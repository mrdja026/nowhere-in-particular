"""Kestrel fascia, exported from Blender bmesh in millimetres, Y-up, +Z forward."""
from pathlib import Path
from math import sin,cos,radians,pi
from mathutils import Matrix,Vector
import bpy,bmesh,struct
bpy.ops.wm.read_factory_settings(use_empty=True)
out=(Path(__file__).resolve().parents[2]/"Test/Assets/Resources/CabCoach.bytes").open("wb")
metal='BAC1B8s'
polish='E6D9B9m'
black='141B1Et'
rubber='242D31t'
buckskin='935332l'
cream='F1D5A7p'
orange='DE7936p'
teal='365554p'
red='FE5220n'
ink='FFFFFFa'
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
    if edge:bmesh.ops.bevel(bm,geom=list(edges),segments=3,offset=min(edge,min(dims)*.449),material=i,affect='EDGES')
def B(m,x,y,z,w,h,d,r=0,a=0,p=0):
    solid(bmesh.ops.create_cube,m,(x,y,z),(w,h,d),a,p,r,size=1)
def C(m,x,y,z,r,d,n=48,p=0,bevel=0):
    solid(bmesh.ops.create_cone,m,(x,y,z),(r,r,d),0,p,bevel,segments=n,radius1=1,radius2=1,depth=1,cap_ends=True)
def T(m,x,y,z,r,b,n=64,k=10):
    vs=[]
    for i in range(n):
        a=2*pi*i/n
        row=[]
        for j in range(k):
            h=2*pi*j/k
            row.append(bm.verts.new((x+(r+b*cos(h))*cos(a),y+(r+b*cos(h))*sin(a),z+b*sin(h))))
        vs.append(row)
    for i in range(n):
        for j in range(k):
            f=bm.faces.new((vs[i-1][j-1],vs[i][j-1],vs[i][j],vs[i-1][j]))
            f.material_index=mat(m)
            f.smooth=True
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
                verts.extend((x,y,z,*n,(x+z*.45)/125,(y+z*.52)/125))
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
def screw(x,y,z,a=42):
    C(metal,x,y,z,4,3,12)
    B(black,x,y,z-1.8,5.8,1,1,a=a)
def vent(x):
    C(black,x,1229,310,53,25)
    T(metal,x,1229,300,51,3.7)
    T(rubber,x,1229,299,45,3.3)
    for i in range(-3,4):
        B(rubber,x,1229+11*i,297,2*(43**2-(11*i)**2)**.5,5,11,1,p=24)
    B(metal,x,1229,289,19,7,9,2)
def dial(x,y,r,j):
    C(black,x,y,287,r+6,30)
    C(metal,x,y,270,r+3,11)
    C(black,x,y,264,r,6)
    T(polish,x,y,265,r+1,3.2)
    T(rubber,x,y,261,r-3,2)
    decal(x,y,259,2*r-8,2*r-8,j*512+3,3,506,506,64)
begin()
# Cabinet and stitched crash pad
B(rubber,0,1142,505,1655,269,335,35)
B(orange,0,1183,412,1648,257,186,21)
B(rubber,0,1302,479,1688,59,355,24)
B(buckskin,0,1296,306,1614,6,9,2)
B(polish,0,1092,318,1608,6,6,2)
B(black,0,1077,319,1616,9,8,2)
B(black,-420,1317,381,427,244,181,35)
B(teal,-420,1313,329,414,232,87,25)
B(rubber,-420,1429,322,435,39,132,16)
B(buckskin,-420,1419,260,412,5,6,2)
dial(-519,1325,67,0)
dial(-323,1325,59,1)
dial(-420,1371,32,2)
for i,x in enumerate((-603,-237)):
    for j in range(2):
        screw(x,1223+164*j,281,i*67+32*j)
for i in range(4):
    C(black,-462+i*28,1314,281,10,12)
    T(metal,-462+i*28,1314,275,10,1.5,24,6)
# Steering column
B(black,-420,1184,247,115,95,128,24,p=18)
C(rubber,-420,1285,194,37,209,p=18,bevel=4)
C(metal,-420,1313,149,43,9,p=18)
for x in [-711,724]:vent(x)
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
# Rockers
B(black,24,1245,313,344,131,39,15)
B(teal,24,1245,299,332,123,24,10)
for i in range(4):
    x=-93+i*78
    B(metal,x,1246,289,58,91,18,7)
    B(black,x,1246,279,52,82,16,5)
    decal(x,1273,270,47,19,i*256+3,519,249,109)
for x in [-130,178]:
    for y in [1200,1291]:screw(x,y,284)
# Receiver
B(black,21,1138,306,340,99,57,14)
B(metal,21,1138,279,323,86,19,7)
B(rubber,21,1138,270,316,78,17,7)
B(black,79,1145,259,179,54,11,4)
decal(79,1146,252,173,45,3,644,1015,204)
for i in range(7):
    B(metal,3+i*24,1112,261,18,7,8,2)
C(metal,-60,1139,267,39,29)
# Starter bezel
C(black,-148,1135,278,39,87)
T(metal,-148,1135,233,35,4)
C(cream,-148,1135,234,27,11)
T(polish,-148,1135,229,19,3)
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

