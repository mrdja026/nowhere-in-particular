"""Original calibrated, vehicle-space surface fields. Metres. No photo inputs."""
from pathlib import Path
from PIL import Image
import numpy as np, uuid
root=Path('Test/Assets/Resources/Coach')
def meta(f,example='Hardware.bytes'):
 p=root/(f+'.meta')
 if p.exists():return
 s=(root/(example+'.meta')).read_text()
 p.write_text(s.replace(s.split('guid: ')[1][:32],uuid.uuid4().hex))
rng=np.random.default_rng(91713)
h,w=768,1536
def field(a,b):
 return np.array(Image.fromarray(rng.random((a,b),dtype='f')).resize((w,h),Image.Resampling.BICUBIC))-.5
y,x=np.mgrid[0:h,0:w].astype('f')
x=x/(w-1)*4.8-2.4
y=(1-y/(h-1))*2.4
def clip(n):return n.clip(0,1)
def exp(x,y,dx,dy):return np.exp(-((x/dx)**2+(y/dy)**2))
grain=field(h,w)
orange=field(512,1024)
wide=field(11,18)
streak=field(7,401)
edge=clip((.94-y+.14*wide)/.39)
arches=exp(abs(x)-1.32,y-.45,.6,.46)
handle=exp(x+.60,y-1.12,.16,.068)
seam=exp(x,y-1.253,6,.024)+exp(x,y-.78,6,.012)
dust=clip(.064+.12*wide+.071*grain+.031*streak+.38*edge+.21*arches+.26*handle+.12*seam)
# Thin scoring in the scrub band and tiny areas where primer has broken through.
scratch=np.zeros_like(x)
for i in range(125):
 cx=rng.uniform(-2.22,2.22)
 cy=rng.uniform(.57,1.34)
 sl=rng.uniform(-.17,.17)
 rx=rng.uniform(.022,.21)
 segment=(slice(int((2.4-cy)*320)-26,int((2.4-cy)*320)+26),slice(max(0,int((cx+2.4)*320)-118),int((cx+2.4)*320)+118))
 dx=x[segment]-cx
 scratch[segment]+=exp(dx,y[segment]-cy+sl*dx,rx,.0015)*rng.uniform(.18,.95)
chip=clip((.32*edge+.32*handle+.14*seam+grain+.43*orange-.79)*15)
oxide=clip(.46*scratch+chip)
base=clip(1-.42*dust-.58*oxide+.04*orange)
smooth=clip(.86-.52*dust+.074*grain+.06*orange-.34*oxide)
def write(name,*channels):
 data=np.stack([np.broadcast_to(c,(h,w)) for c in channels],axis=-1)
 dest=root/(name+'.bytes')
 Image.fromarray((clip(data)*255).round().astype('uint8')).save(dest,format='PNG')
 meta(dest.name)
write('Lacquer',base,base-.029*dust,base-.053*dust)
write('Polish',.035+.45*chip,1-.084*seam-.13*chip,0,smooth)
# A packed tangent normal for the fine, shallow pebbled coat.
a,b=np.gradient(.077*orange+.024*grain-.13*oxide)
write('Peel',.5-b,.5+a,1,1)
s=(root.parent/'LabLit.mat').read_text().replace('m_Name: LabLit','m_Name: AutoLit').replace('  - _NORMALMAP_TANGENT_SPACE','  - _MASKMAP\n  - _MATERIAL_FEATURE_CLEAR_COAT\n  - _NORMALMAP\n  - _NORMALMAP_TANGENT_SPACE').replace('_CoatMask: 0','_CoatMask: 0.42')
(root/'AutoLit.mat').write_text(''.join(a.rstrip()+'\n' for a in s.splitlines()))
meta('AutoLit.mat','CoachLit.mat')
