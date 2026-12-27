"""Audit every recorded interval, independently of the delivery validator.
Run from repository root with a new output name, followed by player run IDs.
Use 4/<run> to include an earlier Phase 4 drive for comparison."""
from pathlib import Path
from collections import Counter
import statistics as st
import csv, json, sys, math, re, argparse, hashlib
from datetime import datetime
from array import array
from xml.etree import ElementTree as ET

ROOT=Path(__file__).resolve().parents[3]
E=ROOT/'evidence'
LIMIT=8.33
PRIMARY=[('native711',711,False),('scaled711',711,True),('scaled1823',1823,True),
         ('native1823',1823,False),('native4819',4819,False),('scaled4819',4819,True)]
FIELDS='frame ms cpu mainMs render presentMs gpu frameStart rss unity x y z speed index offset simTime contacts chunks chunkMs loads evictions queued alloc allocatedBytes gc snow wet physicsMs environmentMs wildlifeMs waterMs coatMs audioMs audioPeakMs tapSec'.split()
def require(test,comment):
    if not test: raise ValueError(comment)
def read(path): return path.read_text(encoding='utf-8-sig')
def load(path): return json.loads(read(path))
def sha(path):
    with path.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def stats(seq):
    a=sorted(seq)
    if not a: return None
    return dict(count=len(a),mean=st.fmean(a),median=st.median(a),p95=a[math.ceil(.95*len(a))-1],
                p99=a[math.ceil(.99*len(a))-1],peak=a[-1])
def perf(ms):
    a=sorted(ms)
    return dict(**stats(a),fps=1000/st.fmean(a),slow=sum(x>LIMIT for x in a),
          slowestPercentFPS=1000/st.fmean(a[-math.ceil(len(a)*.01):]),
          strictPass=1000/st.fmean(a)>=120 and a[-1]<=LIMIT)
