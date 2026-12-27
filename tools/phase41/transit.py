"""Check actual vehicle positions against ordered road gates, including junctions.

The nearest-road ID can change at a fork even if the car stays on the main.
Check against both sides of each island and the intended centreline instead.
"""
from pathlib import Path
import argparse, csv, hashlib, json, math, re

base=Path(__file__).resolve().parents[2]/'evidence/phase41'
cli=argparse.ArgumentParser(description=__doc__)
cli.add_argument('name')
cli.add_argument('runs',nargs='+')
args=cli.parse_args()
for name in [args.name,*args.runs]:
    if not re.fullmatch('[A-Za-z0-9_-]+',name):raise ValueError(name)
out=base/args.name
out.mkdir()
read=lambda p:json.loads(p.read_bytes())
xyz=lambda r:tuple(float(r[k]) for k in ('x','y','z'))
graphs={}
results={}
for name in args.runs:
    folder=base/name
    spec=read(folder/'scenario.json')
    case=spec['trial']
    seed=spec['seed']
    start=read(folder/'initial.json')
    end=read(folder/'arrival.json')
    raw=folder/f'network-{seed}.csv'
    fingerprint=hashlib.sha256(raw.read_bytes()).hexdigest()
    if graphs.setdefault(seed,fingerprint)!=fingerprint:raise ValueError('Graph changed')
    if case not in ('cross','loop','reverse','passes','backroads','alder','repeat'):
        raise ValueError(f'No acceptance gates defined for trial {case}')
    if start['seed']!=seed or end['seed']!=seed or start['scenario']!=case or end['scenario']!=case:
        raise ValueError('Drive metadata differs from requested run')
    tracks=[[] for _ in range(8)]
    with raw.open(encoding='utf-8-sig') as f:
        for row in csv.DictReader(f):
            if int(row['seed'])!=seed:
                raise ValueError('Seed differs from network')
            tracks[int(row['road'])].append((float(row['s']),xyz(row)))
    if any(len(road)<2 for road in tracks):
        raise ValueError('Network missing roads')
    gates=[]
    def gate(road,station,kind):
        arc,p=min(tracks[road],key=lambda r:abs(r[0]-station))
        gates.append(dict(road=road,station=arc,kind=kind,position=p))
    if case=='alder':
        for s,kind in [(90,'approach'),(160,'gravel'),(700,'forest'),(tracks[4][-1][0]*.5,'lodge'),(tracks[4][-1][0]*.5+190,'dirt'),(2490,'exit')]:
            gate(4,s,kind)
    elif case=='cross':
        gate(0,tracks[0][-1][0]-300,'approach')
        gate(1,0,'strait')
        gate(1,300,'landing')
        gate(1,tracks[1][-1][0]-320,'exit')
    else:
        branch=case in ('passes','backroads')
        for i in range(4):
            length=tracks[i][-1][0]
            # Both directions drive through station 30 on departure and arrival.
            # Station zero is beyond the final lookahead in reverse.
            gate(i,30 if i==0 else 0,'strait')
            gate(i,352,'fork')
            j=i+4 if branch else i
            gate(j,tracks[j][-1][0]*.5,'pass' if branch else 'main')
            gate(i,length-352,'merge')
        if case=='repeat':gates.extend(dict(g) for g in gates[:])
        gate(0,30,'strait')
        if case in ('reverse','backroads'):gates.reverse()
    gateIndex=0
    prev=None
    longest=0
    distance=0
    shortest=None
    lastPass=None
    times=[]
    spacings=[]
    first=None
    closestSupport=4
    frame=0
    with (folder/'frames.csv').open(encoding='utf-8-sig') as f:
        for r in csv.DictReader(f):
            point=xyz(r)
            t=float(r['simTime'])
            if int(r['frame'])!=frame or not all(math.isfinite(x) for x in (*point,t)):
                raise ValueError('Missing or malformed position sample')
            closestSupport=min(closestSupport,int(r['contacts']))
            frame+=1
            if first is None:first=t
            if prev is not None:
                step=math.dist(point,prev)
                longest=max(longest,step)
                distance+=step
            prev=point
            if gateIndex==len(gates):continue
            current=gates[gateIndex]
            d=math.dist(point,current['position'])
            if d<=5:
                if shortest is None or shortest>d:
                    current.update(closest=d,simSecond=t-first,frame=int(r['frame']),actual=point,km=distance/1000)
                    shortest=d
            elif shortest is not None:
                gateIndex+=1
                shortest=None
                if current['kind']=='pass':
                    if lastPass is not None:
                        times.append(current['simSecond']-lastPass['simSecond'])
                        spacings.append(current['km']-lastPass['km'])
                    lastPass=current
    checks=(folder/'checks.tsv').read_text(encoding='utf-8-sig').splitlines()
    clean=(folder/'process.log').read_bytes()
    status=clean.decode('utf16' if clean.startswith((b'\xff\xfe',b'\xfe\xff')) else 'utf-8-sig').strip()
    verified=(gateIndex==len(gates) and longest<=5 and start['journey']==end['journey'] and
              start['collision'] and end['collision'] and not end['crashed'] and end['damage']==0 and
              start['build']==end['build'] and all(x.startswith('PASS\t') for x in checks) and
              any('arrived without rescue or crash' in x for x in checks) and
              checks[-1]=='PASS\tno player errors' and status.startswith('Exit 0 after '))
    results[name]=dict(passed=verified,measuredMetres=distance,maxStep=longest,simDuration=t-first,
                       gatesPassed=gateIndex,intervals=times,intervalKm=spacings,
                       secondsAt15=[km*1000/15 for km in spacings],samples=frame,
                       minContacts=closestSupport,journey=end['journey'],receiver=end['gps'],
                       graph=fingerprint,source=end['build'],gates=gates)
    print(name,verified,gateIndex,'of',len(gates),round(distance,1),'m', round(longest,3),'m max step', [round(v,2) for v in times])
(out/'gates.json').write_text(json.dumps(results,indent=2)+'\n',encoding='utf8')
lines=['# Ordered physical gate checks','',
       'Measured from vehicle coordinates. Intervals describe consecutive inland road midpoints crossed on this drive. Only the three complete intervals are included. The route survey separately estimates the closing interval.','',
       '| Run | Reached | Distance km | Simulation s | Largest step m | Minimum wheels | Interval s | At 15 m/s | Result |',
       '|---|---:|---:|---:|---:|---:|---:|---:|---|']
for run,t in results.items():
    fmt=lambda seq:', '.join(f'{v:.1f}' for v in seq) or '—'
    lines.append(f"| [{run}](../{run}/frames.csv) | {t['gatesPassed']}/{len(t['gates'])} | {t['measuredMetres']/1000:.3f} | {t['simDuration']:.2f} | {t['maxStep']:.3f} | {t['minContacts']} | {fmt(t['intervals'])} | {fmt(t['secondsAt15'])} | {'PASS' if t['passed'] else 'FAIL'} |")
(out/'gates.md').write_text('\n'.join(lines)+'\n',encoding='utf8')
if not all(t['passed'] for t in results.values()):raise SystemExit(1)
