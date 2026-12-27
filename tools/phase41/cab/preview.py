"""Offline geometry inspection in Blender. This is not a Unity player capture."""
import bpy, numpy as np, sys
from pathlib import Path
from mathutils import Vector, Matrix
from math import radians
sys.path.insert(0,str(Path(__file__).parent))
from check import load,root,res
out=root/'evidence/phase41/cab'
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.render.engine='CYCLES'
scene.cycles.samples=6
scene.cycles.use_denoising=True
scene.cycles.max_bounces=3
scene.render.resolution_x=1360
scene.render.resolution_y=740
scene.render.resolution_percentage=100
scene.world=bpy.data.worlds.new('Diffuse daylight')
scene.world.color=(.23,.27,.32)
scene.view_settings.view_transform='AgX'
scene.view_settings.look='AgX - Medium High Contrast'

def pos(v):return Vector((v[0],v[2],v[1]))*.001
def aim(ob,target):ob.rotation_euler=(pos(target)-ob.location).to_track_quat('-Z','Y').to_euler()
def light(p,t,energy,size):
    data=bpy.data.lights.new('Softbox','AREA')
    data.energy=energy
    data.shape='DISK'
    data.size=size
    ob=bpy.data.objects.new('Softbox',data)
    scene.collection.objects.link(ob)
    ob.location=pos(p)
    aim(ob,t)
light((-910,1860,-440),(-150,1270,100),35,.82)
light((600,1540,80),(-420,1325,40),14,.54)
light((-400,1810,407),(-400,1350,75),14,.55)
camera=bpy.data.objects.new('Eye',bpy.data.cameras.new('Eye'))
scene.collection.objects.link(camera)
scene.camera=camera
camera.location=pos((-420,1635,-520))
camera.data.lens=24
aim(camera,(-249,1280,221))
def finish(tag):
    if tag in bpy.data.materials:return bpy.data.materials[tag]
    mat=bpy.data.materials.new(tag)
    mat.use_nodes=True
    tree=mat.node_tree
    bsdf=tree.nodes.get('Principled BSDF')
    shade=tuple((int(tag[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,)
    bsdf.inputs['Base Color'].default_value=shade
    bsdf.inputs['Metallic'].default_value={'m':.76,'s':.56}.get(tag[6],0)
    bsdf.inputs['Roughness'].default_value={'m':.21,'s':.46,'p':.52,'t':.75,'l':.61}.get(tag[6],.62)
    def tex(path):
        tex=tree.nodes.new('ShaderNodeTexImage')
        tex.image=bpy.data.images.load(str(res/path),check_existing=True)
        return tex
    if tag[6]=='a':
        tex0=tex('CabInk.bytes')
        tree.links.new(tex0.outputs['Color'],bsdf.inputs['Base Color'])
        tree.links.new(tex0.outputs['Color'],bsdf.inputs['Emission Color'])
        bsdf.inputs['Emission Strength'].default_value=.35
    elif tag in ('BCB4A1s','EDDCB8p','D47D3Ep','485D5Bp') or tag[6] in ('l','t'):
        hide=tag[6] in ('l','t')
        base='Coach/Hide' if hide else 'ArtisanCab/Patina'
        color=tex(base+'.png')
        normal=tex(base+'Bump.png')
        normal.image.colorspace_settings.name='Non-Color'
        if hide:
            u=tree.nodes.new('ShaderNodeTexCoord')
            uv=tree.nodes.new('ShaderNodeVectorMath')
            uv.operation='SCALE'
            uv.inputs['Scale'].default_value=.3125
            tree.links.new(u.outputs['UV'],uv.inputs[0])
            for node in (color,normal):tree.links.new(uv.outputs[0],node.inputs[0])
        dye=tree.nodes.new('ShaderNodeMixRGB')
        dye.blend_type='MULTIPLY'
        dye.inputs[0].default_value=1
        dye.inputs[1].default_value=shade
        tree.links.new(color.outputs['Color'],dye.inputs[2])
        tree.links.new(dye.outputs[0],bsdf.inputs['Base Color'])
        relief=tree.nodes.new('ShaderNodeNormalMap')
        relief.inputs['Strength'].default_value=.7
        tree.links.new(normal.outputs['Color'],relief.inputs['Color'])
        tree.links.new(relief.outputs['Normal'],bsdf.inputs['Normal'])
    return mat

models=load(res/'CabCoach.bytes')
models.update(load(res/'ArtisanCab/Shell.bytes'))
for name,(p,slots) in models.items():
    if name.startswith(('on','lamp','blade')):continue
    ob=bpy.data.objects.new(name,bpy.data.meshes.new(name))
    me=ob.data
    scene.collection.objects.link(ob)
    if name=='horn':ob.parent=bpy.data.objects['helm']
    ob.location=pos(p)
    if name=='helm':ob.rotation_euler.x=radians(-18)
    if name in ('lights','wipers','lock','manual'):ob.rotation_euler.x=radians(-18)
    if name in ('kmh','rpm','fuel'):ob.rotation_euler.y=radians(-100)
    v=np.concatenate(list(slots.values()))
    v=v.reshape((-1,3,8))[:,::-1,:].reshape((-1,8)).copy()
    me.from_pydata((v[:,[0,2,1]]*.001).tolist(),[],np.arange(len(v)).reshape((-1,3)).tolist())
    me.update()
    for tag in slots:me.materials.append(finish(tag))
    idx=np.concatenate([np.full(len(data)//3,i,dtype='i') for i,data in enumerate(slots.values())])
    me.polygons.foreach_set('material_index',idx)
    me.polygons.foreach_set('use_smooth',np.ones(len(idx),dtype='?'))
    me.normals_split_custom_set_from_vertices(v[:,[3,5,4]].tolist())
    layer=me.uv_layers.new()
    layer.data.foreach_set('uv',v[:,6:8].flatten())
scene.render.filepath=str(out/'assembly.png')
bpy.ops.render.render(write_still=True)
