"""Blender --background --factory-startup --python-exit-code 1 -P porter.py [-- preview]
Rack, mount hardware, hard case, field duffel and bedroll. Author in the
vehicle frame (+Y up, +Z forward), millimetres. Export ReadCoach records.
"""
import bpy, sys, struct, hashlib, json, random
from math import pi, sin, cos, exp, atan2, copysign
from mathutils import Vector as V
from pathlib import Path
from collections import defaultdict
root = Path(__file__).resolve().parents[3]
res = root/'Test/Assets/Resources'
asset = res/'Porter/Carrier.bytes'
proof = root/'evidence/phase41/porter'
proof.mkdir(parents=True,exist_ok=True)
asset.parent.mkdir(parents=True,exist_ok=True)
steel, nickel, foot = '373C3Fs','ADABA0m','1D2022t'
case, web, leather = '8B8167p','403934f','955E3At'
duck, roll, welt = 'AE7549f','73816Af','D0B88Ef'
rng = random.Random(8062)
parts = defaultdict(list)
preview = 'preview' in sys.argv
snow, records = [], []
stream = bytearray()

def unit(p):
    return V(p).normalized()

def triangle(m, a, b, c, ns=None, uv=None):
    pts = list(map(V,(a,b,c)))
    n = (pts[1]-pts[0]).cross(pts[2]-pts[0])
    if n.length < 1.e-4:
        return
    n.normalize()
    if not ns:
        ns = [n]*3
    if not uv:
        k = max(range(3),key=lambda j:abs(n[j]))
        # CoachFinish uses millimetre UV scale 400 for textile, 125 for trim.
        size = 400 if m[-1]=='f' else 125
        uv = [(v[(k+1)%3]/size,v[(k+2)%3]/size) for v in pts]
    parts[m].append(list(zip(pts,ns,uv)))

def stitch(m, rows, normals=None, uvs=None, close=True):
    for i in range(1,len(rows)):
        for j in range(0 if close else 1,len(rows[i])):
            a,b,c,d = (i-1,j-1),(i-1,j),(i,j),(i,j-1)
            for tri in ((a,b,c),(a,c,d)):
                def sample(grid):
                    return [grid[u][v] for u,v in tri] if grid else None
                triangle(m(j) if callable(m) else m,*sample(rows),sample(normals),sample(uvs))

def roundrect(w,d,r,steps=3):
    pts = []
    for q,(x,z) in enumerate(((1,1),(-1,1),(-1,-1),(1,-1))):
        for j in range(steps+1):
            a=(q+j/steps)*pi*.5
            pts.append((x*(w/2-r)+r*cos(a), z*(d/2-r)+r*sin(a)))
    return pts

def block(m,x,y,z,w,h,d,r=1,n=1):
    # Clockwise viewed from above. For outward side normals build top first.
    r=min(r,w*.45,h*.45,d*.45)
    chamfer=min(.6*r,h*.18,4)
    rows=[[(x+u,y+t,z+v) for u,v in roundrect(w-2*o,d-2*o,r-o,n)]
          for t,o in ((h/2,chamfer),(h/2-chamfer,0),(-h/2+chamfer,0),(-h/2,chamfer))]
    stitch(m,rows)
    for i in range(len(rows[0])):
        triangle(m,(x,y+h/2,z),rows[0][i],rows[0][i-1])
        triangle(m,(x,y-h/2,z),rows[-1][i-1],rows[-1][i])

def tube(m, path, radius, guide=(0,1,0), sides=8, closed=False, width=None):
    # Parallel guide for planar sweeps. A rectangular section produces webbing.
    path=list(map(V,path))
    rows, normals = [], []
    for i,p in enumerate(path):
        p0=path[i-1] if i or closed else p
        p1=path[(i+1)%len(path)] if i+1<len(path) or closed else p
        tangent=unit(unit(p-p0)+unit(p1-p))
        v=unit(tangent.cross(V(guide)))
        u=unit(v.cross(tangent))
        if width:
            rows.append([p+width*.5*a*u+radius*b*v for a,b in [(1,1),(-1,1),(-1,-1),(1,-1)]])
        else:
            nn=[cos(2*pi*j/sides)*u+sin(2*pi*j/sides)*v for j in range(sides)]
            normals.append(nn)
            rows.append([p+radius*d for d in nn])
    if closed:
        rows.append(rows[0])
        if normals: normals.append(normals[0])
    else:
        for j in range(len(rows[0])):
            triangle(m,path[0],rows[0][j],rows[0][j-1])
            triangle(m,path[-1],rows[-1][j-1],rows[-1][j])
    stitch(m,rows,normals)

