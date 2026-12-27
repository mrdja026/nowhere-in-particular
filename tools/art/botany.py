"""Author and export Archipelago landmark and plant meshes in a new batch scene.
Use Blender --background --factory-startup --python-exit-code 1 --python tools/art/botany.py
"""
import bpy, struct, random
from pathlib import Path
from math import sin, cos, tau, pi
from mathutils import Vector as V, Euler

root=Path(__file__).resolve().parents[2]
target=root/'Test/Assets/Resources'
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
random.seed(1938)
r=random.uniform
verts,faces=[],[]
Z=V((0,0,1))
oak,wood,trim,red,oxide='826045w','654839w','ECE3CAw','B63F2Aw','833D2Bw'
iron,steel,brass,glass='27383Es','A5AFABs','DA963Bs','354C55p'
snow,slate,stone='E0EEF4t','4B5A62r','948C7Br'
glow='FFE29Ce'
def vertex(p,n,uv):
    verts.append((V(p),V(n).normalized(),uv))
    return len(verts)-1
def poly(m,*p):
    pts=list(map(V,p))
    a,b,c=pts[:3]
    n=(b-a).cross(c-a).normalized()
    uv=[i for i in range(3) if i!=max(range(3),key=lambda i:abs(n[i]))]
    ids=[vertex(q,n,[q[i] for i in uv]) for q in pts]
    for i in range(2,len(ids)):faces.append((m,ids[0],ids[i-1],ids[i]))
def block(m,p,size,rot=(0,0,0)):
    t=Euler(rot).to_matrix() if isinstance(rot,tuple) else rot
    v=[V(p)+t@V(tuple((.5 if i&1<<j else -.5)*d for j,d in enumerate(size))) for i in range(8)]
    for quad in ((0,2,3,1),(4,5,7,6),(0,1,5,4),(1,3,7,5),(3,2,6,7),(2,0,4,6)):
        poly(m,*(v[i] for i in quad))
def beam(m,a,b,w,d=None):
    u=V(b)-V(a)
    block(m,(V(a)+V(b))/2,(w,d or w,u.length),u.to_track_quat('Z','Y').to_matrix())
def tube(m,a,b,radius,n=10,end=None,cap=True):
    axis=(V(b)-V(a)).normalized()
    h=(V(b)-V(a)).length
    x=axis.orthogonal().normalized()
    y=axis.cross(x)
    end=radius if end is None else end
    rings=[]
    for p,rad,dy in ((a,radius,0),(b,end,h)):
        ring=[]
        for i in range(n+1):
            t=tau*i/n
            u=x*cos(t)+y*sin(t)
            ring.append(vertex(V(p)+rad*u,u+axis*((radius-end)/h),(radius*t,dy)))
        rings.append(ring)
    for i in range(n):
        j,k=rings
        faces.extend([(m,j[i],j[i+1],k[i+1]),(m,j[i],k[i+1],k[i])])
    if cap:
        for ring in (rings[0][-1:0:-1],rings[1][:-1]):
            poly(m,*[verts[i][0] for i in ring])
def rod(m,x,y,z,top,rad,n=10,end=None):
    tube(m,(x,y,z),(x,y,top),rad,n,end)
def hoop(m,x,y,z,rad,w,n=32):
    for i in range(n):
        a,b=tau*i/n,tau*(i+1)/n
        beam(m,(x+rad*cos(a),y+rad*sin(a),z),(x+rad*cos(b),y+rad*sin(b),z),w)
def save(name,offset):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata([v[0] for v in verts],[],[f[1:] for f in faces]);mesh.update()
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(obj)
    obj.location=offset
    uv=mesh.uv_layers.new()
    for i,l in enumerate(mesh.loops):uv.data[i].uv=verts[l.vertex_index][2]
    mats=list(dict.fromkeys(f[0] for f in faces))
    for tag in mats:
        mat=bpy.data.materials.get(tag) or bpy.data.materials.new(tag)
        mat.diffuse_color=[(x/255)**2.2 for x in bytes.fromhex(tag[:6])]+[1]
        mesh.materials.append(mat)
    for i,f in enumerate(mesh.polygons):f.material_index=mats.index(faces[i][0])
    mesh.normals_split_custom_set_from_vertices([v[1] for v in verts])
    with (target/f'Botany{name}.bytes').open('wb') as file:
        file.write(struct.pack('<iii',len(verts),len(faces),len(mats)))
        for m in mats:file.write(m.encode('ascii'))
        for (x,y,z),(a,b,c),uv in verts:file.write(struct.pack('<8f',x,z,-y,a,c,-b,*uv))
        for m,i,j,k in faces:file.write(struct.pack('<4i',i,j,k,mats.index(m)))
    print(name,len(verts),len(faces),len(mats))
    faces.clear()
    verts.clear()

