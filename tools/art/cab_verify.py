"""Verify serialized cab vertices, and compare unobstructed sightlines in metres.
The sightline proxy omits arms and external trim, which need actual player tests.
"""
from pathlib import Path
from math import radians,sin,cos
import struct
import numpy as np

assets=Path(__file__).resolve().parents[2]/"Test/Assets/Resources"
file=(assets/'CabCoach.bytes').open('rb')
def r(a):
    a=radians(a)
    return np.array([[1,0,0],[0,cos(a),-sin(a)],[0,sin(a),cos(a)]])
parts={}
offsets={}
groups=0
unique=set()
while h:=file.read(32):
    key,x,y,z,m=struct.unpack('<16s3fi',h)
    key=key.decode().rstrip('\0')
    group=[]
    offsets[key]=np.array([x,y,z])
    assert key not in parts
    for i in range(m):
        material,n=struct.unpack('<7si',file.read(11))
        assert n>0 and n%3==0
        unique.add(material)
        groups+=1
        data=np.frombuffer(file.read(32*n),np.dtype('<f4')).reshape(n,8)
        assert np.isfinite(data).all() and np.max(abs(np.linalg.norm(data[:,3:6],axis=1)-1))<.01
        if material.endswith(b'a'):
            assert data[:,6:].min()>=0 and data[:,6:].max()<=1
        group.append(data[:,:3].reshape(-1,3,3))
    parts[key]=np.vstack(group)
print(len(parts),'meshes',sum(len(a) for a in parts.values()),'triangles',groups,'groups',len(unique),'finishes')
assert all(key in parts for key in ('helm','horn','lights','wipers','gear','radio','ignition','manual','lock','brake','blade0','blade1'))
# Moller-Trumbore visibility at gauge face samples against helm and horn.
tri=np.vstack([parts['helm'],parts['horn']+offsets['horn']])@r(18).T+offsets['helm']
a=tri[:,0]
e,f=tri[:,1]-a,tri[:,2]-a
def visible(origin,pt):
    d=pt-origin
    p=np.cross(d,f)
    det=(p*e).sum(axis=1)
    t=origin-a
    q=np.cross(t,e)
    with np.errstate(invalid='ignore',divide='ignore'):
        u=(t*p).sum(axis=1)/det
        v=(q*d).sum(axis=1)/det
        depth=(q*f).sum(axis=1)/det
        return not ((u>=0)&(v>=0)&(u+v<=1)&(depth>0)&(depth<1)).any()
eye=np.array([-420,1635,-520])
for key,old,radius in [('kmh',[-497,1311,255],58),('rpm',[-347,1315,255],51),('fuel',[-243,1305,255],25)]:
    def clearance(center):
        samples=[np.array([x,y,0]) for x in np.arange(-radius,radius+.01,radius/4) for y in np.arange(-radius,radius+.01,radius/4) if x*x+y*y<=radius**2]
        return f'{sum(visible(eye,pt+center) for pt in samples)}/{len(samples)}'
    print(key,'initial vs revised placement behind final rim',clearance(old),clearance(offsets[key]))
for key,point in [('ignition',[0,0,-19]),('radio',[0,0,-20]),('lights',[0,0,-22]),('wipers',[0,0,-22]),('lock',[0,0,-22]),('manual',[0,0,-22]),('brake',[0,15,-137]),('gear',[0,145,0])]:
    point=offsets[key]+r(18 if key in ("lights","wipers","manual","lock") else 3 if key=="brake" else 1 if key=="gear" else 0)@point
    print(key,'rim clearance default near far',*[visible(eye,point) for eye in [np.array([-420,1635,-520]),np.array([-420,1540,-330]),np.array([-420,1710,-690])]])

