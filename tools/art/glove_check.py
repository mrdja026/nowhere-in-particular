"""Offline analytical checks of glove poses and rim clearance. Requires numpy, scipy."""
import numpy as np
from scipy.spatial.transform import Rotation as R, Slerp
from pathlib import Path
src=Path(__file__).resolve().parents[2]/'Test/Assets/Resources/Glove.bytes'
v=np.array
with src.open('rb') as f:
    for i in range(3):
        n,k=np.fromfile(f,np.int32,2)
        raw=np.fromfile(f,np.float32,n*k*6).reshape(k,n,6)
        if i==0:p=raw[:,:,:3].copy()
        uv=np.fromfile(f,np.float32,n*2)
        assert np.isfinite(raw).all() and np.isfinite(uv).all()
        assert np.max(abs(np.linalg.norm(raw[:,:,3:],axis=-1)-1))<1e-5
        for m in range(6):
            count=np.fromfile(f,np.int32,1)[0]
            if count:
                indices=np.fromfile(f,np.uint16,count).reshape(-1,3)
                assert np.max(indices)<n
        print(n,'vertices,',k,'keys')
    assert not f.read(1)
hub=v([-.42,1.345,.075])
wheel=R.from_euler('x',18,degrees=True)
controls=[[-.19,1.195,.20],[-.09,1.252,.247],[.145,1.252,.247],[-.074,1.146,.235],[-.025,1.128,-.067],[-.126,1.089,-.16],[-.42,1.359,.031],[-.726,1.16,-.187]]
def ease(a,b,x):
    t=np.clip((x-a)/(b-a),0,1)
    return t*t*(3-2*t)
def unit(v):return v/np.linalg.norm(v)
def gesture(steer,ct,progress,arc):
    side=-1 if ct[0]<=-.42 else 1
    angle=wheel*R.from_euler('z',side*10+steer,degrees=True)
    start=hub+angle.apply([side*.177,0,0])
    behind=ct[2]>hub[2]+.035
    low=ct[1]<1.16
    fwd=unit(v([-side*.25 if behind else 0,-.86 if low else -.12,1]))
    if ct[0]<-.63:fwd=unit(v([-1,-.43,.56]))
    right=unit(np.cross([-side*.48,1,0],fwd))
    pointing=R.from_matrix(np.stack([right,np.cross(fwd,right),fwd],axis=1))
    tip=v([side*.031,.03616,.07488])
    end=ct-pointing.apply(tip)
    around=hub+v([side*.365,0,-.145]) if behind else start*.45+end*.55+v([side*.032,.04,-.12])
    turn=Slerp([0,1],R.from_matrix(np.stack([angle.as_matrix(),pointing.as_matrix()])))
    result=[]
    for t in progress:
        x=ease(.23,1,t)
        loc=start*(1-x)+end*x
        if arc:
            loc=start*(1-x)**2+2*around*x*(1-x)+end*x*x
            loc+=angle.apply([side*.041,0,-.102*ease(.16,.32,t)])*ease(.11,.225,t)*(1-ease(.36,.74,t))
        pose=ease(0,.2,t)+ease(.32,.78,t)
        i=1 if pose>1 else 0
        blend=pose-i
        q=turn(ease(.24,.84,t))
        pts=q.apply((p[i]*(1-blend)+p[i+1]*blend)*v([side,1,1]))+loc
        wp=wheel.inv().apply(pts-hub)
        depth=.017-np.hypot(np.hypot(wp[:,0],wp[:,1])-.177,wp[:,2])
        result.append((np.sum(depth>.003),max(0,depth.max())*1000))
        if t==1:assert np.min(np.linalg.norm(pts-ct,axis=1))<.003
    return result
for arc in [False,True]:
    result=v([[gesture(s,c,np.linspace(0,1,61),arc) for c in controls] for s in [-70,-35,0,35,70]])
    print('arc' if arc else 'direct',result.shape,'deep vertex samples',int(result[:,:,:,0].sum()),'max depth mm',result[:,:,:,1].max())
    print('per control',result[:,:,:,0].sum(axis=(0,2)).astype(int))
    if arc:assert result[:,:,:,1].max()<4
    print('at grip mm',result[:,:,0,1].max(),'at contact mm',result[:,:,-1,1].max())

