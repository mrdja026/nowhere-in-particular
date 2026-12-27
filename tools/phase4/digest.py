"""Summarize verified traces. Keep individual crossings and every frame hitch."""
import argparse
import csv
import json
import re
from pathlib import Path
from analyze import BASE, timing, digest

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
for r in data:
    if digest(BASE/r['run']/'frames.csv')!=r['traceSha256']['frames.csv']:
        raise ValueError("Frame trace changed after analysis")
out.mkdir()
rows=['# Ride detail','', 'Wall time uses Unity frame intervals. Sim time is the in-world driving duration. All memory in MiB. Durations and samples omit the warmup except for process counters and start times.', '']
def stat(r, key, field='mean'):
    return (r.get(key) or {}).get(field)

def table(title, header, line, digits=2):
    rows.extend(['## '+title,'','| Run | '+header+' |','|---|'+'---:|'*(1+header.count('|'))])
    for r in data:
        values=line(r)
        rows.append('| ['+r['run']+'](../'+r['run']+'/frames.csv) | '+' | '.join('n/a' if v is None else f'{v:.{digits}f}' if isinstance(v,float) else str(v) for v in values)+' |')
    rows.append('')

table('Timing','Warm frames | Start s | Ready s | Sim s | Wall s | Samples | FPS | 1% low | Median ms | p95 | p99 | Worst | >8.33 | >16.67 | >33.33 | >50',
lambda r:[r['settleFrames'], r['launchToStartupFileSeconds'], r['launchToInitialFileSeconds'],r['recordedSimSeconds']]+[r['timing'][k] for k in 'seconds n fps low1 median p95 p99 peak over833 over1667 over3333 over50'.split()])
table('Streaming strategy','Scheduling | Publish | Frames after ≥0.1 ms of stream work | p99 ms | Misses | Hitches with prior tile change | Hitches with Gen 0 at either boundary',
lambda r:[r['streamingMode'],r['tilePublication']]+[stat(r['windows'],'afterStreamWork',k) for k in ('n','p99','over833')]+
         [sum(bool(h['previousLoads'] or h['previousEvictions']) for h in r['hitches']),
          sum(bool(h['previousGC'] or h['currentGC']) for h in r['hitches'])])

table('Frame work in ms','CPU avg | Render avg | GPU avg | GPU samples | Physics avg | Physics p99 | Stream peak | Stream ≥4 frames | After tile p99 | Open road p99',
lambda r:[stat(r,'cpu'), stat(r,'render'), stat(r,'gpu'), stat(r,'gpu','n'),
          stat(r,'physicsMs'),stat(r,'physicsMs','p99'),r['stream']['streamMs']['peak'],
          r['stream']['atLeast4ms'],stat(r['windows'],'afterTileChange','p99'),stat(r['windows'],'openRoad','p99')])

rows.append('Regional time includes wildlife. Vehicle deposits and water have their own timers. A missing timer is shown as n/a.\n')
table('Environment in ms','Region mean | p99 | Peak | Wildlife mean | p99 | Peak | Vehicle mean | p99 | Peak | Water mean | p99 | Peak',
lambda r:[stat(r['environment'],key,field) for key in ('environmentMs','wildlifeMs','coatMs','waterMs')
          for field in ('mean','p99','peak')],4)
table('Surface and wildlife','Peak snow | Wet | Mud | Runoff | Rut | Animals | Frames with animals | Peak impressions | Impressions at arrival',
lambda r:[stat(r['environment'],key,'peak') for key in ('snow','wet','mud','flow','rut','animals')]+
         [r['animalFrames'],r['environment']['marks']['peak'],r['marksEnd']],4)
table('Quality gates','Output | Internal | Mode | Primary frame budget | Stream <4 ms | RSS growth >100 MiB | GC byte samples',
lambda r:[' × '.join(map(str,r[k])) for k in ('output','internal')]+
         [r['scaling'],r['stable1440p120'],r['streamBudget'],r['rssInvestigation'],stat(r,'gcAllocBytes','n')])
