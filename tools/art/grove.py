"""Blender authored lobed mountain pine, meadow tuft and eroded basalt."""
import bpy,bmesh,struct,random
from pathlib import Path
from mathutils import Vector
from math import sin,cos,pi
target=Path(__file__).resolve().parents[2]/'Test/Assets/Resources'
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
random.seed(812)
r=random.uniform
verts=[];uv=[];norm=[];idx=[]
def v(p,u,n):
    verts.append(tuple(p));uv.append(u);norm.append(tuple(Vector(n).normalized()))
def quad(a,b,c,d,m=0):
    idx.append((a,b,c,m));idx.append((a,c,d,m))
def save(name,offset):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(verts,[],[i[:3] for i in idx]);mesh.update()
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(obj)
    obj.location.x=offset
    tex=mesh.uv_layers.new()
    for loop in mesh.loops:tex.data[loop.index].uv=uv[loop.vertex_index]
    for i in range(1+max(a[3] for a in idx)):
        mat=bpy.data.materials.new(name+str(i));mat.diffuse_color=(.12,.23,.13,1) if i else (.2,.15,.09,1)
        mesh.materials.append(mat)
    for f in mesh.polygons:f.material_index=idx[f.index][3]
    with (target/('Grove'+name+'.bytes')).open('wb') as out:
        out.write(struct.pack('<iii',len(verts),len(idx),len(mesh.materials)))
        for (x,y,z),(a,b,c),t in zip(verts,norm,uv):
            out.write(struct.pack('<8f',x,z,-y,a,c,-b,*t))
        for tri in idx:out.write(struct.pack('<4i',*tri))
    print(name,len(verts),len(idx))
    verts.clear();uv.clear();norm.clear();idx.clear()
for tier in range(2):
    n=9 if not tier else 5
    for y,rad in ((-1,.32),(.62,.23),(5,.164),(13,.029)):
        for j in range(n+1):
            a=j*2*pi/n
            v((cos(a)*rad,sin(a)*rad,y),(j/n,y*.34),(cos(a),sin(a),.04))
            k=len(verts)-1
            if j>0 and y>0:quad(k-n-2,k-n-1,k,k-1)
    count=83 if not tier else 38
    for i in range(count):
        t=i/count
        a=i*2.4+r(-.18,.18)
        d=Vector((cos(a),sin(a),0))
        b=Vector((-sin(a),cos(a),0))
        o=Vector((0,0,2.56+t*10.8+r(-.18,.18)))
        length=(2.84-2.6*t**1.37)*r(.76,1.22)
        span=length*(.55 if not tier else .76)
        for mode in range(1 if tier else 2):
            for j in range(3):
                x=j*.5
                p=o+d*x*length+Vector((0,0,x*length*(-.38+t*.56)+x*t**8*.52-sin(x*pi)*.18))
                for u in (-1,1):
                    if mode:q=p+b*span*u*.23+Vector((0,0,span*.65*u))
                    else:q=p+b*span*u+Vector((0,0,-span*.19))
                    v(q,((u+1)*.5,x),d*.47+b*u*.34+Vector((0,0,.84)))
                k=len(verts)-1
                if j:quad(k-3,k-1,k,k-2,1)
    save('Fir' if tier==0 else 'FirFar',tier*7)
for j in range(4):
    a=j*.786
    k=len(verts)
    for h in (0,.52):
        for u in (-1,1):
            v((u*(.54+h*.2)*cos(a),u*(.54+h*.2)*sin(a),h-.09),((u+1)*.5,h/.52),(0,0,1))
    quad(k,k+1,k+3,k+2)
save('Tuft',-3)
bm=bmesh.new()
bmesh.ops.create_icosphere(bm,subdivisions=3,radius=1)
for p in bm.verts:
    x,y,z=p.co
    p.co=(max(-.81,min(.83,x))*1.43+.23*z+r(-.072,.072),max(-.83,min(.79,y))*1.12+r(-.063,.063),min(.55+.214*x+.06*y,z)+r(-.036,.036)+.36)
bm.normal_update();bm.verts.index_update()
for p in bm.verts:
    x,y,z=p.co
    v(p.co,(x+y*.32,z+y*.48),p.normal)
for f in bm.faces:idx.append((*[p.index for p in f.verts],0))
save('Basalt',-6)
bpy.ops.wm.save_as_mainfile(filepath=str(Path(__file__).with_suffix('.blend')))
