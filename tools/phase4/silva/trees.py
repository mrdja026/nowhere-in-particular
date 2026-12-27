"""Blender batch build from the checkout root. Coordinates baked Y-up in metres."""
import bpy, random, math, struct, pathlib
from mathutils import Vector as V
from math import sin,cos,pi
root=pathlib.Path("Test/Assets/Resources/Silva")
R=random.uniform
verts=[]; faces=[]
Y=V((0,1,0))
def polar(t): return V((cos(t),0,sin(t)))
def add(p,n,u,v):
    verts.append((*p,*n.normalized(),u,v))
def quad(a,b,c,d,slot):
    faces.extend([(a,b,c,slot),(c,d,a,slot)])
def wood(a,b,r,s,n=5,v=0):
    h=(b-a).normalized()
    x=h.cross(V((0,0,1))).normalized();z=h.cross(x)
    for i in range(n+1):
        t=2*pi*i/n
        N=x*cos(t)+z*sin(t)
        add(a+r*N,N,i/n,v)
        add(b+s*N,N,i/n,v+(a-b).length*.5)
        k=len(verts)-4
        if i:quad(k,k+2,k+3,k+1,0)
def frond(a,b,x,t,slot,curve=0):
    # Rounded vertex normals avoid the bright and black strips of planar lighting.
    L=x.normalized();f=(b-a).normalized()
    for q in ([0,.51,1] if curve else [0,1]):
        p=a.lerp(b,q)+Y*(curve*q*(1-q)*4)
        for s in [-1,1]:
            n=Y*.72+f*(.36+q*.41)+.44*L*s
            add(p+x*s,n,.25+.5*(t%2)+s*.248,.502-.5*(t//2)+q*.496)
        k=len(verts)-4
        if q:quad(k,k+1,k+3,k+2,slot)
def publish(name,m):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata([a[:3] for a in verts],[],[f[:3] for f in faces])
    assert not mesh.validate(),name
    mesh.update()
    assert all(p.area>0 for p in mesh.polygons)
    print(name,len(verts),len(faces))
    with (root/(name+".bytes")).open("wb") as out:
        out.write(struct.pack("<3i",len(verts),len(faces),m))
        for a in verts:out.write(struct.pack("<8f",*a))
        for a in faces:out.write(struct.pack("<4i",*a))
    verts.clear();faces.clear()
for id,name in enumerate(["Spruce","Hemlock","Pine","Ridge","Snag"]):
    random.seed(808+id)
    H=[15,19,17,16,9][id];base=[.13,.31,.52,.21,.93][id]
    near=id!=3
    def axis(y):return Y*y+V((.019*y+sin(y*.68)*.051,0,.018*y*cos(.21*y)))
    def radius(y):return (.255+.06*id%0.15)*max(.055,1-y/H)**.81+.17*max(0,1-y)**1.5
    levels=[-.41,0,.45,1.8,H*.29,H*.53,H*.77,H] if near else [-.66,H*.5,H]
    for a,b in zip(levels,levels[1:]):wood(axis(a),axis(b),radius(a),radius(b),10 if near else 4,a*.5)
    if near:
        for i in range(7):
            f=polar(i*.91)
            wood(f*.21+Y*R(.25,.62),f*R(.58,1.03)-Y*.42,.164,.044,5)
        for i in range(11 if id!=4 else 24):
            y=R(1,base*H)
            a=axis(y); f=polar(i*2.41); b=a+f*R(.31,1.26)+Y*R(-.63,.16)
            wood(a,b,.061,.01,4)
    if id!=4:
        count=[93,106,76,52][id]
        for i in range(count):
            q=i/count
            y=H*(base+q*(1-base))+R(-.19,.19)
            a=axis(y)
            t=i*2.397+R(-.45,.45)
            f=polar(t);right=polar(t+pi/2)
            size=[3.25,3.8,4.1,3.14][id]*(1-q)**[.66,.61,.39,.62][id]*R(.54,1.19)
            b=a+f*size+Y*size*(R(-.48,.07)+[.08,-.04,.36,.04][id]+.64*q*q)
            if near and size>1:
                wood(a,a.lerp(b,.74),.052,.009,3)
            frond(a,b,(right+Y*R(-.62,.62))*size*(.36 if near else .59),id%2,1,-.09*size if near else 0)
            if near or i%2==1:
                frond(a.lerp(b,.12),b+Y*.14,(right*R(-.65,.65)+Y)*size*(.31 if near else .47),id%2,1)
            if near and size>1:
                for s in [-1,1]:
                    c=a.lerp(b,R(.19,.43))
                    d=c+size*(f*.46+right*s*R(.18,.39)+Y*R(-.39,.21))
                    frond(c,d,(Y+right*R(-1,1))*size*.21,id%2,1)
        for j in range(3): frond(axis(H-1.32),axis(H+.36),polar(j*2.17)*.41,id%2,1)
    publish(name,1 if id==4 else 2)
for i in range(13):
    d=polar(2.4*i)
    frond(-Y*.04,d*R(.28,.76)+Y*R(.08,.65),d.cross(Y)*.12,2,0,.23)
publish("Fern",1)
for i in range(4):
    d=polar(2.4*i)
    frond(-Y*.031+d*.1,d*.15+Y*R(.26,.53),d.cross(Y)*.26,3,0)
publish("Bent",1)
a=V((-1.6,0,0));b=V((1.6,0,0))
wood(a,b,.175,.116,9)
for i in range(8):
    p=a.lerp(b,R(.1,.89))
    wood(p,p+V((.19,R(.14,.43),R(-.51,.51))),.058,.012,4)
for p,sign,r in [(a,-1,.175),(b,1,.116)]:
    wood(p,p+V((sign*.008,0,0)),r,.001,9)
publish("Deadfall",1)
# Angular bedded joint blocks with rounded erosion on the top arris.
for name in ["Joint","Shelf"]:
    n=9
    rad=[R(.68,1.02) for i in range(n)]
    for level,(y,w) in enumerate([(-.89,.61),(-.43,.92),(.33,1),(.62,.84),(.76,.63),(.81,.002)]):
        ring=[]
        for i in range(n):
            p=polar(i*2*pi/n)*rad[i]*w*R(.9,1.09)
            p.y=y+R(-.064,.064)+p.x*.21
            p.z*=.86 if name=="Joint" else .71
            ring.append(p)
        if level:
            for i in range(n):
                points=(last[i-1],ring[i-1],ring[i],last[i])
                normal=(points[1]-points[0]).cross(points[2]-points[0]).normalized()
                k=len(verts)
                for p in points:add(p,normal+p*.82,p.x+p.z*.39,p.z*.89+p.y)
                quad(k,k+1,k+2,k+3,0)
        last=ring
    publish(name,1)