# Elevated survey cabin. Open braces, diagonal tie rods and a planked catwalk.
for s in (-1,1):
    for t in (-1,1):
        x,y=2.6*s,2.3*t
        block(stone,(x,y,.13),(.87,.87,.92))
        beam(wood,(x,y,.51),(x*.84,y*.84,5.36),.39)
        for z in (.77,3.05,4.89):
            u=1-.16*(z-.51)/4.85
            block(iron,(x*u,y*u,z),(.48,.48,.14))
    for t in (-1,1):
        beam(oak,(2.54*s,2.24*t,.75),(-2.23*s,1.97*t,4.94),.15)
        beam(oak,(2.54*s,2.24*t,.75),(2.23*s,-1.97*t,4.94),.15)
    block(wood,(0,s*2,5.14),(8,.35,.35))
    block(iron,(3.93*s,0,5.2),(.16,7,.26))
    for z in (5.92,6.44):
        if s==1:block(iron,(0,3.42*s,z),(7.9,.066,.066))
        else:
            for side in (-1,1):block(iron,(side*2.18,3.42*s,z),(3.53,.066,.066))
        block(iron,(s*3.9,0,z),(.066,6.86,.066))
    for i in range(-3,4):
        for x,y in ((i*1.3,3.42*s),(3.9*s,i*1.14)):
            if abs(x)>.02 or y>0:rod(iron,x,y,5.32,6.45,.038,8)
for i in range(28):block(oak if i%3 else wood,(0,(i-13.5)*.25,5.37),(8,.245,.14))
# Wall boards, sill, glazing, steel roof and banks of snow hanging over the eaves.
block(oxide,(0,0,6.06),(5.9,4.9,1.24))
block(glass,(0,0,7.31),(5.84,4.84,1.33))
for s in (-1,1):
    for i in range(7):
        z=5.535+i*.169
        block(red,(0,s*2.46,z),(5.99,.072,.16))
        block(red,(s*2.96,0,z),(.072,4.94,.16))
    for z in (6.65,7.61,7.95):
        block(trim,(0,s*2.465,z),(6.03,.11,.086))
        block(trim,(s*2.965,0,z),(.11,4.94,.086))
    for i in range(-3,4):
        block(trim,(i*.985,2.47*s,7.3),(.11,.105,1.35))
        block(trim,(2.97*s,i*.82,7.3),(.105,.11,1.35))
    a,b=V((0,0,9.31)),V((s*3.72,0,7.78))
    poly(oxide,(-2.97*s,-2.46*s,7.92),(2.97*s,-2.46*s,7.92),(0,-2.46*s,9.25))
    block(iron,(a+b)/2,(4.04,6.07,.13),(0,s*.39,0))
    block(snow,(a+b)/2+Z*.161,(4.06,6.12,.2),(0,s*.39,0))
    for i in range(20):
        rod(snow,3.73*s,r(-3,3),7.83-r(.13,.46),7.85,r(.012,.027),6,.05)
    beam(iron,(2.46*s,-3.42,-.2),(2.46*s,-3.42,5.47),.12)
for x in (-.4,.4):
    beam(iron,(x,-3.62,-.12),(x,-3.62,6.57),.072)
    beam(iron,(x,-3.62,6.45),(x,-3.42,6.45),.072)
for i in range(19):beam(steel,(-.4,-3.62,.3+i*.29),(.4,-3.62,.3+i*.29),.038)
block(oak,(0,-2.546,6.44),(1.13,.11,2))
block(glass,(0,-2.612,6.89),(.81,.02,.7))
block(brass,(.417,-2.64,6.4),(.055,.066,.22))
rod(steel,1.6,.36,7.52,12.76,.058)
for i in range(4):rod(red,1.6,.36,9.5+i*.84,9.88+i*.84,.062)
for x in (-2,3.16):beam(iron,(x,.36,8.3),(1.6,.36,11.75),.018)
# Remote thermometry louvre unit.
for x in (-6.6,-5.2):
    for y in (-4.1,-3.19):beam(trim,(x,y,-.21),(x,y,2),.074)
