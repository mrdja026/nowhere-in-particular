"""Lead-only milestone writer, from the repository root. JSON input on stdin."""
from datetime import datetime,timezone
import json,sys
from pathlib import Path
now=datetime.now(timezone.utc).isoformat()
p=Path("Game_Decisions.json")
b=json.loads(p.read_bytes())
m=Path(".codex/memory")
s=json.loads((m/"state.json").read_bytes())
d=json.load(sys.stdin)
s["prepared_goal"]["status"]="delivered"
b["contributors"].update(d.get("people",{}))
idx=""
for row in d.get("rows",[]):
 topic,decision,rationale,alternatives,by,evidence,*rest=row
 scope=rest[0] if rest else "reversible_prototype"
 who=by.split()
 status={"owner":"accepted","production":"proposed"}.get(scope,"implemented")
 num="NIP-%04d"%(len(b["decisions"])+1)
 b["decisions"].append(dict(id=num,topic=topic,decision=decision,rationale=rationale,alternatives=alternatives.split("|"),scope=scope,status=status,proposed_by=who,decided_by=[] if status=="proposed" else ["owner" if scope=="owner" else "lead41"],implemented_by=who if status=="implemented" else [],resolve_with="lead41" if scope=="reversible_prototype" else "owner",evidence=evidence.split(),reviewed_by=rest[1:] or [],utc=now))
 idx+=f"- {num} {topic} ({status}) {decision}\n"
def write(path,data):
 tmp=path.with_suffix(".pending")
 tmp.write_text(data,encoding="utf8",newline="\n")
 tmp.replace(path)
sys.path.insert(0,"tools")
from nip_context_hook import validate_book
validate_book(b)
s.update(phase=4,subphase='4.1',promotion_approved=False,status=d["status"],progress=d["progress"],next=d["next"],utc=now)
if "live_hooks" in d:s["live_hooks"]=d["live_hooks"]
write(p,json.dumps(b,indent=2)+"\n")
write(m/"state.json",json.dumps(s,indent=2)+"\n")
for path,msg in [("tasks.md",f"- {now} {s['status']} / {s['progress']} Next — {s['next']}\n"),("decisions.md",idx)]:
 write(m/path,(m/path).read_text(encoding="utf8")+msg)
write(m/"scratchpad.md",f"""# Phase 4.1 / {s['status']}
Owner requested Phase 4.1 for autonomous test only. {s['progress']}

Next — {s['next']}

{s['live_hooks']} Check manifests after natural compaction. Never restart on count. Read PHASE_4.md and Reports/Phase41. Keep earlier deliveries intact, unique evidence/phase41 runs, Builds/Test/Phase41 only. Lead handles builds, integration, local commits, ledger. No push, production, promotion or Phase 5.
""")
