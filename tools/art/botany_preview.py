"""Render local modelling studies after opening botany.blend in batch."""
import bpy,sys
from pathlib import Path
from mathutils import Vector
scene=bpy.context.scene
scene.render.engine='CYCLES'
scene.cycles.samples=3
scene.cycles.use_denoising=True
scene.render.resolution_x=784
scene.render.resolution_y=764
scene.render.resolution_percentage=100
scene.world=bpy.data.worlds.new('Open sea')
scene.world.color=(.58,.71,.85)
for mat in bpy.data.materials:
    c=mat.diffuse_color[:]
    mat.use_nodes=True
    n=next(n for n in mat.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
    n.inputs['Base Color'].default_value=c
    n.inputs['Roughness'].default_value=.34 if mat.name[-1] in 'esp' else .67
bpy.ops.object.light_add(type='SUN',rotation=(.49,-.51,-.18))
bpy.context.object.data.energy=4
bpy.ops.object.camera_add(location=(8,9,6))
cam=scene.camera=bpy.context.object
cam.data.type='ORTHO'
bpy.ops.mesh.primitive_plane_add(size=200)
def render(tag,target,scale):
    centre=Vector(target)
    cam.location=centre+Vector((12,-32,9))
    cam.rotation_euler=(centre-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.ortho_scale=scale
    folder=Path(__file__).resolve().parents[2]/'evidence/phase2'/sys.argv[-1]
    if not folder.name.startswith('botany') or not folder.exists():raise ValueError(folder)
    path=folder/(tag+'.png')
    if path.exists():raise FileExistsError(path)
    scene.render.filepath=str(path)
    bpy.ops.render.render(write_still=True)
render('Alpine',(-22,0,6),15)
render('Dry',(1,0,6.7),17)
render('Sea',(22,0,12),30)
render('Cacti',(40,0,3.1),7.4)
