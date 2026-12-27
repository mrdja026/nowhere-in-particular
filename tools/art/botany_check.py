"""Read exported Unity streams using Python only, from the repo root."""
from pathlib import Path
from struct import unpack
from math import isfinite,sqrt,sin
from io import BytesIO
from hashlib import sha256
import json
root=Path(__file__).resolve().parents[2]
def read(key):
    p=root/'Test/Assets/Resources'/f'Botany{key}.bytes'
    payload=p.read_bytes()
    s=BytesIO(payload)
    nv,nf,nm=unpack('<iii',s.read(12))
    palette=[s.read(7).decode('ascii') for _ in range(nm)]
    assert all(len(bytes.fromhex(tag[:6]))==3 for tag in palette)
    data=[unpack('<8f',s.read(32)) for j in range(nv)]
    assert all(isfinite(v) for row in data for v in row)
    assert max(abs(sum(a*a for a in point[3:6])-1) for point in data)<.0001
    area=9999999
    seen=set()
    for _ in range(nf):
        a,b,c,m=unpack('<4i',s.read(16))
        assert 0<=min(a,b,c) and max(a,b,c)<nv and 0<=m<nm
        seen.add(m)
        u=[data[b][j]-data[a][j] for j in range(3)]
        v=[data[c][j]-data[a][j] for j in range(3)]
        n=[u[j-2]*v[j-1]-u[j-1]*v[j-2] for j in range(3)]
        area=min(area,sqrt(sum(j*j for j in n))*.5)
    assert area>1e-10 and len(seen)==nm and not s.read(),(key,area)
    low,high=([f(v) for v in list(zip(*data))[:3]] for f in (min,max))
    return dict(asset=key,sha256=sha256(payload).hexdigest(),vertices=nv,faces=nf,materials=nm,minimum_area_m2=area,
                minimum=low,maximum=high,extent=[high[j]-low[j] for j in range(3)])
models={key:read(key) for key in ('Observatory','Well','Light','Rotor','Cups','Rosette','Column','Young','Flag')}
for k in ['Well','Light','Observatory']:
    m=models[k]
    assert sqrt(sum(max(abs(m['minimum'][i]),m['maximum'][i])**2 for i in [0,2]))<14
assert models['Rotor']['minimum'][1]+11.1>8
assert models['Light']['maximum'][1]>26

def spacing(seed,stratified):
    """Compare candidates before slope/biome rejection on identical probe corridors."""
    points=[]
    cells={}
    pairs=0
    nearest=999
    for xoff in (-1,0,1):
        for zoff in (-1,0,1):
            state=((seed*36653+xoff*13371337+zoff*7919)&0xffffffff) or 0x80000000
            def roll():
                nonlocal state
                state^=(state<<13)&0xffffffff
                state^=state>>17
                state^=(state<<5)&0xffffffff
                return (state>>8)/16777216
            for i in range(256):
                u,v=roll(),roll()
                x=96*xoff+(6*((i%16)+.15+.7*u) if stratified else u*96)
                z=96*zoff+(6*((i//16)+.15+.7*v) if stratified else v*96)
                # Same analytical road and clearance for both candidate sets.
                if abs(x-24*sin(z*.02)) < 7.2:continue
                a,b=int(x//6),int(z//6)
                for j in range(a-1,a+2):
                    for k in range(b-1,b+2):
                        for p,q in cells.get((j,k),[]):
                            dsq=(x-p)**2+(z-q)**2
                            nearest=min(nearest,dsq)
                            pairs+=int(dsq<1.8**2)
                cells.setdefault((a,b),[]).append((x,z))
                points.append((x,z))
    return dict(seed=seed,stratified=stratified,points=len(points),minimum_m=sqrt(nearest),pairs_under_1_8m=pairs)
test=[spacing(seed,method) for seed in (711,1823,4819,9931,87943) for method in (False,True)]
assert all(s["minimum_m"]>=1.8 for s in test if s["stratified"])
print(json.dumps(dict(models=models,candidates=test),indent=2))
