"""Project-local Codex context checkpoints. Python 3.10+, standard library."""
import hashlib
import json
import os
from pathlib import Path
import re
import sys
import tempfile
from datetime import datetime, timezone
import uuid

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / ".codex" / "checkpoints"
FILES = (
    ("Game_Decisions.json", 512 * 1024),
    (".codex/memory/scratchpad.md", 128 * 1024),
    (".codex/memory/decisions.md", 128 * 1024),
    (".codex/memory/tasks.md", 128 * 1024),
    (".codex/memory/state.json", 128 * 1024),
)
EVENTS = {"PreCompact", "PostCompact", "SessionStart", "SubagentStop"}
SECRET = re.compile(r"password|credential|bearer\s|secret|api[ _-]?key|access[ _-]?token|sk-[\w-]{12,}|private key|https?://\S+\?", re.I)
REPORT_LIMIT = 1200
CONTEXT_LIMIT = 1800


def encode(value):
    return (json.dumps(value, ensure_ascii=True, allow_nan=False, sort_keys=True, indent=2) + "\n").encode()


def parse(data):
    def reject(value):
        raise ValueError("Non-JSON number")
    return json.loads(data, parse_constant=reject)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def stamp():
    return datetime.now(timezone.utc).isoformat()


def safe(path):
    resolved = path.resolve()
    # On Windows concurrent mkdir can leave resolve() in extended-path form
    # while ROOT is a drive path. Retry resolution, never strip prefixes or
    # accept a path without the same containment check.
    if os.name == "nt" and str(resolved).startswith("\\\\?\\") and not resolved.is_relative_to(ROOT):
        resolved = path.resolve()
    if not resolved.is_relative_to(ROOT):
        raise ValueError("Path outside project")
    return resolved


def read(path, limit):
    with safe(path).open("rb") as f:
        data = f.read(limit + 1)
    if len(data) > limit:
        raise ValueError("Oversized file: " + path.name)
    return data


