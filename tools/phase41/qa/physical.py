"""Check panel, upholstery and wheel payloads, then independently count probe labels."""
from pathlib import Path
import argparse, csv, hashlib, json, re, struct
from collections import Counter, defaultdict

root=Path(__file__).resolve().parents[3]
base=root/'evidence'/'phase41'
resources=root/'Test'/'Assets'/'Resources'

def require(v,m):
    if not v: raise ValueError(m)
def digest(src):return hashlib.sha256(src.read_bytes()).hexdigest()
def mesh_stats(asset):
    f=resources/(asset+'.bytes')
    b=f.read_bytes()
    i=0
    records={}
    while i<len(b):
        name=b[i:i+16].rstrip(b'\0').decode()
        count,=struct.unpack_from('<i',b,i+28)
        i+=32
        require(name and name not in records and 0<count<1000,name)
        total=unique=0
        for _ in range(count):
            _,n=struct.unpack_from('<7si',b,i)
            i+=11
            require(0<n and n%3==0 and i+32*n<=len(b),name)
            total+=n
            unique+=len({b[i+j:i+j+32] for j in range(0,n*32,32)})
            i+=32*n
        records[name]=dict(indexCount=total,triangles=total//3,slots=count,uniquePNV=unique)
    return dict(sha256=digest(f),records=records)
def geometry(folder):
    with (folder/'vehicle.tsv').open(encoding='utf-8-sig',newline='') as f:
        rows=list(csv.DictReader(f,delimiter='\t'))
    bad=[r['object'] for r in rows if r['submeshes']!=r['materials'] or int(r['indices'])%3]
    require(not bad and len([r for r in rows if r['object']=='Rubber'])==5,f'incomplete slots or wheels {folder} {bad}')
    return dict(objects=len(rows),totals={k:sum(int(r[k]) for r in rows) for k in ('vertices','indices','materials','submeshes')})
def probe(folder):
    checks=(folder/'checks.tsv').read_text(encoding='utf-8-sig').splitlines()
    require(all(r.startswith('PASS\t') for r in checks),'player assertion failed')
    plants=[int(r.rsplit(' ',1)[-1]) for r in checks if r.startswith('PASS\tjunipers ')]
    require(len(plants)==2 and plants[0]>0 and plants[0]==plants[1],'population changed')
    require(sum('no cactus slots' in r for r in checks)==3 and sum('same population in snowfall' in r for r in checks)==3,'missing snowfall checks')
    rows=defaultdict(list)
    with (folder/'boundary.csv').open(encoding='utf-8-sig') as f:
        for r in csv.DictReader(f):
            rows[float(r['station'])].append(r)
            support=r['contact']
            label='mud' if support.startswith('Bank ') else 'gravel' if support.startswith('Causeway 4 ') else '?'
            require(label==r['material']==r['expected'],str(r))
    require(len(rows)==9,'station count')
    transitions={}
    for s,group in rows.items():
        require(all(float(a['distance'])<float(b['distance']) for a,b in zip(group,group[1:])),'order')
        transitions[s]=[(r['material'],float(r['distance'])) for i,r in enumerate(group) if i==0 or group[i-1]['material']!=r['material']]
    totals=dict(Counter(r['material'] for group in rows.values() for r in group))
    require(set(totals)=={'mud','gravel'},'no mixed support')
    return dict(plants=plants,totals=totals,skipCount=333-sum(totals.values()),transitions=transitions)
def evidence(folder):
    require((folder/'process.log').read_text(encoding='utf-8-sig').startswith('Exit 0 '),str(folder))
    name='vehicle.tsv' if (folder/'vehicle.tsv').is_file() else 'boundary.csv'
    return dict(sha256=digest(folder/name),checks=geometry(folder) if name=='vehicle.tsv' else probe(folder),
                player=json.loads((folder/'startup.json').read_bytes())['build'])
if __name__=='__main__':
    arg=argparse.ArgumentParser(description=__doc__)
    arg.add_argument('output')
    arg.add_argument('runs',nargs='+')
    args=arg.parse_args()
    require(all(re.fullmatch('[a-zA-Z0-9_-]+',n) for n in [args.output,*args.runs]),'unsafe name')
    out=base/'qa'/args.output
    out.mkdir(parents=True)
    assets={k:mesh_stats(k) for k in ('Coach/Hardware','ArtisanCab/Shell','Porter/Carrier')}
    runs={k:evidence(base/k) for k in args.runs}
    (out/'components.json').write_text(json.dumps(dict(assets=assets,runs=runs),indent=2)+'\n',encoding='utf8')
    for k,v in runs.items():print(k,v['checks']['totals'])
