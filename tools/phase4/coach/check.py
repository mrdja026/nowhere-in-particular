"""Read the actual vehicle records and compare glove contact with and without torus fitting."""
from pathlib import Path
import numpy as np
import struct, hashlib
root=Path(__file__).resolve().parents[3]
res=root/'Test/Assets/Resources'
for folder in (root/'evidence/phase4/coach/ref01',root/'evidence/phase4/coach/src01',res/'Coach'):
    for f in sorted(folder.iterdir()):
        if f.suffix!='.meta':
            print(f.name,hashlib.sha256(f.read_bytes()).hexdigest())
hardware=res/'Coach/Hardware.bytes'
with hardware.open('rb') as f:
    while f.tell()<hardware.stat().st_size:
        name,x,y,z,count=struct.unpack('<16s3fi',f.read(32))
        parts=[]
        for i in range(count):
            tag,n=struct.unpack('<7si',f.read(11))
            assert n%3==0
            parts.append(np.fromfile(f,'<f4',n*8).reshape(n,8))
        data=np.concatenate(parts)
        assert np.isfinite(data).all()
        assert np.max(abs(np.linalg.norm(data[:,3:6],axis=1)-1))<.001
        name=name.strip(b'\0').decode()
        print(name,len(data)//3,'triangles',count,'materials')
        if name=='Rubber':
            r=np.linalg.norm(data[:,:2],axis=1).max()
            print('wheel radius',r,'mm')
            assert abs(r-410)<.1
with (res/'Glove.bytes').open('rb') as f:
    n,k=struct.unpack('<ii',f.read(8))
    p=np.fromfile(f,'<f4',n*6).reshape(n,6)[:,:3]*1000
    radius=np.hypot(np.hypot(p[:,0]+177,p[:,1])-177,p[:,2])
    t=np.clip((22-radius)/8.5,0,1)
    for a in [radius,radius+3.1*t*t*(3-2*t)]:
        print('deepest penetration mm',17-a.min(),'vertices over 1 mm',sum(a<16))