for i in range(10):block(trim,(-5.9,-3.645,1.14+i*.09),(1.51,1.1,.067))
block(slate,(-5.9,-3.645,2.069),(1.72,1.29,.086))
block(snow,(-5.9,-3.645,2.14),(1.75,1.29,.084))
save('Observatory',(-22,0,0))
for i in range(3):
    a=i*tau/3
    u=V((cos(a),sin(a),0))
    v=V((-sin(a),cos(a),0))
    tube(iron,(0,0,0),u*.58,.038)
    tube(red,u*.55-v*.105,u*.55+v*.066,.063,12,.149)
    tube(iron,u*.55+v*.066,u*.55+v*.071,.124,12)
rod(iron,0,0,-.07,.11,.11)
save('Cups',(-20.4,.36,12.76))

# Windpump. Legs taper to the gearbox, with rows of braces and separate rotor.
hub=11.1
for k in range(4):
    a=tau*k/4
    v=V((cos(a),sin(a),0))
    w=V((-sin(a),cos(a),0))
    def leg(z,s=1):return (v+w*s)*(1.92-1.61*z/10.67)+Z*z
    block(stone,leg(.08),(.68,.68,.83))
    beam(oxide,leg(.2),leg(10.67),.164)
    for i in range(5):
        z,h=i*2.04+.3,(i+1)*2.04+.3
        beam(iron,leg(z),leg(h,-1),.05)
        beam(steel,leg(z,-1),leg(h),.044)
        beam(oxide,leg(h,-1),leg(h),.104)
        block(iron,leg(h),(.26,.26,.153))
block(wood,(0,0,9.12),(2.5,1.9,.16))
block(iron,(0,0,10.88),(.54,.68,.75))
tube(steel,(0,-1.18,hub),(0,1,hub),.141)
rod(iron,0,0,-.2,10.89,.127)
for z in (10.88,11.46):
    beam(oxide,(.13,.26,z),(.13,4.33,z),.07)
block(steel,(.125,3.85,11.14),(.085,1.78,1.63))
block(red,(.125,4.64,11.14),(.11,.2,1.71))
for x in (-.32,.32):beam(iron,(x,1.9,.2),(x,.91,9.13),.063)
for i in range(26):
    z=.31+.332*i
    beam(steel,(-.32,1.92-.112*z,z),(.32,1.92-.112*z,z),.039)
# Staved rain-darkened cistern and watering trough.
for i in range(40):
    a=tau*i/40
    x,y=5.3+2.09*cos(a),.2+2.09*sin(a)
    block(random.choice([wood,oak,oxide]),(x,y,1.43),(.128,.328,3.42+r(-.043,.043)),(0,0,a))
for z in (.31,.6,1.44,2.63,2.97):
    hoop(iron,5.3,.2,z,2.18,.074,40)
    block(steel,(5.3,-1.99,z),(.17,.117,.134))
    tube(iron,(5.3,-2.145,z),(5.3,-2,z),.039,6)
rod('437471p',5.3,.2,2.26,2.29,2.05,36)
for a,b in [((0,0,.69),(2.77,0,.69)),((2.77,0,.69),(2.77,0,3.56)),((2.77,0,3.56),(3.89,0,3.56)),((3.89,0,3.56),(3.89,0,3.21))]:
    tube(oxide,a,b,.088,12)
for s in (-1,1):
    block(wood,(3.92,-4.18+.61*s,.36),(3.94,.155,.62))
    block(wood,(3.92+s*1.91,-4.18,.36),(.155,1.23,.62))
    for x in (2.48,5.3):block(iron,(x,-4.18+.61*s,.335),(.12,.184,.702))
block('386760p',(3.92,-4.18,.42),(3.8,1.12,.09))
for i in range(6):
    x=-8+i*1.97
    block(oak,(x,4.26,.54),(.16,.16,1.87),(0,r(-.12,.12),0))
for z in (.49,.95):block(wood,(-3.1,4.24,z),(9.94,.115,.211))
save('Well',(0,0,0))
for i in range(18):
    a=i*tau/18
    v=V((cos(a),0,sin(a)))
    w=V((-sin(a),0,cos(a)))
    def blade(u,s):return v*u+w*u*s*.151+V((0,s*.043*u-.12,0))
    for lo,hi,m in ((1.07,2.79,steel),(2.79,3.01,red)):
        p=[blade(lo,-1),blade(hi,-1),blade(hi,1),blade(lo,1)]
        poly(m,*p)
        poly(m,*reversed(p))
    beam(iron,(0,0,0),v*2.67,.046)
    for rad in (1.24,2.64):beam(oxide,rad*v,rad*V((cos(a+tau/18),0,sin(a+tau/18))),.05)
