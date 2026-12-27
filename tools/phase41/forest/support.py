"""Offline bearing test against real Silva meshes on synthetic sloped planes.
Run from the checkout with Python + NumPy. No Unity simulation or rendering.
"""
from pathlib import Path
import struct,numpy as np
root=Path(__file__).resolve().parents[3]
def mesh(name):
    data=(root/('Test/Assets/Resources/Silva/'+name+'.bytes')).read_bytes()
    nv,nf,slots=struct.unpack_from('<3i',data)
    v=np.frombuffer(data,'<f4',count=nv*8,offset=12).reshape(nv,8)
    assert np.isfinite(v).all()
    return v[:,:3].astype(float)
def slope_test():
    rng=np.random.default_rng(711)
    for name in ('Joint','Shelf'):
        v=mesh(name)
        root=v[v[:,1]<-.57]
        # Conservative support check on a plane. Include the full yaw range
        # and both cross-axis widths, including the lowest stone profile.
        good=0
        worst=-100
        for i in range(10000):
            grade=rng.uniform(0,2.2)
            if 1/np.hypot(grade,1)<.77:continue
            theta=rng.uniform(0,2*np.pi)
            height=rng.uniform(.84,1.39)
            width=rng.uniform(.69,1.07)
            probes=.80*grade*np.cos(theta+np.arange(8)*np.pi/4)
            drop=-probes.min()
            if drop>.48*height:continue
            sink=max(.28*height,drop+.055*height)
            yaw=rng.uniform(0,2*np.pi)
            local=grade*(np.cos(yaw)*root[:,0]+np.sin(yaw)*root[:,2]*width)
            above=root[:,1]*height-sink-local
            worst=max(worst,above.max())
            good+=1
        print(name,'passed planes',good,'of 10000. Highest low vertex over support plane in scale units',round(worst,4))
        assert good>1000 and worst<0
    for name in ('Spruce','Hemlock','Pine','Ridge','Snag','Bent','Fern'):
        points=mesh(name)
        print(name,len(points),'vertices. Lowest point',round(points[:,1].min(),4))
        assert points[:,1].min()<0
if __name__=='__main__':slope_test()
