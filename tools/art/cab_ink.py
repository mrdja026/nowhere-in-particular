"""Original printed faces for the Kestrel, kept as a single mipmapped texture."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
from math import sin, cos, radians
import random
im=Image.new("RGB",(1536,1024),"#1a2529")
pen=ImageDraw.Draw(im)
ivory="#fff2ce"
mint="#81d9c3"
fire="#ff7347"
def typeface(x,y,msg,h,c=ivory,font="bahnschrift"):
    pen.text((x,y),msg,c,ImageFont.truetype("C:/Windows/Fonts/"+font+".ttf",h),anchor="mm",stroke_width=int(h*.02),stroke_fill=c)
def ring(x,y,r,c,w):
    pen.ellipse((x-r,y-r,x+r,y+r),outline=c,width=w)
for j in range(3):
    x=j*512+256
    y=256
    for r in range(252,0,-1):
        n=int((1-r/252)*26)
        pen.ellipse((x-r,y-r,x+r,y+r),fill=(12+n,19+n,21+n))
    ring(x,y,243,"#887e69",3)
    ring(x,y,230,ivory,3)
    ring(x,y,103,"#516363",2)
    count=[70,60,40][j]
    sweep=[260,260,200][j]
    for k in range(count+1):
        a=radians(sweep*(k/count-.5))
        def pt(r): return x+sin(a)*r,y-cos(a)*r
        freq=10
        c=fire if (j==1 and k>=50 or j==2 and k<8) else ivory
        pen.line((pt(222),pt(184 if k%freq==0 else 196 if k%5==0 else 207)),fill=c,width=8 if k%freq==0 else 4)
        if k%freq==0:
            label=str(k*2) if not j else str(k//10) if j==1 else ["E","¼","½","¾","F"][k//10]
            typeface(*pt(146),label,[41,48,49][j],c)
    typeface(x,201,["km/h","RPM","FUEL"][j],32,mint)
    typeface(x,318,["KESTREL","x 1000","LITRES"][j],25)
    if j==0:
        pen.rounded_rectangle((x-84,344,x+84,387),radius=6,fill="#080f10")
        typeface(x,365,"0 4 1 8 6",34,ivory,"consolab")
    if j==1:typeface(x,371,"I N L I N E    6",20,fire)
    if j==2:typeface(x,367,"90",39,fire)
for i,label in enumerate(["LAMPS","WIPER","LOCK","MODE","KEY","FIELD"]):
    x=i*256+128
    typeface(x,567,label,63)
    pen.line((x-52,610,x+52,610),mint,5)
# Analog tuning scale
pen.rounded_rectangle((3,645,1017,848),radius=15,fill="#203e3e",outline="#935738",width=7)
typeface(92,691,"FM",43,mint)
typeface(88,793,"AM",39,ivory)
for i in range(81):
    x=167+10*i
    pen.line((x,759,x,721 if i%10==0 else 737),mint,5 if i%10==0 else 3)
    if i%10==0:
        typeface(x,698,str(88+i//4),39,mint)
        typeface(x,794,str(55+i),30)
pen.line((587,658,587,837),fire,10)
typeface(1277,700,"K E S T R E L",66)
typeface(1277,781,"4   ×   4",56,fire)
typeface(509,945,"N O R T H     C O A S T    /    S E R I E S    I V",47,ivory)
for i in range(2):
    x=1152+i*256
    pen.polygon([(x-110,993),(x-27,901),(x-3,929),(x+39,878),(x+115,993)],fill=ivory)
    pen.polygon([(x-50,993),(x+39,894),(x+11,964),(x+26,955),(x+4,993)],fill="#263437")
    pen.ellipse((x-89,872,x-43,918),fill=fire)
rng=random.Random(31911)
data=bytearray(im.tobytes())
for j,v in enumerate(data):data[j]=max(0,min(255,v+rng.randint(-4,4)))
im.frombytes(bytes(data))
im.save(Path(__file__).resolve().parents[2]/"Test/Assets/Resources/CabInk.bytes","PNG")
