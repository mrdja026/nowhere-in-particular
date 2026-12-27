"""Merge project-local hooks, preserving unrelated handlers. No trust changes."""
import json
import os
from pathlib import Path
import shlex
import sys
import tempfile

ROOT = Path(__file__).resolve().parents[1]
TARGET = ROOT / ".codex" / "hooks.json"
HOOK = ROOT / "tools" / "nip_context_hook.py"
MATCH = {"SessionStart": "^(startup|resume|clear|compact|fork)$",
         "PreCompact": "^(auto|manual)$", "PostCompact": "^(auto|manual)$",
         "SubagentStop": None}


def command():
    args = [str(Path(sys.executable).resolve()), "-I", "-B", str(HOOK)]
    if os.name == "nt":
        # Codex command hooks use PowerShell on Windows; single-quoted literals
        # prevent interpolation, and double embedded apostrophes.
        quote = lambda s: "'" + s.replace("'", "''") + "'"
        return "& " + " ".join(quote(s) for s in args)
    return shlex.join(args)


def install():
    if not TARGET.resolve().is_relative_to(ROOT):
        raise ValueError("Hook configuration outside project")
    if not HOOK.is_file():
        raise ValueError("Missing hook script")
    cfg = json.loads(TARGET.read_text(encoding="utf-8-sig")) if TARGET.exists() else {}
    events = cfg.setdefault("hooks", {})
    cmd = command()
    changed = False
    for event, matcher in MATCH.items():
        groups = events.setdefault(event, [])
        handler = {"type": "command", "command": cmd, "timeout": 15}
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
    TARGET.parent.mkdir(parents=True, exist_ok=True)
    original = TARGET.read_bytes() if TARGET.exists() else None
    with tempfile.NamedTemporaryFile(dir=TARGET.parent, delete=False) as f:
        tmp = Path(f.name)
        f.write((json.dumps(cfg, indent=2) + "\n").encode())
    try:
        if (TARGET.read_bytes() if TARGET.exists() else None) != original:
            raise ValueError("Configuration changed during installation; retry")
        if original is not None:
            backup = TARGET.with_name("hooks.before-nip.json")
            if not backup.exists():
                with backup.open("xb") as f:
                    f.write(original)
        os.replace(tmp, TARGET)
    finally:
        tmp.unlink(missing_ok=True)
    return True


if __name__ == "__main__":
    try:
        print("Installed/merged" if install() else "Already installed", TARGET)
        print("Review and trust the specific project commands in Codex /hooks; do not bypass trust.")
    except (OSError, ValueError, KeyError, TypeError, AttributeError) as exc:
        print("Not installed:", exc, file=sys.stderr)
        sys.exit(1)
