"""Blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python coach.py
Kestrel coachwork. Body coordinates are mm, +Y up, +Z front. No direct Test writes.
"""
from pathlib import Path
from math import pi, sin, cos, radians, sqrt, isfinite
from mathutils import Vector, Matrix
import bpy, bmesh, struct, json, hashlib, sys

root = Path(__file__).resolve().parents[3]
out = root/'evidence/phase41/body'
out.mkdir(exist_ok=True, parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
bpy.context.preferences.filepaths.file_preview_type='NONE'
bm=bmesh.new()
tags=[]
report={}
steel, enamel, linen, nickel = '263238s','E88539p','F0E1BFp','B8B9AEm'
rubber, black, red, amber = '212A30t','12181Bt','DF3527p','FFB513p'
glass='709399g'
sides=(-1,1)
def index(m):
    if m not in tags: tags.append(m)
    return tags.index(m)
def skin(m,rows,loop=False):
    vs=[[bm.verts.new(v) for v in row] for row in rows]
    def face(points):
        f=bm.faces.new(points)
        f.material_index=index(m)
    if not loop:
        face(vs[0][::-1])
        face(vs[-1])
    for a,b in zip(vs,vs[1:]+vs[:int(loop)]):
        assert len(a)==len(b)
        for i in range(len(a)):
            face((a[i-1],a[i],b[i],b[i-1]))
def box(m,x,y,z,w,h,d,b=0,a=0,p=0,n=2):
    # Hard bends are bevelled in mm before export.
    V=bmesh.ops.create_cube(bm,size=1)['verts']
    rot=Matrix.Rotation(radians(a),4,'Z')@Matrix.Rotation(radians(p),4,'X')
    mat=Matrix.Translation((x,y,z))@rot@Matrix.Diagonal((w,h,d,1))
    bmesh.ops.transform(bm,matrix=mat,verts=V)
    E={e for v in V for e in v.link_edges}
    for f in {f for e in E for f in e.link_faces}:f.material_index=index(m)
    if b: bmesh.ops.bevel(bm,geom=sorted(E,key=lambda e:tuple(e.verts[0].co)+tuple(e.verts[1].co)),offset=min(b,min(w,h,d)*.45),segments=n,affect='EDGES',material=index(m))
def circle(n):return [(cos(2*pi*i/n),sin(2*pi*i/n)) for i in range(n)]
def turn(m,x,y,z,profile,n=24,axis='Z',loop=False):
    def coord(u,v,h):
        a,b,c=dict(X=(h,u,v),Y=(v,h,u),Z=(u,v,h))[axis]
        return x+a,y+b,z+c
    skin(m,[[coord(r*u,r*v,h) for u,v in circle(n)] for r,h in profile],loop)
def pin(m,x,y,z,r,d,n=16,axis='Z'):
    turn(m,x,y,z,[(r,-d/2),(r,d/2)],n,axis)
def rod(m,A,B,r,n=8):
    d=(Vector(B)-Vector(A)).normalized()
    a=d.orthogonal().normalized()
    b=d.cross(a)
    skin(m,[[Vector(p)+r*(u*a+v*b) for u,v in circle(n)] for p in (A,B)])
def roundrect(w,h,r,n=4):
    for j,(u,v) in enumerate(((1,1),(-1,1),(-1,-1),(1,-1))):
        for i in range(n+1):
            a=(j+i/n)*.5*pi
            yield (w/2-r)*u+r*cos(a),(h/2-r)*v+r*sin(a)
def trim(m,x,y,z,w,h,r,width,d,axis='Z'):
    def row(i,h0):
        return [(x+u,y+v,z+h0) if axis=='Z' else (x+h0,y+v,z+u)
            for u,v in roundrect(w-i*2,h-i*2,r-i)]
    skin(m,[row(i,k*d*.5) for i,k in ((0,-1),(width,-1),(width,1),(0,1))],True)
def color(tag):
    mat=bpy.data.materials.get(tag) or bpy.data.materials.new(tag)
    mat.diffuse_color=tuple((j/255)**2.2 for j in bytes.fromhex(tag[:6]))+(1,)
    mat.metallic=.85 if tag[-1]=='m' else .3 if tag[-1]=='s' else 0
    mat.roughness=.2 if tag[-1] in 'mg' else .31 if tag[-1]=='p' else .68
    return mat
def save(name):
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    bm.normal_update()
    for edge in bm.edges:
        assert edge.is_manifold
        edge.smooth=edge.calc_face_angle()<radians(36)
    for f in bm.faces: f.smooth=True
    path=out/(name+'.bytes')
    with path.open('wb') as stream:
        stream.write(struct.pack('<i',len(tags)))
        for i,tag in enumerate(tags):
            faces=[f for f in bm.faces if f.material_index==i]
            assert len(tag)==7 and faces
            stream.write(struct.pack('<7si',tag.encode('ascii'),len(faces)))
            triangles=[]
            for f in faces:
                assert f.calc_area()>.00001,(name,tag,[tuple(v.co) for v in f.verts])
                corners=[]
                for v in f.verts:
                    assert all(isfinite(x) and abs(x)<3000 for x in v.co)
                    corners.append(tuple(v.co*.001))
                # Stable triangle order, preserving winding.
                triangles.append(min(corners[j:]+corners[:j] for j in range(3)))
            for tri in sorted(triangles):
                for p in tri:stream.write(struct.pack('<3f',*p))
    report[name]={'triangles':len(bm.faces),'slot':tags[:],
        'bounds_mm':[[round(f(a),2) for a in zip(*(tuple(v.co) for v in bm.verts))] for f in (min,max)],
        'sha256':hashlib.sha256(path.read_bytes()).hexdigest()}
    print(name,report[name],flush=True)
    mesh=bpy.data.meshes.new(name)
    for tag in tags:mesh.materials.append(color(tag))
    for v in bm.verts:
        x,y,z=v.co
        v.co=Vector((x,-z,y))*.001
    bm.normal_update()
    bm.to_mesh(mesh)
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(obj)
    tags.clear()
    bm.clear()

# Roof crown with tangential edge roll. Keep exact pad elevations for the separate basket.
def roof(y,w,h,r,sag):
    return [(x,y-sag*(x/700)**2,z-630) for x,z in roundrect(w,h,r,6)]
skin(linen,[roof(*args) for args in [
    (1888,1764,2828,81,0),(1924,1810,2872,94,0),(1965,1798,2868,92,7),
    (2001,1776,2846,84,15),(2026,1728,2798,72,21),(2039,1640,2710,55,26),
    (2043,1530,2600,40,28),(2043,1400,2470,35,28),
    (2043,1150,2220,35,28),(2043,900,1970,35,28),
    (2043,550,1620,35,28),(2043,270,1340,35,28),(2043,50,1120,20,28)]])
skin(black,[roof(1881,1789,2848,84,0),roof(1902,1800,2860,89,0)])
skin(linen,[roof(*args) for args in [(1899,1797,2864,90,0),(1906,1842,2910,103,0),
    (1923,1850,2916,106,0),(1928,1846,2912,104,0),(1928,1833,2899,101,0),
    (1917,1824,2889,98,0),(1914,1790,2860,91,0)]],True)

# Sills and tub, narrowed at axles to clear tread shoulders.
box(steel,0,590,0,970,154,3884,31)
box(black,0,706,-86,1674,156,1455,22)
box(steel,0,823,-1388,1280,214,1195,30)
box(black,0,931,-1391,1284,70,1180,18)
box(enamel,0,725,-1948,1780,138,125,22)
box(steel,0,969,583,1632,535,167,24)
box(enamel,0,1248,643,1767,126,138,18)
box(black,0,1243,728,1420,102,43,16)
box(linen,0,1854,675,1689,57,85,12)
box(linen,0,1851,-1963,1706,70,84,14)
box(glass,0,1576,674,1616,520,2)
trim(rubber,0,1576,677,1650,548,46,24,32)
trim(steel,0,1576,695,1623,522,31,5,6)
trim(black,0,1576,662,1612,513,28,6,12)
for s in sides:
    for z,w in ((-1950,104),(-889,88),(671,106)):
        box(linen,s*844,1558,z,80,669,w,16,n=3)
        box(rubber,s*839,1553,z+w*.47,65,627,15,6)
    box(linen,s*744,1562,-1961,223,644,91,24)
    trim(enamel,s*746,1558,-2008,150,532,27,8,6)
    for y in (1327,1789):
        pin(nickel,s*746,y,-2013,9,6,8)
    box(linen,s*844,1854,-1410,76,55,1028,11)
    box(black,s*858,1558,-1385,16,595,13,4)
    box(nickel,s*868,1558,-1385,6,575,6)
    trim(rubber,s*867,1565,-1415,957,623,46,20,13,'X')
    box(steel,s*901,535,0,239,86,1514,22)
    box(nickel,s*1022,544,0,9,22,1403,4)
    box(enamel,s*843,641,-86,140,121,1504,20)
    box(black,s*891,694,-106,45,14,1444)
    for z in (-573,0,573):pin(nickel,s*915,644,z,9,7,6,'X')
    # Filled ends behind suspension wells
    for z,d in ((-1956,142),(1994,165),(718,174),(-867,78)):
        box(enamel,s*764,879,z,267,544,d,24)
    box(enamel,s*757,995,-1983,232,459,80,22)
    box(black,s*637,1009,-1980,15,440,83,4)
    for k in sides:
        # Deep drawn wings follow the tyre arc and taper towards each end.
        def station(j):
            a=(j/22-.5)*pi*.98
            return 1340+493*sin(a),604+502*cos(a)
        arc=[station(j) for j in range(23)]
        start=837 if k<0 else 627
        if k<0:arc=arc[1:]
        arc=[(start,589)]+arc+[(2016 if k<0 else 2078,655)]
        def wing(t,u):
            h=1232 if k<0 else 1210-33*((t-785)/1340)**2
            x=910-16*((t-1290)/845)**4
            return [(s*a,b,k*t) for a,b in ((607,u),(x-38,u),(x-7,u+14),
                (x,u+26),(x+6,u+(h-u)*.45),(x-1,h-39),(x-11,h-19),(x-33,h-6),
                (x-63,h),(660,h),(607,h-14))]
        skin(enamel,[wing(t,u) for t,u in arc])
        # Continuous wheel-tub returns hide gaps towards the bay and load floor.
        width=467 if k>0 else 642
        skin(black,[[(s*a,b,t*k) for a,b in ((width-24,505),(width,505),
            (width,u-5),(691,u-5),(691,u+29),(width-24,u+29))] for t,u in arc])
        # Section returns back inside the arch, then pinches off at a seam.
        def flare(j,profile):
            a=(j/22-.5)*pi*.997
            return [(s*x,592+(504+r*.8)*cos(a),k*(1340+(462+r*.82)*sin(a))) for x,r in profile]
        for tag,profile in [
            (black,[(593,0),(960,0),(963,17),(593,17)]),
            (enamel,[(884,10),(973,10),(989,19),(995,39),(989,56),(961,76),(920,86),(888,81)]),
            (rubber,[(980,13),(995,15),(998,27),(986,28)])]:
            skin(tag,[flare(j,profile) for j in range(23)])
        for j in (2,6,11,16,20):
            a=(j/22-.5)*pi*.997
            pin(nickel,s*995,592+535*cos(a),k*(1340+494*sin(a)),7,8,6,'X')
    # Long pressed swage line crops to the two wings.
    box(linen,s*877,1226,-1423,84,49,1162,10)
    for z,d in ((-1790,392),(-958,193),(857,421),(1813,379)):
        box(linen,s*904,1098,z,35,47,d,5)
        box(nickel,s*907,1069,z,28,7,d,3)
    for z in (-1764,-1130):
        box(steel,s*912,1181,z,12,50,78,5)
        rod(nickel,(s*914,1170,z-22),(s*932,1193,z-22),6)
        rod(nickel,(s*914,1170,z+22),(s*932,1193,z+22),6)
        pin(nickel,s*932,1193,z,6,54,8)
    for j in range(4):
        z=736+61*j
        box(black,s*918,997,z,12,108,29,5,p=17)
        box(enamel,s*929,995,z+6,21,110,22,9,p=17)
    pin(steel,s*919,1041,1763,46,17,18,'X')
    pin(amber,s*932,1041,1763,33,14,18,'X')
pin(rubber,-916,1003,-1852,72,27,28,'X')
turn(nickel,-929,1003,-1852,[(58,0),(58,-10),(51,-19)],28,'X')
box(steel,-952,1003,-1852,12,18,89,4)

# Formed saddle shells. A ring follows the seat perimeter and rolls continuously
# over the nose. Squab taper keeps the two eye extremes clear.
hide='8C5538l'
welt='53352Bl'
crown='A36B49l'
for s in sides:
    x=421*s
    box(steel,x,814,-404,454,94,496,29)
    for j in sides:
        xx=x+j*190
        box(black,xx,880,-408,43,51,559,12)
        box(nickel,xx,870,-352,35,9,568,4)
        pin(steel,x+j*276,982,-710,73,66,24,'X')
        pin(rubber,x+j*318,982,-710,46,28,24,'X')
        pin(nickel,x+j*335,982,-710,16,7,6,'X')
    def bottom(h,w,d,r):
        return [(x+u,h+v*.045+(u/300)**2*11,-420+v) for u,v in roundrect(w,d,r,4)]
    skin(hide,[bottom(*a) for a in [(881,468,562,85),(887,530,602,92),(906,573,624,102),
        (932,596,639,106),(961,599,640,108),(996,581,625,102),
        (1017,543,587,104),(1025,492,541,91),(1026,432,487,81)]])
    skin(welt,[bottom(944,598,642,106),bottom(946,607,650,111),
        bottom(951,607,650,111),bottom(953,598,642,106)],True)
    # Shallow transverse puckers, with height and radius varying towards front.
    for j in range(5):
        dz=85*j-165
        skin(crown,[[(x+u,1030+dz*.045+(u/228)**2*7+h,-413+dz+v)
             for u,v in roundrect(w,d,r,3)] for h,w,d,r in
             [(-22,395,91,27),(2,405,84,33),(14,391,70,25),(21,364,42,17),(22,313,18,8)]])
    def squab(y,w,d):
        return [(x+u,y,-780-(y-1000)*.184+v+25*(u/300)**2) for u,v in roundrect(w,d,min(d*.49,70),4)]
    skin(hide,[squab(*p) for p in [(931,421,81),(952,527,154),(997,573,180),(1090,579,192),
        (1183,573,173),(1320,548,152),(1440,530,141),(1508,502,131),
        (1541,453,108),(1556,377,79),(1560,301,35)]])
    # Wing bolsters run into the shoulder. Piping sits on each outer crown.
    for j in sides:
        path=[(-723,67,30),(-684,90,51),(-554,117,71),(-362,128,74),
            (-236,122,61),(-159,89,40),(-146,44,29)]
        def pad(z,w,h):
            return [(x+j*231+u*w*.5,1010+v*h,z) for u,v in circle(12)]
        skin(hide,[pad(*p) for p in path])
        skin(welt,[[(x+j*233+u*4,1010+h+v*4,z) for u,v in circle(7)] for z,w,h in path])
        def bolster(y,w,h,z):
            return [(x+j*(240-(y-1050)*.068)+u*w*.5,y,z+v*h*.5) for u,v in circle(12)]
        sidesquab=[(1011,56,43,-703),(1052,101,107,-685),(1164,132,132,-705),
            (1296,123,101,-751),(1422,116,95,-775),(1502,70,59,-808),(1511,30,25,-817)]
        skin(hide,[bolster(*a) for a in sidesquab])
        skin(welt,[bolster(y,8,8,z+h*.5) for y,w,h,z in sidesquab])
        pin(black,x+j*88,1562,-879,20,18,12,'Y')
        pin(nickel,x+j*88,1593,-879,11,78,12,'Y')
    for j in range(5):
        y=1097+j*76
        z=-689-j*20
        skin(crown,[[(x+u,y+v,z+h-.17*v+15*(u/200)**2) for u,v in roundrect(w,d,r,3)]
            for h,w,d,r in [(-58,380,82,30),(0,390,75,32),(15,378,58,25),(22,344,32,14)]])
    # Soft headrest, radiused into two chromed stems.
    def rest(z,w,h):
        return [(x+u,1670+v,z+14*(u/183)**2-.18*v) for u,v in roundrect(w,h,h*.43,5)]
    skin(hide,[rest(*p) for p in [(-955,251,97),(-948,326,146),(-925,365,168),(-884,378,176),
        (-845,372,169),(-815,349,149),(-798,283,109),(-793,235,80)]])
    skin(welt,[rest(-895,376,175),rest(-894,385,183),rest(-887,385,183),rest(-886,376,175)],True)
    # Rear elastic map pocket, tilted with the back.
    skin(hide,[[(x+u,y,-915-(y-1160)*.14+v) for u,v in roundrect(w,d,12,3)]
        for y,w,d in [(1095,321,33),(1123,410,45),(1304,427,64),(1338,410,69)]])
    box(welt,x,1332,-948,408,31,43,13)
    for j in sides:pin(nickel,x+j*165,1331,-970,8,7,10)

# Engine is dressed for inspection with the bonnet open.
box(steel,0,797,1360,958,244,1293,21)
box(steel,0,1024,1443,541,251,758,31)
box(nickel,0,1138,1434,343,113,722,38,n=3)
box(steel,0,1193,1443,311,25,681,12)
for j in range(6):
    z=1160+j*105
    box(nickel,0,1207,z,167,8,14)
    rod(rubber,(241,1169,z),(152,1182,z),15)
    rod(black,(230,1164,z),(280,1096,1374+j*14),7)
    pin(nickel,-182,1118,z,19,74,6,'X')
for s in sides:
    box(enamel,s*642,1152,1338,46,103,1304,17)
    for z in (873,1404,1858):
        pin(nickel,s*640,1203,z,11,11,6,'Y')
turn(black,-411,1053,1205,[(144,-7),(176,24),(179,116),(171,133),(137,137)],32,'Y')
for y in (1144,1161,1178):pin(steel,-411,y,1205,182,7,32,'Y')
pin(nickel,-411,1197,1205,19,19,6,'Y')
rod(rubber,(-411,1102,1236),(-138,1070,1309),61)
box(rubber,449,1084,1196,288,121,441,19)
box(black,449,1144,1196,291,48,450,10)
for j in range(6):pin(steel,442,1171,1041+j*62,20,15,12,'Y')
for s in sides:
    pin(red if s>0 else nickel,531,1170,1194+s*167,26,41,12,'Y')
    rod(black,(531,1184,1194+s*167),(569,1096,1194+s*282),10)
box(black,0,984,1925,1150,401,107,24)
box(nickel,0,1183,1925,1112,33,90,14)
pin(steel,114,1208,1925,39,32,12,'Y')
for i in range(-10,11):box(steel,i*44,1002,1867,6,318,8)

# Curved front apron, recessed black grille, individual vertical cores and horizontal blades.
box(enamel,0,933,2014,1771,511,131,61,n=4)
for s in sides:
    box(steel,s*626,1163,2048,172,43,43,10)
    box(enamel,s*774,1160,2034,165,33,76,15,n=3)
    box(black,s*621,1190,2025,124,13,31,5)
    box(nickel,s*624,1180,2064,19,42,14,5)
    # Stationary hood trunnion. Leave the pin on the hard point.
    pin(steel,s*457,1240,715,24,101,20,'X')
    for u in (-48,48):
        pin(nickel,s*457+u,1240,715,12,14,6,'X')
box(black,0,1004,2080,867,404,65,30,n=3)
trim(nickel,0,1004,2112,866,402,52,19,21)
trim(steel,0,1004,2115,828,364,35,9,18)
for j in range(-14,15):box(steel,j*27,1000,2116,8,340,9)
for j in range(-4,5):
    w=777 if abs(j)==4 else 804
    box(steel,0,1004+j*38,2122,w,21,31,p=-17)
    box(nickel,0,1007+j*38,2138,w,7,9)
# Original winged lozenge with bird in relief.
pin(steel,0,1004,2146,74,24,10)
pin(amber,0,1004,2162,59,12,10)
for s in sides:
    box(nickel,109*s,1018,2145,79,13,13)
    box(nickel,88*s,991,2145,65,9,13)
    rod(steel,(0,987,2171),(s*32,1026,2171),9)
    rod(steel,(s*32,1026,2171),(s*45,1022,2171),6)
    x=s*603
    # Halogen disk is the live face. The rim projects 6 mm ahead of the luminous face.
    pin(black,x,1032,2096,179,68,40)
    turn(nickel,x,1032,0,[(112,2126),(166,2114),(165,2146),(159,2164),
        (148,2175),(134,2176),(125,2168),(119,2156),(112,2150)],40,loop=True)
    pin(linen,x,1032,2152,132,12,40)
    for j in (-1,1):
        pin(steel,x+j*148,1032,2175,6,8,6)
        pin(nickel,x,1032+j*146,2177,5,6,6)
    for j in range(-6,7):
        h=2*sqrt(113**2-(17*j)**2)
        box(nickel,x+j*17,1032,2171,2,h,3)
    box(nickel,x,1032,2172,219,3,4)
    x=818*s
    pin(black,x,1021,2098,61,61,24)
    pin(nickel,x,1021,2132,55,16,24)
    turn(amber,x,1021,2141,[(49,-2),(47,17),(41,23),(30,27)],24)
    # Rear tower carries separate amber, stop and white reflectors.
    x=s*750
    box(rubber,x,923,-2039,174,406,53,25,n=3)
    box(steel,x,923,-2057,158,391,27,10)
    trim(nickel,x,923,-2072,151,384,26,5,7)
    for h,tag in ((792,linen),(920,red),(1048,amber)):
        x=s*743
        pin(black,x,h,-2068,65,24,28)
        turn(nickel,x,h,0,[(45,-2063),(60,-2065),(61,-2079),(58,-2087),(53,-2087),(47,-2078)],28,loop=True)
        if tag==red:pin(red,x,h,-2072,51,5,28)
        else:turn(tag,x,h,0,[(51,-2076),(48,-2091),(39,-2096),(24,-2099)],24)
        for j in sides:
            pin(steel,x+j*56,h,-2088,3.5,4,6)
            box(tag,x+j*14,h,-2088 if tag==red else -2100,3,69 if tag==red else 42,7)
    for h in (746,1100):
        pin(nickel,s*808,h,-2076,6,10,6)

# Bent bumpers return around the wing, with over-riders, towing eyes and stamped plates.
digits={'N':[(0,0,0,6),(4,0,4,6),(0,6,4,0)],'I':[(0,0,4,0),(0,6,4,6),(2,0,2,6)],
    'P':[(0,0,0,6),(0,6,3,6),(3,6,4,5),(4,5,4,4),(4,4,3,3),(3,3,0,3)],
    '4':[(0,2,4,2),(3,6,0,2),(3,6,3,0)],'1':[(1,5,2,6),(2,6,2,0),(0,0,4,0)],
    '7':[(0,6,4,6),(4,6,1,0)]}
for s in sides:
    box(steel,0,585,s*2046,1972,183,202,36,n=3)
    box(nickel,0,642,s*2143,1904,19,21,6)
    box(rubber,0,539,s*2147,1892,24,12,5)
    box(black,0,591,s*2165,488,146,23,10)
    trim(linen,0,591,s*2178,478,136,15,4,5)
    for j,ch in enumerate('NIP417'):
        for x,y,X,Y in digits[ch]:
            u=((j-2.5)*64+(-12 if j<3 else 12)-23)
            rod(linen,(-s*(u+x*11),549+y*14,s*2182),(-s*(u+X*11),549+Y*14,s*2182),6)
    for k in sides:
        pin(nickel,218*k,597,2184*s,6,9,6)
        box(steel,191*k,678,2166*s,71,36,60,12)
        box(linen,191*k,661,2184*s,48,9,21)
        box(black,682*k,593,2154*s,94,235,55,25,n=3)
        for x in (356,857):
            pin(nickel,x*k,589,s*2151,17,20,6)
        box(steel,477*k,470,2067*s,113,112,143,19)
        turn(nickel,477*k,420,s*2140,[(32,-14),(48,-18),(56,-8),(56,8),(48,18),(32,14)],18,loop=True)
        box(steel,477*k,462,s*2147,47,39,51,8)
box(black,0,736,2103,752,92,64,24)
for j in range(-10,11):box(steel,32*j,739,2139,13,65,17)
save('Kestrel')

# Door panels, hinge knuckles, locks, mirrors and window reveals travel with each door.
for s in sides:
    # Seal then a variable-crown press at the outer skin
    box(rubber,s*854,964,-105,100,530,1440,21)
    def press(x,i):
        return [(s*x,966+v,-105+u) for u,v in roundrect(1429-i*2,514-i*2,max(18,42-i*.1),6)]
    skin(enamel,[press(x,i) for x,i in ((887,0),(904,0),(913,4),(916,12),(921,78),(923,134),(924,190))])
    box(linen,s*920,1098,-105,16,47,1423,6)
    box(nickel,s*924,1069,-105,11,7,1423)
    box(linen,s*865,1225,-105,126,51,1436,21,n=3)
    box(black,s*855,1250,-105,98,19,1421,7)
    # Matching frame around the glass fitted by the existing trim assembly.
    trim(black,s*868,1546,-105,1423,607,48,13,13,'X')
    box(rubber,s*860,1546,288,29,568,29,9)
    box(nickel,s*877,1546,288,7,562,10,3)
    box(steel,s*869,1351,327,16,32,69,5)
    pin(nickel,s*880,1351,308,13,12,12,'X')
    skin(hide,[[(s*x,1037+v,-175+u) for u,v in roundrect(w,h,r,5)]
        for x,w,h,r in [(818,1232,360,41),(791,1232,355,41),(778,1202,331,47),(771,1160,291,47)]])
    trim(welt,s*775,1038,-176,1182,308,53,7,12,'X')
    for j in range(3):
        box(crown,772*s,1002+j*26,-186,9,11,1060,4)
    box(black,s*763,1072,-241,107,56,451,22)
    skin(hide,[[(s*762+u,1092+v,z) for u,v in roundrect(w,h,h*.45)]
        for z,w,h in [(-471,74,24),(-447,107,51),(-387,123,56),(-85,119,53),(-36,103,46),(-20,68,27)]])
    pin(steel,s*747,1159,-247,22,44,18,'X')
    box(nickel,s*727,1159,-190,31,26,151,12)
    box(rubber,s*924,1131,-642,19,64,208,9)
    for z in (-711,-574):
        pin(nickel,s*946,1121,z,20,44,16,'X')
    box(nickel,s*964,1121,-642,32,28,179,12,n=3)
    pin(steel,s*978,1121,-700,10,13,18,'X')
    box(black,s*985,1121,-700,4,14,3)
    for y in (814,1134):
        box(steel,s*927,y,611,34,86,142,14)
        pin(nickel,s*949,y,611,19,105,20,'Y')
        for z in (565,651):
            for h in (-22,22):
                pin(nickel,s*945,y+h,z,8,8,6,'X')
        for h in (-34,34):
            pin(steel,s*949,y+h,611,21,19,16,'Y')
    # Hinge caps and split pin visible from a low door-side inspection.
    for z in (-691,-560):
        pin(steel,s*937,1150,z,5,7,6,'X')
    pin(nickel,s*924,1021,-644,23,14,24,'X')
    box(black,s*932,1021,-644,4,23,5)
    # Mirror gasket, glass and diagonal stay are fitted at runtime.
    rod(steel,(s*887,1294,490),(s*1081,1322,490),20,16)
    pin(nickel,s*1081,1330,490,18,114,16,'Y')
    box(steel,s*1097,1421,483,154,228,68,31,n=4)
    box(rubber,s*1097,1421,456,153,220,20,9)
    box(nickel,s*1097,1421,452,120,190,15,7)
    save('LeftLeaf' if s<0 else 'RightLeaf')

# Hinged bonnet shell, tapered to the front, underside X-brace and pins.
def bonnet(z,t,w):
    # Keep the rising panel outside the glass reveal throughout its -58 degree sweep.
    return [(x*w,t+y,z) for side in (1,-1) for x,y in (
        [(side*u,h) for u,h in ((644,0),(688,4),(705,13),(709,34),(703,60),(683,76),
            (642,83),(537,89),(410,94),(221,100))][::side])]
skin(enamel,[bonnet(*a) for a in [
    (774,1209,1.011),(798,1210,1.014),(890,1214,1.011),(1246,1215,1.004),
    (1634,1212,.999),(1912,1202,.991),(2022,1196,.989),
    (2059,1189,.982),(2075,1188,.966)]])
for s in sides:
    box(steel,s*573,1193,1397,56,19,1111,6)
    rod(steel,(s*572,1198,848),(-s*566,1198,1898),13)
    box(steel,s*457,1240,752,76,31,84,9)
    box(steel,s*457,1303,835,72,25,101,10)
    box(nickel,s*457,1315,831,26,14,76,5)
    for x in (434,480):pin(nickel,s*x,1317,842,8,12,6,'Y')
    skin(enamel,[[(s*x,y+h,z) for x,h in ((380,-11),(380,0),(404,13),(437,14),
        (458,1),(458,-12))] for z,y in ((839,1297),(912,1306),(1338,1307),(1722,1301),(1941,1286),(1974,1280))])
    box(steel,s*591,1285,1976,59,46,55,14)
    box(nickel,s*591,1307,1976,21,33,40,10)
    box(nickel,s*630,1244,2071,46,79,13,6)
    pin(steel,s*630,1266,2080,11,12,6)
box(black,0,1249,2076,221,61,23,11)
box(nickel,0,1251,2088,166,36,28,11)
# Bonnet must never cross the viewing aperture even at maximum swing.
for degree in range(59):
    pivot=Vector((0,1240,715))
    rot=Matrix.Rotation(radians(-degree),3,'X')
    for v in bm.verts:
        p=rot@(v.co-pivot)+pivot
        if p.y>=1320:assert p.z>680,(degree,p)
save('Bonnet')
bm.free()
(out/'metrics.json').write_text(json.dumps(report,indent=2)+'\n')
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Coachwork.blend'),compress=True)
