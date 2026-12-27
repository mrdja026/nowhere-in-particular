"""Blender 5.3 background authoring. Local coordinates below are right, up, forward in metres."""
from pathlib import Path
import bpy, bmesh, struct, math
from mathutils import Vector as V

source = Path(__file__).resolve()
res = source.parents[2]/'Test/Assets/Resources'
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
colors = {}
parts=[]

def paint(hexcode):
    if hexcode not in colors:
        m=bpy.data.materials.new(hexcode)
        m.diffuse_color=[(c/255)**2.2 for c in bytes.fromhex(hexcode)]+[1.]
        colors[hexcode]=m
    return colors[hexcode]

def bone(name,pivot,parent=0):
    global verts,faces,inks
    verts,faces,inks=[],[],[]
    parts.append((name,V(pivot),parent,verts,faces,inks))

def face(index,c):
    faces.append(index)
    inks.append(c)

# Closed elliptic sections on a centreline. The material split follows the belly.
def loaf(sections,c,under=None,n=10,axis=(1,0,0)):
    points=[V(q[:3]) for q in sections]
    start=len(verts)
    for j,(p,(_,_,_,w,h)) in enumerate(zip(points,sections)):
        d=(points[min(j+1,len(points)-1)]-points[max(0,j-1)]).normalized()
        v=d.cross(V(axis)).normalized()
        u=v.cross(d)
        for k in range(n):
            a=math.tau*k/n
            verts.append(p+u*w*math.cos(a)+v*h*math.sin(a))
            if j:
                a=start+j*n+k
                b=start+j*n+(k+1)%n
                face((a-n,b-n,b,a), under if under and n*.58<k<n*.92 else c)
    face(tuple(reversed(range(start,start+n))),c)
    face(tuple(range(len(verts)-n,len(verts))),c)

def oval(x,y,z,w,h,d,c,n=8):
    loaf([(x,y,z+d*t,w*s,h*s) for t,s in ((-.98,.19),(-.6,.82),(0,1),(.6,.82),(.98,.19))],c,n=n)

def export(label,offset):
    out=res/('Wildlife'+label+'.bytes')
    with out.open('wb') as f:
        f.write(struct.pack('<I',len(parts)))
        count=0
        for name,pivot,parent,v,faces,inks in parts:
            mesh=bpy.data.meshes.new(name)
            mesh.from_pydata([(q.x,q.z,q.y) for q in v],[],faces)
            for key in dict.fromkeys(inks):mesh.materials.append(paint(key))
            for poly,key in zip(mesh.polygons,inks):poly.material_index=mesh.materials.find(key)
            bm=bmesh.new()
            bm.from_mesh(mesh)
            bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
            bm.to_mesh(mesh)
            bm.free()
            mesh.update()
            assert not mesh.validate()
            ob=bpy.data.objects.new(label+' • '+name,mesh)
            bpy.context.collection.objects.link(ob)
            ob.location.x=offset
            f.write(struct.pack('<BfffI',parent,*pivot,len(mesh.loop_triangles)))
            count+=len(mesh.loop_triangles)
            for tri in mesh.loop_triangles:
                # Swapping the forward and up axes flips signed volume.
                f.write(bytes.fromhex(mesh.materials[tri.material_index].name))
                for idx in reversed(tri.vertices[:]):
                    x,z,y=mesh.vertices[idx].co
                    f.write(struct.pack('<fff',x,y,z))
    print(label,len(parts),count,'triangles')
    parts.clear()

ink='261F22'
bone('Chest',(0,.57,0))
coat='B46C3C'
sand='DFA46B'
cream='F5DFB3'
loaf([(0,.56,-.406,.05,.068),(0,.56,-.336,.138,.155),(0,.566,-.23,.158,.17),
      (0,.552,-.055,.138,.149),(0,.536,.115,.156,.168),(0,.537,.221,.138,.174),(0,.534,.29,.072,.12)],coat,sand,14)
oval(0,.553,-.377,.096,.11,.042,cream)
for s in [-1,1]:
    oval(s*.083,.53,-.266,.075,.158,.112,coat)
bone('Withers',(0,.561,.19))
loaf([(0,.514,.162,.127,.123),(0,.579,.23,.117,.139),(0,.733,.356,.077,.087),
      (0,.86,.407,.066,.077),(0,.926,.427,.057,.065)],coat,cream,12)
bone('Poll',(0,.898,.411),1)
loaf([(0,.929,.367,.043,.055),(0,.946,.42,.086,.094),(0,.933,.485,.076,.081),
      (0,.889,.548,.047,.049),(0,.87,.61,.041,.034)],'AD714A',cream,12)
oval(0,.885,.608,.043,.028,.026,ink)
oval(0,.85,.595,.037,.016,.029,cream)
for s in [-1,1]:
    oval(s*.071,.951,.481,.018,.021,.026,'513329')
    oval(s*.08,.951,.485,.013,.016,.018,ink)
    oval(s*.091,.955,.489,.003,.004,.004,'FFE6C8',5)
    oval(s*.022,.902,.625,.01,.008,.005,'100F10',6)
for s in [-1,1]:
    bone('Pinna'+str(s),(s*.044,.993,.404),2)
    loaf([(s*.046,.98,.414,.018,.017),(s*.079,1.055,.385,.049,.023),
          (s*.124,1.142,.373,.026,.013),(s*.13,1.158,.37,.005,.005)],'86502F',cream,10)
    oval(s*.085,1.065,.404,.024,.047,.012,'E8BF93')
