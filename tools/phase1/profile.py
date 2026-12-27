"""Summarize untouched per-frame exports from the Phase 1 test player."""
from pathlib import Path
import sys,csv,json,statistics,math
root=Path("evidence/phase1")
def report(run):
 folder=root/run
 rows=list(csv.DictReader((folder/'frames.csv').open()))
 first,last=[json.loads((folder/(key+'.json')).read_bytes()) for key in ('initial','arrival')]
 def values(field):return [float(r[field]) for r in rows]
 def costs(field):
  valid=sorted(x for x in values(field) if x>0)
  if not valid:return None
  return dict(samples=len(valid),mean=statistics.mean(valid),p95=valid[math.ceil(.95*len(valid))-1],
    p99=valid[math.ceil(.99*len(valid))-1],maximum=valid[-1])
 frames=values('ms')
 seconds=sum(frames)*.001
 v=sorted(frames,reverse=True)
 n=math.ceil(.01*len(v))
 return dict(run=run,seed=first['seed'],build=first["build"],preset=first["preset"],scale=first["scaling"],display=[first["width"],first["height"]],
    checks=(folder/'checks.tsv').read_text().splitlines(),frames=len(rows),seconds=seconds,fps=len(rows)/seconds,
    worstPercentFps=1000/statistics.mean(v[:n]),misses=sum(x>1000/120 for x in v),frameMs=costs("ms"),
    cpuMs=costs("cpuMs"),gpuMs=costs("gpuMs"),renderCpuMs=costs("renderMs"),physicsMs=costs("physicsMs"),
    memoryMiB=max(values('memoryMiB')),rssMiB=max(values('rssMiB')),chunks=sorted(set(values("chunks"))),
    surfaces=sorted(set(x.get('surface','unlogged') for x in rows)),wheelContactMin=min(values("contacts")),
    damage=last['damage'],crashed=last['crashed'],z=last['car']['z'])
summary=[report(x) for x in sys.argv[1:]]
(root/'benchmark.json').write_text(json.dumps(summary,indent=2)+'\n')
for r in summary:
 print(r["run"],r["display"],r["scale"],round(r["fps"],1),'fps',round(r["worstPercentFps"],1),'1%',r["misses"],'missed',
       round(r['frameMs']['p95'],2),'p95',round(r['frameMs']['p99'],2),'p99',r['surfaces'],round(r['z'],1),'m')
