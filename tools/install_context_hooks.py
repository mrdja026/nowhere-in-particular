"""Merge project-local hooks, preserving unrelated handlers. No trust changes."""
import argparse
import json
import os
from pathlib import Path
import shlex
import sys
import tempfile

ROOT = Path(__file__).resolve().parents[1]
HOOK = ROOT / "tools" / "nip_context_hook.py"
MATCH = {"SessionStart": "^(startup|resume|clear|compact|fork)$",
         "PreCompact": "^(auto|manual)$", "PostCompact": "^(auto|manual)$",
         "SubagentStop": None}


def command(parent_project=False):
    args = [str(Path(sys.executable).resolve()), "-I", "-B", str(HOOK)]
    if parent_project:
        args.extend(["--parent-project", str(ROOT.parent)])
    if os.name == "nt":
        # Codex command hooks use PowerShell on Windows; single-quoted literals
        # prevent interpolation, and double embedded apostrophes.
        quote = lambda s: "'" + s.replace("'", "''") + "'"
        return "& " + " ".join(quote(s) for s in args)
    return shlex.join(args)


def install(parent_project=False):
    scope = ROOT.parent if parent_project else ROOT
    if parent_project and scope == scope.parent:
        raise ValueError("Refusing to install at filesystem root")
    target = scope / ".codex" / "hooks.json"
    if target.resolve() != target:
        raise ValueError("Hook configuration outside project")
    if not HOOK.is_file():
        raise ValueError("Missing hook script")
    original = target.read_bytes() if target.exists() else None
    cfg = json.loads(original.decode("utf-8-sig")) if original is not None else {}
    events = cfg.setdefault("hooks", {})
    cmd = command(parent_project)
    changed = False
    for event, matcher in MATCH.items():
        groups = events.setdefault(event, [])
        handler = {"type": "command", "command": cmd, "timeout": 15}
        if parent_project:
            handler["statusMessage"] = "Nowhere in Particular / " + event
        entry = {"hooks": [handler]}
        if matcher:
            entry["matcher"] = matcher
        found = False
        for group in groups:
            for old in group.get("hooks", []):
                old_cmd = old.get("command", "")
                if isinstance(old_cmd, str) and ("nip_context_hook.py" in old_cmd or "post_compact.py" in old_cmd):
                    if old != handler or group.get("matcher") != matcher:
                        raise ValueError(f"Conflicting context hook in {event}; inspect and merge manually")
                    if found:
                        raise ValueError(f"Duplicate NIP handler in {event}; remove duplicate manually")
                    found = True
        if not found:
            groups.append(entry)
            changed = True
    if not changed:
        return False
    target.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(dir=target.parent, delete=False) as f:
        tmp = Path(f.name)
        f.write((json.dumps(cfg, indent=2) + "\n").encode())
    try:
        if (target.read_bytes() if target.exists() else None) != original:
            raise ValueError("Configuration changed during installation; retry")
        if original is not None:
            backup = target.with_name("hooks.before-nip.json")
            if not backup.exists():
                with backup.open("xb") as f:
                    f.write(original)
        os.replace(tmp, target)
    finally:
        tmp.unlink(missing_ok=True)
    return True


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--parent-project", action="store_true",
                        help="Install only for sessions rooted at the immediate parent of this repository")
    parent = parser.parse_args().parent_project
    try:
        print("Installed/merged" if install(parent) else "Already installed",
              (ROOT.parent if parent else ROOT) / ".codex" / "hooks.json")
        print("Review and trust the specific project commands in Codex /hooks; do not bypass trust.")
    except (OSError, ValueError, KeyError, TypeError, AttributeError) as exc:
        print("Not installed:", exc, file=sys.stderr)
        sys.exit(1)
