"""Blender -b --factory-startup --python-exit-code 1 -P iron.py
Millimetres in Kestrel's frame. Each rigid group is one CabCoach record.
"""
from pathlib import Path
from math import cos, sin, pi, radians
from mathutils import Matrix, Vector
import bmesh, struct
base=Path(__file__).resolve().parents[3]
target=base/'Test/Assets/Resources/Coach'
out=(target/'Hardware.bytes').open('wb')
bm=bmesh.new()
tags=[]
rubber='242423u'
lug='393733u'
epoxy='323638s'
silver='ACA698s'
nickel='BCB6A2m'
wheat='DED0AFp'
amber='BE762Cp'
black='151617u'
steel='535454s'
def slot(m):
    if m not in tags: tags.append(m)
    return tags.index(m)
def solid(m,p,size,rot,r=0,n=0):
    if n: v=bmesh.ops.create_cone(bm,segments=n,radius1=1,radius2=1,depth=1,cap_ends=True)['verts']
    else: v=bmesh.ops.create_cube(bm,size=1)['verts']
    t=Matrix.Translation(p)@rot@Matrix.Diagonal(Vector((*size,1)))
    bmesh.ops.transform(bm,matrix=t,verts=v)
    edges=set(e for a in v for e in a.link_edges)
    for e in edges:
        for f in e.link_faces:f.material_index=slot(m)
    if r:bmesh.ops.bevel(bm,geom=list(edges),segments=2,offset=r,material=slot(m),affect='EDGES')
def rot(a,axis='Z'):return Matrix.Rotation(radians(a),4,axis)
def box(m,x,y,z,w,h,d,r=0,a=0,p=0):solid(m,(x,y,z),(w,h,d),rot(a)@rot(p,'X'),r)
def pin(m,x,y,z,r,d,n=24,axis='Z',b=0):
    solid(m,(x,y,z),(r,r,d),rot(0) if axis=='Z' else rot(90,'X' if axis=='Y' else 'Y'),b,n)
def turn(m,profile,n=64):
    # CCW cross section (radius, depth)
    rows=[[bm.verts.new((r*cos(i*2*pi/n),r*sin(i*2*pi/n),z)) for i in range(n)] for r,z in profile]
    for a,b in zip(rows,rows[1:]+rows[:1]):
        for i in range(n):
            f=bm.faces.new((a[i-1],a[i],b[i],b[i-1]))
            f.material_index=slot(m)
            f.smooth=True
def save(name,p=(0,0,0)):
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    bm.normal_update()
    out.write(struct.pack('<16s3fi',name.encode(),*p,len(tags)))
    print(name,len(bm.faces),len(tags))
    for i,m in enumerate(tags):
        fs=[f for f in bm.faces if f.material_index==i]
        out.write(struct.pack('<7si',m.encode(),len(fs)*3))
        for f in fs:
            k=max(range(3),key=lambda j:abs(f.normal[j]))
            for v in f.verts:
                out.write(struct.pack('<8f',*v.co,*(v.normal if f.smooth else f.normal),
                    v.co[(k+1)%3]/400,v.co[(k+2)%3]/400))
    tags.clear()
    bm.clear()

# Rounded shoulders, embossed gauge rings, open valleys between interlocking blocks
wall=[(211,106),(218,117),(241,123),(278,134),(308,136),(346,131),(369,124),(387,111),(395,90),(396,45)]
turn(rubber,[(r,-z) for r,z in wall]+list(reversed(wall)),80)
for r,z in [(240,123),(264,131),(310,136),(342,132)]:
    turn(lug,[(r-3,z-3),(r+3,z-3),(r+2,z+1),(r-1,z+2)],72)
