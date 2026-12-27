"""Build original full-scale P07 props with Blender in a fresh background session."""
import bpy, bmesh, random, struct
from math import cos, sin, pi, atan
from mathutils import Matrix,Vector
from pathlib import Path
here=Path(__file__).resolve().parent
target=here.parents[1]/'Test/Assets/Resources/Art'
random.seed(41)
rnd=random.uniform
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
bm=bmesh.new()
mats=[]
def material(tag):
    if tag not in mats:mats.append(tag)
    return mats.index(tag)
def solid(op,tag,p,scale,angle=0,axis='Z',edge=0,**args):
    x,y,z=p
    rot=Matrix.Rotation(angle,4,axis)
    V=op(bm,**args)['verts']
    M=Matrix.Translation((x,-z,y)) @ rot @ Matrix.Diagonal(Vector((scale[0],scale[2],scale[1],1)))
    bmesh.ops.transform(bm,matrix=M,verts=V)
    E=set(e for v in V for e in v.link_edges)
    mat=material(tag)
    for e in E:
        for f in e.link_faces:f.material_index=mat
    if edge:bmesh.ops.bevel(bm,geom=list(E),offset=min(edge,min(scale)*.45),segments=2,affect='EDGES',material=mat)
    return V
def box(tag,x,y,z,w,h,d,edge=0,roll=0,pitch=0):
    solid(bmesh.ops.create_cube,tag,(x,y,z),(w,h,d),pitch if pitch else roll,'X' if pitch else 'Y',edge,size=1)
def cyl(tag,x,y,z,r,h,n=12,top=1,front=False):
    return solid(bmesh.ops.create_cone,tag,(x,y,z),(r,h,r),pi/2 if front else 0,'X',segments=n,radius1=1,radius2=top,depth=1,cap_ends=True,cap_tris=False)
def save(name,px):
    global bm,mats
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    bm.normal_update()
    mesh=bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    o=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(o)
    o.location.x=px
    with (target/(name+'.bytes')).open('wb') as file:
        file.write(struct.pack('<i',len(mats)))
        for i,t in enumerate(mats):
            m=bpy.data.materials.get(t) or bpy.data.materials.new(t)
            m.diffuse_color=tuple((j/255)**2.2 for j in bytes.fromhex(t[:6]))+(1,)
            mesh.materials.append(m)
            faces=[f for f in bm.faces if f.material_index==i]
            file.write(t.encode('ascii')+struct.pack('<i',len(faces)))
            for f in faces:
                for v in f.verts:
                    x,y,z=v.co
                    file.write(struct.pack('<fff',x,z,-y))
    print(name,len(bm.faces),mats)
    bm.free()
    bm=bmesh.new()
    mats=[]
# Model in mm. Face +Z in Unity, which maps to Blender -Y.
tin='B6B7AAs'
ink='171F24t'
steel='36414As'
gold='E6903Ep'
glass='315C67p'
ivory='F8E3B6p'
hide='653B2Aw'
box(ink,0,-7,0,142,74,43,6)
box(tin,0,-41,0,143,8,44,3)
box(tin,0,24,0,143,15,44,3)
box(steel,0,15,0,143,4,44,1)
box(ink,56,-8,6,33,59,58,7)
box(hide,59,-10,8,29,52,56,6)
for y in range(-28,14,5):box(ink,71,y,7,4,2,45,.86)
for s in [-1,1]:
    box(tin,s*72,16,-1,8,6,8,2)
    cyl(steel,s*73,16,-1,2,7,12)
