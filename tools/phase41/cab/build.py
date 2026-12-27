"""Blender 5.3.1 -b --factory-startup --python-exit-code 1 -P tools/phase41/cab/build.py

Kestrel. Dimensions and float stream follow tools/art/cab.py. Original project
primitives, ink packing, control mounts and field-book dimensions retained.
X across, Y up, +Z forward in millimetres. Driver sees the negative-Z faces.
"""
from pathlib import Path
from math import sin, cos, radians, pi, atan2
from mathutils import Matrix, Vector
import bmesh, struct
target=Path(__file__).resolve().parents[3]/'Test/Assets/Resources/ArtisanCab'
out=(target/'Shell.bytes').open('wb')
# Unique finish tags. Worn faces use the UV atlas in surface.py.
metal='BCB4A1s'
polish='DECCA9m'
black='141819u'
rubber='282A29t'
buckskin='7A4229l'
cream='EDDCB8p'
orange='D47D3Ep'
teal='485D5Bp'
ink='FFFFFFa'

def uv(name,m,a,f):
    x,y,z=a.co
    if m in (orange,teal,metal,cream) and not (name=='helm' and m==cream):
        # Atlas bottom rows hold the instrument panel in millimetres.
        if name=='fascia':
            u,v=1024+1.17*x,24+1.15*(y-945)
        elif name=='helm':
            u,v=343+1.7*x,906+1.7*y
        elif name=='locker':
            u,v=1200+2*x,657+2*y
        elif name in ('lights','wipers','lock','manual'):
            u,v=1810+7*x,818+7*y
        else:
            u,v=730+2*x,844+2*y
        # Oblique side projection avoids collapsed UVs on the returns.
        if abs(f.normal.z)<.35:
            if abs(f.normal.y)>abs(f.normal.x):v=805+z*.18
            else:u=1440+z*.45
        return u/2048,v/1024
    if m==cream and name=='helm':return (810+x*.08)/2048,(683+y*.08)/1024
    if m==buckskin and name=='helm':
        # Project circumference and cross section into a continuous hide strip.
        # Use face centre to unwind angles only on the seam triangles.
        c=f.calc_center_median()
        def angle(p):return atan2(p.y,p.x)
        def cross(p):return atan2(p.z,(p.x*p.x+p.y*p.y)**.5-177)
        def unfold(fn):
            d=fn(a.co)
            return d+round((fn(c)-d)/(2*pi))*2*pi
        return unfold(angle)*177/125,unfold(cross)*17/125
    k=max(range(3),key=lambda j:abs(f.normal[j]))
    return a.co[(k+1)%3]/125,a.co[(k+2)%3]/125

def begin():
    global bm,mats,images
    bm=bmesh.new()
    mats=[]
    images=[]
def mat(t):
    if t not in mats:mats.append(t)
    return mats.index(t)
def solid(generator,m,p,dims,roll=0,pitch=0,edge=0,**kwargs):
    vs=generator(bm,**kwargs)['verts']
    R=Matrix.Translation(p)@Matrix.Rotation(radians(roll),4,'Z')@Matrix.Rotation(radians(pitch),4,'X')@Matrix.Diagonal(Vector((*dims,1)))
    bmesh.ops.transform(bm,matrix=R,verts=vs)
    edges=set(e for v in vs for e in v.link_edges)
    i=mat(m)
    for e in edges:
        for f in e.link_faces:f.material_index=i
    if edge:bmesh.ops.bevel(bm,geom=list(edges),segments=2,offset=min(edge,min(dims)*.449),material=i,affect='EDGES')
def B(m,x,y,z,w,h,d,r=0,a=0,p=0):
    solid(bmesh.ops.create_cube,m,(x,y,z),(w,h,d),a,p,r,size=1)
def C(m,x,y,z,r,d,n=48,p=0,bevel=0):
    solid(bmesh.ops.create_cone,m,(x,y,z),(r,r,d),0,p,bevel,segments=n,radius1=1,radius2=1,depth=1,cap_ends=True)

def decal(x,y,z,w,h,u,v,s,t,n=4):
    images.append((x,y,z,w,h,u,v,s,t,n))
