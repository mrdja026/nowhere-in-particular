"""Offline validation of proposed Atlas receiver, sightline and hand poses.
Requires Python 3.10+, NumPy, SciPy. Read-only on project assets."""
from pathlib import Path
from itertools import product
import struct, hashlib
import numpy as np
from scipy.spatial.transform import Rotation as R, Slerp
from scipy.spatial import ConvexHull

assets=Path(__file__).resolve().parents[2]/'Test/Assets/Resources'
def mesh_parts(name):
    data=(assets/(name+'.bytes')).read_bytes()
    print(name,len(data),hashlib.sha256(data).hexdigest())
    off=0
    while off<len(data):
        label,x,y,z,n=struct.unpack_from('<16s3fi',data,off)
        off+=32
        parts=[]
        for _ in range(n):
            tag,m=struct.unpack_from('<7si',data,off)
            off+=11
            v=np.frombuffer(data,'<f',8*m,off).reshape((-1,8))
            assert np.isfinite(v).all() and not m%3
            parts.append(v[:,:3]*.001)
            off+=m*32
        yield label.rstrip(b'\0').decode(),(np.array([x,y,z])*.001,np.concatenate(parts))
    assert off==len(data)

def rot(axis,deg):return R.from_euler(axis,deg,degrees=True)
def v(*x):return np.array(x)
def unit(x):return x/np.linalg.norm(x)
def look(forward,up):
    f=unit(forward)
    r=unit(np.cross(up,f))
    return R.from_matrix(np.stack((r,np.cross(f,r),f),axis=1))
def smooth(a,b,x):
    t=np.clip((x-a)/(b-a),0,1)
    return t*t*(3-2*t)

with (assets/'Glove.bytes').open('rb') as fp:
    n,k=np.fromfile(fp,'<i',2)
    poses=np.fromfile(fp,'<f',n*k*6).reshape(k,n,6)[:,:,:3].copy()