def memory(values):
    v=[x for x in values if x>0]
    n=len(v)
    if n<10:return None
    m=n//10
    return dict(n=n,peak=max(v),growth=st.median(v[-m:])-st.median(v[:m]),
                medians=[st.median(v[i*n//10:(i+1)*n//10]) for i in range(10)])
def counters(folder,seconds):
    path=folder/'process-memory.csv'
    if not path.is_file():return None
    start=(folder/'initial.json').stat().st_mtime
    with path.open(encoding='utf-8-sig') as f:
        samples=[r for r in csv.DictReader(f) if 0<=datetime.fromisoformat(r['utc']).timestamp()-start<=seconds]
    require(len({r['pid'] for r in samples})==1,'empty or mixed PIDs')
    return {k:memory(float(r[k])/1048576 for r in samples) for k in ('working_set','private_bytes','dedicated_bytes','shared_bytes')}
def loadframes(folder):
    trace=folder/'frames.csv'
    data={k:array('d') for k in FIELDS}
    with trace.open(encoding='utf-8-sig',newline='') as f:
        rd=csv.reader(f,strict=True);head=next(rd)
        require(len(set(head))==len(head),'duplicate column')
        cols=[(head.index(k),v.append) for k,v in data.items()]
        s,w=head.index('surface'),head.index('weather')
        data.update(surface=[],weather=[])
        for i,row in enumerate(rd):
            require(len(row)==len(head),f'{trace} partial frame {i}')
            for j,put in cols:put(float(row[j]))
            data['surface'].append(row[s]);data['weather'].append(row[w])
            require(data['frame'][-1]==i and data['ms'][-1]>0,'frame numbering or interval')
    require(data['frame'] and all(all(map(math.isfinite,data[k])) for k in FIELDS),'nonfinite or empty')
    return data
def travel(d):
    pos=list(zip(d['x'],d['y'],d['z']))
    step=[math.dist(a,b) for a,b in zip(pos,pos[1:])]
    laps=[0];away=False
    for i,p in enumerate(pos):
        r=math.dist(p,pos[0])
        if r>1000:away=True
        elif away and r<12:
            laps.append(i);away=False
        elif not away and r<math.dist(pos[laps[-1]],pos[0]):laps[-1]=i
    sections=[]
    for a,b in zip(laps,laps[1:]):
        sections.append(dict(first=a,end=b,metres=math.fsum(step[a:b]),maxOffset=max(d['offset'][a:b]),
             maxStep=max(step[a:b]),maxChunk=max(d['chunkMs'][a:b]),time=perf(d['ms'][a:b]),
             rss=memory(d['rss'][a+(-a)%120:b:120]),unity=memory(d['unity'][a:b]),
             gen0=d['gc'][b]-d['gc'][a],minWheels=min(d['contacts'][a:b])))
    return dict(metres=math.fsum(step),peakStep=max(step),lapReturns=sections,maxOffset=max(d['offset']),
                minWheels=min(d['contacts']),endIndex=d['index'][-1],peakSpeed=max(d['speed']))
def audit(folder,name,events,corner):
    spec=load(folder/'scenario.json')
    initial=load(folder/'initial.json')
    checks=read(folder/'checks.tsv').splitlines()
    success=read(folder/'process.log').startswith('Exit 0 ') and not any(t.startswith('FAIL') for t in checks)
    d=loadframes(folder)
    n=len(d['ms']);seconds=math.fsum(d['ms'])/1000
    errors=[st.median(abs(d['ms'][i]-d['cpu'][i+lag]) for i in range(n-lag) if d['cpu'][i+lag]>0) for lag in range(7)]
    lag=min(range(len(errors)),key=errors.__getitem__)
    slow=[i for i,v in enumerate(d['ms']) if v>LIMIT]
    streams=[i for i,v in enumerate(d['chunkMs']) if v>=4]
    def change(k,i):return i>0 and d[k][i]!=d[k][i-1]
    for i in sorted(set(slow+streams)):
        for j in range(max(0,i-4),min(n,i+7)):
            events.writerow([name,i,j-i,i in slow,i in streams,*[d[k][j] for k in FIELDS],d['surface'][j],d['weather'][j]])
    aligned=[i+lag for i in slow if i+lag<n]
    nearbyGPU=[max(d['gpu'][i+1:i+3],default=-1) for i in slow]
    diag=dict(medianCpuAbsoluteErrorPerLag=errors,lag=lag,aligned=len(aligned),
              cpuMatchWithin0p1ms=sum(abs(d['ms'][j-lag]-d['cpu'][j])<=.1 for j in aligned),
              waitingMajority=sum(d['presentMs'][j]>d['cpu'][j]*.5 for j in aligned),
              present=stats(d['presentMs'][j] for j in aligned),main=stats(d['mainMs'][j] for j in aligned),
              nearbyGpuAbove=sum(v>LIMIT for v in nearbyGPU),nearbyGpuValid=sum(v>0 for v in nearbyGPU),
              priorStreamingOverHalfMs=sum(i>0 and d['chunkMs'][i-1]>.5 for i in slow),
              priorTile=sum(change('loads',i-1) or change('evictions',i-1) for i in slow),
              adjacentGc=sum(change('gc',i) or change('gc',i-1) for i in slow),
              priorAudio=stats(d['audioMs'][i-1] for i in slow if i>0))
    metrics={k:stats(v for v in d[k] if v>0 or v==0 and k not in ('cpu','gpu','render','mainMs')) for k in
                'cpu gpu render mainMs presentMs chunkMs physicsMs environmentMs waterMs wildlifeMs coatMs audioMs'.split()}
    band=None
    if spec['trial']=='repeat' and spec['seed']==4819:
        indices=[i for i,k in enumerate(d['index']) if 5960<=k<=6220]
        for i in indices:
            corner.writerow([name,*[d[k][i] for k in BEND]])
        if indices:
            band=dict(first=indices[0],last=indices[-1],entrySpeed=d['speed'][indices[0]],exitSpeed=d['speed'][indices[-1]],
                      weather=dict(Counter(d['weather'][i] for i in indices)),surfaces=dict(Counter(d['surface'][i] for i in indices)),
                      peakOffset=max(d['offset'][i] for i in indices),snowPeak=max(d['snow'][i] for i in indices),
                      wetPeak=max(d['wet'][i] for i in indices),minContacts=min(d['contacts'][i] for i in indices))
    out=dict(name=name,spec=spec,fingerprint=initial['build'],firstFrame=initial['frame'],quality=initial['preset'],
             scaling=initial['scaling'],success=success,sha256=sha(folder/'frames.csv'),duration=seconds,
             timing=perf(d['ms']),worst=d['ms'].index(max(d['ms'])),streamBreaches=streams,metrics=metrics,
             diagnostics=diag,gen0=d['gc'][-1]-d['gc'][0],allocMax=max(d['alloc']),managedRange=[min(d['allocatedBytes']),max(d['allocatedBytes'])],
             maxQueue=max(d['queued']),tiles=max(d['chunks']),audioPeak=max(d['audioPeakMs']),tapSeconds=d['tapSec'][-1],
             rss=memory(d['rss'][::120]),unity=memory(d['unity']),external=counters(folder,seconds),
             course=travel(d),wetBend=band)
    return out,d['ms']
BEND='frame index x y z simTime speed offset contacts surface weather wet snow'.split()
def nunit(build):
    root=E/'phase41'/build
    def cases(path):
        return {x.attrib['fullname']:x.attrib['result'] for x in ET.parse(path).iter('test-case')}
    result={}
    for mode in ('EditMode','PlayMode'):
        prior=cases(E/'phase4'/'Watershed'/(mode+'.xml'))
        live=cases(root/(mode+'.xml'))
        result[mode]=dict(priorCount=len(prior),currentCount=len(live),missing=sorted(prior.keys()-live.keys()),
                          added=sorted(live.keys()-prior.keys()),errors={k:v for k,v in live.items() if v!='Passed'})
    return result
def main():
    cli=argparse.ArgumentParser(description=__doc__)
    cli.add_argument('output')
    cli.add_argument('runs',nargs='+')
    cli.add_argument('--tests')
    args=cli.parse_args()
    safe=lambda k:bool(re.fullmatch('[a-zA-Z0-9_-]+',k))
    require(safe(args.output) and (not args.tests or safe(args.tests)) and len(set(args.runs))==len(args.runs),'unsafe or duplicate input')
    out=E/'phase41'/'qa'/args.output
    out.mkdir(parents=True)
    frames={False:array('d'),True:array('d')}
    audits={};primary={}
    with (out/'events.csv').open('x',newline='') as first,(out/'bend.csv').open('x',newline='') as second:
        events=csv.writer(first);events.writerow(['run','trigger','relative','slow','stream',*FIELDS,'surface','weather'])
        bend=csv.writer(second);bend.writerow(['run',*BEND])
        for run in args.runs:
            old=run.startswith('4/')
            key=run[2:] if old else run
            require(safe(key),'invalid input')
            base=E/('phase4' if old else 'phase41')/key
            a,values=audit(base,run,events,bend)
            audits[run]=a
            print(run,a['timing']['slow'],a['diagnostics']['waitingMajority'],a['streamBreaches'],round(a['rss']['growth'],1))
            if not old and key in {k for k,_,_ in PRIMARY}:
                primary[key]=a;frames[a['spec']['scaled']].extend(values)
    pooled={}
    if len(primary)==6:
        names=[k for k,_,_ in PRIMARY]
        require(sorted(primary,key=lambda k:primary[k]['spec']['startUTC'])==names,'first six order')
        require(len({a['fingerprint'] for a in primary.values()})==1,'primary build mixed')
        for name,seed,scaled in PRIMARY:
            a=primary[name];s=a['spec']
            require(a['success'] and a['quality']=='cinematic' and a['firstFrame']==281 and s['trial']=='cross'
                    and s['seed']==seed and s['scaled']==scaled and (s['width'],s['height'])==(2560,1440),'invalid primary '+name)
        pooled={('scaled' if k else 'native'):perf(ms) for k,ms in frames.items()}
    report=dict(tests=nunit(args.tests) if args.tests else None,runs=audits,primary=pooled)
    (out/'summary.json').write_text(json.dumps(report,indent=2,allow_nan=False)+'\n',encoding='utf8')
if __name__=='__main__':main()