table('Travel and residency','Metres | Peak speed m/s | Offset m | <4 contacts | Zero | Live peak | Queue peak | Loads | Evictions | Reloads | Worker p95 ms | Publish p95 | Latency p95 | Latency max',
lambda r:[r['ride'][k] for k in 'metres maxSpeed maxOffset framesBelowFour zeroContactFrames'.split()]+[r['stream'][k] for k in 'peakLive maxQueue loads evictions reloads'.split()]+[stat(r['stream']['duringRide'],k,'p95') for k in 'generateMs publishMs latencyMs'.split()]+[stat(r['stream']['duringRide'],'latencyMs','peak')])
table('Memory and CPU','Unity peak | RSS peak | RSS growth | Gen 0 | WDDM samples | Dedicated peak | Shared peak | Private peak | Process CPU s',
lambda r:[stat(r,'unityMiB','peak'),stat(r,'rssMiB','peak'),stat(r,'rssMiB','medianGrowth'),r['gc0'],r.get('processSamples')]+[(r.get(k) or {}).get('peak') for k in 'vramMiB sharedGpuMiB privateMiB'.split()]+[r.get('processCpuSeconds')])

table('Resident set medians by tenth of the drive in MiB',' | '.join(str(k+1) for k in range(10)),
lambda r:stat(r,'rssMiB','decileMedians') or [None]*10)

pools={}
# A diagnostic single-frame publication or alternate mix comparison cannot be
# pooled into a staged/default performance cohort.
def cohort(r):
    return (r['streamingMode'],r['tilePublication'],r['oldMix'],r['dryMix'],
            r['skipProcessSampling'],r['preset'],r['cockpit'])
groups={cohort(r) for r in data if r['stable1440p120']!='NOT RUN' and not r['replay']}
for label,filename in [('hitches','hitches.csv'), ('streamMisses','stream-misses.csv')]:
    with (out/filename).open('x',newline='') as f:
        keys=('run frame ms x y z road speed previousStreamMs previousLoads previousEvictions pending previousGC '
              'currentGC currentStreamMs followingMs gpuPlus2 nearbyGpuPeak nearbyCpuPeak previousEnvironmentMs '
              'previousCoatMs previousWildlifeMs previousWaterMs').split()
        writer=csv.DictWriter(f,fieldnames=keys)
        writer.writeheader()
        for r in data:
            for event in r[label]:
                writer.writerow(dict(run=r['run'],**event))
with (out/'crossings.csv').open('x', newline='') as crossings:
    w=csv.writer(crossings)
    w.writerow('run type roads clipped beginFrame lastFrame metres contacts loads frames p99 peak over833'.split())
    for r in data:
        for c in r['ride']['crossings']:
            t=c['timing']
            w.writerow([r['run'],c['kind'],','.join(map(str,c['roads'])),c['clipped'],c['startFrame'],c['lastFrame'],c['sampledMetres'],c['minContacts'],c['loads'],t['n'],t['p99'],t['peak'],t['over833']])
        if r['stable1440p120']!='NOT RUN' and not r['replay']:
            with (BASE/r['run']/'frames.csv').open(encoding='utf-8-sig') as f:
                label=r['scaling']
                if len(groups)>1:
                    label+=' / '+', '.join(map(str,cohort(r)))
                pools.setdefault(label,[]).extend(float(row['ms']) for row in csv.DictReader(f))
summary={k:timing(v) for k,v in pools.items()}
if summary:
    rows.extend(['## Primary crossings by output mode','','Rows include all qualifying 1440p crossings supplied to this summary. Replays are excluded. The full sample count and individual hitch records are retained in the CSV and JSON files.','','| Mode | Frames | FPS | Low 1% | Median | p95 | p99 | Peak | >8.33 ms | Target |','|---|---:|---:|---:|---:|---:|---:|---:|---:|---|'])
    for k,t in summary.items():
        status='PASS' if t['fps']>=120 and t['over833']==0 else 'FAIL'
        rows.append(f"| {k} | {t['n']} | {t['fps']:.1f} | {t['low1']:.1f} | {t['median']:.3f} | {t['p95']:.3f} | {t['p99']:.3f} | {t['peak']:.3f} | {t['over833']} | {status} |")
(out/'pooled.json').write_text(json.dumps(summary,indent=2)+'\n',encoding='utf8')
(out/'details.md').write_text('\n'.join(rows)+'\n',encoding='utf8')
print(summary)
