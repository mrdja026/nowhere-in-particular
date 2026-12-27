"""Offline geometry and stride tests. Run python -B tools/art/walker_check.py."""
from pathlib import Path
import hashlib, math
import numpy as np

src=Path(__file__).resolve().parents[2]/'Test/Assets/Resources/Walker.bytes'
print('Walker.bytes SHA256',hashlib.sha256(src.read_bytes()).hexdigest())
with src.open('rb') as f:
    for label in ['Boot','Shin','Thigh','Coat','Hood']:
        n,k=np.fromfile(f,np.int32,2)
        assert k==1 and 0<n<65536
        v=np.fromfile(f,np.float32,n*6).reshape(n,6)
        uv=np.fromfile(f,np.float32,n*2).reshape(n,2)
        assert np.isfinite(v).all() and np.isfinite(uv).all()
        xyz,normal=v[:,:3],v[:,3:]
        assert np.max(np.abs(np.linalg.norm(normal,axis=1)-1))<1e-5
        faces=[]
        for i in range(10):
            length=np.fromfile(f,np.int32,1)[0]
            if length:
                q=np.fromfile(f,np.uint16,length).reshape(-1,3)
                assert q.max()<n
                faces.extend(q)
        tri=np.array(faces)
        p,q,r=xyz[tri].transpose((1,0,2))
        area=np.linalg.norm(np.cross(q-p,r-p),axis=1)/2
        assert np.min(area)>1e-10
        volume=np.sum(np.einsum('ij,ij->i',np.cross(p,q),r))/6
        assert volume>0
        print(label,n,'vertices',len(tri),'triangles',np.round(np.ptp(xyz,axis=0)*1000,1),'mm')
        if label=='Boot':
            assert abs(np.min(xyz[:,1]))<1e-6
            assert .299<np.ptp(xyz[:,2])<.303
            shoe=xyz
    assert not f.read(1)

# Candidates use the same stride length and alternating timing. Measure
# support drift during a half-cycle rather than comparing net endpoints.
pace=.78
u=np.linspace(0,1,121)
for scheme in ('body-space sinusoid','planted support'):
    z=pace*u
    if scheme.startswith('body'):
        support=z+.5*pace*np.cos(math.pi*u)
        swing=z-.5*pace*np.cos(math.pi*u)
    else:
        support=np.full_like(u,pace*.5)
        swing=-.5*pace+2*pace*u*u*(3-2*u)
    drift=np.max(np.abs(support-support[0]))*1000
    print(scheme, 'maximum stance drift %.2f mm'%drift)
    if scheme.startswith('planted'):
        assert drift==0
        assert abs(swing[-1]-swing[0]-2*pace)<1e-6
    else: assert drift>50

# Nominal flat sole clearance through the late-swing pitch on a planar surface.
arc=np.sin(u*math.pi)
for gain in (.058,.122):
    angle=np.radians((25-42*u)*arc if gain>.06 else np.zeros_like(u))
    floor=(.002+arc*gain)[:,None]+np.cos(angle)[:,None]*shoe[:,1]-np.sin(angle)[:,None]*shoe[:,2]
    print('swing',gain,'minimum clearance %.3f mm'%(1000*floor.min()))
    assert floor.min()>.0019
print('PASS offline checks only')
