"""Offline modelling QC using appended temporary lighting and camera only."""
import bpy
from mathutils import Vector
from pathlib import Path
from math import pi
sc=bpy.context.scene
sc.render.engine='CYCLES'
sc.cycles.samples=3
sc.render.resolution_x=820
sc.render.resolution_y=480
sc.render.resolution_percentage=100
sc.world=bpy.data.worlds.new('Sky')
sc.world.color=(.5,.58,.65)
for m in bpy.data.materials:
    c=m.diffuse_color[:]
    m.use_nodes=True
    m.diffuse_color=c
    next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED').inputs['Base Color'].default_value=c
bpy.ops.object.light_add(type='SUN',rotation=(.51,.56,-.37))
bpy.context.object.data.energy=4
bpy.ops.object.camera_add(location=(8,9,6))
cam=sc.camera=bpy.context.object
cam.data.type='ORTHO'
def render(tag,centre,ray,size):
    cam.location=Vector(centre)+Vector(ray)
    cam.rotation_euler=(Vector(centre)-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.ortho_scale=size
    sc.render.filepath=str(Path(__file__).parent/(tag+'.png'))
    bpy.ops.render.render(write_still=True)
def wheel(x,y):
    for r,d,m in [(.41,.27,'212A30t'),(.235,.3,'F0E1BFp'),(.17,.32,'263238s')]:
        bpy.ops.mesh.primitive_cylinder_add(vertices=24,radius=r,depth=d,location=(x-1,y,.41),rotation=(0,pi/2,0))
        bpy.context.object.data.materials.append(bpy.data.materials[m])
for x in (-.82,.82):
    for z in (-1.34,1.34):wheel(x,z)
for name in ('rock','cabin','pine'):bpy.data.objects[name].hide_render=True
bpy.ops.mesh.primitive_plane_add(size=200)
for s,n in [(1,'Rear'),(-1,'Front')]:
    render(n,(-1,0,1.2),(6,s*9,3.25),5.6)
for name in ('rock','cabin','pine'):bpy.data.objects[name].hide_render=False
bpy.data.objects['pine'].location=(11,2,0)
bpy.data.objects['rock'].location=(12,-1,0)
render('Scenery',(6,0,4.8),(9,-23,7),21)