def save(name,p=(0,0,0)):
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    bm.normal_update()
    if images:mat(ink)
    out.write(struct.pack('<16s3fi',name.encode(),*p,len(mats)))
    total=0
    for i,m in enumerate(mats):
        verts=[]
        for f in bm.faces:
            if f.material_index!=i:continue
            for a in f.verts:
                n=a.normal if f.smooth else f.normal
                x,y,z=a.co
                verts.extend((x,y,z,*n,*uv(name,m,a,f)))
        if m==ink:
            for x,y,z,w,h,u,v,s,t,n in images:
                def point(i):
                    a=pi/4-i*2*pi/n
                    k=.70710678 if n==4 else .5
                    dx,dy=(k*cos(a),k*sin(a)) if i>=0 else (0,0)
                    return x+dx*w,y+dy*h,z,0,0,-1,(u+s*(dx+.5))/1536,1-(v+t*(.5-dy))/1024
                for i in range(n):verts.extend((*point(-1),*point(i),*point((i+1)%n)))
        total+=len(verts)//24
        out.write(struct.pack('<7si',m.encode(),len(verts)//8))
        out.write(struct.pack('<%df'%len(verts),*verts))
    print(name,total,'triangles',len(mats),'surfaces')
    bm.free()
    begin()

def face(m,vs,smooth=True):
    f=bm.faces.new(vs)
    f.material_index=mat(m)
    f.smooth=smooth

def strip(m,a,b,smooth=True):
    for i in range(len(a)):
        face(m,(a[i-1],a[i],b[i],b[i-1]),smooth)

def turn(m,x,y,profile,n=48):
    # Closed counterclockwise profile in radius, depth.
    rows=[[bm.verts.new((x+r*cos(i*2*pi/n),y+r*sin(i*2*pi/n),z)) for i in range(n)]
          for r,z in profile]
    for a,b in zip(rows,rows[1:]+rows[:1]):strip(m,a,b)

def stamp(m,x,y,z,w,h,r,depth,lip,closed=False):
    # Rolled and pressed sheet with a low outer bead, intermediate slope,
    # rolled highlight and a recessed flat centre.
    profile=[(0,1),(.12,-.28),(.35,-.82),(.51,-1),(.71,-.96),(1,-.67)]
    rows=[]
    for k,d in profile:
        row=[]
        for j,(sx,sy) in enumerate(((1,1),(-1,1),(-1,-1),(1,-1))):
            for i in range(6):
                t=pi/2*(j+i/5)
                row.append(bm.verts.new((x+sx*(w*.5-r)+(r-k*lip)*cos(t),
                    y+sy*(h*.5-r)+(r-k*lip)*sin(t),z+depth*d)))
        if rows:strip(m,row,rows[-1])
        rows.append(row)
    if closed:face(m,tuple(reversed(rows[-1])),False)
    else:
        inside=[bm.verts.new((a.co.x,a.co.y,z+depth)) for a in rows[-1]]
        strip(m,inside,rows[-1])

def screw(x,y,z,a=42):
    # Recessed slot and dark washer.
    C(black,x,y,z+1,5,1.8,12)
    C(metal,x,y,z,4,2.5,12)
    B(black,x,y,z-1.35,5.8,1,.48,a=a)

def vent(x):
    C(black,x,1229,317,53,25)
    turn(metal,x,1229,[(48,307),(48,299),(50,296),(53,297),(54,302),(54,319),(49,319)])
    turn(rubber,x,1229,[(40,302),(43,296),(47,296),(49,301),(49,310),(40,310)])
    for i in range(-3,4):
        w=2*(41**2-(10*i)**2)**.5
        B(rubber,x,1229+10*i,297,w,4.2,15,1,p=22)
        B(metal,x,1231+10*i,290,w-2,1.3,1.3)
    B(black,x,1229,286,20,9,10,3)
    for i in (-1,0,1):B(metal,x+5*i,1229,280,1.8,6,2)
    for i in (-1,1):screw(x+i*60,1229,318,i*38)

def dial(x,y,r,j):
    # Dial glass is already mounted by Hardware.bytes at Z=247 mm.
    # Curl the lip over its edge, keeping the moving needles clear.
    C(black,x,y,289,r+8,32)
    C(black,x,y,265,r,7)
    turn(rubber,x,y,[(r+1,266),(r+2,260),(r+7,261),(r+8,270),(r+8,287),(r+2,286)])
    # Flare the viewing cone for the closest high seat and the fuel scale.
    nose=r+1.6 if j==2 else r-2.8
    turn(metal,x,y,[(nose,249),(nose+1,246),(nose+2,246),(nose+3,249),
                    (r+4,258),(r+5,263),(r+4,268),(r-2,268)],64)
    turn(polish,x,y,[(nose,249),(nose+.5,245),(nose+1.8,245),(nose+2,249)],64)
    turn(black,x,y,[(r-5,258),(nose,246),(nose+1,247),(r-2,260),(r-4,260)])
    decal(x,y,259,2*r-8,2*r-8,j*512+3,3,506,506,64)

begin()
# Folded dash return with stamped kick horizontal reveals.
B(rubber,0,1142,505,1655,269,335,35)
B(orange,0,1183,412,1648,257,186,21)
B(rubber,0,1302,479,1688,59,355,24)
B(buckskin,0,1296,306,1614,6,9,2)
B(metal,0,1092,317,1608,5,6,2)
B(black,0,1083,319,1616,8,8,2)
for x in (-711,724):
    stamp(orange,x,1180,319,147,166,24,5,13)
    for j in range(5):
        B(black,x,1117+10*j,318,79+5*j,6,5,2)
        B(orange,x,1120+10*j,314,83+5*j,5,11,2,p=16)
    vent(x)
for x in (-568,-281):stamp(orange,x,1143,319,123,70,16,5,11)
for x in (-778,-605,-225,206,642,779):screw(x,1103,318,x%180)
# Sculpted cowl. Set in from crash pad and clear of the glass.
B(black,-420,1317,381,427,244,181,35)
B(teal,-420,1313,329,414,232,87,25)
stamp(teal,-420,1313,286,411,222,26,7,13)
B(rubber,-420,1429,322,435,39,132,16)
B(buckskin,-420,1419,260,412,5,6,2)
B(black,-420,1410,275,380,8,31,3)
dial(-519,1325,67,0)
dial(-323,1325,59,1)
dial(-420,1371,32,2)
for i,x in enumerate((-603,-237)):
    for j in range(2):screw(x,1223+164*j,281,i*67+32*j)
for i in range(4):
    x=-462+i*28
    C(black,x,1314,281,10,12)
    turn(metal,x,1314,[(8,277),(8,273),(10,272),(11,274),(11,280)],24)
# Steering column gaiter. Tilt preserved.
B(black,-420,1184,247,115,95,128,24,p=18)
C(rubber,-420,1285,194,37,209,p=18,bevel=4)
for j in range(6):C(black,-420,1298-j*3,157+j*10,42-j*.4,7,32,p=18,bevel=2)
C(metal,-420,1313,149,43,9,p=18)
# Passenger glovebox and rail
B(black,452,1182,319,363,155,21,8)
for x in [278,626]:
    B(black,x,1182,289,16,155,45,4)
for y in [1111,1250]:
    B(black,452,y,290,348,12,43,3)
# Folded topographic charts and bound field book
for j in range(4):
    B(cream,416+j*7,1120+j*5,292,205,5,36,1)
    B(teal,401,1120+j*5,273,13,5,3)
B(buckskin,425,1157,289,243,33,33,5)
B(cream,429,1157,274,228,22,8,2)
for x in [363,487]:B(rubber,x,1157,270,14,35,9,3)
C(metal,587,1141,289,22,40,32)
C(black,587,1141,267,15,6,32)

# Toggle panel, lamps and rocker boots. Labels retain the original ink and pivots.
B(black,24,1245,313,344,131,39,15)
B(teal,24,1245,299,332,123,24,10)
stamp(teal,24,1245,287,330,119,15,6,10)
for i in range(4):
    x=-93+i*78
    B(black,x,1246,289,62,95,18,9)
    stamp(metal,x,1246,281,59,93,9,6,5)
    B(black,x,1246,279,51,84,16,5)
    B(black,x,1230,269,49,54,13,5)
    B(metal,x,1260,270,40,1,2)
    decal(x,1273,270,47,19,i*256+3,519,249,109)
for x in [-130,178]:
    for y in [1200,1291]:screw(x,y,282,x+y)
# Bakelite receiver with pressed bezel, recessed tuning display and preset tabs.
B(black,21,1138,306,340,99,57,14)
B(metal,21,1138,279,323,86,19,7)
B(rubber,21,1138,270,316,78,17,7)
B(black,79,1145,259,179,54,11,4)
stamp(metal,79,1146,257,185,58,7,5,5)
decal(79,1146,252,173,45,3,644,1015,204)
for i in range(7):
    B(black,3+i*24,1112,259,23,11,11,2)
    B(cream,3+i*24,1112,253,19,8,8,2)
    B(metal,3+i*24,1110,249,14,2,2)
C(metal,-60,1139,267,39,29)
for i in range(13):
    a=radians(30+24*i)
    B(cream,-60+36*cos(a),1139+36*sin(a),252,5,1.7,2,a=30+24*i)
# Starter bezel
C(black,-148,1135,278,39,87)
turn(metal,-148,1135,[(29,238),(31,231),(35,229),(38,230),(39,235),(39,242)])
C(cream,-148,1135,234,27,11)
turn(polish,-148,1135,[(15,230),(18,226),(21,226),(22,231)])
C(metal,-148,1135,225,13,9)
for i in range(-2,3):
    a=i*.48
    B(black,-148+24*sin(a),1135+24*cos(a),228,2,5,2,a=-i*27.5)

# Shifter gaiter and tunnel
B(rubber,-5,926,-44,255,111,523,28)
B(black,-5,973,-38,227,20,341,8)
for j in range(5):
    C(rubber,-16,990+j*12,-62,71-j*9,16,40,p=90,bevel=4)
B(metal,-119,979,-64,38,19,166,7)
# Screen reveals
B(black,0,1334,666,1614,15,45,5)
for x in (-807,807):
    B(black,x,1596,668,13,566,37,6)
B(black,0,1864,667,1614,15,45,5)
for x in (-702,82):C(rubber,x,1340,703,16,54)
save("fascia")


# Rolled passenger door, pinned and lined, carried by the original bottom hinge.
B(orange,0,73,0,353,146,18,8)
stamp(orange,0,73,-9,342,137,19,5,11)
for x in (-144,144):
    B(black,x,102,-11,34,37,7,3)
    B(metal,x,102,-41,23,29,82,8)
    screw(x,102,-83)
B(rubber,0,103,-78,281,25,25,11)
for x in (-122,122):B(metal,x,103,-78,7,26,26,3)
for i in range(-9,10):B(black,i*11,103,-78,3,25.8,25.8,1)
B(black,0,36,-10,222,38,9,4)
stamp(metal,0,36,-13,222,38,6,3.5,4)
decal(0,36,-16,211,32,3,872,1011,146)
for x in (-157,157):
    screw(x,21,-14)
    screw(x,124,-14)
save('locker',(452,1109,255))

# Vegetable-tanned rim. Track the animated gloves' 177 mm centreline and
# 17 mm cross-section exactly. Grooves on the reverse ease finger clearance.
rows=[]
for j in range(20):
    h=j*pi/10
    ring=[]
    for i in range(192):
        t=i*pi/96
        b=17-1.4*max(0,sin(h))**3*(.5+.5*cos(48*t))
        r=177+b*cos(h)
        ring.append(bm.verts.new((r*cos(t),r*sin(t),b*sin(h))))
    rows.append(ring)
for i in range(len(rows)):strip(buckskin,rows[i-1],rows[i])
# Inset edges of inner welt, diagonal stitching and twelve o'clock index.
turn(black,0,0,[(162.5,-9.9),(163.7,-11.3),(166.5,-13.9),(167.4,-14.5),(167,-12),(164,-9)],128)
for i in range(136):
    a=i*pi/68
    B(cream,165.4*cos(a),165.4*sin(a),-12.85,1.35,5,1.2,a=i*180/68+29,p=7)
# Narrow dyed leather register, conforming to the rim radius.
for centre,width,finish in ((pi/2,.085,black),(pi/2,.037,cream)):
    rows=[]
    for i in range(5):
        t=centre+(i-2)*width/4
        b=17.4 if finish==black else 17.75
        row=[]
        for j in range(24):
            h=j*pi/12
            r=177+b*cos(h)
            row.append(bm.verts.new((r*cos(t),r*sin(t),b*sin(h))))
        if rows:strip(finish,row,rows[-1])
        rows.append(row)

def spoke(angle):
    # Three linked webs. Every hole has a drawn edge, return wall and a
    # matching back bevel. The outer rails have no internal partition walls.
    a=radians(angle)
    def pt(x,y,z):
        dish=-13+10*(y-38)/126
        return bm.verts.new((x*cos(a)-y*sin(a),x*sin(a)+y*cos(a),dish+z))
    def half(y):
        return 15+.0024*(y-107)**2
    for index,(lo,hi,c,r) in enumerate(((38,86,70,9.3),(86,116,101,8.45),(116,165,131,7.1))):
        profile=[(0,-3),(1,-3),(2,-2.55),(3,-1.45),(4,1.45),(5,2.55),(6,3),(7,3)]
        rings=[]
        for k,z in profile:
            ring=[]
            for i in range(24):
                t=(i+3)*pi/12
                u,v=cos(t),sin(t)
                if k in (0,7):
                    q=max(abs(u),abs(v))
                    y=(hi+lo)/2+v/q*(hi-lo)/2
                    x=u/q*half(y)
                else:
                    d=r+(1.8,.7,0,0,.7,1.8)[k-1]
                    x,y=d*u,c+d*v
                ring.append(pt(x,y,z))
            rings.append(ring)
        for i in range(1,8):
            strip(metal if i in (1,7) else polish if i in (2,6) else black,rings[i],rings[i-1],i not in (1,7))
        for i in range(24):
            if i in range(0,6) and index<2:continue
            if i in range(12,18) and index>0:continue
            j=(i+1)%24
            face(metal,(rings[0][i],rings[0][j],rings[-1][j],rings[-1][i]),False)
    # Roll the steel edge under a short stitched leather return.
    B(rubber,-sin(a)*160,cos(a)*160,-1,43,21,21,8,a=angle)
    B(black,-sin(a)*151,cos(a)*151,-6,39,3,10,1,a=angle)
    for side in (-1,1):
        x=side*13*cos(a)-158*sin(a)
        y=side*13*sin(a)+158*cos(a)
        screw(x,y,-11,angle+side*24)
for angle in (100,-100,180):spoke(angle)
C(black,0,0,15,50,58,64,bevel=6)
C(metal,0,0,-14,50,14,64,bevel=4)
turn(polish,0,0,[(46,-21),(47,-23),(49,-22),(50,-18),(47,-18)],64)
turn(black,0,0,[(35,-24),(37,-24),(38,-22),(37,-18),(35,-18)])
for i in range(6):
    a=i*pi/3
    screw(41.8*cos(a),41.8*sin(a),-22,22*i+7)
save('helm',(-420,1345,75))
# Separate horn cap. Depressed stroke is 7 mm.
C(rubber,0,0,11,36,23,64,bevel=5)
turn(polish,0,0,[(28,1),(29,-1.8),(31,-2),(32,0),(32,3),(28,3)],64)
C(black,0,0,-1,28,5)
decal(0,0,-4,45,28,1025,859,251,160)
save('horn',(0,0,-41))

for i,key in enumerate(('lights','wipers','lock','manual')):
    # Concave finger pad in a black rocker. Existing jewel at (0,12,-23).
    B(black,0,0,0,43,47,31,6)
    B(cream,0,0,-15,36,40,12,5)
    B(black,0,12,-21,25,6,2,1)
    for j in range(4):
        B(cream,0,-14+j*4,-21.4,23,1.5,1.7,.6)
        B(black,0,-15+j*4,-21,22,.6,.6)
    save(key,(-93+i*78,1231,264))
# Fluted tuning knob and brushed annulus, click stop at original radius.
C(black,0,0,7,32,37,64,bevel=5)
turn(metal,0,0,[(22,-17),(25,-18),(27,-17),(29,-14),(30,-6),(22,-6)],64)
C(black,0,0,-16,24,8,64,bevel=3)
for i in range(40):
    a=i*pi/20
    B(metal,31.9*cos(a),31.9*sin(a),5,1.7,2.6,23,a=i*9)
for i in (8,12,16,20):
    turn(black,0,0,[(i-.5,-19),(i,-20.75),(i+.5,-19)],20)
B(cream,0,16,-20.75,3,12,2)
save('radio',(-60,1139,224))
# Key and sprung ring. Keep swept bounds within column and tuner.
C(metal,0,0,12,5,21,16)
B(black,0,0,-5,18,51,27,6)
B(orange,0,0,-17,8,33,5,2)
for i in (-1,1):
    for j in range(3):B(rubber,i*6,-10+j*10,-17,2,5,3,.8)
turn(polish,0,-29,[(7,-6),(8,-7),(10,-6),(10,-4),(8,-4)],24)
save('ignition',(-148,1135,201))

def mount(p,rot):
    bmesh.ops.transform(bm,matrix=Matrix.Translation(p)@rot,verts=list(bm.verts))

# Shift knob. Open the leather shell at the inlaid five-speed gate so its
# backing cannot break through the lettering. Radius stays inside the grip.
rows=[]
for r,z in ((24,-26),(27,-24.5),(31,-19.5),(35,-11),(37,0),
            (35,11),(30,20),(22,28),(14,32),(9,33)):
    row=[bm.verts.new((r*cos(t*pi/20),r*sin(t*pi/20),z)) for t in range(40)]
    if rows:strip(buckskin,rows[-1],row)
    rows.append(row)
face(buckskin,rows[-1],False)
turn(polish,0,0,[(20,-28),(21,-28.5),(23,-28.5),(25,-26),(26,-23),(20,-23)],40)
C(black,0,0,-26,21,4,40)
B(cream,0,0,-28.3,21,1.3,.8)
for x in (-10,0,10):B(cream,x,0,-28.3,1.35,13,.8)
# Individual enamel strokes for 1 through 5, with no sixth forward ratio.
for i,segments in enumerate(('bc','abdeg','abcdg','bcfg','acdfg')):
    x=i//2*10-10
    y=11 if i%2==0 else -11
    for s in segments:
        dx,dy,h={'a':(0,3,1),'b':(1.7,1.5,0),'c':(1.7,-1.5,0),
                 'd':(0,-3,1),'e':(-1.7,-1.5,0),'f':(-1.7,1.5,0),'g':(0,0,1)}[s]
        B(cream,x+dx,y+dy,-28.3,4 if h else .9,.9 if h else 3,.8)
mount((0,120,0),Matrix.Rotation(radians(65),4,'X'))
C(polish,0,48,0,10,106,24,p=90)
C(black,0,82,0,14,19,24,p=90)
C(polish,0,75,0,15,4,24,p=90)
save('gear',(-16,1007,-62))

# Cylindrical brake handle with a recessed button and grip ribs.
C(black,0,0,-84,15.3,171,24)
C(metal,0,0,-171,10,25,24)
turn(metal,0,0,[(10,-170),(12,-173),(15,-172),(16,-169),(16,-161),(11,-161)],24)
for i in range(8):
    z=-57-i*13
    turn(buckskin,0,0,[(14,z-5),(16,z-5),(16.5,z-4),(16.5,z+4),(15,z+5)],18)
save('brake',(-119,1006,-8))
# Profiled beam stalk built around the original axis and telltale.
C(metal,0,0,-99,5,198,18)
C(black,0,0,-218,13.5,58,28)
turn(metal,0,0,[(5,-193),(13,-194),(14,-192),(14,-189),(12,-187),(5,-186)],24)
for i in range(5):
    z=-243+i*5
    turn(black,0,0,[(13,z-2),(15,z-1.3),(15,z+1.2),(13,z+2)],24)
mount((0,0,0),Matrix.Rotation(radians(90),4,'Y'))
B(cream,-206,0,-13,10,4,1)
save('beam',(-449,1279,182))
out.close()
