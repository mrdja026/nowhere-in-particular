"""Bake a cutout atlas of authored twig paths and pack CC0 HDRP detail channels."""
from pathlib import Path
import numpy as np, random, hashlib, shutil
from PIL import Image, ImageDraw
from scipy.ndimage import distance_transform_edt
root=Path("Test/Assets/Resources")
dst=root/"Silva"
source=Path("evidence/phase4/silva/source")
dst.mkdir(exist_ok=True)
def hash_file(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def configure(p,linear=False,alpha=False):
    meta=(root/"GroveBough.png.meta").read_text().replace("71f2431649dd9b2499dca1e985a713e0",hashlib.md5(p.name.encode()).hexdigest())
    meta=meta.replace("aniso: 1","aniso: 8").replace("filterMode: 1","filterMode: 2")
    if linear:meta=meta.replace("sRGBTexture: 1","sRGBTexture: 0")
    if alpha:meta=meta.replace("alphaIsTransparency: 0","alphaIsTransparency: 1").replace("mipMapsPreserveCoverage: 0","mipMapsPreserveCoverage: 1").replace("alphaTestReferenceValue: 0.5","alphaTestReferenceValue: 0.34")
    Path(str(p)+".meta").write_text(meta)
for s,d in [("pine_bark","Bark"),("rock_ground","Talus"),("forrest_ground_01","Litter")]:
    def read(slot):return np.asarray(Image.open(source/(s+"_"+slot+"_1k.jpg")).convert("RGB"),dtype=float)
    diff=read("diff")[:,:,1]
    n=read("nor_gl")
    rough=read("rough")[:,:,0]
    p=dst/(d+"Relief.png")
    rgba=np.stack([128+((diff-diff.mean())*1.68 if d=="Litter" else 0*diff),n[:,:,1],255-rough,n[:,:,0]],axis=2)
    Image.fromarray(np.clip(rgba,0,255).astype('uint8')).save(p)
    configure(p,linear=True)
    if d!="Litter":
        p=dst/(d+".jpg")
        shutil.copyfile(source/(s+"_diff_1k.jpg"),p)
        configure(p)
random.seed(987)
R=random.uniform
img=Image.new("RGBA",(2048,2048))
draw=ImageDraw.Draw(img)
for slot in range(4):
    def line(a,b,c,w):
        draw.line([(int(x+1024*(slot%2)),int(y+1024*(slot//2))) for x,y in (a,b)],tuple(min(255,int(v)) for v in c),max(1,int(w)))
    def pine(x,y,dx,dy,t):
        line((x,y),(x+dx,y+dy),(74,60,39),5)
        for i in range(34):
            q=(i+R(0,1))/34
            a=x+dx*q;b=y+dy*q
            side=1 if i%2 else -1
            u=dx*.2+side*dy*.33;v=dy*.2-side*dx*.33
            f=R(.5,1.3)*(1-q*.65)
            c=t*R(.71,1.15)*(.82+.34*q)
            for j in range(13):
                xx=a+u*f*j/13;yy=b+v*f*j/13
                C=c*R(.63,1.42)
                line((xx,yy),(xx+R(-12,12)+u*.13,yy+R(-12,12)+v*.13),(66*C,(88 if slot==0 else 84)*C,(43 if slot==0 else 56)*C),R(2,5))
    if slot<2:
        for side in (-1,1):
            for i in range(22):
                y=962-i*38+R(-26,26)
                x=509+20*np.sin(y*.008)
                line((x,y+43),(509+20*np.sin((y-38)*.008),y-38),(76,57,42),4+y/82)
                pine(x,y,side*R(215,411)*(y/1000)**.44,-min(y-58,R(103,287)),R(.65,1.28)*(1.13-y*.00026))
        pine(502,221,6,-170,1.31)
    if slot==2:
        for i in range(37):
            y=920-23*i
            x=500+42*np.sin(y*.005)
            line((x,y+30),(500+42*np.sin((y-24)*.005),y-24),(129,134,61),4+y/100)
            for side in (-1,1):
                dx=R(280,409)*side*np.sin((i+6)/43*np.pi)**.68
                for j in range(32):
                    f=j/32;t=R(.88,1.16)*(.56+i/48)
                    a=x+dx*f;b=y-f*f*69
                    line((a,b),(a+side*31,b-27+f*9),(89*t,117*t,47*t),R(8,13))
    if slot==3:
        for i in range(138):
            x=R(255,770); dx=R(-218,218); h=R(190,863)
            for j in range(19):
                def pt(q):return (x+dx*q*q,1006-h*q)
                c=R(.94,1.12)*(.35+j/22)*(.58+h/1850)
                line(pt(j/19),pt((j+1)/19),(132*c,145*c,68*c),15-j*.72)
# Dilate edge RGB under transparent pixels for mipmaps.
a=np.array(img); indices=distance_transform_edt(a[:,:,3]==0,return_distances=False,return_indices=True)
a[:,:,:3]=a[indices[0],indices[1],:3]
p=dst/"Fronds.png";Image.fromarray(a).save(p);configure(p,alpha=True)
img.resize((760,760)).save(source.parent/"atlas.png")
for p in sorted(source.glob("*jpg")): print(hash_file(p),p.name)