for fore in [True,False]:
    for s in [-1,1]:
        x=s*(.09 if fore else .099)
        z=.199 if fore else -.26
        root=len(parts)
        bone('Brachium' if fore else 'Haunch',(x,.551,z))
        knee=z+(-.022 if fore else -.078)
        loaf([(x,.628,z,.041,.065),(x,.531,z,.064,.092),(x,.412,z+(-.057 if fore else .042),.046,.063),
              (x,.306,knee,.028,.034),(x,.245,knee,.025,.024)],coat,sand,9)
        bone('Cannon',(x,.264,knee),root)
        loaf([(x,.289,knee,.027,.025),(x,.245,knee,.021,.022),(x,.091,z,.015,.017),
              (x,.061,z-.01,.021,.018),(x,.032,z,.017,.018)],'AE784D',sand,8)
        for t in [-1,1]:oval(x+.01*t,.021,z+.012,.012,.021,.038,'443431',6)
export('Roe',-1)

stone='A9A2A0'
frost='F5F1E3'
bone('Back',(0,.157,0))
loaf([(0,.159,-.24,.047,.058),(0,.158,-.16,.099,.123),
      (0,.157,-.069,.108,.132),(0,.133,.055,.087,.093),(0,.149,.122,.065,.071)],stone,frost,12)
oval(0,.15,-.236,.052,.056,.048,frost)
bone('Throat',(0,.137,.067))
oval(0,.189,.111,.068,.086,.074,stone)
bone('Cheeks',(0,.227,.127),1)
loaf([(0,.243,.087,.038,.043),(0,.252,.134,.067,.07),(0,.236,.182,.057,.058),
      (0,.216,.247,.028,.028)],'C6BFB2',frost)
oval(0,.224,.246,.017,.013,.008,ink)
for s in [-1,1]:
    oval(s*.058,.254,.176,.013,.017,.018,'654322')
    oval(s*.067,.254,.176,.01,.014,.014,ink)
    oval(s*.076,.258,.179,.002,.003,.003,'FFFBFA',5)
    oval(s*.019,.211,.238,.019,.014,.012,frost)
for s in [-1,1]:
    bone('Ear'+str(s),(s*.029,.287,.115),2)
    loaf([(s*.026,.279,.118,.013,.009),(s*.038,.362,.083,.022,.013),
          (s*.05,.414,.056,.013,.012)],stone,'C89B88')
    loaf([(s*.05,.414,.056,.014,.012),(s*.052,.431,.05,.009,.007),(s*.053,.437,.048,.002,.002)],ink)
for fore in [True,False]:
    for s in [-1,1]:
        x=s*(.042 if fore else .061)
        z=.104 if fore else -.145
        root=len(parts)
        bone('Foreleg' if fore else 'Haunch',(x,.158,z))
        if fore:oval(x,.103,z,.026,.067,.029,stone)
        else:oval(x,.137,z,.061,.106,.102,stone)
        bone('Paw',(x,.058,z),root)
        oval(x,.046,z,.019,.043,.021,stone)
        oval(x,.017,z+(.025 if fore else .043),.021,.017,.049 if fore else .077,frost)
export('Hare',0)

bone('Keel',(0,0,0))
loaf([(0,.013,-.211,.038,.029),(0,.01,-.117,.078,.057),(0,0,.026,.087,.082),
      (0,0,.109,.066,.064),(0,.031,.184,.044,.049)],'CED4DA',frost,12)
loaf([(0,.022,-.289,.115,.006),(0,.015,-.247,.103,.01),(0,.01,-.145,.04,.021)],'EFEFED')
bone('Bill',(0,.038,.15))
oval(0,.06,.181,.05,.056,.062,'FCFAF0')
loaf([(0,.058,.219,.016,.02),(0,.053,.271,.01,.013),(0,.043,.289,.004,.004)],'E5AA38')
oval(0,.043,.269,.008,.008,.008,'CC5430')
for s in [-1,1]:oval(s*.045,.073,.201,.008,.008,.008,ink)
for s in [-1,1]:
    idx=len(parts)
    bone('Wing'+str(s),(s*.053,.027,.026))
    def feather(a,b,c):
        loaf([(s*x,y,z,h,w) for x,y,z,h,w in (a,b)],c,n=7,axis=(0,1,0))
    feather((.045,.029,.009,.025,.102),(.368,.085,.036,.019,.081),'B4BDC9')
    for j in range(7):
        feather((.09+j*.037,.036+.006*j,-.029,.008,.042),(.12+j*.037,.031+.006*j,-.105+j*.005,.003,.026),'C0C8D1')
    bone('Primaries'+str(s),(s*.352,.081,.032),idx)
    feather((.34,.084,.034,.02,.079),(.649,.07,-.102,.006,.047),'BABFC8')
    for j in range(6):
        x=.695-j*.034
        z=-.083-j*.017
        feather((.431,.084,.049-j*.018,.011,.024),(x,.055,z,.004,.016),'363742' if j<4 else 'A8B2C0')
        oval(s*x,.055,z,.014,.006,.013,frost,6)
export('Gull',1)
bpy.ops.wm.save_as_mainfile(filepath=str(source.with_suffix('.blend')),compress=True)
