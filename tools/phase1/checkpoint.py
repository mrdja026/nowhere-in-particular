"""Lead only. Run from repository root. Never manufacture hook events."""
from pathlib import Path
import json,sys,datetime
mem=Path('.codex/memory')
book=Path('Game_Decisions.json')
b=json.loads(book.read_bytes()); state=json.loads((mem/'state.json').read_bytes())
def dump(p,s): p.write_text(s,encoding='utf8',newline='\n')
stage,progress,todo,live=sys.argv[1:5]
now=datetime.datetime.now(datetime.timezone.utc).isoformat()
state.update(phase=1,status=stage,progress=progress,next=todo,utc=now,live_hooks=live)
for alias in ('cabin1','hands1','forest1'):b['contributors'][alias]='/root/'+alias
for line in sys.argv[5:]:
 topic,choice,why,alt,authors,ev=line.split('|')
 if any(x["topic"]==topic for x in b['decisions']):continue
 who=authors.split(',')
 for a in who:
  if a not in b['contributors']:b['contributors'][a]='/root/'+a
 approved=who==['owner']
 proposal=topic.startswith("ADR-1")
 key=f"NIP-{len(b['decisions'])+1:04}"
 status='accepted' if approved else 'proposed' if proposal else 'implemented'
 b['decisions'].append(dict(id=key,topic=topic,decision=choice,rationale=why,alternatives=alt.split(';'),scope='owner' if approved else 'production' if proposal else 'reversible_prototype',status=status,proposed_by=who,decided_by=who if approved else [] if proposal else ['lead'],implemented_by=[] if proposal or approved else who,resolve_with='owner' if proposal or approved else 'lead',evidence=ev.split(';'),utc=now))
 with (mem/'decisions.md').open('a',encoding='utf8') as f:f.write(f'- {key} {topic} ({status}) {choice}\n')
dump(book,json.dumps(b,indent=2)+'\n')
dump(mem/'state.json',json.dumps(state,indent=2)+'\n')
dump(mem/'scratchpad.md',f'# Phase 1 / {stage}\n\n{progress}\n\nNext — {todo}\n\nHooks — {live}\n\nRead Reports/Phase1, Game_Decisions.json, docs/ROADMAP.md. Preserve df54212 driving, local commits only. Isolate in Test and Builds/Test/Phase1. No production approval, promotion, automatic restart or Phase 2.\n')
p=mem/'tasks.md'
if stage=='resumed':dump(p,p.read_text(encoding='utf8').split('## Phase 1')[0]+'## Phase 1\n')
with p.open('a',encoding='utf8') as f:f.write(f'- {stage} / {progress} Next — {todo}\n')
