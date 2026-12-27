"""Summarize verified traces. Keep individual crossings and every frame hitch."""
import argparse
import csv
import json
import re
from pathlib import Path
from analyze import BASE, timing

parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('out')
parser.add_argument('reports',nargs='+')
cfg=parser.parse_args()
for name in [cfg.out,*cfg.reports]:
    if not re.fullmatch('[A-Za-z0-9_-]+', name):
        raise ValueError(name)
out=BASE/cfg.out
data=[r for name in cfg.reports for r in json.loads((BASE/name/'metrics.json').read_bytes())]
if any(r['validity']!='VALID' for r in data) or len({r['source'] for r in data})!=1:
    raise ValueError('Expected one build and valid traces')
if len(set(r['run'] for r in data))!=len(data):
    raise ValueError('Duplicate run')
out.mkdir()
rows=['# Ride detail','', 'Wall time uses Unity frame intervals. Sim time is the in-world driving duration. All memory in MiB. Durations and samples omit the warmup except for process counters and start times.', '']
def table(title, header, line):
    rows.extend(['## '+title,'','| Run | '+header+' |','|---|'+'---:|'*(1+header.count('|'))])
    for r in data:
        values=line(r)
        rows.append('| ['+r['run']+'](../'+r['run']+'/frames.csv) | '+' | '.join('n/a' if v is None else f'{v:.2f}' if isinstance(v,float) else str(v) for v in values)+' |')
    rows.append('')

table('Timing','Warm frames | Start s | Ready s | Sim s | Wall s | Samples | FPS | 1% low | Median ms | p95 | p99 | Worst | >8.33 | >16.67 | >33.33 | >50',
lambda r:[r['settleFrames'], r['launchToStartupFileSeconds'], r['launchToInitialFileSeconds'],r['recordedSimSeconds']]+[r['timing'][k] for k in 'seconds n fps low1 median p95 p99 peak over833 over1667 over3333 over50'.split()])
table('Frame work in ms','CPU avg | Render avg | GPU avg | GPU samples | Physics avg | Physics p99 | Stream peak | Stream ≥4 frames | After tile p99 | Open road p99',
lambda r:[r['cpu']['mean'], r['render']['mean'],r['gpu']['mean'],r['gpu']['n'],r['physicsMs']['mean'],r['physicsMs']['p99'],r['stream']['streamMs']['peak'],r['stream']['atLeast4ms'],r['windows']['afterTileChange']['p99'],r['windows']['openRoad']['p99']])
table('Travel and residency','Metres | Peak speed m/s | Offset m | <4 contacts | Zero | Live peak | Queue peak | Loads | Evictions | Reloads | Worker p95 ms | Publish p95 | Latency p95 | Latency max',
lambda r:[r['ride'][k] for k in 'metres maxSpeed maxOffset framesBelowFour zeroContactFrames'.split()]+[r['stream'][k] for k in 'peakLive maxQueue loads evictions reloads'.split()]+[r['stream']['duringRide'][k]['p95'] for k in 'generateMs publishMs latencyMs'.split()]+[r['stream']['duringRide']['latencyMs']['peak']])
table('Memory and CPU','Unity peak | RSS peak | RSS growth | Gen 0 | WDDM samples | Dedicated peak | Shared peak | Private peak | Process CPU s',
lambda r:[r['unityMiB']['peak'],r['rssMiB']['peak'],r['rssMiB']['medianGrowth'],r['gc0'],r.get('processSamples')]+[(r.get(k) or {}).get('peak') for k in 'vramMiB sharedGpuMiB privateMiB'.split()]+[r.get('processCpuSeconds')])

pools={}
with (out/'crossings.csv').open('x', newline='') as crossings, (out/'hitches.csv').open('x', newline='') as slow:
    w=csv.writer(crossings)
    w.writerow('run type roads clipped beginFrame lastFrame metres contacts loads frames p99 peak over833'.split())
    z=csv.writer(slow)
    z.writerow('run frame ms x y z road speed previousStreamMs previousLoads previousEvictions pending previousGC'.split())
    for r in data:
        for c in r['ride']['crossings']:
            t=c['timing']
            w.writerow([r['run'],c['kind'],','.join(map(str,c['roads'])),c['clipped'],c['startFrame'],c['lastFrame'],c['sampledMetres'],c['minContacts'],c['loads'],t['n'],t['p99'],t['peak'],t['over833']])
        with (BASE/r['run']/'frames.csv').open(encoding='utf-8-sig') as f:
            last=prev=None
            for row in csv.DictReader(f):
                ms=float(row['ms'])
                if r['trial']=='cross':
                    pools.setdefault(r['scaling'],[]).append(ms)
                if ms>8.33:
                    h=last or row
                    g=prev or h
                    z.writerow([r['run']]+[row[k] for k in 'frame ms x y z road speed'.split()]+[h['chunkMs']]+[int(h[k])-int(g[k]) for k in ('loads','evictions')]+[h['queued'],int(h['gc'])-int(g['gc'])])
                prev,last=last,row
summary={k:timing(v) for k,v in pools.items()}
(out/'pooled.json').write_text(json.dumps(summary,indent=2)+'\n',encoding='utf8')
(out/'details.md').write_text('\n'.join(rows)+'\n',encoding='utf8')
print(summary)
