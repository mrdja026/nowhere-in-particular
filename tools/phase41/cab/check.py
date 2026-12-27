"""Read the actual Test data. Compare pivot origins, ink, hand grip and cost."""
from pathlib import Path
import hashlib, struct, numpy as np
root=Path(__file__).resolve().parents[3]
res=root/'Test/Assets/Resources'
def load(path):
    out={}
    with path.open('rb') as f:
        while f.tell()<path.stat().st_size:
            name,x,y,z,count=struct.unpack('<16s3fi',f.read(32))
            parts={}
            for i in range(count):
                tag,n=struct.unpack('<7si',f.read(11))
                assert n%3==0
                parts[tag.decode()]=np.fromfile(f,'<f4',n*8).reshape(n,8)
            out[name.strip(b'\0').decode()]=((x,y,z),parts)
    return out

def verts(a):
    return np.concatenate(list(a[1].values()))

def hits(triangles,origin,target):
    # Number of triangles hit between origin and target on either side.
    a,b,c=triangles.transpose((1,0,2))
    e1,e2=b-a,c-a
    d=target-origin
    p=np.cross(d,e2)
    det=(p*e1).sum(axis=1)
    good=abs(det)>1.e-5
    det=np.where(good,det,1)
    s=origin-a
    u=(s*p).sum(axis=1)/det
    q=np.cross(s,e1)
    v=(q*d).sum(axis=1)/det
    t=(q*e2).sum(axis=1)/det
    return np.any(good & (u>=0) & (v>=0) & ((u+v)<=1) & (t>0) & (t<.9999))

def sight(pack):
    # Static bezel only. Glass, hands, steering wheel and animated needles excluded.
    tri=verts(pack['fascia'])[:,:3].reshape((-1,3,3))
    tri=tri[(tri[:,:,2].min(axis=1)<259)&(tri[:,:,1].max(axis=1)>1250)]
    failures=[]
    for eye in ((-420,1635,-520),(-420,1540,-330),(-420,1710,-330),
                (-420,1540,-690),(-420,1710,-690)):
        blocked=0
        for x,y,r in ((-519,1325,54),(-323,1325,47),(-420,1371,25)):
            for t in np.arange(24)*np.pi/12:
                point=np.array((x+r*np.cos(t),y+r*np.sin(t),259))
                blocked+=int(hits(tri,np.array(eye),point))
        failures.append(blocked)
    return failures

def check():
    old=load(res/'CabCoach.bytes')
    new=load(res/'ArtisanCab/Shell.bytes')
    assert len(new)==13
    print('part | original triangles, slots | revised triangles, slots | maximum normal error')
    total=np.zeros(4,dtype='i')
    for name,record in new.items():
        data=verts(record)
        error=np.max(abs(np.linalg.norm(data[:,3:6],axis=1)-1))
        cost=(len(verts(old[name]))//3,len(old[name][1]),len(data)//3,len(record[1]))
        print(name,*cost,round(float(error),7))
        assert np.isfinite(data).all() and error<.001
        assert old[name][0]==record[0]
        if 'FFFFFFa' in old[name][1]:
            assert np.allclose(old[name][1]['FFFFFFa'],record[1]['FFFFFFa'])
        total+=cost
    print('Total',*total)
    print('Origins and printed faces unchanged')
    counts=sight(old),sight(new)
    print('Blocked of 72 dial scale samples by static fascia, 5 seat settings',counts)
    assert np.all(np.less_equal(counts[1],counts[0]))
    tri=verts(new['helm'])[:,:3].reshape((-1,3,3))
    for angle in np.deg2rad((100,-100,180)):
        for r in (70,101,131):
            p=np.array((-r*np.sin(angle),r*np.cos(angle),0.))
            assert not hits(tri,p-[0,0,80],p+[0,0,80])
    print('All 9 spoke apertures clear at centres')
    with (res/'Glove.bytes').open('rb') as f:
        n,k=struct.unpack('<ii',f.read(8))
        p=np.fromfile(f,'<f4',n*6).reshape(n,6)[:,:3]*1000
    radius=np.hypot(np.hypot(p[:,0]+177,p[:,1])-177,p[:,2])
    t=np.clip((22-radius)/8.5,0,1)
    fitted=radius+3.1*t*t*(3-2*t)
    v=new['helm'][1]['7A4229l']
    torus=np.hypot(np.hypot(v[:,0],v[:,1])-177,v[:,2])
    print('Rim section extremes mm',torus.min(),torus.max())
    print('Grip against 17 mm envelope, worst penetration mm',17-fitted.min(),'>1 mm',sum(fitted<16))
    assert torus.max()<17.001 and fitted.min()>16
    for file in [res/'Coach/Hide.png',res/'Coach/HideBump.png',res/'CabInk.bytes',res/'CabCoach.bytes',
                 *(sorted((res/'ArtisanCab').iterdir()))]:
        if file.suffix=='.meta':continue
        print(file.name,hashlib.sha256(file.read_bytes()).hexdigest())
if __name__=='__main__':check()