for i in range(44):
    a=i*2*pi/44
    for s in (-1,1):
        for row in range(2):
            offset=(.25 if s>0 else -.25)+row*.39
            ang=a+offset*2*pi/44
            rings=[]
            # Shallow chamfer on each lug. Circumferential shear follows the shoulder.
            for rad,scale in [(381,1.1),(407,1),(410,.86)]:
                ring=[]
                for u,v in [(-30,-14),(-20,-20),(2,-16),(30,-21),(30,13),(9,20),(-5,16),(-30,20)]:
                    z=s*((30 if row==0 else 92)+u*scale)
                    h=ang+s*(v*scale+u*(.25 if row else -.28))/400
                    r=rad-max(0,abs(z)-92)*.24
                    ring.append(bm.verts.new((r*cos(h),r*sin(h),z)))
                rings.append(ring)
            for j in range(2):
                for t in range(8):
                    lo,hi=rings[j:j+2]
                    bm.faces.new((lo[t-1],hi[t-1],hi[t],lo[t])).material_index=slot(rubber if j==0 else lug)
            bm.faces.new(tuple(reversed(rings[-1]))).material_index=slot(lug)
            if row:
                box(lug,362*cos(ang),362*sin(ang),s*122,59,28,17,0,ang*180/pi+(-9 if i%2 else 9))
# Dished steel wheel with dark ventilation holes, bolt circle and castellated hub.
turn(wheat,[(192,-107),(210,-112),(219,-111),(221,-103),(215,-92),(211,92),
            (222,108),(222,116),(216,119),(209,116),(197,96),(190,71),(180,61),(122,90),
            (115,113),(104,119),(54,119),(54,98),(109,98),(179,46),(190,48)])
turn(nickel,[(211,115),(219,115),(218,121),(213,121)])
pin(epoxy,0,0,5,193,77,48)
for i in range(10):
    a=2*pi*i/10
    pos=Vector((150*cos(a),150*sin(a),74))
    tilt=rot(i*36)@rot(26,'Y')
    solid(steel,pos,(25,34,6),tilt,0,18)
    solid(black,pos+Vector((0,0,3)),(22,30,5),tilt,0,18)
for i in range(6):
    a=i*pi/3
    x,y=82*cos(a),82*sin(a)
    pin(epoxy,x,y,119,18,7,16)
    pin(nickel,x,y,131,14,22,6, b=2)
    pin(steel,x,y,142,8,3,12)
pin(epoxy,0,0,93,62,101,32,b=5)
pin(silver,0,0,146,53,16,32,b=3)
pin(epoxy,0,0,156,44,10,32)
pin(amber,0,0,166,32,15,16,b=2)
box(steel,0,0,175,14,50,8,2,28)
save('Rubber')

pin(epoxy,0,0,0,53,1570,20,'X')
pin(steel,0,0,0,144,155,32,b=12)
pin(epoxy,0,0,-78,132,55,24,b=15)
pin(epoxy,0,0,112,73,94,24,b=8)
for i in range(10):
    pin(silver,123*cos(i*pi/5),123*sin(i*pi/5),-83,8,16,6)
for s in (-1,1):
    for i in range(4):
        box(steel,s*502,-59-13*i,0,72,11,900-145*i,3)
    for z in (-87,87):
        box(epoxy,s*502,-43,z,90,142,17,5)
    pin(steel,s*657,0,0,74,60,16,'X')
    pin(epoxy,s*453,-42,0,31,133,16,'X')
save('Live axle')
# Telescoping dampers local +Y
pin(amber,0,92,0,24,180,16,'Y',3)
pin(nickel,0,265,0,12,180,16,'Y')
for y in [0,350]:
    pin(epoxy,0,y,0,27,59,16,'X')
    pin(silver,0,y,0,12,71,8,'X')
save('Shock')
for s in (-1,1):
    box(epoxy,s*498,382,0,95,183,3910,12)
    for z in (885,1795,-885,-1795):
        box(steel,s*498,346,z,97,160,67,8)
        pin(silver,s*498,306,z,16,118,8,'X')
    box(rubber,s*820,453,-1819,278,390,13,5)
    box(steel,s*820,584,-1827,286,27,8,3)
    for x in (-114,0,114):
        pin(silver,s*820+x,584,-1835,8,12,6)
    box(rubber,s*908,581,0,178,12,1360,4)
    for k in range(-3,4):box(steel,s*908+k*22,588,0,6,5,1345,1)
    for y in (1250,1889):
        box(black,s*849,y,-1415,38,26,970,6)
    for z in (-939,-1895):
        box(black,s*849,1570,z,38,27+610,25,6)
    box(epoxy,s*842,1570,-1604,31,623,23,5)
    for dy in (-40,0,40):
        box(steel,s*728,945+dy,-2111,135,3,5,1)
