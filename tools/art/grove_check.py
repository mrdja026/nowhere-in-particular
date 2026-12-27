"""Offline geometry and station checks. Does not claim PhysX or player coverage."""
import math,struct
from pathlib import Path
from PIL import Image
import numpy as np
target=Path(__file__).resolve().parents[2]/'Test/Assets/Resources'
for item in ('Fir','FirFar','Basalt','Tuft'):
    f=(target/('Grove'+item+'.bytes')).read_bytes()
    nv,nt,nm=struct.unpack_from('<3i',f)
    assert len(f)==12+32*nv+16*nt
    vert=np.frombuffer(f,dtype='<f4',count=8*nv,offset=12).reshape(nv,8)
    faces=np.frombuffer(f,dtype='<i4',count=4*nt,offset=12+32*nv).reshape(nt,4)
    assert np.all(np.isfinite(vert)) and np.allclose(np.linalg.norm(vert[:,3:6],axis=1),1,atol=.01)
    assert faces.min()>=0 and faces[:,:3].max()<nv and faces[:,3].max()<nm
    a,b,c=[vert[faces[:,i],:3] for i in range(3)]
    area=np.linalg.norm(np.cross(a-b,a-c),axis=1)
    assert area.min()>1e-6
    print(item, nv,'vertices',nt,'triangles',nm,'materials','min double area',f'{area.min():.6f}')
for item,cut in [('Bough',.183),('Heath',.34)]:
    src=Image.open(target/('Grove'+item+'.png'))
    fractions=[]
    while src.height>=4:
        a=np.asarray(src)[...,3]
        fractions.append(round(float((a>255*cut).mean()),3))
        src=src.resize((src.width//2,src.height//2),Image.Resampling.BOX)
    print(item,'pre-import alpha occupancy by mip',fractions)
def ease(a,b,x):
    t=np.clip((x-a)/(b-a),0,1)
    return t*t*(3-2*t)
def evaluate(seed):
    phase=seed%8191*.29%6.28
    z=np.arange(0.,641.)
    X=7.7*(np.sin(.015*z+phase)-math.sin(phase))+6.4*(np.sin(.029*z-phase)+math.sin(phase))
    Y=5.2+7.75*ease(137,286,z)*ease(425,293,z)+.81*np.sin(z*.032+phase)*ease(24,84,np.abs(z-470))-2.15*ease(388,465,z)
    branch=28*np.sin(np.clip((z-400)/160,0,1)*np.pi)**2
    assert abs(X[0])<.00001 and abs(branch[400])+abs(branch[560])<.00001
    assert Y.min()>1.8
    # Test the same sample set against compatible and steeper alternate alignments.
    def probe(x):
        delta=np.diff(x)
        curvature=np.diff(np.arctan(delta))
        return abs(delta).max(),abs(curvature).max(),np.sqrt(1+delta**2+np.diff(Y)**2).sum()
    return [abs(np.diff(Y)).max(),*probe(X),*probe(X+branch),*probe(X*1.45+branch)]
for name,seeds in [('retained',[15889+997*i for i in range(1,21)]),('additional',[711]+[310921+19*i*i for i in range(25)])]:
    q=np.array([evaluate(s) for s in seeds])
    print(name,len(seeds),'seeds','maximum grade, then dx, heading change (rad/step), length for main, branch, stronger branch')
    print(q.max(axis=0).round(5))
    assert q[:,0].max()<.12 and q[:,1].max()<.4 and q[:,4].max()<.9
# Validate the actual doorway with horizontal clearances at shin, chest and head.
data=(target/'Art/cabin.bytes').read_bytes()
offset=4;tri=[]
for k in range(struct.unpack_from('<i',data)[0]):
    nt=struct.unpack_from('<i',data,offset+7)[0]
    offset+=11
    tri.extend(np.frombuffer(data,dtype='<f4',count=9*nt,offset=offset).reshape(nt,3,3))
    offset+=36*nt
tri=np.array(tri)
lo=tri.min(axis=1);hi=tri.max(axis=1)
door=(lo[:,2]<3.2)&(hi[:,2]>-.68)&(hi[:,1]>.09)&(lo[:,1]<1.98)
w=np.minimum(np.abs(lo[door,0]),np.abs(hi[door,0]))
assert not np.any((lo[door,0]<.6)&(hi[door,0]>-.6))
print('Cabin centre walk clear width at y=.09..1.98, z=3.2..-.68',round(float(2*w.min()),4))
# The lining and the three external boulders share a rotation and origin.
# Expand to the worst scale over all trigonometric phases.
stone=np.fromfile(target/'GroveBasalt.bytes',dtype='<f4',offset=12,count=162*8).reshape(-1,8)[:,:3]
clear_x=14-5.94*float(abs(stone[:,0]).max())
clear_y=12.36+(7.35+2)*float(stone[:,1].min())
print('Tunnel outer rocks min |x| and cap y, local metres',round(clear_x,3),round(clear_y,3))
assert clear_x>5.75 and clear_y>6.45
