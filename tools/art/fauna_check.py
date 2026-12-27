"""Inspect runtime triangles and grazing reach. Run from command line with Python 3."""
import math, struct
from pathlib import Path
from io import BytesIO

assets=Path(__file__).resolve().parents[2]/'Test/Assets/Resources'
def subtract(a,b):
    return tuple(x-y for x,y in zip(a,b))

for name,expected in [('Roe',13),('Hare',13),('Gull',6)]:
    file=BytesIO((assets/f'Wildlife{name}.bytes').read_bytes())
    def read(fmt):
        return struct.unpack('<'+fmt,file.read(struct.calcsize('<'+fmt)))
    num,=read('I')
    assert num==expected
    pivots=[]
    points=[]
    parents=[]
    colors=set()
    for bone in range(num):
        parent,x,y,z,n=read('BfffI')
        assert parent<bone or bone==0 and parent==0
        parents.append(parent)
        pivot=(x,y,z)
        pivots.append(pivot)
        volume=0
        for i in range(n):
            colors.add(read('BBB'))
            a,b,c=(read('fff') for _ in range(3))
            points.extend(((bone,a),(bone,b),(bone,c)))
            a,b,c=(subtract(p,pivot) for p in (a,b,c))
            x,y,z=a
            volume+=(x*(b[1]*c[2]-b[2]*c[1])+y*(b[2]*c[0]-b[0]*c[2])+z*(b[0]*c[1]-b[1]*c[0]))/6
        assert volume>0,(name,bone,'inverted geometry',volume)
    assert not file.read() and len(colors)<=64 and len(points)<65536
    spans=[round(max(v)-min(v),3) for v in zip(*(p for _,p in points))]
    print(name, 'triangles',len(points)//3,'swatches',len(colors),'bounds',spans)
    if name=='Gull':
        assert 1.2<spans[0]<1.6 and .52<spans[2]<.61
        continue
    angles=[5,105,-49] if name=='Roe' else [10,52,-17]
    def ground_height(index,p):
        x,y,z=p
        for bone in [index,1,0]:
            a=math.radians(angles[bone])
            _,u,v=pivots[bone]
            y,z=(y-u)*math.cos(a)-(z-v)*math.sin(a)+u,(y-u)*math.sin(a)+(z-v)*math.cos(a)+v
        return y
    nose=min(ground_height(i,p) for i,p in points if i==2)
    print(name,'lowest point of grazing head at neutral nod', round(nose,3),'m')
    assert -.02<nose<.09
    assert abs(min(p[1] for i,p in points if i>=5))<.005