# Hinged lid, pivot below the passenger rail
B(orange,0,73,0,353,146,18,8)
for x in [-144,144]:
    B(metal,x,102,-41,23,29,82,8)
    screw(x,102,-83)
B(rubber,0,103,-78,281,25,25,11)
B(black,0,36,-10,222,38,9,4)
decal(0,36,-16,211,32,3,872,1011,146)
for x in [-161,161]:
    screw(x,16,-10)
    screw(x,125,-10)
save("locker",(452,1109,255))
# Column stalk for the main beam
B(metal,-102,0,0,204,10,12,4)
B(black,-221,0,0,59,27,28,9)
for j in range(4):
    B(rubber,-242+j*6,0,0,3,28,29,1)
B(cream,-204,0,-14,10,4,1)
save("beam",(-449,1279,182))

# Three-spoke dished wheel with wrapped leather, stitched inner return
T(buckskin,0,0,0,177,17,144,20)
T(rubber,0,0,0,163,4,144,8)
T(black,0,0,-10.6,164,1.0,144,6)
for i in range(160):
    a=2*pi*i/160
    B(cream,165*cos(a),165*sin(a),-12.7,1.6,3.9,1.4,a=360*i/160+12)
for a in (100,-100,180):
    u=radians(a)
    B(rubber,-sin(u)*99,cos(u)*99,2,37,147,16,6,a=a)
    B(metal,-sin(u)*96,cos(u)*96,-5,31,130,6,2,a=a)
    for r in (71,98,125):
        C(black,-sin(u)*r,cos(u)*r,-8.3,10-(r-68)/20,2,24)
    B(buckskin,-sin(u)*160,cos(u)*160,-2,41,25,27,9,a=a)
B(black,0,175,0,19,36,35,7)
B(cream,0,176.8,-1,9,36,36,4)
C(black,0,0,15,51,58,64,bevel=6)
C(metal,0,0,-14,50,14,64,bevel=4)
T(polish,0,0,-21,46,2)
for i in range(6):
    u=i*pi/3
    screw(41*cos(u),41*sin(u),-22,22*i+7)
save("helm",(-420,1345,75))
C(rubber,0,0,11,36,23,64,bevel=5)
T(polish,0,0,1,31,1.6)
C(black,0,0,-1,28,5)
decal(0,0,-4,45,28,1025,859,251,160)
save("horn",(0,0,-41))
for x,y,r,key in [(-519,1325,54,'kmh'),(-323,1325,47,'rpm'),(-420,1371,25,'fuel')]:
    B(red,0,.36*r,0,3 if r<30 else 4,1.26*r,2)
    C(metal,0,0,0,r*.16,6,24)
    C(black,0,0,-4,r*.12,3,24)
    save(key,(x,y,255))
for i,key in enumerate(['lights','wipers','lock','manual']):
    B(rubber,0,0,0,43,47,31,6)
    B(cream,0,0,-15,36,40,12,5)
    B(black,0,12,-21,25,6,2,1)
    for j in range(3):
        B(buckskin,0,-11+j*4,-21,21,1,1.5)
    save(key,(-93+i*78,1231,264))
    B(red,0,12,-23,20,4,2)
    save('on'+key)
for i,key in enumerate(['lights','wipers','lock','manual']):
    C(red,0,0,-1,7.8,4,24)
    save('lamp'+key,(-462+i*28,1314,272))
C(metal,0,0,12,5,21,16)
B(black,0,0,-5,18,51,27,6)
B(orange,0,0,-17,8,33,5,2)
T(polish,0,-29,-5,9,1.6,24,6)
save('ignition',(-148,1135,201))
C(black,0,0,7,33,37,64,bevel=5)
C(metal,0,0,-13,28,7,64,bevel=3)
C(rubber,0,0,-16,24,8,64,bevel=3)
for i in range(36):
    a=i*pi/18
    B(metal,33*cos(a),33*sin(a),7,1.2,2,21,a=i*10)
B(orange,0,17,-20.5,4,12,2)
save('radio',(-60,1139,224))
C(metal,0,55,0,11,130,32,p=90)
solid(bmesh.ops.create_uvsphere,buckskin,(0,120,0),(37,35,37),u_segments=32,v_segments=18,radius=1)
C(polish,0,143,-13,24,10,32,p=65)
C(black,0,146,-14,21,11,32,p=65)
save('gear',(-16,1007,-62))
B(rubber,0,0,-84,32,31,171,9)
C(metal,0,0,-171,10,25,24)
for i in range(7):
    B(buckskin,0,0,-66-i*15,32.5,32.5,9,4)
save('brake',(-119,1006,-8))
for i in (0,1):
    C(rubber,0,0,0,13,22,24)
    B(black,0,128,0,10,253,9,3)
    B(metal,0,110,-4,4,166,2)
    B(rubber,0,262,0,21,50,20,4)
    B(black,0,266,-13,11,391,12,3)
    B(rubber,0,266,-23,6,393,11,2)
    for j in [-1,1]:
        B(black,0,266+j*92,-7,7,93,9)
    save('blade'+str(i),(-702+784*i,1340,711+12*i))
out.close()
