"""Rebuild exported coach meshes for a Blender geometry / print placement check."""
import bpy,struct
from pathlib import Path
from math import radians
from mathutils import Matrix,Euler
bpy.ops.wm.read_factory_settings(use_empty=True)
here=Path(__file__).resolve().parent
assets=here.parents[1]/"Test/Assets/Resources"
scene=bpy.context.scene
scene.render.engine="CYCLES"
scene.cycles.samples=4
scene.cycles.max_bounces=2
scene.cycles.use_denoising=True
scene.render.resolution_percentage=100
scene.render.resolution_x=1600
scene.render.resolution_y=900
scene.world=bpy.data.worlds.new("ambient")
scene.world.use_nodes=True
scene.world.node_tree.nodes["Background"].inputs[0].default_value=(.37,.49,.55,1)
scene.world.node_tree.nodes["Background"].inputs[1].default_value=1.1
def material(m):
    if m in bpy.data.materials:return bpy.data.materials[m]
    mat=bpy.data.materials.new(m)
    mat.use_nodes=True
    nt=mat.node_tree
    b=nt.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value=tuple((x/255)**2.2 for x in bytes.fromhex(m[:6]))+(1,)
    b.inputs['Metallic'].default_value=.68 if m[6] in 'ms' else 0
    b.inputs['Roughness'].default_value=.3 if m[6] in 'msp' else .64
    if m[6]=='a':
        tex=nt.nodes.new("ShaderNodeTexImage")
        tex.image=bpy.data.images.load(str(assets/'CabInk.bytes'))
        nt.links.new(tex.outputs['Color'],b.inputs['Base Color'])
        nt.links.new(tex.outputs['Color'],b.inputs['Emission Color'])
        b.inputs['Emission Strength'].default_value=.6
    return mat
def rot(a,b,c):
    return Euler(tuple(map(radians,(a,b,c)))).to_matrix().to_4x4()
R=Matrix(((1,0,0,0),(0,0,1,0),(0,1,0,0),(0,0,0,1)))
stream=(assets/'CabCoach.bytes').open('rb')
poses={}
triangles=surfaces=0
while h:=stream.read(32):
    name,x,y,z,m=struct.unpack('<16s3fi',h)
    name=name.decode().rstrip('\0')
    pose=Matrix.Translation((x*.001,y*.001,z*.001))
    if name=='helm':pose=pose@rot(18,0,0)
    if name.startswith("blade"):pose=pose@rot(0,0,-89)
    if name=='horn':pose=poses["helm"]@pose
    if name.startswith('on'):pose=poses[name[2:]]@pose
    poses[name]=pose
    for j in range(m):
        code,n=struct.unpack('<7si',stream.read(11))
        verts=list(struct.iter_unpack('<8f',stream.read(32*n)))
        triangles+=n//3
        surfaces+=1
        if name.startswith('on') or name.startswith('lamp'):continue
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata([(x*.001,y*.001,z*.001) for x,y,z,*_ in verts],[],[(i,i+1,i+2) for i in range(0,n,3)])
        mesh.normals_split_custom_set_from_vertices([v[3:6] for v in verts])
        layer=mesh.uv_layers.new()
        for pt,v in zip(layer.data,verts):pt.uv=v[-2:]
        mesh.materials.append(material(code.decode()))
        obj=bpy.data.objects.new(name,mesh)
        scene.collection.objects.link(obj)
        obj.matrix_world=R@pose
print('counts',len(poses),triangles,surfaces)
bpy.ops.object.light_add(type='AREA',location=(-.92,-.04,1.83))
bpy.context.object.data.energy=11
bpy.context.object.data.color=(1,.8,.61)
bpy.context.object.data.size=.84
bpy.context.object.rotation_euler[1]=radians(-60)
bpy.ops.object.camera_add(location=(-.42,-.52,1.635),rotation=(radians(79),0,0))
scene.camera=bpy.context.object
scene.camera.data.sensor_fit='VERTICAL'
scene.camera.data.angle=radians(65)
scene.camera.data.lens=24/(2*.63707)
scene.render.filepath=str(here/'cab_QA.png')
bpy.ops.render.render(write_still=True)
