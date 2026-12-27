"""Offline assembly check. Hardware and lamp placements provide context only."""
from pathlib import Path
from mathutils import Matrix, Vector
from math import pi
import struct, bpy

root=Path(__file__).resolve().parents[3]
out=root/'evidence/phase41/body'
bpy.ops.wm.open_mainfile(filepath=str(out/'Coachwork.blend'))
def mat(tag):
    material=bpy.data.materials.get(tag) or bpy.data.materials.new(tag)
    material.diffuse_color=tuple((j/255)**2.2 for j in bytes.fromhex(tag[:6]))+(1,)
    material.metallic=.7 if tag[-1]=='m' else .3 if tag[-1]=='s' else 0
    material.roughness=.2 if tag[-1] in 'mg' else .34 if tag[-1]=='p' else .68
    return material
def pos(v): return Vector((v[0],-v[2],v[1]))*.001
def hardware(src):
    f=src.open('rb')
    while key:=f.read(16):
        key=key.rstrip(b'\0').decode('ascii')
        x,y,z,n=struct.unpack('<3fi',f.read(16))
        origin=Vector((x,y,z))
        slots=[]
        vertices=[]
        indices=[]
        for i in range(n):
            tag,nv=struct.unpack('<7si',f.read(11))
            slots.append(tag.decode('ascii'))
            verts=struct.iter_unpack('<3f20x',f.read(nv*32))
            vertices.extend([Vector(v)+origin for v in verts])
            indices.extend([i]*(nv//3))
        origins=[]
        if key in ('Cab trim','Gate','Rear glass','Underside','Left trim','Right trim'):origins=[((0,0,0),0)]
        if key=='Rubber':origins=[((150,1185,-2180),pi)]+[((s*820,415,k*1340),s*pi/2) for s in (-1,1) for k in (-1,1)]
        if key=='Live axle':origins=[((0,415,s*1340),0) for s in (-1,1)]
        for p,a in origins:
            M=Matrix.Rotation(a,3,'Y')
            mesh=bpy.data.meshes.new(key)
            mesh.from_pydata([pos(Vector(p)+M@v) for v in vertices],[],[(j,j+1,j+2) for j in range(0,len(vertices),3)])
            for tag in slots:mesh.materials.append(mat(tag))
            mesh.polygons.foreach_set('material_index',indices)
            bpy.context.collection.objects.link(bpy.data.objects.new(key,mesh))
    f.close()
hardware(root/'Test/Assets/Resources/Coach/Hardware.bytes')
for s in (-1,1):
    for xyz,d,t,tag in [((743*s,920,-2078),96,12,'CE2317p'),((603*s,1032,2163),243,10,'FDF2D4p')]:
        bpy.ops.mesh.primitive_cylinder_add(vertices=40,radius=d*.0005,depth=t*.001,location=pos(xyz),rotation=(pi/2,0,0))
        bpy.context.object.data.materials.append(mat(tag))
# Blender's -Y front and Unity's +Z front use opposite handedness.
for obj in bpy.context.scene.objects:
    obj.scale.x=-1
scene=bpy.context.scene
scene.render.engine='BLENDER_WORKBENCH'
scene.display.render_aa='8'
scene.display.shading.light='STUDIO'
scene.display.shading.color_type='MATERIAL'
scene.display.shading.show_cavity=True
scene.display.shading.cavity_type='BOTH'
scene.display.shading.show_shadows=True
scene.display.shading.show_specular_highlight=True
scene.world=bpy.data.worlds.new('Studio')
scene.world.color=(.045,.055,.06)
scene.view_settings.view_transform='AgX'
scene.view_settings.look='AgX - Medium High Contrast'
scene.render.resolution_x=1376
scene.render.resolution_y=900
scene.render.resolution_percentage=100
bpy.ops.object.camera_add()
cam=bpy.context.object
scene.camera=cam
for label,xyz in [('front',(5540,2740,6180)),('rear',(-5030,2430,-6280)),('profile',(-8770,1540,0))]:
    cam.location=pos(xyz)
    cam.location.x*=-1
    cam.rotation_euler=(Vector((0,0,1.05))-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.lens=49
    scene.render.filepath=str(out/(label+'.png'))
    bpy.ops.render.render(write_still=True)

def articulate(names,pivot,axis,angle):
    p=pos(pivot)
    p.x*=-1
    matrix=Matrix.Translation(p)@Matrix.Rotation(angle*pi/180,4,axis)@Matrix.Translation(-p)
    for name in names:
        obj=bpy.data.objects.get(name)
        if obj:obj.matrix_world=matrix@obj.matrix_world
articulate(['LeftLeaf','Left trim'],(-920,1000,606),'Z',-60)
articulate(['Bonnet'],(0,1240,715),'X',-58)
cam.location=(5.8,-6.3,4.15)
cam.rotation_euler=(Vector((0,0,1.09))-cam.location).to_track_quat('-Z','Y').to_euler()
scene.render.filepath=str(out/'hinges.png')
bpy.ops.render.render(write_still=True)

cam.location=(1.97,.15,1.57)
cam.rotation_euler=(Vector((.414,.460,1.17))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.lens=43
scene.render.filepath=str(out/'seat.png')
bpy.ops.render.render(write_still=True)

