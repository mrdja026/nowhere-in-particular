"""Read hook metadata via the installed Codex app-server protocol. No turns, trust edits or event injection."""
from pathlib import Path
import json,subprocess,shutil,sys
notifications=[]
def inspect(msg):
    if msg.get('method','').startswith('hook/'):
        run=msg['params']['run']
        row={k:run[k] for k in ['eventName','status']}
        row['project']=Path(run['sourcePath'])==parent/'.codex/hooks.json'
        notifications.append(row)
root=Path(__file__).resolve().parents[2]
parent=root.parent
cmd=shutil.which("codex.cmd") or shutil.which("codex")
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
                inspect(answer)
                if answer.get("id")==i:
                    if 'error' in answer:raise RuntimeError(answer['error'].get('code'))
                    return answer["result"]
            raise RuntimeError('No response')
    send("initialize",{"clientInfo":{"name":"nip_check","title":"NIP","version":"1"},"capabilities":{"experimentalApi":True}},1)
    send("initialized",{})
    result=send("hooks/list",{"cwds":[str(parent)]},2)
    info=list(summarize(result))
    print(json.dumps(info,indent=2),flush=True)
    if "--startup-check" in sys.argv:
        send("thread/start",{"cwd":str(parent),"ephemeral":True,"sandbox":"read-only"},3)
        # No model turn. A bounded series of read-only requests lets asynchronous events arrive.
        import time
        for i in range(4,12):
            time.sleep(.32)
            send("hooks/list",{"cwds":[str(parent)]},i)
        print(json.dumps(notifications),flush=True)
    client.stdin.close()
    assert len(info)==4 and all(i['enabled'] and i['trustStatus']=='trusted' for i in info),list(result.keys())
