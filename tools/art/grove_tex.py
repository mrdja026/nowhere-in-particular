"""Seeded needle sprays and heath blades. Transparent border carries foliage hue."""
from pathlib import Path
import random,math
import numpy as np
from PIL import Image,ImageDraw,ImageFilter
target=Path(__file__).resolve().parents[2]/'Test/Assets/Resources'
random.seed(173)
r=random.uniform
def plant(y,x,h,w,c):
    global d
    d.line([(x,y),(x+w,y-h)], fill=c,width=3)
def twig(x,y,dx,dy,n,s,g):
    d.line([(x,y),(x+dx,y+dy)],fill=(56,61,34),width=max(2,int(4*s)))
    for j in range(n):
        a=j/n
        X=x+dx*a
        Y=y+dy*a
        for t in (-1,1):
            l=r(.36,.94)*(1-a*.62)
            ex=(dx*.26+dy*t*.43)*l
            ey=(dy*.26-dx*t*.43)*l
            k=r(.63,1.18)*(.91+.34*a)
            base=tuple(int(v*k*g) for v in (59,108,71))
            d.line([(X,Y),(X+ex,Y+ey)],fill=base,width=6)
            for i in range(15):
                b=i/15
                tip=tuple(min(255,int((v+b*18)*r(.94,1.2))) for v in base)
                plant(Y+b*ey,X+b*ex,r(7,17)*s,r(-13,13)*s,tip)
img=Image.new('RGBA',(768,1024),(42,81,55,0));d=ImageDraw.Draw(img)
d.line([(384,1024),(384,53)],fill=(69,58,42),width=14)
for j in range(17):
    a=j/17
    for sign in (-1,1):
        y=1007-a*823+r(-24,24)
        L=(1-a*.72)*r(225,300)
        twig(384+r(-12,12),y,sign*L,r(-.46,-.99)*L,16,r(.77,1.3),.68+.4*a)
    twig(384,1003-a*844,r(-43,43),r(-128,-94),10,1,.86+.42*a)
img.save(target/'GroveBough.png')
print('needle coverage',np.mean(np.asarray(img)[:,:,3]>0))
img=Image.new('RGBA',(512,256),(113,138,68,0));d=ImageDraw.Draw(img)
for j in range(480):
    x=r(38,470);h=r(37,174)+math.sin(x*.072)*24
    w=r(-41,41)
    k=r(.61,1.12)
    c=tuple(int(v*k) for v in random.choice([(126,149,57),(164,167,79),(197,165,71)]))
    d.polygon([(x-3,255),(x+w*.3-2,255-h*.61),(x+w,255-h),(x+w*.3+2,255-h*.61),(x+2,255)],fill=c)
    if j%9==1:d.line([(x+w,255-h),(x+w*1.1,238-h)],fill=(229,198,136),width=3)
img.save(target/'GroveHeath.png')
# Multiscale, periodically wrapped aggregate, with warm sand inclusions.
rng=np.random.default_rng(48)
for name,roughness in [('Shingle',1),('Schist',.62),('Spume',.32),('Current',.12)]:
    size=512
    arr=rng.normal(0,18*roughness,(size,size))
    for freq in (3,8,23,78,190):
        h=freq if name=='Shingle' else max(2,int(freq*.33))
        w=freq if name!='Current' else max(2,int(freq*.35))
        if name=='Current':h=freq*2
        grid=rng.integers(0,255,(h,w),dtype='uint8')
        img=Image.fromarray(np.pad(grid,2,mode='wrap')).resize((round(512*(w+4)/w),round(512*(h+4)/h)),Image.Resampling.BICUBIC)
        x=round(1024/w);y=round(1024/h)
        arr+=(np.array(img.crop((x,y,x+size,y+size)),dtype=float)-128)*(.16 if freq<50 else .14)
    if name=='Spume':arr=arr*1.9
    if name=='Schist':arr=arr*.52+rng.normal(0,8,(size,size))
    img=Image.fromarray(np.uint8(np.clip(arr+190,55,255))).convert('RGB')
    if name=='Shingle':
        d=ImageDraw.Draw(img)
        for j in range(13080):
            x,y=r(0,512),r(0,512);q=r(.4,2)
            v=int(r(90,232));d.ellipse((x,y,x+q,y+q*.74),fill=(v+6,v,v-5))
    img.save(target/('Grove'+name+'.png'))