def lock(x,y,z,scale=1):
    tube(nickel,[(x+u*scale,y+v*scale,z) for u,v in roundrect(51,48,8,2)],3.6*scale,(0,0,1),6,True)
    tube(nickel,[(x-25*scale,y,z-2),(x+25*scale,y,z-2)],4*scale,(0,0,1),6)
    block(web,x,y-11*scale,z-6,27*scale,24*scale,5)

def gradient(q,offset):
    return copysign(abs(q)**offset,q)

def bundle(m,cx,cy,cz,w,h,d,straps,bed=False):
    # Sewn cross sections. Small creases fan out from cinched waistlines,
    # the fabric slumps under gravity, and the bottom rests on the rack.
    N,K=(45,30) if bed else (49,36)
    def sample(x,a):
        f=(x-cx)*2/w
        t=abs(f)
        y=gradient(cos(a),.91 if bed else .76)
        z=gradient(sin(a),.95 if bed else .72)
        strap=min(abs(s-x) for s in straps)
        wrinkle=.5*sin(8*a+7*f)+.32*sin(13*a-15*f)+.18*sin(19*a+21*f)
        crease=(12 if bed else 17)*exp(-(strap/31)**2)
        end=(18 if bed else 39)*t**12
        tuck=.8*sin(14*a+f*3)+.2*sin(12*a-f*42)
        # Shallow puckers near the ends with sharper diagonal folds leading
        # away from the webbing. Leave land between folds for the weave.
        ripple=(3 if bed else 6)*wrinkle+7*tuck*t**6
        ripple+=4*sin(6*f+5*a)+3*cos(5*a+8*f)
        for dx,alpha,slope in ((.38,-.77,1.68),(-.40,-1.65,-1.32),(.63,1.17,-1.4),
                (-.79,.39,1.86),(.24,-2.05,.88),(-.54,-.42,-1.15),(-.73,-.81,2.3)):
            line=sin(.5*(a-alpha-slope*(f-dx)))
            ripple-=(9 if bed else 17)*exp(-(line/.083)**2-((f-dx)/.227)**2)
        deform=ripple*(1-exp(-(strap/24)**2))-crease-end
        sag=5*sin(8*f+.4)-8*(1-t*t)
        return V((x+8*sin(5*a+f*4)*t**9,max(2107,cy+(h/2+deform)*y+sag),
                  cz+(d/2+deform)*z+6*cos(9*f)))
    xs=sorted(set([cx-w*.5+w*j/(N-1) for j in range(N)]+[x+k for x in straps for k in (-19,0,19)]))
    rows, normals, uvs = [], [], []
    for x in xs:
        angles=[2*pi*k/K for k in range(K+1)]
        row=[sample(x,a) for a in angles]
        normal=[unit((sample(x,a+.01)-sample(x,a-.01)).cross(sample(x+.2,a)-sample(x-.2,a))) for a in angles]
        rows.append(row)
        normals.append(normal)
        uvs.append([((x-cx)/400,a*(h+d)/1600) for a in angles])
    stitch(m if bed else lambda j: leather if 11<=j<=26 else m,rows,normals,uvs,False)
    for i,s in ((0,-1),(-1,1)):
        end=rows[i]
        center=V((xs[i]+s*11,cy,cz))
        lip=[v.lerp(center,.2)+V((s*9,0,0)) for v in end]
        stitch(m,[end,lip] if s==1 else [lip,end],close=False)
        for j in range(1,K+1):
            triangle(m,center,*([lip[j-1],lip[j]] if s==1 else [lip[j],lip[j-1]]))
        tube(web if not bed else leather,end[:-1],4.4,(1,0,0),5,True)
        if bed:
            tube(web,[(xs[i]+s*19,cy+(11+5*a)*cos(a),cz+(11+5*a)*sin(a)) for a in [k*.32 for k in range(71)]],
                 5,(1,0,0),6)
        else:
            tube(leather,[(xs[i]+s*18,cy+49,cz-88),(xs[i]+s*47,cy+70,cz-55),
                          (xs[i]+s*49,cy+75,cz+50),(xs[i]+s*18,cy+49,cz+88)],7,(0,1,0),7)
    # Long rolled seam and rain flap. Winding maps +Y to the top.
    for a in ((-.74,) if bed else (-.37,-.26,-1.744,1.744)):
        tube(web if not bed else leather,[sample(cx-w*.5+w*j/(N-1),a) for j in range(N)],3.3,(0,1,0),5)
    if not bed:
        # Twin zipper sliders and small pull tails.
        for dx in (66,88):
            x=cx+dx
            p=sample(x,-.315)+V((0,4,-2))
            block(nickel,*p,14,13,29,2)
            tube(leather,[p,p+V((0,11,-11)),p+V((19,8,-44)),p+V((29,0,-56))],
                 2.2,(1,0,0),width=11)
    for x in straps:
        path=[]
        for j in range(33):
            a=(j-16)*pi/24
            point=sample(x,a)
            point.x=x
            point+=V((0,5*cos(a),5*sin(a)))
            path.append(point)
        path=[(x,2094,cz-d*.38),(x,2150,cz-d*.47)]+path+[(x,2150,cz+d*.47),(x,2094,cz+d*.38)]
        tube(web,path,3.6,(1,0,0),width=37)
        lock(x,cy+6,cz-d/2+1)
    if not bed:
        # A folded grab loop secured to the two cinching straps.
        pts=[]
        for i in range(17):
            t=i/16
            x=straps[0]+t*(straps[1]-straps[0])
            point=sample(x,-1.26)
            point.z-=12+32*sin(pi*t)
            point.y-=33*sin(pi*t)
            pts.append(point)
        tube(leather,pts,3.5,(0,1,0),width=23)
        for t in (pts[0],pts[-1]):
            tube(nickel,[t,t+V((0,0,-6))],4.8,(0,1,0),7)
        tube(web,pts[5:12],15,(0,1,0),8)

