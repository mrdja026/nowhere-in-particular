"""Original offshore walking kit. Blender -b -t 4 --factory-startup -P tools/art/walker.py.
Metres on export, hand shape format shared with GlovePart. -- preview adds a pose study.
"""
import bpy, math, struct, sys
from math import sin, cos, pi
from mathutils import Vector as V
from pathlib import Path

base=Path(__file__).resolve().parents[2]
bpy.ops.wm.read_factory_settings(use_empty=True)
palette=[]
for name,hex in zip(('Waxed twill','Storm flap','Ticket pocket','Canvas','Patch','Leather','Rubber','Lace','Hook','Welt'),
                    ('406467','293D3F','54787A','726751','4B4B40','9A5331','282725','E7B35C','CB9254','613823')):
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=tuple((int(hex[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,)
    mat.roughness=.51 if len(palette)>=5 else .78
    if name=='Hook': mat.metallic=.65
    mat.use_nodes=True
    mat.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=mat.diffuse_color
    palette.append(mat)

class Pattern:
    def __init__(self):
        self.verts=[];self.faces=[];self.slots=[];self.uv=[]
    def stitch(self,rows,k):
        first=len(self.verts)
        n=len(rows[0])
        for j,row in enumerate(rows):
            start=len(self.verts)
            for i,q in enumerate(row):
                self.verts.append((q.x*.001,q.z*.001,q.y*.001))
                self.uv.append(((q.x+q.z*.46)/52,(q.y+q.z*.73)/52))
                if j>0:
                    a=start+i;b=start+(i+1)%n
                    self.faces.append([a-n,a,b,b-n])
                    self.slots.append(k)
        self.faces.append(list(range(first,first+n)))
        self.faces.append(list(range(start+n-1,start-1,-1)))
        self.slots.extend([k,k])
    def seam(self,k,r,*points):
        path=list(map(V,points));rings=[]
        v=V((0,0,1))
        if abs((path[1]-path[0]).normalized().dot(v))>.89:v=V((0,1,0))
        for i,p in enumerate(path):
            axis=(path[min(len(path)-1,i+1)]-path[max(0,i-1)]).normalized()
            u=axis.cross(v).normalized()
            v=u.cross(axis)
            rings.append([p+r*(cos(t*pi/4)*v+sin(t*pi/4)*u) for t in range(8)])
        self.stitch(rings,k)
    def loft(self,k,rows,n=28,wrinkle=0,power=.88,x=0):
        # Row is height, half-width, half-depth, fore/aft offset, optional lateral offset.
        rings=[]
        def curve(t):return math.copysign(abs(t)**power,t)
        for j,(h,w,d,z,*shift) in enumerate(rows):
            ring=[]
            for i in range(n):
                a=i*2*pi/n
                r=1+wrinkle*(.02*sin(a*4+h*.012)+.035*sin(h*.07+sin(a*3)*1.1))
                y=h+wrinkle*(5*sin(3*a-h*.031)+4*sin(a+h*.023))
                ring.append(V((x+(shift[0] if shift else 0)+r*w*curve(sin(a)),y,z+r*d*curve(cos(a)))))
            rings.append(ring)
        self.stitch(rings,k)
    def write(self,file,name):
        m=bpy.data.meshes.new(name)
        m.from_pydata(self.verts,[],self.faces)
        for p in palette:m.materials.append(p)
        for f,i in zip(m.polygons,self.slots):
            f.use_smooth=True;f.material_index=i
        assert not m.validate(verbose=True)
        m.update();m.calc_loop_triangles()
        print(name,len(self.verts),len(m.loop_triangles))
        file.write(struct.pack('<ii',len(self.verts),1))
        for v in m.vertices:
            assert v.normal.length>.99 and len(self.verts)<65536
            file.write(struct.pack('<6f',v.co.x,v.co.z,v.co.y,v.normal.x,v.normal.z,v.normal.y))
        for uv in self.uv:file.write(struct.pack('<ff',*uv))
        for k in range(len(palette)):
            triangles=[t for t in m.loop_triangles if t.material_index==k]
            file.write(struct.pack('<i',len(triangles)*3))
            for t in triangles:file.write(struct.pack('<3H',*reversed(t.vertices)))
        return m

def boot():
    g=Pattern()
    # Centre of the planted sole is the stamp anchor. Rubber tread blocks
    # leave a break under the instep. The ankle centre is 72 mm aft.
    for z in (-125,-99,-73,-47,3,29,55,81,107,133):
        for s in (-1,1):
            g.loft(6,[(0,21,9,z),(9,23,10,z)],n=8,power=.33,x=s*26)
    g.loft(6,[(7,57,146,0),(11,64,150,0),(26,65,151,0),(33,62,149,0)],power=.59)
    g.loft(7,[(29,63,150,0),(34,64,150,0),(37,63,148,0)],power=.59)
    g.loft(9,[(36,64,150,0),(40,65,151,0),(55,62,149,0),(60,59,146,0)],power=.59)
    g.loft(5,[(47,60,146,0),(71,61,142,1),(82,59,131,-2),(86,57,123,-6),
               (92,56,102,-21),(108,55,84,-37),(134,54,67,-51),(157,53,61,-64),(192,56,63,-67)],power=.74)
    g.loft(9,[(41,61,47,102),(62,61,43,104),(77,56,40,101),(84,50,35,97),(90,33,20,92)],power=.69)
    g.loft(9,[(152,55,63,-64),(165,59,67,-66),(187,61,67,-68),(198,58,64,-68)])
    g.loft(4,[(182,49,53,-68),(210,52,57,-68),(232,50,54,-68)])
    for side in (-1,1):
        g.seam(9,4,(side*31,86,77),(side*35,105,36),(side*33,133,5),(side*32,166,-10))
        for y,z in ((93,66),(105,43),(119,24),(138,8),(159,-3)):
            g.seam(8,6,(side*35,y-6,z-5),(side*32,y,z),(side*30,y+2,z+1))
            g.seam(7,2.8,(side*32,y,z),(0,y+11,z+2+side*2),(-side*31,y+14,z-15))
        g.seam(7,1.7,(side*45,83,75),(side*20,88,71),(0,90,71))
    return g

def lower():
    g=Pattern()
    g.loft(3,[(82,60,63,1),(103,68,69,2),(135,61,66,-3),(154,69,69,-2),
              (181,63,69,-3),(214,67,71,-6),(268,68,73,-7),(324,67,72,-4),
              (361,66,68,0),(414,67,70,1),(447,61,62,1)],wrinkle=1)
    g.loft(4,[(80,63,66,2),(93,68,69,2),(109,70,74,2),(118,66,69,2)],wrinkle=.45)
    g.seam(4,2.5,(59,103,25),(62,179,21),(65,265,20),(63,377,27))
    return g

def upper():
    g=Pattern()
    g.loft(3,[(-51,43,45,3),(-35,61,61,1),(-10,71,71,2),(18,75,75,0),(36,71,78,2),
              (55,80,85,-2),(78,72,82,-4),(132,78,94,-7),(223,84,98,-6),(324,91,108,-2),
              (403,94,103,-4),(452,90,92,0),(490,64,68,0)],wrinkle=.75)
    g.loft(4,[(-29,58,60,9),(-11,69,70,9),(25,71,74,9),(42,70,72,9)],wrinkle=.36)
    g.loft(4,[(156,17,53,9),(165,22,61,10),(278,21,61,10),(284,17,54,10)],x=71,power=.48)
    g.loft(3,[(241,23,64,10),(251,26,66,10),(281,22,65,10)],x=71,power=.48)
    g.seam(4,2,(56,53,55),(57,101,57),(63,162,57),(73,318,60))
    return g

def coat():
    g=Pattern()
    g.loft(0,[(-73,184,124,0),(-45,202,136,0),(-18,206,138,0),(38,203,138,1),
              (88,189,128,-3),(115,188,133,0),(144,182,125,0),(173,191,138,-4),
              (217,186,131,-2),(266,192,132,-2),(332,203,136,-1),(388,212,137,0),
              (452,217,128,1),(513,201,103,1),(554,123,94,2),(565,82,72,-1)],n=52,wrinkle=.6)
    g.loft(1,[(-81,189,124,0),(-69,196,131,0),(-53,199,135,0)],n=48,wrinkle=.25)
    g.loft(1,[(523,90,90,1),(562,104,100,3),(607,100,93,3),(619,95,87,3)])
    # Storm flap over the zip and brass hardware.
    rows=[(-71,122),(-38,135),(24,139),(84,127),(148,128),(184,137),(226,132),
          (307,136),(369,138),(441,132),(501,110),(561,94)]
    g.loft(1,[(h,20,13,z) for h,z in rows],power=.32,n=14)
    g.seam(2,3,*[(14,h,z+12) for h,z in rows])
    for h,z in rows[1::2]:
        g.seam(8,6,(-5,h,z+8),(-5,h,z+15),(-5,h,z+17))
    for s in (-1,1):
        g.loft(0,[(3,52,27,96),(12,63,34,96),(88,60,34,94),(138,56,30,95)],
               power=.65,x=99*s)
        g.loft(2,[(100,55,25,111),(109,60,29,108),(139,58,27,107),(146,54,25,102)],
               power=.63,x=99*s)
        g.seam(8,6,(91*s,117,128),(91*s,117,139))
        g.seam(1,4,(41*s,340,134),(102*s,334,125),(153*s,327,98),(198*s,324,42))
    return g

def hood():
    g=Pattern()
    g.loft(1,[(512,70,65,0),(586,79,79,3),(645,92,114,13),(700,90,107,10),(737,72,82,8),(753,43,50,6)])
    return g

with (base/'Test/Assets/Resources/Walker.bytes').open('wb') as f:
    shoe,shin,thigh,torso,cap=[make().write(f,make.__name__) for make in (boot,lower,upper,coat,hood)]

if 'preview' in sys.argv:
    # Offline fit check of the exact rest-pose transforms. Load the same
    # driver gloves the player uses, without touching their source data.
    from mathutils import Matrix as M
    def gear(f,name):
        nv,nk=struct.unpack('<ii',f.read(8))
        v=[]
        for key in range(nk):
            for i in range(nv):
                x,y,z=struct.unpack('<6f',f.read(24))[:3]
                if key==0:v.append(V((x,z,y)))
                elif key==1:v[i]=v[i].lerp(V((x,z,y)),.85)
        f.read(nv*8)
        tris=[];slots=[]
        for k in [5,9,7,8,0,1]:
            t=struct.unpack('<i',f.read(4))[0]//3
            tris.extend([tuple(reversed(struct.unpack('<3H',f.read(6)))) for i in range(t)])
            slots.extend([k]*t)
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata(v,[],tris)
        for m in palette:mesh.materials.append(m)
        for face,k in zip(mesh.polygons,slots):
            face.material_index=k;face.use_smooth=True
        mesh.update()
        return mesh
    with (base/'Test/Assets/Resources/Glove.bytes').open('rb') as f:
        glove,sleeve,upper=[gear(f,name) for name in ('glove','sleeve','upper')]
    def angle(x=0,y=0,z=0):
        return M.Rotation(math.radians(y),3,'Y')@M.Rotation(math.radians(x),3,'X')@M.Rotation(math.radians(z),3,'Z')
    def place(m,p,r,sign=1,stretch=1):
        o=bpy.data.objects.new(m.name,m);bpy.context.collection.objects.link(o)
        swap=M(((1,0,0),(0,0,1),(0,1,0)))
        o.matrix_world=M.Translation(swap@p)@(swap@r@M.Diagonal((sign,stretch,1))@swap).to_4x4()
    down=V((0,-1,0));forward=V((0,0,1))
    def look(f,u):
        f=f.normalized()
        x=u.cross(f).normalized()
        return M((x,f.cross(x),f)).transposed()
    pelvis=V((0,.961,-.325)); coat=angle(1.4)
    place(torso,pelvis,coat)
    for s in (-1,1):
        foot=V((s*.136,.002,-.116)); toe=angle(y=s*9)
        place(shoe,foot,toe,s)
        ankle=foot+toe@V((0,.105,-.072))
        hip=pelvis+V((s*.102,0,.031))
        d=(hip-ankle).length;axis=(hip-ankle).normalized()
        along=(.421**2-.441**2+d*d)/(2*d)
        pole=forward+toe@forward*.5
        knee=ankle+axis*along+(pole-pole.project(axis)).normalized()*math.sqrt(max(.0004,.421**2-along**2))
        for a,b,m,l in [(ankle,knee,shin,.421),(knee,hip,thigh,.441)]:
            place(m,a,look(forward-forward.project(b-a),b-a),s,(b-a).length/l)
        pivot=pelvis+coat@V((s*.201,.464,.008))
        elbow=pivot+coat@angle(9,0,s*13)@down*.313
        lower=coat@angle(-27,0,-s*2)
        wrist=elbow+lower@down*.305
        palm=lower@angle(93,s*12,s*8)
        place(glove,wrist-palm@V((s*.034,-.035,-.114)),palm,s)
        place(upper,elbow,look(pivot-elbow,coat@V((1,0,0))))
        place(sleeve,elbow,look(wrist-elbow,coat@V((1,0,0))))
    scene=bpy.context.scene
    scene.render.engine='CYCLES';scene.cycles.samples=4
    scene.render.resolution_x=960;scene.render.resolution_y=540
    scene.world=bpy.data.worlds.new('Fog');scene.world.color=(.35,.35,.35)
    bpy.ops.mesh.primitive_plane_add(size=10,location=(0,0,-.001))
    bpy.ops.object.light_add(type='AREA',location=(1,2,4))
    lamp=bpy.context.object;lamp.data.energy=250;lamp.data.size=3
    bpy.ops.object.camera_add(location=(0,0,1.65))
    cam=scene.camera=bpy.context.object
    cam.rotation_euler.x=math.radians(4)
    cam.data.lens=36/(2*math.tan(math.radians(39))*16/9)
    cam.data.clip_start=.022
    scene.render.filepath=str(base/'tools/art/walker-fit.png')
    bpy.ops.render.render(write_still=True)
