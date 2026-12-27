"""Offline material packing in Blender. Input originals are CC0, see Coach.md.
Call from Blender -b --factory-startup -P tools/phase4/coach/stock.py
No downloaded scripts, engine project settings or third party extensions.
"""
import bpy, numpy as np
import hashlib, re
from pathlib import Path

root=Path(__file__).resolve().parents[3]
raw=root/'evidence/phase4/coach/src01'
res=root/'Test/Assets/Resources'
assets=res/'Coach'
def key(name):return hashlib.sha256(('coach_1/'+name).encode()).hexdigest()[:32]
def rawmap(name):
    path=raw/(name+'_1k.jpg')
    print(name,hashlib.sha256(path.read_bytes()).hexdigest())
    image=bpy.data.images.load(str(path))
    image.colorspace_settings.name='Non-Color'
    x=np.empty(4*1024**2,dtype=np.float32)
    image.pixels.foreach_get(x)
    bpy.data.images.remove(image)
    return x.reshape(1024,1024,4)[:,:,:3]

def emit(tag,data,normal=False):
    # Non-colour data are encoded directly, including the greyscale sRGB reflectance.
    h,w,c=data.shape
    rgba=np.ones((h,w,4),dtype=np.float32)
    rgba[:,:,:3]=np.clip(data,0,1)
    image=bpy.data.images.new(tag,width=w,height=h,alpha=False,is_data=True)
    image.pixels.foreach_set(rgba.ravel())
    image.file_format='PNG'
    path=assets/(tag+'.png')
    image.filepath_raw=str(path)
    image.save()
    bpy.data.images.remove(image)
    usage='nor_gl' if normal else 'diff'
    meta=(res/f'Cutbank/gravel_{usage}.jpg.meta').read_text()
    meta=re.sub(r'guid: [0-9a-f]+','guid: '+key(tag),meta,count=1)
    (assets/(tag+'.png.meta')).write_text(meta,encoding='utf-8')
    print(path.name,hashlib.sha256(path.read_bytes()).hexdigest())

for title,kind,channel in [('Hide','brown_leather','albedo'),('Twill','denim_fabric','diff')]:
    c=rawmap(kind+'_'+channel)
    n=rawmap(kind+'_nor_gl')
    if title=='Twill':
        # Select one continuous panel between the denim's two vertical seams.
        # Overlap the first/last 24 texels to keep warp and weft periodic.
        def tile(x):
            a=x[:,453:925].copy()
            k=np.linspace(0,1,24)[None,:,None]
            a[:,:24]=a[:,:24]*k+a[:,-24:]*(1-k)
            return a[:,:448]
        c,n=tile(c),tile(n)
        # One turn of the woven cloth in 10 cm. Power-of-two dimensions.
        u=np.arange(512)*448/512
        k=(u%1)[None,:,None]
        def resample(x):
            return x[:,u.astype(int)]*(1-k)+x[:,(u.astype(int)+1)%448]*k
        c,n=resample(c),resample(n)
    l=c@np.array([.26,.63,.11])
    # Re-dye the stock to the owner's established jacket / hide / timber palette.
    grey=.799+(l-l.mean())*(1.3 if title=='Twill' else 2.1)
    emit(title,grey[:,:,None])
    emit(title+'Bump',n,True)

mat=(res/'LabLit.mat').read_text().replace('m_Name: LabLit','m_Name: CoachLit')
mat=mat.replace('  - _NORMALMAP_TANGENT_SPACE','  - _NORMALMAP\n  - _NORMALMAP_TANGENT_SPACE')
mat=mat.replace('_NormalMap:\n        m_Texture: {fileID: 0}',
    '_NormalMap:\n        m_Texture: {fileID: 2800000, guid: '+key('HideBump')+', type: 3}')
assert key('HideBump') in mat
(assets/'CoachLit.mat').write_text(mat,encoding='utf-8')

# Low tint plate glass. Keep motion-vector writes and depth writes off.
pane=(res/'LabLit.mat').read_text().replace('m_Name: LabLit','m_Name: CoachGlass')
pane=pane.replace('m_CustomRenderQueue: 2225','m_CustomRenderQueue: 3000')
pane=pane.replace('  - _NORMALMAP_TANGENT_SPACE',
    '  - _NORMALMAP_TANGENT_SPACE\n  - _SURFACE_TYPE_TRANSPARENT\n  - _ENABLE_FOG_ON_TRANSPARENT')
for field,value in dict(AlphaDstBlend=10,DstBlend=10,DstBlend2=10,SurfaceType=1,ZWrite=0,
    ZTestDepthEqualForOpaque=4,Smoothness=.87,EnableBlendModePreserveSpecularLighting=0).items():
    pane=re.sub(rf'    - _{field}: [0-9.]+',f'    - _{field}: {value}',pane)
pane=pane.replace('_BaseColor: {r: 1, g: 1, b: 1, a: 1}',
    '_BaseColor: {r: 0.078, g: 0.13, b: 0.14, a: 0.114}')
(assets/'CoachGlass.mat').write_text(pane,encoding='utf-8')