def basket():
    for z in (-1720,-770,190):
        block(steel,0,2064,z,1500,26,54,6)
        for s in (-1,1):
            x=s*700
            block(foot,x,2017,z,94,24,146,15,2)
            block(steel,x,2039,z,69,34,93,10)
            for a in (-1,1):
                tube(nickel,[(x,2028,z+a*57),(x,2035,z+a*57)],7.5,(1,0,0),6)
    for i in range(-5,6):
        block(steel,i*133,2092,-759.5,46,31,2275,6)
    for y,r in ((2094,16),(2222,13)):
        tube(steel,[(x,y,z-759.5) for x,z in roundrect(1476,2291,112,5)],r,sides=10,closed=True)
    for s in (-1,1):
        for z in (-1720,-1260,-770,-281,190):
            tube(steel,[(738*s,2094,z),(738*s,2222,z+(-43 if z>-770 else 43))],9,(1,0,0))
        for z in (-1905,386):
            tube(steel,[(583*s,2094,z),(539*s,2222,z)],10,(0,0,1))
            tube(steel,[(87*s,2094,z),(87*s,2222,z)],9,(0,0,1))
    for z in (-1804,-1305,-944,-525):
        block(steel,0,2098,z,1460,16,27,4)
    # Wind deflector and rivets.
    block(foot,0,2160,383,1090,131,10,4)
    for x in (-486,-91,91,486):
        tube(nickel,[(x,2190,388),(x,2190,393)],6)

def trunk():
    x,z=357,-1545
    block(case,x,2227,z,575,238,484,37,4)
    block(foot,x,2343,z,590,15,497,37,4)
    block(case,x,2377,z,589,60,495,36,4)
    for s in (-1,1):
        # Folded lid hinge, retainer and corner rivets.
        block(steel,x+s*161,2343,z+253,102,63,11,4)
        tube(nickel,[(x+s*161-57,2343,z+261),(x+s*161+57,2343,z+261)],7.4)
        for t in (-1,1):
            a,b=x+s*252,z+t*206
            block(foot,a,2135,b,92,51,96,32,3)
            block(foot,a,2382,b,90,56,97,31,3)
            block(case,a,2249,b,83,178,85,31,3)
            tube(nickel,[(a,2381,b+t*51),(a,2381,b+t*47)],5.6,(0,1,0),7)
        for k in (62,208):
            block(case,x+k*s,2411,z,24,13,400,7)
        for k in (79,175):
            block(case,x+285*s,2253,z-k+112,20,154,21,6)
        for k in (111,215):
            block(case,x+k*s,2249,z-241,21,169,19,6)
        # Double cam latches with recessed catches and brass hinge pins.
        a=x+170*s
        block(foot,a,2324,z-254,64,111,28,7)
        block(steel,a,2328,z-273,47,72,17,5)
        for y in (2308,2358):
            tube(nickel,[(a-28,y,z-280),(a+28,y,z-280)],6)
        block(foot,x+s*82,2266,z-257,34,42,37,7)
        path=[(x+s*121,2090,z-289),(x+s*121,2395,z-260),(x+s*121,2411,z-239),
              (x+s*121,2411,z+239),(x+s*121,2395,z+260),(x+s*121,2090,z+289)]
        tube(leather,path,3.8,(1,0,0),width=32)
    tube(foot,[(x-82,2266,z-265),(x-82,2213,z-276),(x-72,2200,z-280),
              (x+72,2200,z-280),(x+82,2213,z-276),(x+82,2266,z-265)],11,(0,0,1),8)
    block(steel,x,2351,z-253,88,30,7,3)
    block(welt,x-7,2351,z-258,62,16,3)
    # Local wear chips around frequently contacted edges.
    for i in range(40):
        a = x+rng.uniform(-236,236)
        b = z-rng.uniform(247.7,248.2)
        y = rng.choice((2356,2400))+rng.uniform(-2,2)
        triangle(welt,(a,y,b),(a+rng.uniform(6,19),y+1,b),(a+5,y-2,b))
