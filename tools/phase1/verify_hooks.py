"""Read hook metadata via the installed Codex app-server protocol. No turns, trust edits or event injection."""
from pathlib import Path
import argparse
import json
import os
import shutil
import subprocess
import sys

root=Path(__file__).resolve().parents[2]
parent=root.parent
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--startup-check", action="store_true",
                    help="Require a local SessionStart receipt for this CODEX_THREAD_ID")
if parser.parse_args().startup_check:
    tid = os.environ.get("CODEX_THREAD_ID")
    if not tid:
        parser.error("Run from the Codex thread being checked")
    sys.path.insert(0, str(root / "tools"))
    from nip_context_hook import parse, read, session_folder
    folder = session_folder(tid)
    latest = max((parse(read(p, 2048)) for p in (folder / "starts").glob("*.json")),
                 key=lambda item: item["observed_at_utc"], default=None)
    print(json.dumps({"current_thread_folder": folder.name, "latest_start": latest}, indent=2))
    sys.exit(0 if latest else 1)

cmd = os.environ.get("CODEX_APP_RUNTIME_CLI_PATH") or shutil.which("codex.cmd") or shutil.which("codex")
if not cmd:
    parser.error("Codex runtime unavailable")
def summarize(x):
    if isinstance(x,dict):
        if "eventName" in x and "nip_context_hook.py" in str(x):
            yield {k:x[k] for k in ["eventName","trustStatus","enabled"]}
        for v in x.values():yield from summarize(v)
    if isinstance(x,list):
        for v in x:yield from summarize(v)
with subprocess.Popen([cmd,"app-server"],cwd=parent,text=True,stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.DEVNULL,encoding="utf-8") as client:
    import threading
    def stop_check():
        if client.poll() is None:
            client.stdin.close()
    timeout=threading.Timer(18,stop_check)
    timeout.daemon=True
    timeout.start()
    def send(method,params,i=None):
        payload={"method":method,"params":params}
        if i:payload["id"]=i
        client.stdin.write(json.dumps(payload)+"\n");client.stdin.flush()
        if i:
            for msg in client.stdout:
                answer=json.loads(msg)
                if answer.get("id")==i:
                    if 'error' in answer:raise RuntimeError(answer['error'].get('code'))
                    return answer["result"]
            raise RuntimeError('No response')
    send("initialize",{"clientInfo":{"name":"nip_check","title":"NIP","version":"1"},"capabilities":{"experimentalApi":True}},1)
    send("initialized",{})
    result=send("hooks/list",{"cwds":[str(parent)]},2)
    info=list(summarize(result))
    print(json.dumps({"scope": "fresh discovery only", "hooks": info}, indent=2), flush=True)
    client.stdin.close()
    expected = {"preCompact", "postCompact", "sessionStart", "subagentStop"}
    if (len(info) != 4 or {i["eventName"] for i in info} != expected or
            not all(i["enabled"] and i["trustStatus"] == "trusted" for i in info)):
        sys.exit("Expected four enabled, trusted parent hooks.")
