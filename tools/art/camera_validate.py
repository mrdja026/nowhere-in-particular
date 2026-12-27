"""Independent structural check of the exported Unity payload, no Blender required."""
import struct
from pathlib import Path
from math import isfinite
for p in sorted((Path(__file__).resolve().parents[2]/'Test/Assets/Resources/Art').glob('camera.bytes')):
    with p.open('rb') as f:
        count,=struct.unpack('<i',f.read(4))
        vertices=[]
        degenerate=0
        volume=0
        for _ in range(count):
            tag,n=struct.unpack('<7si',f.read(11))
            assert n>0
            for _ in range(n):
                a,b,c=[struct.unpack('<3f',f.read(12)) for _ in range(3)]
                vertices.extend((a,b,c))
                for v in (a,b,c):
                    assert all(map(isfinite,v))
                u=[x-y for x,y in zip(b,a)]
                v=[x-y for x,y in zip(c,a)]
                d=[u[i-2]*v[i-1]-u[i-1]*v[i-2] for i in range(3)]
                if sum(x*x for x in d)<1e-16:degenerate+=1
                volume+=sum(x*y for x,y in zip(d,a))/6
        assert volume>0
        assert not f.read(1)
        assert len(vertices)<65536
        bounds=[(round(min(values),3),round(max(values),3)) for values in zip(*vertices)]
        print(p.stem,'groups',count,'triangles',len(vertices)//3,'degenerate',degenerate,'bounds',bounds,'signed volume sum',round(volume,8))

