"""Cedar hide driving gloves. Run Blender --background --factory-startup --python tools/art/glove.py from repository root."""
import bpy, math, struct, pathlib
from mathutils import Vector as V
from math import pi, sin, cos

root=pathlib.Path(__file__).resolve().parents[2]
bpy.ops.wm.read_factory_settings(use_empty=True)
mats=[]
for name,hexcolor in [('Buckskin','C57940'),('Oiled welting','693923'),('Waxed thread','E5B773'),('Snap','D9A362'),('Twill','36565B'),('Ribs','263B3B')]:
    c=tuple((int(hexcolor[i:i+2],16)/255)**2.2 for i in range(0,6,2))+(1,)
    m=bpy.data.materials.new(name)
    m.diffuse_color=c
    m.use_nodes=True
    m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=c
    m.roughness=.55 if len(mats)<4 else .8
    if name=='Snap':m.metallic=.74
    mats.append(m)

class Form:
    def __init__(self):
        self.xyz=[];self.uv=[];self.faces=[];self.ids=[]
    def ring(self,j,n,k):
        for i in range(n):
            u=j+i;v=j+(i+1)%n
            self.faces.append([u-n,u,v,v-n]) # axis swap to Blender
            self.ids.append(k)
    def tube(self,points,k=0,n=14,b=(0,1,0),smooth=2,cloth=False):
        # Hermite sweeps in right hand space (x outward, y along rim, z away).
        p=[(*q,q[-1]) if len(q)==4 else q for q in points]
        a=[]
        for i in range(len(p)-1):
            m=[(c-d)*.5 for c,d in zip(p[i+1],p[max(i-1,0)])]
            v=[(c-d)*.5 for c,d in zip(p[min(i+2,len(p)-1)],p[i])]
            for j in range(smooth):
                r=j/smooth
                a.append([u*(1-r)**2*(1+2*r)+w*r*(1-r)**2+x*r*r*(3-2*r)-y*r*r*(1-r) for u,w,x,y in zip(p[i],m,p[i+1],v)])
        a.append(p[-1])
        line=[V(q[:3]) for q in a]
        arc=0
        for i,(pos,q) in enumerate(zip(line,a)):
            j=len(self.xyz)
            if i:arc+=(line[i]-line[i-1]).length
            t=(line[min(i+1,len(line)-1)]-line[max(0,i-1)]).normalized()
            side=V(b).cross(t).normalized()
            up=t.cross(side)
            for u in range(n):
                angle=2*pi*u/n
                dx=cos(angle)
                dy=sin(angle)
                wrinkle=1
                if cloth:
                    wrinkle+=.026*sin(angle*5+.024*arc)+.033*sin(arc*.165+1.25*sin(angle*2))+.017*cos(arc*.2+angle*3)
                offset=(side*dx*q[3]+up*dy*q[4])*wrinkle
                self.xyz.append((pos+offset)*.001)
                self.uv.append((u/n*round(2*pi*max(7,p[len(p)//2][3])/35),arc/35))
            if i:self.ring(j,n,k)
        j=len(self.xyz)-len(a)*n
        self.faces.extend([list(range(j,j+n)),list(range(len(self.xyz)-1,len(self.xyz)-n-1,-1))])
        self.ids.extend([k,k])
    def stitch(self,p,q,k=2,b=(0,1,0),step=5):
        p,q=V(p),V(q);count=max(1,round((q-p).length/step))
        for j in range(count):
            self.tube([(*p.lerp(q,(j+.12)/count),.52),(*p.lerp(q,(j+.83)/count),.52)],k,5,b,1)
    def mesh(self,name):
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata([(v.x,v.z,v.y) for v in self.xyz],[],self.faces)
        for m in mats:mesh.materials.append(m)
        for face,index in zip(mesh.polygons,self.ids):
            face.use_smooth=True;face.material_index=index
        mesh.update()
        mesh.calc_loop_triangles()
        assert not mesh.validate(verbose=True)
        return mesh

def hand(pose):
    g=Form()
    g.tube([(34,-39,-125,26,32),(34,-36,-104,28,35),(34,-29,-83,25,36),(34,-20,-62,23,40),(34,-10,-42,21,46),(33,-4,-23,19.5,48),(32,-2,-10,18,47),(31,0,1,15,43),(30,0,7,10,36),(30,0,9,4,24)],n=32)
    # Four fingers with individual knuckles. The index opens before the rest fold under.
    for i,y in enumerate([32,10,-11,-31]):
        r=[11.5,11.8,11.2,9.9][i]
        s=[.98,1,.97,.87][i]
        d=y*.13
        curves=[
           [(31,1),(27,15),(21,22),(15,26),(5,28),(-4,27),(-13*s,23),(-22*s,17),(-27*s,10),(-28*s,7),(-28*s,5)],
           [(31,1),(31,16),(31,26),(30,34),(28,43),(25,53),(22,61),(18,67),(15,73),(13,76),(12,78)],
           [(31,1),(27,13),(21,20),(13,23),(4,22),(-4,19),(-10,12),(-13,3),(-12,-4),(-11,-6),(-10,-8)]]
        which=1 if pose==1 or (pose==2 and i==0) else pose
        seq=[(33,y-4,-26,r*.84),(34,y-1,-10,r*1.065)]
        for j,((x,z),rf) in enumerate(zip(curves[which],[1.01,.96,1,.98,.91,.96,.9,.85,.68,.45,.18])):
            if pose==2 and not i:x=31
            seq.append((x-(2 if i==3 else 0),y+(d*j*.1 if which==1 else -i*.5),z*(.96 if pose==2 and not i else s),r*rf))
        g.tube(seq,n=16)
        # Dorsal pintucks follow finger bend. Dark compressed channels with warm raised seams.
        path=[]
        for j in range(1,11):
            dx=seq[j+1][0]-seq[j-1][0];dz=seq[j+1][2]-seq[j-1][2]
            x,h,z,w=seq[j]
            t=w/math.hypot(dx,dz)
            path.append((x+t*dz,h,z-t*dx,.56))
        g.tube(path,1,6)
    # Opposable thumb with palm pad and rounded cap.
    tips=[ [(-18,18,-28),(-25,26,-23),(-29,33,-15),(-30,41,-8),(-30,46,-5),(-30,49,-3)],
           [(-8,22,-38),(-10,34,-38),(-11,44,-36),(-12,53,-35),(-12,58,-35),(-12,61,-35)],
           [(-9,15,-27),(-15,15,-18),(-20,14,-9),(-22,12,-2),(-22,10,1),(-22,9,3)] ]
    g.tube([(34,-19,-71,17),(19,-12,-61,21),(8,0,-49,20),(-3,10,-36,16)]+[(*pos,r) for pos,r in zip(tips[pose],[14,13,12,10,7,3])],0,20,(0,0,1))
    # Rolled thumb seam follows the base into the joint.
    line=[(20,-18,-80),(8,-10,-70),(-4,0,-64),(-13,7,-48)]
    for p,r in zip(tips[pose][:4],[14,13,12,10]):
        line.append((p[0]-.68*r,p[1]-.16*r,p[2]-.69*r))
    g.tube([(*p,.95) for p in line],1,8,b=(0,1,0))
    # Turned-out gauntlet, strap and metal snap.
    g.tube([(34,-39,-128,32,38),(34,-38,-124,34,39),(34,-35,-113,31,37),(34,-32,-96,28,36),(34,-31,-92,27,35)],0,32)
    for zz,yy,rx,ry,k in [(-124,-38,34,39,1),(-105,-34,31,38,1),(-94,-31,28,36,1)]:
        g.tube([(34,yy,zz-1,rx,ry),(34,yy,zz,rx+1,ry+1),(34,yy,zz+1,rx,ry)],k,36,smooth=1)
    g.tube([(34,-36,-115,32,38),(34,-34,-111,32,39),(34,-31,-97,30,38),(34,-31,-94,28,36)],1,36)
    for zz,yy,rx,ry in [(-111,-34,32,39),(-98,-31,30,38)]:
        def arc(t):return (34+rx*cos(t),yy+ry*sin(t),zz)
        for j in range(39):
            g.tube([(*arc(j*.161),.57),(*arc(j*.161+.11),.57)],2,5,smooth=1)
    for k,r,h in [(1,10,0),(3,7,2),(1,2,3)]:
        g.tube([(63+h,-35,-104,r),(65+h,-35,-104,r*.93),(66+h,-35,-104,r*.48)],k,20,smooth=1)
    # Tapered three-line quilting over the back.
    for i in [-1,0,1]:
        p=(53,-21+i*13,-77);q=(54,-12+i*19,-27)
        g.tube([(*p,1),(57,-19+i*15,-63,1.35),(55,-14+i*17,-38,1.55),(*q,1)],1,8)
    return g

def sleeve():
    g=Form()
    g.tube([(0,0,-35,42),(0,0,-20,60),(0,0,25,63),(1,0,54,67),(-4,0,101,58),(2,0,138,60),(-4,0,167,54),(-6,0,186,58),(3,0,215,52),(5,0,229,54),(-3,0,243,51),(0,0,263,55),(0,0,271,46),(0,0,274,40)],4,32,smooth=4,cloth=True)
    g.tube([(0,0,259,39),(0,0,269,45),(0,0,285,43),(0,0,298,44),(0,0,305,40)],5,40)
    for i in range(40):
        def rib(r):return (r*cos(i*pi/20),r*sin(i*pi/20))
        g.tube([(*rib(44),270,1.7),(*rib(43),282,1.6),(*rib(44),297,1.6),(*rib(40),305,1.1)],4,6)
    return g

def shoulder():
    g=Form()
    g.tube([(0,0,-48,12),(0,0,-34,48),(0,0,0,61),(0,0,40,62),(0,0,60,67),(0,0,99,63),(0,0,133,69),(0,0,180,73),(0,0,259,75),(0,0,306,61),(0,0,340,20)],4,26,smooth=3,cloth=True)
    return g

def export(f,name,forms):
    gs=[g.mesh(name+str(i)) for i,g in enumerate(forms)]
    obj=bpy.data.objects.new(name,gs[0])
    bpy.context.collection.objects.link(obj)
    if len(gs)>1:
        obj.shape_key_add(name="Grip")
        for i in range(1,len(gs)):
            key=obj.shape_key_add(name=["Grip","Release","Press"][i])
            key.value=0
            for q,v in zip(key.data,gs[i].vertices):q.co=v.co
    vc=len(gs[0].vertices)
    print(name,vc,'vertices',len(gs[0].loop_triangles),'triangles')
    f.write(struct.pack('<ii',vc,len(gs)))
    for i,g in enumerate(gs):
        assert len(g.vertices)==vc
        for v in g.vertices:
            assert v.normal.length>.99
            f.write(struct.pack('<ffffff',v.co.x,v.co.z,v.co.y,v.normal.x,v.normal.z,v.normal.y))
    for uv in forms[0].uv:f.write(struct.pack('<ff',*uv))
    for k in range(len(mats)):
        faces=[tuple(reversed(t.vertices)) for t in gs[0].loop_triangles if t.material_index==k]
        f.write(struct.pack('<i',len(faces)*3))
        for face in faces:f.write(struct.pack('<HHH',*face))
    return obj

with (root/'Test/Assets/Resources/Glove.bytes').open('wb') as f:
    handobj=export(f,"Cedar",[hand(i) for i in range(3)])
    sleeveobj=export(f,"Twill",[sleeve()])
    upper=export(f,"Jacket",[shoulder()]);upper.hide_render=True
sleeveobj.location=(.034,-.42,-.039)
# Studio closeup, grip and press. Proxy wheel for contact inspection only.
bpy.ops.mesh.primitive_torus_add(major_radius=.177,minor_radius=.017,location=(-.177,0,0),rotation=(pi/2,0,0),major_segments=72,minor_segments=24)
wheel=bpy.context.object;wheel.data.materials.append(mats[5])
scene=bpy.context.scene
scene.world=bpy.data.worlds.new('Overcast')
scene.world.color=(.4,.4,.4)
scene.render.engine='CYCLES';scene.cycles.samples=3
scene.render.resolution_x=512;scene.render.resolution_y=512
bpy.ops.object.light_add(type='AREA',location=(-.13,-.25,.33))
light=bpy.context.object
light.data.energy=4;light.data.shape='DISK';light.data.size=.42
light.rotation_euler=(-light.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(-.177,-.656,.092))
cam=scene.camera=bpy.context.object
cam.data.lens=78
cam.data.clip_start=.01
for i,pos in enumerate([(-.177,-.656,.092),(.54,.27,.38),(.5,.4,.3)]):
    cam.location=pos
    if i==2:
        wheel.hide_render=True;handobj.data.shape_keys.key_blocks["Press"].value=1
    cam.rotation_euler=(V((.01,-.04,-.03))-cam.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=str(root/f'tools/art/glove{i}.png')
    bpy.ops.render.render(write_still=True)

