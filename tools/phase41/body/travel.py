"""Discrete overlap checks against the installed geometry. Does not modify Test."""
from pathlib import Path
from mathutils import Vector,Matrix
from mathutils.bvhtree import BVHTree
from math import pi,radians
import json,struct

base=Path(__file__).resolve().parents[3]
out=base/'evidence/phase41/body'
target=base/'Test/Assets/Resources'
def tyre():
    with (target/'Coach/Hardware.bytes').open('rb') as f:
        while key:=f.read(16):
            x,y,z,n=struct.unpack('<3fi',f.read(16))
            verts=[]
            for _ in range(n):
                tag,count=struct.unpack('<7si',f.read(11))
                for v in struct.iter_unpack('<3f20x',f.read(count*32)):
                    verts.append(Vector(v))
            if key.rstrip(b'\0')==b'Rubber':return verts
def chassis():
    with (out/'Kestrel.bytes').open('rb') as f:
        n,=struct.unpack('<i',f.read(4))
        verts=[]
        for _ in range(n):
            tag,count=struct.unpack('<7si',f.read(11))
            verts.extend([Vector(v)*1000 for v in struct.iter_unpack('<3f',f.read(count*36))])
        return verts
def make(verts):
    return BVHTree.FromPolygons(verts,[(j,j+1,j+2) for j in range(0,len(verts),3)],all_triangles=True)
rubber=tyre()
body=make(chassis())
result=[]
for k in (1,-1):
    for s in (-1,1):
        for y in (305,415,525,665):
            for turn in ((-31,0,31) if k==1 else (0,)):
                transform=Matrix.Translation((s*820,y,k*1340))@Matrix.Rotation(radians(turn)+s*pi/2,4,'Y')
                pos=[transform@v for v in rubber]
                overlaps=body.overlap(make(pos))
                count=len(overlaps)
                entry={'side':s,'axle':k,'hub_y_mm':y,'steer_deg':turn,'triangle_pairs':count}
                if count:
                    samples=[pos[b*3] for _,b in overlaps]
                    entry['sample_min_mm']=[round(min(axis)) for axis in zip(*samples)]
                    entry['sample_max_mm']=[round(max(axis)) for axis in zip(*samples)]
                result.append(entry)
                print(entry)
(out/'travel.json').write_text(json.dumps(result,indent=2)+'\n')

