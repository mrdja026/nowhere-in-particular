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

# Irregular drooping boughs, alternating sun and shaded needle faces.
bark='633E2Dw'
fir='225447f'
shoot='417454f'
cyl(bark,0,3.95,0,.27,9.5,7,.2)
for j in range(7):
    y=1.58+j*1.22
    r=2.16-.225*j
    n=7 if j<4 else 6
    height=2.92-.14*j
    top=bm.verts.new((.08,0,min(y+height,11)))
    foot=bm.verts.new((0,0,y+.36))
    v=[]
    for k in range(n*2):
        a=(k+rnd(-.18,.18))*pi/n+1.35*j
        d=r*(rnd(.84,1.12) if k%2 else rnd(.52,.71))
        v.append(bm.verts.new((d*cos(a),d*sin(a),y+rnd(-.24,.16)+(.54 if not k%2 else 0))))
    for k,a in enumerate(v):
        b=v[k-1]
        bm.faces.new((b,a,top)).material_index=material(shoot if (j>3 or k%4==1) else fir)
        bm.faces.new((a,b,foot)).material_index=material(fir)
for k in range(23):
    a=k*2.4
    h=2.1+k*.285
    r=2.20-k*.049
    V=solid(bmesh.ops.create_cone,fir if k%3==0 else shoot,(.76*r*cos(a),h,.76*r*sin(a)),(.47,1.45,.49),segments=5,radius1=1,radius2=0,depth=1,cap_ends=True,cap_tris=False)
    for v in V:
        scale=(v.co.z-h)*(.76 if v.co.z>h else .28)*r
        v.co.x-=scale*cos(a)
        v.co.y-=scale*sin(a)
save('pine',-9)
for x,y,z,r in [(0,.61,0,1),(.62,.26,.34,.66),(-.75,.18,-.5,.52)]:
    V=solid(bmesh.ops.create_icosphere,'827E73r',(x,y,z),(1.55*r,1.24*r,1.32*r),rnd(-1,1),subdivisions=2,radius=1)
    for v in V:
        v.co.z=min(v.co.z+rnd(-.15,.16),1.74+.14*v.co.x+.11*v.co.y)
        v.co.x+=v.co.z*.24
save('rock',-5)

oak='AA693Ew'
beam='653B2Aw'
trim='E8D0A0w'
tin='36515As'
iron='263238s'
# Cabin with exposed joists, standing seams and window openings.
box(beam,0,-.25,0,7.1,.51,5.1)
for i in range(13):
    y=.118+.232*i
    t=oak if i%3 else '955736w'
    for s in (-1,1):
        if 5<=i<=9:
            for z in (-1.7,1.7): box(t,3.43*s,y,z,.18,.23,1.92)
        else: box(t,3.43*s,y,0,.18,.23,5.32)
        if 4<=i<=9:
            for offset in (-1,1):box(t,2.13*s+offset*1.105,y,2.43,.56,.223,.18)
        else:box(t,2.13*s,y,2.43,2.76,.223,.18)
    box(t,0,y,-2.43,7.1,.223,.18)
box(beam,0,2.66,2.44,1.54,.65,.21)
for i in range(9):
    for s in (-1,1):box(oak,0,3.12+.226*i,s*2.43,max(.1,6.58-.8*i),.226,.15)
for s in (-1,1):
    for j in (-1,1):box(beam,3.39*s,1.55,2.42*j,.27,3.1,.27)
    box(trim,.77*s,1.18,2.54,.15,2.36,.15)
    for z in (-.76,0,.76): box(trim,3.48*s,1.73,z,.23,1.19,.081)
    for y in (1.16,1.81,2.32):box(trim,3.48*s,y,0,.23,.089,1.62)
    for x in (-1,1):
        box(tin,2.13*s+x*1.075,1.64,2.566,.498,1.37,.068)
        for y in (1.21,2.075):box(iron,2.13*s+x*1.075,y,2.613,.483,.077,.061)
    box(beam,s*.88,2.704,2.901,.13,.14,1.05)
    box(beam,s*.88,2.47,2.842,.1,.11,.69,pitch=.648)
    for x in (-.78,0,.78):box(trim,2.13*s+x,1.62,2.53,.09,1.45,.12)
    for y in (.93,1.75,2.32):box(trim,2.13*s,y,2.53,1.76,.1,.18)
    box(beam,3.77*s,2.8,0,.19,.18,6.55)
    box(tin,2*s,3.92,0,4.68,.16,6.52,roll=.516*s)
    for i in range(15):box(iron,2*s,4.02,.45*i-3.15,4.67,.06,.038,roll=.516*s)
    for end in (-1,1):box(trim,2*s,3.9,3.28*end,4.69,.23,.12,roll=.516*s)
box(tin,0,5.1,0,.31,.17,6.62)
box(tin,0,2.833,3,2.26,.135,1.19,pitch=.146)
box(trim,0,2.747,3.58,2.311,.136,.082)
for i in range(4):box(beam,0,2.83,i*1.54-2.285,7.89,.18,.15)

box(beam,1.7,4.58,-1.71,.57,1.51,.65)
box(iron,1.7,5.34,-1.71,.73,.16,.82)
box(oak,-1.75,.75,-1.61,2,.1,1.02)
for i in (-1,1):
    for j in (-1,1):box(beam,-1.75+i*.89,.38,-1.61+.4*j,.13,.76,.13)
    box(beam,2,.46,i*1.45,1.66,.92,.82)
save('cabin',5)