pin(epoxy,0,330,0,52,2570,20)
box(steel,0,297,167,595,74,780,21)
pin(steel,321,308,-1082,99,673,24,b=11)
pin(silver,321,302,-1780,41,763,24,b=4)
pin(black,321,302,-2161,35,6,24)
save('Underside')
# Replace the all-in-one old tailgate so the same road wheel can serve as a spare.
box('E88539p',0,1024,-1985,1262,472,93,26)
box('F0E1BFp',0,1228,-1985,1263,66,116,16)
for s in (-1,1):
    box('F0E1BFp',610*s,1540,-1987,52,640,70,10)
    box(black,578*s,1539,-1995,22,562,64,7)
    box(black,632*s,1002,-1980,12,432,99,4)
    box(epoxy,632,1005+140*s,-2043,85,60,19,6)
    pin(silver,632,1005+140*s,-2051,14,82,14,'Y')
    for x in (607,657):
        pin(nickel,x,1005+140*s,-2054,7,9,6)
box('F0E1BFp',0,1844,-1987,1262,52,70,12)
for y in (1262,1814):
    box(black,0,y,-1996,1160,26,66,7)
box(epoxy,-496,1116,-2033,193,76,20,9)
box(nickel,-496,1116,-2066,162,36,44,15)
pin(silver,-496,1041,-2039,18,23,24, b=4)
box(black,-496,1041,-2051,3,17,5)
pin(epoxy,150,1185,-2087,128,137,28)
box(black,0,805,-2026,1216,18,24,6)
save('Gate')

# Hinged side windows, inside elastomer trim, mirror blades and case gaskets.
glass='334850g'
fabric='83796Cf'
for s in (-1,1):
    x=855*s
    for z in (-816,601):
        box(epoxy,x,1564,z,34,647,29,8)
        box(black,837*s,1564,z,11,635,15,4)
    box(epoxy,x,1855,-107,34,36,1427,7)
    box(black,x,1834,-107,21,12,1427,5)
    box(black,848*s,1256,-105,18,35,1420,5)
    box(silver,834*s,1261,-107,9,9,1410,3)
    box(glass,x,1551,-106,4,572,1405)
    for z in (-813,609):
        box(rubber,s*921,961,z,9,511,9,3)
    box(black,s*919,699,-104,8,8,1424,2)
    # Braced mirror arm and deep bezel around the existing live glass.
    for k in (-1,1):
        box(rubber,s*1097+k*66,1421,443,12,211,16,5)
        box(rubber,s*1097,1421+k*99,443,133,13,16,5)
        box(silver,s*1097+k*73,1421,447,4,182,9,1)
        box(silver,s*1097,1421+k*106,447,126,4,9,1)
        pin(nickel,s*1097+k*65,1421+97*k,434,4,5,8)
    pin(steel,1081*s,1319,490,25,84,18,'Y')
    pin(silver,1081*s,1273,490,17,10,6,'Y')
    box(steel,s*968,1260,491,212,17,21,6,a=s*31)
    box(black,s*949,1192,491,43,86,72,12)
    # Door pull surround, map sleeve, fluted lining and brass pins.
    box('7C4630l',s*777,882,-354,52,177,625,19)
    box('573625l',s*751,948,-354,12,32,621,5)
    for z in (-626,-82):
        pin(nickel,s*742,945,z,7,14,14,'X')
    box(black,s*772,1159,-226,26,54,240,11)
    pin(silver,s*762,1162,72,28,60,24,'X')
    box(epoxy,s*725,1138,68,18,33,103,8,p=-23)
    pin(black,s*706,1124,21,15,45,18,'X')
    save('Left trim' if s<0 else 'Right trim')