# Film door, brass hinge, thumb pad and memo holder.
box(steel,-4,-10,-22,123,52,3,1.2)
box(ink,-4,-10,-24,118,48,2,.9)
box(tin,-62,-10,-25,4,43,4,1.5)
box(steel,46,-8,-25,23,44,5,2)
for i in range(5):box(ink,38+i*4,-8,-28,2.5,36,2,.75)
box(hide,-9,-9,-25,38,25,2,.75)
box(ivory,-9,-9,-26,34,21,1)
box(gold,-9,-5,-26.8,34,9,1)
for x in range(7):box(ink,-22+x*3,-13,-26.8,1.6,3,1)
for x in [-27,9]:box(tin,x,-9,-27,3,26,2)
# Eyepiece and prism
V=solid(bmesh.ops.create_cube,tin,(-7,35,1),(50,24,43),edge=0,size=1)
for v in V:
    if v.co.z>25:v.co.x=-7+(v.co.x+7)*(1-.017*(v.co.z-25))
box(steel,-7,47,0,21,3,19,1)
for x in (-16,2):box(tin,x,49,0,4,3,19,1)
cyl(gold,-7,49,1,2,1.3)
box(ink,-7,31,-23,38,23,9,4)
box(steel,-7,31,-28,30,19,3,1)
box(ink,-7,31,-30,26,16,3,1)
box(glass,-7,31,-32,22,12,2,.9)
for x in [-24,10]:cyl(tin,x,31,-27.7,1.2,1,10,front=True)
# Index marks and thumb wheels
for x,r in ((-52,12),(33,13)):
    cyl(ink,x,33,0,r,4,28)
    cyl(tin,x,37,0,r-1,5,28)
    cyl(steel,x,40,0,r-2,2,28)
    for j in range(24):
        a=pi*j/12
        cyl(ink,x+(r-1)*cos(a),37,(r-1)*sin(a),.67,4.4,6)
        if j%2==0:cyl(gold if j==0 else ivory,x+(r-4)*cos(a),41,(r-4)*sin(a),.68,1.3,6)
    cyl(tin,x,41,0,4,2,16)
box(tin,-52,43,0,17,2,4,.8)
cyl(ink,-59,44,0,2.2,3,12)
cyl(ink,58,32,8,8,3,24)
cyl(gold,58,35,8,6,4,24)
cyl(ivory,58,37,8,4,1,20)
solid(bmesh.ops.create_cube,tin,(48,34,-11),(36,3,6),.52,'Z',1,size=1)
solid(bmesh.ops.create_cube,ink,(62,34,-19),(17,5,9),.32,'Z',1.5,size=1)
cyl(steel,27,24,-22,5,4,16,front=True)
cyl(gold,27,24,-24,3,2,16,front=True)
# Focus barrel, ridges, glass nesting
for mat,r,z,d in [(tin,33,24,9),(ink,31,34,12),(gold,31,40,2),(steel,30,47,12),(ink,31,58,11),(tin,30,64,3),(ink,29,66,3),(steel,26,68,2),(glass,24,69,2),(ink,15,70,2)]:
    cyl(mat,-7,-4,z,r,d,32,front=True)
for j in range(40):
    a=pi*j/20
    cyl(ink,-7+30*cos(a),-4+30*sin(a),47,1.15,10,6,front=True)
for v in bm.verts:v.co*=.001
save('camera',0)
bpy.ops.wm.save_as_mainfile(filepath=str(here/'camera.blend'))
sc=bpy.context.scene
sc.render.engine='CYCLES'
sc.cycles.samples=5
sc.render.resolution_x=800
sc.render.resolution_y=560
sc.render.resolution_percentage=100
sc.world=bpy.data.worlds.new('Sky')
sc.world.color=(.49,.62,.76)
for m in bpy.data.materials:
    c=m.diffuse_color[:]
    m.use_nodes=True
    next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED').inputs['Base Color'].default_value=c
bpy.ops.object.light_add(type='SUN',rotation=(.67,.47,-.52))
bpy.context.object.data.energy=4
bpy.ops.object.camera_add(location=(.28,1,.52))
cam=sc.camera=bpy.context.object
cam.data.type='ORTHO'
cam.data.ortho_scale=.202
cam.rotation_euler=(-cam.location).to_track_quat('-Z','Y').to_euler()
sc.render.filepath=str(here/'camera.png')
bpy.ops.render.render(write_still=True)

