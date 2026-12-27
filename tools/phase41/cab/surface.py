"""Procedural surface maps for the authored cab UV layout. Python + NumPy.
No raster inputs. Generate height fields, baked contact shadows and RGB dye.
"""
from pathlib import Path
import numpy as np
import zlib, struct
root=Path(__file__).resolve().parents[3]
target=root/'Test/Assets/Resources/ArtisanCab'
rng=np.random.default_rng(42879)
H,W=1024,2048

def png(name,rgb):
    def block(tag,data):
        return struct.pack('>I',len(data))+tag+data+struct.pack('>I',zlib.crc32(tag+data))
    rows=b''.join(b'\0'+row.tobytes() for row in rgb[::-1].astype(np.uint8))
    (target/name).write_bytes(b'\x89PNG\r\n\x1a\n'+
        block(b'IHDR',struct.pack('>2I5B',W,H,8,2,0,0,0))+
        block(b'IDAT',zlib.compress(rows,8))+block(b'IEND',b''))

def noise(sx,sy):
    # Independent value-noise octaves ranging from pitting to broad smudges.
    h,w=H//sy+2,W//sx+2
    field=rng.standard_normal((h,w),dtype=np.float32)
    u=np.arange(W,dtype='f')/sx
    v=np.arange(H,dtype='f')/sy
    i,j=u.astype('i'),v.astype('i')
    u,v=u%1,v%1
    f=field[:,i]*(1-u)+field[:,i+1]*u
    return f[j]*(1-v[:,None])+f[j+1]*v[:,None]

fine=noise(1,1)
mid=noise(5,4)
stain=noise(19,31)*.65+noise(55,48)*.8
brush=noise(17,1)
value=212+6*fine+7*mid+6*stain+4*brush
height=.035*fine+.06*mid+.028*brush
dust=np.zeros_like(value)
scuffs=np.zeros_like(value)
edge=np.zeros_like(value)
U,V=np.meshgrid(np.arange(W,dtype='f'),np.arange(H,dtype='f'))

def region(l,b,r,t,cx,cy,sx,sy):
    global x,y,S
    S=np.s_[b:t,l:r]
    x,y=(U[S]-cx)/sx,(V[S]-cy)/sy

def groove(d,width=3,amount=1):
    w=np.exp(-abs(d)/width)
    edge[S]=np.maximum(edge[S],amount*w)
    dust[S]+=w*.42*amount

def shadow(d,width=6,strength=.35):
    dust[S]+=strength*np.exp(-abs(d)/width)

def box(cx,cy,w,h,r):
    qx=abs(x-cx)-w*.5+r
    qy=abs(y-cy)-h*.5+r
    return np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)-r

region(0,0,W,605,1024,24,1.17,1.15)
y+=945
for cx in (-711,724):
    groove(box(cx,1180,140,159,21),3)
    shadow(np.hypot(x-cx,y-1229)-52,11,.5)
    for j in range(5):shadow(box(cx,1117+10*j,79+5*j,6,2),3,.65)
for cx in (-568,-281):groove(box(cx,1143,115,62,12))
for cx,cy,r in ((-519,1325,74),(-323,1325,66),(-420,1371,39),(-148,1135,39),(-60,1139,36)):
    d=np.hypot(x-cx,y-cy)-r
    shadow(d,13,.59)
    groove(d+6,2,.72)
for i in range(4):
    d=box(-93+i*78,1246,61,94,8)
    shadow(d,7,.51)
    groove(d+5,1.8,.83)
for shape in ((-420,1313,401,212,21),(24,1245,321,109,10),(21,1138,341,99,12),
              (452,1182,363,155,8),(79,1145,180,54,5)):
    d=box(*shape)
    shadow(d,7,.28)
    groove(d,2)
shadow(y-1276,16,.42)
groove(y-1092,3)
groove(y-1082,3)
for cx in (-778,-605,-225,206,642,779):shadow(np.hypot(x-cx,y-1103)-4,4,.67)
# Wheel slot. Abrasion around the punched openings, turned machining lines
# on the hub, stains on the thumb returns.
region(0,605,630,H,343,906,1.7,1.7)
rad=np.hypot(x,y)
groove(rad-48,2)
shadow(rad-37,4)
value[S]+=np.where(rad<50,np.sin(4*rad)*13,brush[S]*7)
height[S]+=np.where(rad<50,.16*np.sin(4*rad),.035*brush[S])
for i in range(6):
    a=i*np.pi/3
    shadow(np.hypot(x-41.8*np.cos(a),y-41.8*np.sin(a))-4,2,.55)
for a in np.deg2rad((100,-100,180)):
    for r,b in ((70,9.3),(101,8.45),(131,7.1)):
        d=np.hypot(x+r*np.sin(a),y-r*np.cos(a))-b
        groove(d-1.2,1.6,.83)
        shadow(d,3,.3)
    shadow(rad-154,5,.2)
region(630,605,845,H,730,844,2,2)
rad=np.hypot(x,y)
value[S]+=np.sin(rad*2.3)*17
height[S]+=.16*np.sin(rad*2.3)
region(845,605,1580,H,1200,657,2,2)
groove(box(0,73,333,128,14),2,1.2)
shadow(box(0,36,222,38,4),6,.65)
shadow(box(0,101,276,19,6),16,.29)
for cx in (-144,144):shadow(box(cx,102,34,37,7),6,.55)
region(1580,605,W,H,1810,818,7,7)
groove(box(0,0,34,38,4),1.2,.83)
shadow(box(0,12,25,6,1),1.3,.6)
for i in range(4):shadow(y+15-4*i,1,.38)
# Uneven rubbed highlights, chips to dark primer and stray scratches.
wear=edge*(.37*stain+.74*mid+.39*fine)
for _ in range(3900):
    l,b=int(rng.integers(W-36)),int(rng.integers(H-36))
    S=np.s_[b:b+36,l:l+36]
    a=rng.uniform(-np.pi,np.pi)
    dx,dy=U[S]-l-18,V[S]-b-18
    line=(dx*np.cos(a)-dy*np.sin(a))/rng.uniform(2,14)
    off=(dx*np.sin(a)+dy*np.cos(a))/rng.uniform(.35,1.2)
    scuffs[S]+=np.exp(-line**2-off**2)*rng.uniform(-.7,1.2)
chips=np.clip((wear-.53)*2.4,0,1)
value-=80*np.clip(dust,0,1.65)
value+=55*scuffs+24*edge-81*chips+33*np.clip(-wear,0,1)
height-=.42*chips+.03*edge+.19*scuffs
rgb=np.stack((value+7*chips+6*dust,value-7*dust,value-7*chips-13*dust),axis=-1)
png('Patina.png',np.clip(rgb,23,255))
dy,dx=np.gradient(height)
normal=np.stack((-dx,-dy,np.ones_like(dx)),axis=-1)
normal/=np.linalg.norm(normal,axis=-1,keepdims=True)
png('PatinaBump.png',np.rint(127.5+127.5*normal))
