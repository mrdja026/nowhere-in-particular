"""Measure spatial pans, material contacts and clock drift in Talus stereo callback files."""
import csv, json, sys, re, wave, hashlib
from pathlib import Path
import numpy as np
from collections import Counter
base=Path(__file__).resolve().parents[3]/'evidence/phase41'
assert all(re.fullmatch('[A-Za-z0-9_-]+',r) for r in sys.argv[1:])
out=base/'audition'/sys.argv[1]
out.mkdir()
def read(p):
    return list(csv.DictReader(p.open()))
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def db(x):
    return round(float(20*np.log10(max(1e-8,x))),3)
def measure(src):
    spec=json.loads((src/'scenario.json').read_text())
    start=json.loads((src/'startup.json').read_text())
    assert 'PASS\tno player errors' in (src/'checks.tsv').read_text()
    marks=read(src/'contacts.csv')
    frames=read(src/'sync.csv') if (src/'sync.csv').exists() else []
    clip=src/'live-mix.wav'
    with wave.open(str(clip)) as w:
        assert w.getnchannels()==2 and w.getsampwidth()==2 and w.getframerate()==48000
        hz=w.getframerate()
        x=np.frombuffer(w.readframes(w.getnframes()),dtype='<i2').reshape((-1,2)).astype('f')/32768
    z=dict(build=start['build'],player=spec['build'],seed=spec['seed'],trial=spec['trial'],duration=len(x)/hz,sha256=sha(clip),
        peak=db(abs(x).max()),fullScale=int((abs(x)>=32767/32768).sum()),frames=len(frames),steps=len(marks),
        statuses=dict(Counter(c['status'] for c in marks)),surfaces=dict(Counter(c['surface'] for c in marks)),
        mismatches=sum(not r['clip'].startswith(r['surface']+'_') for r in marks),
        clipRepeats=sum(r['clip']==marks[i-1]['clip'] for i,r in enumerate(marks) if i),
        maxLatencyMs=max((float(c['latencyMs']) for c in marks),default=None))
    if frames:
        t=np.array([float(r['wallSec']) for r in frames])
        tape=np.array([float(r['tapSec']) for r in frames])
        assert np.all(np.diff(t)>0) and np.all(np.diff(tape)>=0)
        assert tape[-1]<=z['duration']+.001
        z.update(start=tape[0],end=tape[-1],clockSpreadMs=round(float(np.ptp(tape-t))*1000,3))
        windows={'listenbank':[(.25,1.75),(4.25,5.75),(9.25,10.75),(15.25,16.75)],
            'ramble':[(i+.5,i+11.5) for i in range(0,72,12)],
            'squall':[(i+.5,i+11.5) for i in range(0,72,12)]}
        for a,b in windows.get(spec['trial'],[]):
            v=x[round(np.interp(a,t,tape)*hz):round(np.interp(b,t,tape)*hz)]
            left,right=np.sqrt(np.mean(v*v,axis=0))
            middle=frames[int(np.argmin(abs(t-(a+b)/2)))]
            q=[m['surface'] for m in marks if a<=float(m['plantSec'])-tape[0]<b]
            z.setdefault('windows',[]).append(dict(seconds=[a,b],yaw=float(middle['yaw']),left=db(left),right=db(right),
                LminusR=db(left/right),surfaces=dict(Counter(q))))
    return z
records={r:measure(base/r) for r in sys.argv[2:]}
assert len(set(v['build'] for v in records.values()))==1
(out/'summary.json').write_text(json.dumps(records,indent=2)+'\n')
for r,z in records.items():
    print(r,z['frames'],z['steps'],z['peak'],z['statuses'],z['surfaces'],z['mismatches'],z['clipRepeats'],z['maxLatencyMs'])
    for window in z.get('windows',[]):print(window)
