"""Create a folding survey receiver using the CabCoach binary layout in millimetres."""
import bmesh, bpy, struct
from pathlib import Path
from math import radians
from mathutils import Matrix, Vector

bpy.ops.wm.read_factory_settings(use_empty=True)
out=(Path(__file__).resolve().parents[2]/'Test/Assets/Resources/Chart.bytes').open('wb')
steel='BFAF95s'
trim='101B21t'
rubber='262D30t'
cream='FFDFABp'
green='35565Bp'
amber='E97339p'

def begin():
    global mesh, slots
    mesh=bmesh.new()
    slots=[]

def add(s,x,y,z,w,h,d,r=0,angle=0,round=False):
    if s not in slots:slots.append(s)
    idx=slots.index(s)
    if round:
        verts=bmesh.ops.create_cone(mesh,segments=32,radius1=.5,radius2=.5,depth=1,cap_ends=True)['verts']
    else:
        verts=bmesh.ops.create_cube(mesh,size=1)['verts']
    mat=Matrix.Translation((x,y,z))@Matrix.Rotation(radians(angle),4,'Z')@Matrix.Diagonal(Vector((w,h,d,1)))
    bmesh.ops.transform(mesh,matrix=mat,verts=verts)
    edges=set(e for v in verts for e in v.link_edges)
    for e in edges:
        for f in e.link_faces:f.material_index=idx
    if r:bmesh.ops.bevel(mesh,geom=list(edges),segments=4,offset=r,material=idx,affect='EDGES')

def export(name,x=0,y=0,z=0):
    bmesh.ops.triangulate(mesh,faces=list(mesh.faces))
    mesh.normal_update()
    out.write(struct.pack('<16s3fi',name.encode(),x,y,z,len(slots)))
    print(name,len(mesh.faces),slots)
    for idx,colour in enumerate(slots):
        data=[]
        for f in mesh.faces:
            if f.material_index!=idx:continue
            for v in f.verts:
                a,b,c=v.co
                data.extend((a,b,c,*f.normal,(a+c*.45)/120,(b+c*.45)/120))
        out.write(struct.pack('<7si',colour.encode(),len(data)//8))
        out.write(struct.pack('<%df'%len(data),*data))
    mesh.free()
    begin()

begin()
# Rear case, impact band, aged metal lip and a deeply inset smoked glass window.
add(rubber,-17,0,10,258,150,39,15)
add(green,-17,0,8,259,151,21,10)
add(steel,-17,0,-2,256,148,17,8)
add(trim,-17,0,-4,253,145,16,7)
add(green,0,0,-9,205,132,8,3.9)
add(trim,0,0,-12,201,128,4,1.9)
# Captive screws, short sun visor and cast fins on the back.
for xx in (-130,95):
    for yy in (-68,68):
        add(steel,xx,yy,-12,5,5,2.8,.68,round=True)
        add(trim,xx,yy,-13.5,3.3,.9,.5,angle=xx+yy)
add(rubber,-17,74,-11,243,4,28,1.6)
for i in range(16):add(rubber,-107+i*12,0,31,4,93,8,1.6)
for i in range(3):add(rubber,-123,42-i*42,-11,34,35,7,3.3)
export('receiver')
for i,key in enumerate(('scale','north','places')):
    add(amber if i==0 else green,0,0,0,29,30,9,4)
    if i==0:
        add(cream,0,0,-4.9,16,3,1)
        add(cream,0,0,-4.9,3,16,1)
    if i==1:
        for side in (-1,1):add(cream,side*3.4,0,-4.9,3,17,1,angle=side*24)
    if i==2:
        for j in (-1,0,1):add(cream,0,j*5,-4.9,15,2,1)
    export(key,-123,42-i*42,-17)
out.close()