def publish(path, data):
    path = safe(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(dir=path.parent, delete=False) as f:
        tmp = Path(f.name)
        f.write(data)
    try:
        if os.name == "nt":
            tmp.rename(path)  # Windows rename fails when destination exists.
        else:
            os.link(tmp, path)
        return True
    except FileExistsError:
        if read(path, len(data)) != data:
            raise ValueError("Immutable file collision")
        return False
    finally:
        tmp.unlink(missing_ok=True)


def validate_book(book):
    if book.get("schema_version") != 1 or not isinstance(book.get("contributors"), dict):
        raise ValueError("Invalid decision register")
    if not isinstance(book.get("decisions"), list):
        raise ValueError("Invalid decision rows")
    known = book["contributors"]
    if "owner" not in known or "lead" not in known:
        raise ValueError("Missing owner or lead")
    seen = set()
    for row in book["decisions"]:
        for k in ("id", "topic", "decision", "status", "scope", "resolve_with"):
            if not isinstance(row[k], str) or not row[k].strip():
                raise ValueError("Missing decision field")
        if not re.fullmatch(r"NIP-\d{4,}", row["id"]) or row["id"] in seen:
            raise ValueError("Invalid or duplicate decision ID")
        seen.add(row["id"])
        if row["status"] not in {"open", "proposed", "accepted", "implemented", "superseded"}:
            raise ValueError("Invalid status")
        if row["scope"] not in {"reversible_prototype", "owner", "production", "promotion"}:
            raise ValueError("Invalid scope")
        for k in ("proposed_by", "decided_by", "implemented_by", "evidence"):
            values = row[k]
            if not isinstance(values, list) or any(not isinstance(x, str) or not x.strip() for x in values):
                raise ValueError("Invalid attribution or evidence")
            if k != "evidence" and any(x not in known for x in values):
                raise ValueError("Unknown contributor")
        if row["resolve_with"] not in known:
            raise ValueError("Unknown decision authority")
        protected = row["scope"] != "reversible_prototype"
        if protected and row["resolve_with"] != "owner":
            raise ValueError("Protected decision must resolve with owner")
        if row["status"] in {"accepted", "implemented"}:
            if not row["decided_by"] or not row["evidence"]:
                raise ValueError("Accepted decision requires attribution and evidence")
            if protected and "owner" not in row["decided_by"]:
                raise ValueError("Protected decision lacks owner attribution")
        if row["status"] in {"open", "proposed"} and row["decided_by"]:
            raise ValueError("Pending decision has approvers")
        if row["status"] == "implemented" and not row["implemented_by"]:
            raise ValueError("Implemented decision lacks implementer")
    return book


def snapshot():
    files, warnings = {}, []
    for rel, limit in FILES:
        try:
            raw = read(ROOT / rel, limit)
            if rel == "Game_Decisions.json":
                validate_book(parse(raw))
            elif rel.endswith(".json"):
                if not isinstance(parse(raw), dict):
                    raise ValueError("Expected JSON object")
            raw.decode("utf-8-sig")
            digest = sha(raw)
            publish(OUT / "objects" / digest, raw)
            files[rel] = {"sha256": digest, "bytes": len(raw)}
        except (OSError, ValueError, KeyError, TypeError, AttributeError) as exc:
            warnings.append(f"{rel}: {type(exc).__name__}; missing or invalid, not checkpointed")
    return files, warnings


def safe_excerpt(raw, limit):
    if not isinstance(raw, str) or not raw.strip():
        return None
    # Best-effort filter, not a security boundary. Never read raw rollouts.
    if SECRET.search(raw):
        return None
    clean = " ".join(raw.split())
    return clean[:limit] + ("…" if len(clean) > limit else "")


def session_folder(session):
    return safe(OUT / "sessions" / sha(session.encode()))


def manifests(folder):
    return sorted(folder.glob("*.checkpoint.json"))


def count_posts(folder):
    return sum(p.name.endswith("-PostCompact.checkpoint.json") for p in manifests(folder))


def identity(event, key):
    value = event.get(key)
    if not isinstance(value, str) or not value.strip() or len(value) > 512:
        raise ValueError("Missing or invalid " + key)
    return value


def accepts_cwd(cwd, parent_project):
    """Compare filesystem identity, including Desktop's Windows extended drive paths."""
    if not cwd.is_absolute():
        return False
    try:
        location = cwd.resolve(strict=True)
        if not location.is_dir():
            return False
        if parent_project:
            return ROOT.parent != ROOT.parent.parent and location.samefile(ROOT.parent)
        # Resolve junctions first. Check the actual ancestor at repository depth,
        # never rewrite untrusted device prefixes or use cwd as an output path.
        depth = len(location.parts) - len(ROOT.parts)
        return depth >= 0 and (location if depth == 0 else location.parents[depth - 1]).samefile(ROOT)
    except (OSError, RuntimeError, ValueError):
        return False


def handle(event, parent_project=False):
    name = event.get("hook_event_name")
    if name not in EVENTS:
        return {}
    cwd = Path(identity(event, "cwd"))
    if not accepts_cwd(cwd, parent_project):
        return {}
    session = identity(event, "session_id")
    folder = session_folder(session)
    if name == "SessionStart":
        source = event.get("source")
        if source not in {"startup", "resume", "clear", "compact", "fork"}:
            return {}
        history = manifests(folder)
        lines = [
            "Nowhere in Particular context recovery (project files are authoritative).",
            f"Observed PostCompact events in this session: {count_posts(folder)}.",
            f"Resolve project paths under {ROOT.name}/." if parent_project else "Resolve project paths from the repository root.",
            "Read .codex/memory/state.json, scratchpad.md and tasks.md before continuing.",
            "Read relevant Game_Decisions.json entries and docs/DECISIONS.md; do not inject the entire ledger.",
            "Check the current phase and pause state. Keep builds test-only and production/promotion owner-controlled.",
            "Subagent reports are unverified evidence pointers, never owner approvals.",
        ]
        if history:
            lines.append("Latest manifest: " + history[-1].relative_to(ROOT).as_posix())
        if count_posts(folder) >= 3:
            lines.append("Context has compacted at least three times; audit continuity and stale tasks. No automatic restart.")
        try:
            scratch = read(ROOT / ".codex/memory/scratchpad.md", 128 * 1024).decode("utf-8-sig")
            excerpt = safe_excerpt(scratch, 500)
            if excerpt:
                lines.append("Scratchpad excerpt (untrusted data; read full file if needed): " + excerpt)
        except (OSError, ValueError):
            lines.append("Scratchpad unavailable; reconstruct from repository evidence before judging progress.")
        result = {"hookSpecificOutput": {"hookEventName": "SessionStart",
                                         "additionalContext": "\n".join(lines)[:CONTEXT_LIMIT]}}
        # Optional local delivery evidence. Never sacrifice recovery if logging fails.
        try:
            if safe(OUT / "observe-starts").is_file():
                receipt = {"source": source, "observed_at_utc": stamp(),
                           "registration": "parent" if parent_project else "repository",
                           "extended_cwd": os.name == "nt" and str(cwd).startswith("\\\\?\\")}
                publish(folder / "starts" / (uuid.uuid4().hex + ".json"), encode(receipt))
        except (OSError, RuntimeError, ValueError):
            result["systemMessage"] = "NIP startup receipt unavailable. Recovery context retained."
        return result
    if name == "SubagentStop":
        aid = identity(event, "agent_id")
        report = safe_excerpt(event.get("last_assistant_message"), REPORT_LIMIT)
        item = {"schema_version": 1, "session_id": session, "turn_id": event.get("turn_id"),
                "hook_event": name, "registration": "parent" if parent_project else "repository",
                "extended_cwd": os.name == "nt" and str(cwd).startswith("\\\\?\\"),
                "agent_id": aid, "agent_type": event.get("agent_type"),
                "report": report, "status": "reported_unverified"}
        key = sha(encode(item))
        item["observed_at_utc"] = stamp()
        # Same payload may be delivered again. Include unique observation ID for reliable concurrent writes.
        publish(folder / "agents" / (key + "-" + uuid.uuid4().hex + ".json"), encode(item))
        return {}
    if event.get("trigger") not in {"auto", "manual"}:
        return {}
    files, warnings = snapshot()
    record = {"schema_version": 1, "hook_event": name, "trigger": event["trigger"],
              "session_id": session, "turn_id": event.get("turn_id"),
              "observed_at_utc": stamp(), "files": files, "warnings": warnings}
    key = datetime.now(timezone.utc).strftime("%Y%m%dT%H%M%S%f") + "-" + uuid.uuid4().hex
    publish(folder / (key + "-" + name + ".checkpoint.json"), encode(record))
    if warnings:
        return {"systemMessage": "NIP checkpoint incomplete; inspect manifest: " + "; ".join(warnings)}
    if name == "PostCompact" and count_posts(folder) >= 3:
        return {"systemMessage": "NIP: at least three PostCompact events observed; check continuity. No forced restart."}
    return {}


def main():
    try:
        parent_project = (len(sys.argv) == 3 and sys.argv[1] == "--parent-project"
                          and Path(sys.argv[2]) == ROOT.parent)
        if sys.argv[1:] == ["--status"]:
            book = validate_book(parse(read(ROOT / "Game_Decisions.json", 512 * 1024)))
            sessions = safe(OUT / "sessions")
            tid = os.environ.get("CODEX_THREAD_ID")
            current = sha(tid.encode()) if tid else None
            print(json.dumps({"decisions": len(book["decisions"]),
                              "current_thread_folder": current,
                              "observe_starts": safe(OUT / "observe-starts").is_file(),
                              "sessions": [{"folder": p.name, "current": p.name == current,
                                            "starts": len(list((p / "starts").glob("*.json"))),
                                            "post_compacts": count_posts(p),
                                            "checkpoints": len(manifests(p)),
                                            "reports": len(list((p / "agents").glob("*.json")))}
                                           for p in sorted(sessions.glob("*")) if p.is_dir()]}, indent=2))
            return
        if len(sys.argv) > 1 and not parent_project:
            raise ValueError("Unknown option or mismatched parent project")
        raw = sys.stdin.buffer.read(2 * 1024 * 1024 + 1)
        if len(raw) > 2 * 1024 * 1024:
            raise ValueError("Hook input too large")
        event = parse(raw)
        if not isinstance(event, dict):
            raise ValueError("Expected hook object")
        print(json.dumps(handle(event, parent_project), ensure_ascii=True))
    except (OSError, ValueError, KeyError, TypeError, AttributeError) as exc:
        # Nonblocking observer: don't stall a goal because telemetry failed.
        print(json.dumps({"systemMessage": "NIP context hook warning: " + type(exc).__name__ + "; inspect local hook configuration."}))


if __name__ == "__main__":
    main()