grip,release,press=poses
radius=np.linalg.norm(grip,axis=1)
ball=grip*(1+.021*(1-smooth(.018,.084,radius))/radius)[:,None]
chart=dict(mesh_parts('Chart'))
coach=dict(mesh_parts('CabCoach'))
assert tuple(chart)==('receiver','scale','north','places')
assert np.allclose(chart['scale'][0],[-.123,.042,-.017])
print('receiver and buttons',sum(len(x[1])//3 for x in chart.values()),'triangles')
hub=coach['helm'][0]
wheel=rot('x',18)
seats=[v(-.42,h,-d) for h,d in product([1.54,1.635,1.71],[.33,.42,.52,.61,.69])]
steer=[-70,-35,0,35,70]
corners=np.array([(x,y,-.015) for x,y in product([-.098,.098],[-.06125,.06125])])
buttons=np.array([p[0]+v(0,0,-.005) for p in list(chart.values())[1:]])
def projection(pts,seat,angle,fov):
    eye=angle.inv().apply(pts-seat)
    return eye[:,:2]/eye[:,2:]*720/np.tan(np.deg2rad(fov/2))
def compare(x,yaw,z=.325):
    base=v(x,1.427,z)
    pose=rot('y',yaw)*rot('x',12)
    panel=pose.apply(corners)+base
    contacts=pose.apply(buttons)+base
    allpts=np.concatenate((panel,contacts))
    for focused in (False,True):
        footprints=[]
        count=0
        for seat in seats:
            angle=look(base-seat,[0,1,0]) if focused else rot('x',11)
            pts=projection(allpts,seat,angle,18 if focused else 65)
            footprints.append(np.ptp(pts[:4,0]))
            if np.all(abs(pts)<[1280,720]):count+=1
        print('x',x,'z',z,'focus',focused,'within frame',count,'/',len(seats),'screen width px range',np.round([min(footprints),max(footprints)],1))
    offset=v(.188,-.207,-.053)
    aim=look(v(.52,-.2,1),v(-.48,1,0))
    wrist=contacts+aim.apply(v(.034,-.035,-.114)-v(.031,.03616,.07488))
    ext=[max(0,np.linalg.norm(w-seat-offset)-.604) for w,seat in product(wrist,seats)]
    print('peak shoulder advance mm',round(1000*max(ext),2))
    return contacts

def sight():
    goal=coach['beam'][0]+v(-.224,0,-.015)
    for raised in [False,True]:
        blocked=0
        for angle,seat in product(steer,seats):
            pose=wheel*rot('z',-42 if raised else angle-10)
            pts=pose.apply(grip*[-1,1,1]+[-.177,0,0])+hub
            test=look(goal-seat,[0,1,0])
            uv=projection(pts,seat,test,65)
            hull=ConvexHull(uv)
            if np.all(hull.equations[:,2]<=0):blocked+=1
        print('beam contact within convex silhouette of left glove',blocked,'/',len(seats)*len(steer),'raised',raised)

def sample(ct,lever,steer,arc):
    startrot=wheel*rot('z',steer+10)
    start=hub+startrot.apply([.177,0,0])
    if lever:
        aim=lever
        target=ct
    else:
        aim=look(v(.52,-.2,1),v(-.48,1,0))
        target=ct-aim.apply([.031,.03616,.07488])
    around=hub+v(.365,0,-.145) if not lever else start*.45+target*.55+v(.032,.04,-.12)
    interp=Slerp([0,1],R.from_matrix([startrot.as_matrix(),aim.as_matrix()]))
    count=0;maxrim=0;atcontact=0
    for t in np.linspace(0,1,61):
        x=smooth(.23,1,t)
        pos=start*(1-x)+target*x
        if arc:
            pos=start*(1-x)**2+2*around*x*(1-x)+target*x*x
            pos+=startrot.apply([.041,0,-.102*smooth(.16,.32,t)])*smooth(.11,.225,t)*(1-smooth(.36,.74,t))
        shape=ball if lever and ct[1]>1.11 else grip if lever else press
        pose=smooth(0,.2,t)+(smooth(.79,1,t) if lever else smooth(.32,.78,t))
        pts=grip+(release-grip)*pose if pose<=1 else release+(shape-release)*(pose-1)
        pts=interp(smooth(.24,.84,t)).apply(pts)+pos
        q=wheel.inv().apply(pts-hub)
        penetration=.017-np.hypot(np.hypot(q[:,0],q[:,1])-.177,q[:,2])
        count+=int(np.sum(penetration>.003))
        maxrim=max(maxrim,penetration.max()*1e3)
        if t==1:
            atcontact=max(penetration.max()*1e3,0)
            if not lever:assert np.min(np.linalg.norm(pts-ct,axis=1))<.003
    return count,maxrim,atcontact

compare(.31,42)
compare(.052,27)
chosen=compare(.052,27,.240)
sight()
print('37mm shift ball max vertex overlap mm, ordinary grip vs fitted',37-radius.min()*1000,37-np.linalg.norm(ball,axis=1).min()*1000)
lever=[]
for p in (3,34):
    lever.append((coach['brake'][0]+rot('x',p).apply([0,0,-.116]),rot('x',90+p)))
for p,r in [(1,-6),(-14,17),(15,-17)]:
    a=rot('x',p)*rot('z',r)
    lever.append((coach['gear'][0]+a.apply([0,.120,0]),a))
for arc in (False,True):
    data=np.array([sample(ct,rot,s,arc) for (ct,rot),s in product([(x,None) for x in chosen]+lever,steer)])
    print('staged',arc,'trials',len(data),'samples >3mm',int(data[:,0].sum()),'max rim mm',round(data[:,1].max(),4),'at contact',round(data[:,2].max(),4))
    print('worst by key or pose',np.round(data[:,1].reshape(-1,5).max(axis=1),4))
    if arc:
        assert data[:,1].max()<4 and data[:,2].max()==0
# Axis-aligned envelope in the receiver's local frame. Conservative check
# against blocking driver sightlines to rockers, labels and gauge centres.
pose=rot('y',27)*rot('x',12)
origin=v(.052,1.427,.240)
lo=[-.147,-.075,-.024]
hi=[.113,.075,.038]
targets=[coach[k][0]+v(0,0,-.022) for k in ('lights','wipers','lock','manual')]
targets+=[v(-.093+.078*k,1.273,.270) for k in range(4)]
targets+=[coach[k][0] for k in ('rpm','kmh','fuel')]
count=0
for pt,seat in product(targets,seats):
    a,b=pose.inv().apply([seat-origin,pt-origin])
    t1=(lo-a)/(b-a);t2=(hi-a)/(b-a)
    if max(max(np.minimum(t1,t2)),0)<min(min(np.maximum(t1,t2)),1):count+=1
print('receiver case intercepts',count,'of',len(targets)*len(seats),'gauge, switch, and label rays')
assert not count
for axis in [(-.25,-.12,1),(.52,-.2,1)]:
    aim=look(v(*axis),v(-.48,1,0))
    local=(pose.inv()*aim).apply(press-v(.031,.03616,.07488))
    print('pointing',axis,'deepest tip into GPS key plane mm',round(local[:,2].max()*1000,3))
