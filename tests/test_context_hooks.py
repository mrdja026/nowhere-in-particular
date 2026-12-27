"""Synthetic hook contract tests. They do not invoke a running Codex client."""
import concurrent.futures
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import unittest

PACKAGE = Path(__file__).resolve().parents[1]


class Hooks(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory(prefix="nip hooks ")
        self.root = Path(self.tmp.name) / "project with spaces"
        self.root.mkdir()
        for name in ("tools", ".codex", "Game_Decisions.json"):
            source = PACKAGE / name
            if source.is_dir():
                shutil.copytree(source, self.root / name)
            else:
                shutil.copy2(source, self.root / name)
        self.out = self.root / ".codex/checkpoints"
        self.script = self.root / "tools/nip_context_hook.py"
        self.base = {"session_id": "session-1", "turn_id": "turn-1", "cwd": str(self.root),
                     "transcript_path": str(self.root / "private.jsonl")}
        (self.root / "private.jsonl").write_text("RAW_PRIVATE_TRANSCRIPT_SHOULD_NOT_BE_READ")
        self.session = self.out / "sessions" / hashlib.sha256(b"session-1").hexdigest()

    def tearDown(self):
        self.tmp.cleanup()

    def call(self, name, **kwargs):
        payload = dict(self.base, hook_event_name=name, **kwargs)
        p = subprocess.run([sys.executable, "-I", "-B", str(self.script)],
                           input=json.dumps(payload), text=True, capture_output=True, check=True)
        return json.loads(p.stdout)

    def test_checkpoint_dedup_and_exact_bytes(self):
        self.assertEqual(self.call("PreCompact", trigger="manual"), {})
        self.assertEqual(self.call("PostCompact", trigger="manual"), {})
        files = list(self.session.glob("*.checkpoint.json"))
        self.assertEqual(len(files), 2)
        self.assertEqual(len(list((self.out / "objects").iterdir())), 5)
        for path in files:
            data = json.loads(path.read_text())
            for rel, ref in data["files"].items():
                self.assertEqual((self.out / "objects" / ref["sha256"]).read_bytes(),
                                 (self.root / rel).read_bytes())
        self.assertNotIn("RAW_PRIVATE_TRANSCRIPT", str([x.read_bytes() for x in self.out.rglob("*") if x.is_file()]))

    def test_recovery_bounded_and_counted(self):
        for _ in range(3):
            self.call("PostCompact", trigger="auto")
        before = list(self.out.rglob("*"))
        result = self.call("SessionStart", source="compact")["hookSpecificOutput"]
        self.assertEqual(result["hookEventName"], "SessionStart")
        self.assertLessEqual(len(result["additionalContext"]), 1800)
        self.assertIn("session: 3", result["additionalContext"])
        self.assertIn("No automatic restart", result["additionalContext"])
        self.assertEqual(before, list(self.out.rglob("*")))
        for source in ("startup", "resume", "clear", "fork"):
            self.assertIn("hookSpecificOutput", self.call("SessionStart", source=source))

    def test_concurrency_and_report_privacy(self):
        with concurrent.futures.ThreadPoolExecutor(max_workers=8) as pool:
            events = [pool.submit(self.call, "PreCompact", trigger="auto") for _ in range(4)]
            events += [pool.submit(self.call, "SubagentStop", agent_id=f"agent-{i}",
                                   agent_type="QA", last_assistant_message="Evidence at tests/report.md") for i in range(4)]
            for e in events:
                self.assertEqual(e.result(), {})
        self.assertEqual(len(list(self.session.glob("*.checkpoint.json"))), 4)
        self.assertEqual(len(list((self.out / "objects").iterdir())), 5)
        reports = list((self.session / "agents").glob("*.json"))
        self.assertEqual(len(reports), 4)
        self.call("SubagentStop", agent_id="secret-agent", last_assistant_message="password: dummy")
        items = [json.loads(p.read_text()) for p in (self.session / "agents").glob("*.json")]
        self.assertTrue(all(x["status"] == "reported_unverified" for x in items))
        self.assertIsNone(next(x for x in items if x["agent_id"] == "secret-agent")["report"])

    def test_invalid_decision_preserves_other_snapshots(self):
        self.call("PreCompact", trigger="manual")
        book = self.root / "Game_Decisions.json"
        book.write_text("{bad json")
        self.assertIn("incomplete", self.call("PostCompact", trigger="manual")["systemMessage"])
        last = json.loads(sorted(self.session.glob("*.checkpoint.json"))[-1].read_text())
        self.assertNotIn("Game_Decisions.json", last["files"])
        self.assertTrue(last["warnings"])
        self.assertEqual(len(list((self.out / "objects").iterdir())), 5)

    def test_owner_gate(self):
        path = self.root / "Game_Decisions.json"
        book = json.loads(path.read_text())
        book["decisions"] = [{"id":"NIP-0001","topic":"Production","decision":"Approve",
                              "status":"accepted","scope":"production","resolve_with":"owner",
                              "proposed_by":["lead"],"decided_by":["lead"],"implemented_by":[],
                              "evidence":["ADR.md"]}]
        path.write_text(json.dumps(book))
        self.assertIn("incomplete", self.call("PreCompact", trigger="auto")["systemMessage"])

    def test_external_path_stays_rejected(self):
        import importlib.util
        spec = importlib.util.spec_from_file_location("isolated_hook", self.script)
        hook = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(hook)
        with self.assertRaises(ValueError):
            hook.safe(self.root / ".." / "outside.json")
        self.assertEqual(hook.safe(self.root / "Game_Decisions.json"), self.root.resolve() / "Game_Decisions.json")

    def test_ignored_events_and_wrong_cwd(self):
        self.assertEqual(self.call("Stop"), {})
        self.assertEqual(self.call("PreCompact", trigger="unknown"), {})
        self.base["cwd"] = str(self.root.parent)
        self.assertEqual(self.call("PreCompact", trigger="auto"), {})
        self.assertFalse(self.out.exists())

    def test_installer_merge_idempotence_conflict(self):
        target = self.root / ".codex/hooks.json"
        original = {"hooks":{"Stop":[{"hooks":[{"type":"command","command":"unrelated"}]}]}}
        target.write_text(json.dumps(original))
        install = self.root / "tools/install_context_hooks.py"
        run = lambda: subprocess.run([sys.executable, "-I", "-B", str(install)], capture_output=True, text=True)
        self.assertEqual(run().returncode, 0)
        merged = json.loads(target.read_text())
        self.assertEqual(merged["hooks"]["Stop"], original["hooks"]["Stop"])
        self.assertEqual(len(merged["hooks"]), 5)
        if sys.platform != "win32":
            cmd = merged["hooks"]["PreCompact"][0]["hooks"][0]["command"]
            invoked = subprocess.run(cmd, shell=True, input=json.dumps(dict(self.base, hook_event_name="PreCompact", trigger="manual")), text=True, capture_output=True, check=True)
            self.assertEqual(json.loads(invoked.stdout), {})
            self.assertEqual(len(list(self.session.glob("*.checkpoint.json"))), 1)
        self.assertEqual(json.loads((target.parent / "hooks.before-nip.json").read_text()), original)
        data = target.read_bytes()
        self.assertEqual(run().returncode, 0)
        self.assertEqual(data, target.read_bytes())
        merged["hooks"]["PreCompact"][0]["hooks"][0]["command"] = "old/path/nip_context_hook.py"
        target.write_text(json.dumps(merged))
        before = target.read_bytes()
        self.assertNotEqual(run().returncode, 0)
        self.assertEqual(before, target.read_bytes())

    def test_malformed_input_nonblocking(self):
        out = subprocess.run([sys.executable, "-I", "-B", str(self.script)],
                             input="{bad", text=True, capture_output=True, check=True)
        self.assertIn("warning", json.loads(out.stdout)["systemMessage"])


if __name__ == "__main__":
    unittest.main()