# Front shelf, visor brackets and snap fasteners. Hinged windscreen reveal
# leaves the wiper arcs and the route line of sight entirely clear.
box(fabric,0,1887,-601,1660,16,2721,6)
box('383B39l',0,1869,636,1632,26,51,9)
for s in (-1,1):
    box(glass,s*843,1570,-1414,4,630,958)
    box(epoxy,s*816,1571,632,22,617,31,8)
    box(silver,s*826,1577,617,5,563,6,2)
    for y in (1357,1529,1713,1829):
        pin(steel,817*s,y,613,9,7,18)
        pin(nickel,817*s,y,608,6,6,6)
    box('4B4841l',s*451,1859,493,554,31,182,13,p=-3)
    box(fabric,s*451,1840,493,535,6,167,2,p=-3)
    box('5C5346l',s*582,1835,494,33,9,184,4,p=-3)
    pin(nickel,s*451,1854,589,7,620,12,'X')
    for x in (152,750):
        box(steel,s*x,1864,589,28,32,52,7)
        pin(silver,s*x,1847,573,7,7,12,'Y')
    for y in (1341,1793):
        box(black,s*793,y,643,49,35,21,6)
        pin(nickel,s*783,y,630,6,8,6)
    # Stamped demister vents
    box(black,s*490,1331,555,391,6,69,2)
    for j in range(-2,3):box(steel,s*490,1335,555+j*12,381,5,5,1)
box(epoxy,0,1867,492,94,22,59,8)
pin(nickel,-15,1848,499,15,37,18,'Y')
for x in (-519,-323,-420):
    y,r=(1371,27) if x==-420 else (1325,62 if x==-519 else 54)
    pin(glass,x,y,247,r,2,52)
    # Dark lip in front of each movement
    for i in range(3):
        a=pi/2+2*pi*i/3
        pin(silver,x+(r+6)*cos(a),y+(r+6)*sin(a),257,2,6,8)
box('674131l',-420,1432,255,387,16,10,4)
for i in range(59):box(wheat,-609+6.5*i,1431,249,3.7,.97,1)
for x in [-622,-218]:
    for y in (1266,1381):
        pin(silver,x,y,281,7,15,14)
        box(black,x,y,273,8,1,2,a=13)
# Passenger kick panel and relays
box('323232t',406,1040,367,635,235,181,22)
for x in (-520,-390,-267):
    box(steel,x,1017,278,36,154,27,6,p=-22)
    box(black,x,961,237,82,65,22,5,p=-22)
    for i in range(5):box(steel,x,941+i*10,237-i*4,66,4,12,1,p=-22)
save('Cab trim')
box(glass,0,1536,-1988,1150,550,4)
box(black,-176,1789,-2033,359,11,15,4)
pin(epoxy,-352,1788,-2038,14,36,20)
box(steel,-298,1785,-2054,108,10,9,3)
save('Rear glass')
# Trim around the existing centre reflection plane
for s in (-1,1):
    box(rubber,s*123,0,-12,10,76,17,4)
    box(rubber,0,s*39,-12,248,9,17,4)
    box(nickel,0,s*43,-10,229,3,6,1)
box(steel,0,-49,-8,31,16,18,4)
save('Dipping lever',(-16,1793,495))

# Original repair kit in wrist-local coordinates. Y runs along the grip.
box(silver,0,16,0,22,209,11,4)
box(steel,0,8,-5,14,163,4,1)
box(black,0,0,0,26,112,24,8)
for i in range(11):box('56372Bl',0,i*9-45,0,27,6,26,2)
for s in (-1,1):box(silver,s*16,127,0,12,40,13,4,a=s*-11)
box(silver,0,109,0,40,18,13,6)
for i in range(12):
    a=i*pi/6
    box(silver,14*sin(a),-96+14*cos(a),0,9,9,12,2,a=-30*i)
save('Spanner')
can='9D4829p'
box(can,0,0,223,146,304,282,28)
box(steel,0,0,359,147,297,15,6)
box('79311Ep',0,0,223,12,311,278,5)
for s in (-1,1):
    box(can,0,s*85,47,31,35,116,10,p=s*16)
    for a in (-42,42):
        box(can,71*s,0,218,14,297,24,6,p=a)
box(epoxy,0,0,0,32,171,34,12)
pin(steel,0,123,76,29,42,20,b=6)
pin(amber,0,123,54,32,21,12,b=4)
box(nickel,0,123,41,14,73,9,3)
save('Reserve')
out.close()
