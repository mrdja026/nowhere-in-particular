"""Read live receipts and hash curated snapshots without invoking hooks."""
import argparse, datetime, hashlib, json, os, re
from pathlib import Path
arg=argparse.ArgumentParser(description=__doc__)
arg.add_argument('run')
name=arg.parse_args().run
if not re.fullmatch('[A-Za-z0-9_-]+', name):raise ValueError(name)
base=Path(__file__).resolve().parents[2]
p=base/'.codex/checkpoints'
thread=os.environ['CODEX_THREAD_ID']
session=p/'sessions'/hashlib.sha256(thread.encode()).hexdigest()
if not session.is_dir():raise ValueError('Missing thread folder')
read=lambda f:json.loads(f.read_bytes())
hashof=lambda raw:hashlib.sha256(raw).hexdigest()
agents={}
for f in (session/'agents').glob('*.json'):
    a=read(f)
    if a['session_id']!=thread:raise ValueError(f)
    agents[a['turn_id']]={k:a[k] for k in ('agent_id','turn_id','session_id','hook_event','observed_at_utc')}
    agents[a['turn_id']]['record']=f.name;agents[a['turn_id']]['marker']=a['report'][:22]
names={'.codex/memory/'+k for k in ('scratchpad.md','decisions.md','tasks.md','state.json')}|{'Game_Decisions.json'}
records=[]
for f in sorted(session.glob('*Compact.checkpoint.json')):
    d=read(f)
    if d['warnings'] or d['session_id']!=thread or set(d['files'])!=names:raise ValueError(f)
    for info in d['files'].values():
        digest=info['sha256']
        if not re.fullmatch('[a-f0-9]{64}',digest):raise ValueError(digest)
        raw=(p/'objects'/digest).read_bytes()
        if len(raw)!=info['bytes'] or hashof(raw)!=digest:raise ValueError(f)
    records.append(dict(path=f.name,verified=True,matchingAgentTurn=agents.get(d['turn_id']),checkpoint=d))
result=dict(utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),session=session.name,receipts=len(agents),
            agents=list(agents.values()),verified=records,liveHashes={k:hashof((base/k).read_bytes()) for k in sorted(names)})
out=base/'evidence/phase41'/name
out.mkdir()
(out/'manifest.json').write_text(json.dumps(result,indent=2)+'\n')
print(session.name,len(agents),'agent deliveries',len(records),'verified manifests')
for r in records:print(r['path'][:15],(r['matchingAgentTurn'] or {}).get('agent_id','no matching agent record'))