tube(steel,(0,-.27,0),(0,.1,0),.368,24)
tube(red,(0,-.471,0),(0,-.265,0),.167,16,.281)
save('Rotor',(0,-1.16,hub))

# Coastal aid to navigation. Fresnel courses, gallery, copper cap and keeper's door.
for lo,hi,m in ((-.6,.64,slate),(.64,6.7,trim),(6.7,10.63,red),(10.63,14.3,trim),(14.3,18.51,red),(18.51,20.14,trim)):
    rod(m,0,0,lo,hi,3.35-.07*lo,40,3.35-.07*hi)
for z,rad in ((.64,3.39),(1.08,3.35),(6.71,2.916),(14.27,2.405),(19.81,2.059)):
    rod(stone,0,0,z,z+.113,rad,40)
rod(slate,0,0,20.13,20.85,2.12,40,3.08)
rod(iron,0,0,20.8,21,3.16,40)
for i in range(20):
    a=tau*i/20
    rod(iron,2.97*cos(a),2.97*sin(a),21,22.12,.041,8)
    beam(iron,(1.95*cos(a),1.95*sin(a),19.14),(2.93*cos(a),2.93*sin(a),20.83),.081)
for z in (21.45,22.1):hoop(iron,0,0,z,2.965,.058,40)
rod(iron,0,0,20.99,21.73,1.76,32)
rod(iron,0,0,21.7,21.82,1.95,32)
for i in range(12):
    a=tau*i/12
    rod(iron,1.66*cos(a),1.66*sin(a),21.72,24.03,.069,8)
for i in range(10):rod(glow,0,0,21.83+.2*i,21.998+.2*i,.98,24,.849)
rod(brass,0,0,21.82,23.92,.849,24)
for z in (22.36,23.32):hoop(iron,0,0,z,1.67,.045,24)
rod('26605Bs',0,0,23.92,25.22,2.21,40,.46)
rod(iron,0,0,23.89,24,2.25,40)
rod(brass,0,0,25.22,25.59,.35,20,.15)
rod(iron,0,0,25.59,26.86,.045,8)
for i in range(6):
    z=3.9+i*2.69
    a=i*pi/2
    d=3.35-.07*z
    for p,w,h,m in ((.035,.76,1.42,stone),(.131,.53,1.12,glass),(.219,.07,1.15,trim),(.227,.56,.085,trim)):
        block(m,((d+p)*sin(a),-(d+p)*cos(a),z),(w,.191,h),(0,0,a))
block(stone,(0,-3.3,1.46),(2.3,.89,3.36))
for i in range(7):block('2E615Dw',((i-3)*.223,-3.796,1.5),(.214,.146,2.57))
for z in (.67,2.32):block(iron,(0,-3.889,z),(1.49,.065,.104))
tube(brass,(.52,-4.033,1.34),(.52,-3.81,1.34),.098,10)
block(slate,(0,-3.64,3.22),(2.69,1.27,.19))
for i in range(16):
    a=tau*i/16
    block(slate if i%3 else stone,(3.36*sin(a),-3.36*cos(a),.243),(1.264,.175,.499),(0,0,a))
for x in (-1,1):
    block(iron,(x*.946,-3.85,2.38),(.22,.22,.59))
    block(glow,(x*.946,-3.916,2.38),(.156,.186,.346))
for i in range(4):
    tube(brass,(-.622+i*.419,-3.94,.669),(-.622+i*.419,-3.901,.669),.036,8)
for i in range(2):block(stone,(0,-4.02-i*.34,.013-i*.111),(2.32,.81,.36))
# Keeper's fence, tied bollards and crated lantern oil.
for i in range(11):
    a=(i-5)*.482
    b=a+.482
    rod(wood,8*cos(a),8*sin(a),-.48,1.13,.168,10)
    rod(trim,8*cos(a),8*sin(a),.92,1.154,.17,10)
    if i!=10 and abs(a+1.57)>.68:
        def cord(t):return V((8*(cos(a)*(1-t)+cos(b)*t),8*(sin(a)*(1-t)+sin(b)*t),.89-.24*sin(t*pi)))
        for j in range(6):tube(oak,cord(j/6),cord((j+1)/6),.026,6)