body='E88539p'
ivory='F0E1BFp'
chrome='B8B9AEm'
rubber='212A30t'
saddle='804632w'
black='12181Bt'
red='DF3527p'
amber='FFB513p'
box(iron,0,.48,0,1.29,.32,3.9,.045)
box(body,0,.77,-.64,1.58,.38,2.61,.036)
box(body,0,1.001,-1.922,1.773,.48,.142,.025)
for sign in (-1,1):
    box(body,sign*.831,.995,-.64,.12,.47,2.73,.021)
    box(saddle,sign*.407,.959,-.198,.569,.225,.541,.051)
    box(rubber,sign*.421,.91,-1.17,.57,.183,.79,.036)
box(rubber,0,.884,-1.65,1.49,.201,.39,.025)
box(iron,0,.975,.582,1.61,.471,.15,.025)
box(body,0,.99,1.377,1.41,.49,1.4,.04)
box(body,0,1.25,1.39,1.45,.117,1.35,.048)
box(rubber,0,1.222,.51,1.67,.06,.45,.026)
box(black,0,1.01,2.07,1.63,.43,.051,.02)
for i in range(7):box(chrome,0,.859+.05*i,2.1,.84,.016,.023)
box(amber,0,1.02,2.12,.18,.091,.024,.01)
box(ivory,0,1.963,-.63,1.86,.12,2.91,.055)
box(ivory,0,1.9,-.63,1.9,.034,2.95,.011)
box(body,0,1.024,-1.98,1.7,.42,.071,.024)
for s in (-1,1):
    box(iron,0,.585,s*2.046,1.97,.184,.2,.035)
    box(chrome,0,.635,s*2.151,1.76,.023,.019)
    box(black,0,.556,s*2.152,.414,.11,.023)
    for i in range(5):box(ivory,-.13+.065*i,.558,2.17*s,.034,.057,.01)
    for side in (-1,1):
        box(iron,side*.813,.844,s*1.34,.35,.074,.786,.02)
        for t in (-1,1):
            box(iron,side*.813,.705,s*1.34+.441*t,.35,.071,.356,.02,pitch=.91*t)
        box(body,side*.764,.942,s*1.34,.302,.131,.87,.025)
    for i in (-1.94,-.51,.684):
        box(ivory,.835*s,1.56,i,.1,.69,.12,.016)
        box(rubber,.824*s,1.56,i+.059,.088,.675,.022)
    box(ivory,s*.842,1.219,-.64,.112,.065,2.728)
    box(ivory,s*.886,.992,-.78,.021,.077,2.34)
    box(rubber,.892*s,.96,.07,.024,.51,1.106,.011)
    box(body,.905*s,.966,.07,.027,.489,1.074,.012)
    box(chrome,s*.941,1.108,-.32,.043,.043,.19,.015)
    box(iron,.915*s,.543,0,.243,.077,1.419,.024)
    box(iron,s*.98,1.32,.49,.29,.04,.051)
    box(iron,s*1.097,1.421,.49,.153,.227,.076,.029)
    box(chrome,s*1.097,1.421,.452,.12,.19,.015,.007)
    box(saddle,s*.421,1.25,-.49,.602,.63,.153,.058)
    box(saddle,s*.421,1.607,-.49,.346,.206,.134,.051)
    for i in range(4):box(beam,s*.421,1.078+i*.101,-.565,.504,.015,.01)
    cyl(chrome,s*.603,1.032,2.11,.176,.057,20,front=True)
    cyl(ivory,s*.603,1.032,2.146,.139,.028,20,front=True)
    box(amber,.824*s,1.04,2.086,.086,.131,.068,.026)
    for j in range(5):box(iron,.708*s,1.119,1.609-j*.063,.018,.123,.027,.004,pitch=.25)
    box(iron,.538*s,.719,2.103,.24,.142,.126,.015)
    box(amber,.538*s,.721,2.171,.199,.113,.024,.009)
    box(iron,.51*s,.421,-2.086,.146,.124,.181,.03)
    box(chrome,.51*s,.438,-2.159,.057,.071,.051)
    box(iron,.575*s,1.851,-1.956,.318,.056,.074,.018)
    box(red,.575*s,1.851,-1.999,.27,.034,.025,.012)
    box(rubber,.728*s,.946,-2.035,.178,.382,.079,.023)
    for i,t in enumerate([ivory,red,amber]):box(t,s*.728,.831+i*.114,-2.079,.154,.102,.032,.016)
    # Tubular roof basket and tie-downs
    for y in (2.09,2.22):box(iron,.714*s,y,-.76,.043,.043,2.313)
    for i in range(4):box(iron,.714*s,2.108,-1.83+.714*i,.051,.236,.054)
    for y in (2.09,2.22):box(iron,0,y,-.76+s*1.129,1.414,.043,.042)
for i in range(8):box(iron,0,2.096,-1.81+i*.299,1.411,.038,.068)
box('A09A62w',.228,2.26,-1.168,.734,.282,1.218,.112)
for z in (-1.52,-.924):box(beam,.228,2.261,z,.753,.299,.064,.027)
box('B7422Bp',-.409,2.264,-1.215,.391,.304,1.14,.047)
for z in (-1.592,-.802):box(rubber,-.409,2.266,z,.397,.31,.05,.022)
cyl(rubber,.15,1.185,-2.15,.413,.252,32,front=True)
for i in range(24):
    a=i*pi/12
    box(black,.15+.404*sin(a),1.185+.404*cos(a),-2.15,.078,.035,.251,.01,roll=a)
for mat,r,z in [(ivory,.245,-2.288),(iron,.195,-2.31),(chrome,.085,-2.345)]:
    cyl(mat,.15,1.185,z,r,.041,24,front=True)
for i in range(6):
    a=i*pi/3
    cyl(ivory,.15+.128*sin(a),1.185+.128*cos(a),-2.337,.025,.032,6,front=True)
save('truck',-1)
bpy.ops.wm.save_as_mainfile(filepath=str(here/'Props.blend'))