def colour(tag):
    return tuple((int(tag[i:i+2],16)/255)**2.2 for i in (0,2,4))

def save(id,pivot=(0,0,0),snow_surface=False):
    count = sum(map(len,parts.values()))
    stream.extend(struct.pack('<16s3fi',id.encode(),*pivot,len(parts)))
    print(id,count,len(parts))
    records.append({'id':id,'triangles':count,'slots':list(parts),'pivot_mm':pivot})
    for m,faces in parts.items():
        stream.extend(struct.pack('<7si',m.encode(),len(faces)*3))
        for face in faces:
            for p,n,uv in face:
                stream.extend(struct.pack('<8f',*(p-V(pivot)),*n,*uv))
            if snow_surface:
                a,b,c=[v[0] for v in face]
                n=unit((b-a).cross(c-a))
                if n.y>.64 and min(a.y,b.y,c.y)>2110:
                    snow.append([(p+V((0,4,0)),nn,(p.x*.00061,p.z*.00061)) for p,nn,uv in face])
        if preview and id!='Porter snow':
            # Unity Y-up to Blender Z-up, preserving triangle winding.
            mesh=bpy.data.meshes.new(m)
            mesh.from_pydata([(p.x*.001,-p.z*.001,p.y*.001) for face in faces for p,n,uv in face],[],
                             [(j,j+1,j+2) for j in range(0,3*len(faces),3)])
            mesh.update()
            mesh.normals_split_custom_set_from_vertices([(n.x,-n.z,n.y) for face in faces for p,n,uv in face])
            mat=bpy.data.materials.new(m)
            if not mat.node_tree: mat.use_nodes=True
            bsdf=mat.node_tree.nodes.get('Principled BSDF')
            bsdf.inputs['Base Color'].default_value=(*colour(m),1)
            bsdf.inputs['Roughness'].default_value={'s':.41,'m':.29,'p':.48}.get(m[-1],.77)
            bsdf.inputs['Metallic'].default_value={'s':.56,'m':.76}.get(m[-1],0)
            mesh.materials.append(mat)
            bpy.context.collection.objects.link(bpy.data.objects.new(m,mesh))
    parts.clear()

def render():
    scene=bpy.context.scene
    scene.render.engine='CYCLES'
    scene.cycles.samples=5
    scene.cycles.use_denoising=True
    scene.render.resolution_x,scene.render.resolution_y=1120,760
    scene.render.resolution_percentage=100
    world=scene.world.node_tree.nodes.get('Background')
    world.inputs[0].default_value=(.42,.49,.56,1)
    world.inputs[1].default_value=.74
    bpy.ops.object.light_add(type='AREA',location=(2.1,2,4.8))
    lamp=bpy.context.object
    lamp.data.energy=235
    lamp.data.size=2.0
    lamp.rotation_euler=(V((0,.7,2.3))-lamp.location).to_track_quat('-Z','Y').to_euler()
    bpy.ops.object.camera_add(location=(-1.3,4.5,3.5))
    cam=bpy.context.object
    scene.camera=cam
    for name,position,target,lens in [('rack',(-1.9,4.56,3.9),(0,1,2.12),58),
                                      ('rear',(.4,4.28,2.86),(0,1.47,2.28),56)]:
        cam.location=position
        cam.rotation_euler=(V(target)-cam.location).to_track_quat('-Z','Y').to_euler()
        cam.data.lens=lens
        scene.render.filepath=str(proof/(name+'.png'))
        bpy.ops.render.render(write_still=True)

if preview:
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete()
basket()
trunk()
bundle(duck,-318,2282,-1550,674,355,471,(-511,-136))
bundle(roll,-20,2254,-740,1098,300,332,(-374,345),True)
save('Porter',snow_surface=True)
# The free webbing tab pivots about the compression buckle. The load remains fixed.
tube(web,[(-511,2283,-1801),(-511,2255,-1816),(-506,2210,-1825),
          (-503,2169,-1820),(-493,2143,-1825)],2.6,(1,0,0),width=29)
save('Porter tab',(-511,2283,-1801))
parts['FFFFFFu']=snow
save('Porter snow')
asset.write_bytes(stream)
def digest(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()
files=[asset,*sorted((res/'Coach').glob('Twill*.png')),*sorted((res/'Coach').glob('Hide*.png')),
       *sorted((root/'evidence/phase4/coach/src01').glob('*.jpg'))]
report={'records':records,'sha256':{p.relative_to(root).as_posix():digest(p) for p in files}}
(proof/'mesh.json').write_text(json.dumps(report,indent=2)+'\n')
if preview:
    render()