for i in range(3):
    x,y=(4+i*.87,-3.38)
    block(oak,(x,y,.31),(.81,.74,.75))
    for d in (-.31,.31):block(iron,(x+d,y,.31),(.054,.78,.79))
save('Light',(22,0,0))

# Upright succulent arms from curved ring sections. Radial fluting gives texture in side light.
def column(points):
    n=20
    for j,(p,rad) in enumerate(points):
        axis=(points[min(len(points)-1,j+1)][0]-points[max(0,j-1)][0]).normalized()
        x=axis.cross(V((0,1,0))).normalized()
        y=axis.cross(x)
        for i in range(n+1):
            a=i*tau/n
            d=x*cos(a)+y*sin(a)
            q=p+rad*d*(.915 if i%2 else 1)
            t=vertex(q,d+(-.28 if i%2 else .28)*axis.cross(d)+axis*(.97 if j==len(points)-1 else 0),(i/n,p.z))
            if i and j:faces.extend([('67855Af',t-n-2,t-n-1,t),('67855Af',t-n-2,t,t-1)])
    poly('67855Af',*[a[0] for a in verts[-n-1:-1]])
column([(Z*z,rad) for z,rad in ((-.5,.29),(.43,.344),(3.15,.391),(6.08,.31),(6.24,.235),(6.36,.097))])
for s,z,h in ((1,2.57,4.88),(-1,3.42,5.45)):
    column([(V((s*x,0,y)),rad) for x,y,rad in ((.13,z,.239),(.62,z+.03,.233),(.91,z+.181,.22),(1.07,z+.45,.216),(1.11,h-.16,.198),(1.11,h-.04,.157),(1.11,h+.04,.096))])
for x,z in ((1.11,4.88),(-1.11,5.45),(0,6.36)):
    for i in range(4):
        a=tau*i/4
        rod('E5C486f',x+.127*cos(a),.122*sin(a),z-.104,z+r(.032,.153),.041,5,.066)
save('Column',(39,0,0))
column([(Z*z,rad) for z,rad in ((-.41,.21),(.35,.257),(2.94,.3),(3.31,.22),(3.45,.108))])
save('Young',(36,0,0))

for i in range(23):
    t=i/23
    a=i*2.399
    d=V((cos(a),sin(a),0))
    b=V((-sin(a),cos(a),0))
    l=r(.79,1.13)
    p,q=d*.03-Z*.149,(d*(.97-t*.82)+Z*(t+.16))*l
    u=(p+q)*.53+Z*.174
    m='699584f' if i%4 else '96A45Ef'
    for s in (-1,1):
        edge=u+b*s*(.112-.055*t)+Z*.046
        tri=(p,u,edge)
        for f in (tri,(u,q,edge)):
            poly(m,*f)
            poly(m,*reversed(f))
save('Rosette',(42,0,0))

# Salt-flagged pine. Lean is persistent across all trees in a grove.
trunk='5F4937w'
branch='2E4F38b'
def stem(a,b,ra,rb):tube(trunk,a,b,ra,7,rb,False)
base=[V(p) for p in ((0,0,-.6),(.15,0,1.71),(.79,0,2.76),(1.24,-.12,4.22),(2.27,.03,5.51),(2.55,.11,6.14))]
for j in range(5):stem(base[j],base[j+1],.253-j*.043,.21-j*.043)
for i in range(8):
    a=2.4*i
    p=base[2+i//3]
    q=p+V((1.53+cos(a)*1.85,sin(a)*1.72,r(.97,1.58)))
    stem(p,(p+q)*.5-Z*.36,.122,.086)
    stem((p+q)*.5-Z*.36,q,.086,.041)
    for k in range(13):
        u=a+2.39*k
        d=V((cos(u),sin(u),0))
        b=V((-sin(u),cos(u),0))
        origin=q-Z*r(.09,.69)
        w=r(.45,.98)
        end=q+w*d*1.73+Z*r(-.19,.71)+V((.71,0,0))
        # Both faces use GroveBough's two-sided material.
        for s in (-1,1):
            vertex(origin+b*w*s,d*.41+b*s*.36+Z,((s+1)*.5,0))
            t=vertex(end+b*w*s+Z*s*.17,d*.41+b*s*.36+Z,((s+1)*.5,1))
        faces.extend([(branch,t-3,t-2,t),(branch,t-3,t,t-1)])
save('Flag',(46,0,0))

bpy.ops.wm.save_as_mainfile(filepath=str(Path(__file__).with_suffix('.blend')),compress=True)
