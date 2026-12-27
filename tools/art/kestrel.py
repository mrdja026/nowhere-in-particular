"""Build original full-scale Silver Inlet hinged truck panels with Blender in a fresh background session."""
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
    if edge:bmesh.ops.bevel(bm,geom=list(E),offset=min(edge,min(scale)*.45),segments=3,affect='EDGES',material=mat)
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

iron='263238s'
beam='653B2Aw'
body='E88539p'
ivory='F0E1BFp'
chrome='B8B9AEm'
rubber='212A30t'
saddle='804632w'
black='12181Bt'
red='DF3527p'
amber='FFB513p'
box(iron,0,.48,0,1.29,.32,3.9,.045)
box(body,0,.72,-.64,1.58,.38,2.61,.036)
box(black,0,.921,-.61,1.72,.024,2.55,.01)
for sign in (-1,1):
    box(body,sign*.831,.995,-1.425,.12,.47,1.165,.021)
    box(saddle,sign*.42,.987,-.435,.594,.112,.68,.046)
    box(rubber,sign*.421,1.021,-1.385,.52,.183,.79,.036)
    for j in range(6):
        box('975C3Dt',sign*.42-.19+.076*j,1.043,-.445,.072,.018,.59,.008)
box(iron,0,.975,.582,1.61,.471,.15,.025)
# Frame rails, air cleaner, cylinder bank, plug leads, radiator
box(body,0,.837,1.377,1.41,.24,1.4,.04)
box(iron,0,1.03,1.46,.58,.21,.77,.031)
box(chrome,0,1.15,1.434,.39,.106,.72,.037)
for j in range(6):
    box(rubber,.214,1.13,1.16+.105*j,.122,.04,.034,.014)
    box(iron,.02,1.203,1.16+.105*j,.26,.02,.036,.008)
cyl(black,-.445,1.079,1.21,.189,.195,40)
cyl(iron,-.445,1.185,1.21,.182,.035,40)
box(rubber,.487,1.055,1.166,.338,.202,.51,.012)
box(red,.55,1.165,1.267,.061,.037,.065,.012)
for s in (-1,1):
    box(body,s*.68,1.09,1.357,.059,.25,1.406,.016)
    box(body,.752*s,1.025,-1.98,.233,.42,.071,.024)
    box(ivory,s*.842,1.219,-1.425,.112,.065,1.165)
    box(ivory,s*.886,.992,-1.425,.021,.077,1.165)
box(black,0,1.01,2.07,1.63,.43,.051,.02)
for i in range(7):box(chrome,0,.859+.05*i,2.1,.84,.016,.023)
box(amber,0,1.02,2.12,.18,.091,.024,.01)
box(ivory,0,1.963,-.63,1.86,.12,2.91,.055)
box(ivory,0,1.9,-.63,1.9,.034,2.95,.011)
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
    for i in (-1.94,-.89,.684):
        box(ivory,.835*s,1.56,i,.073,.69,.091,.016)
        box(rubber,.824*s,1.56,i+.051,.065,.675,.022)
    box(iron,.915*s,.543,0,.243,.077,1.419,.024)
    box(saddle,s*.421,1.25,-.82,.602,.63,.153,.058)
    box(saddle,s*.421,1.607,-.82,.346,.206,.134,.051)
    for i in range(4):box(beam,s*.421,1.078+i*.101,-.896,.504,.015,.01)
    for j in range(7):
        box('9A6240t',s*.421-.216+.072*j,1.295,-.746,.068,.424,.028,.012)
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
save('Kestrel',0)
for s in (-1,1):
    box(rubber,.858*s,.954,-.103,.087,.541,1.455,.024)
    box(body,.905*s,.954,-.103,.034,.51,1.44,.016)
    box(ivory,s*.921,.992,-.103,.012,.077,1.438)
    box(ivory,s*.854,1.219,-.103,.124,.065,1.455,.025)
    box(black,s*.808,1.252,-.103,.045,.034,1.444,.014)
    box(saddle,.807*s,1.052,-.19,.033,.314,1.196,.013)
    for j in range(4):
        box(beam,.787*s,.956+.056*j,-.19,.016,.013,1.134,.006)
    box(rubber,.765*s,1.079,-.236,.106,.05,.43,.022)
    box(chrome,.742*s,1.159,-.188,.024,.029,.133,.012)
    box(chrome,s*.941,1.108,-.642,.043,.043,.19,.015)
    for y in (.816,1.12):
        box(iron,.933*s,y,.582,.037,.069,.112,.009)
        cyl(chrome,.955*s,y,.607,.017,.091,12)
    box(iron,s*.98,1.32,.49,.29,.04,.051)
    box(iron,s*1.097,1.421,.49,.153,.227,.076,.029)
    box(chrome,s*1.097,1.421,.452,.12,.19,.015,.007)
    save('LeftLeaf' if s<0 else 'RightLeaf',0)
box(body,0,1.25,1.39,1.45,.117,1.35,.048)
for s in (-1,1):
    box(body,s*.48,1.311,1.388,.052,.017,1.135,.008)
    box(chrome,s*.578,1.296,1.978,.046,.082,.036,.012)
box(chrome,0,1.251,2.076,.167,.041,.044,.016)
save('Bonnet',0)
box(body,0,1.024,-1.985,1.262,.472,.093,.03)
box(ivory,0,1.228,-1.985,1.263,.066,.116,.018)
for s in (-1,1):box(ivory,.61*s,1.54,-1.987,.052,.64,.07,.013)
box(ivory,0,1.844,-1.987,1.262,.052,.07,.013)
box(chrome,-.496,1.116,-2.066,.162,.036,.044,.015)
cyl(rubber,.15,1.185,-2.15,.413,.252,32,front=True)
for i in range(24):
    a=i*pi/12
    box(black,.15+.404*sin(a),1.185+.404*cos(a),-2.15,.078,.035,.251,.01,roll=a)
for mat,r,z in [(ivory,.245,-2.288),(iron,.195,-2.31),(chrome,.085,-2.345)]:
    cyl(mat,.15,1.185,z,r,.041,24,front=True)
for i in range(6):
    a=i*pi/3
    cyl(ivory,.15+.128*sin(a),1.185+.128*cos(a),-2.337,.025,.032,6,front=True)
save('Tailgate',0)
bpy.ops.wm.save_as_mainfile(filepath=str(here/'Kestrel.blend'))

