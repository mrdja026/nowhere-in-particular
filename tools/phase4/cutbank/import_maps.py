"""Import selected CC0 maps and bind the HDRP variant in the player. No downloader."""
from pathlib import Path
import hashlib, json, shutil, re
import uuid
from PIL import Image, ImageStat

root=Path(__file__).resolve().parents[3]
maps={'asphalt_02':('Rob Tuytel',3),'gravelly_sand':('Dario Barresi',2.5),
      'gravel_road':('Amal Kumar',2),'gravel':('Dimitrios Savva',2),'rocks_ground_01':('Rob Tuytel',2)}
source=root/'evidence/phase4/cutbank/material2'
target=root/'Test/Assets/Resources/Cutbank'
settings=(target.parent/'GroveShingle.png.meta').read_text()
def guid(file):
    return uuid.uuid5(uuid.NAMESPACE_URL, "urn:nip:cutbank:"+file).hex

manifest=[]
for name,(author,width) in maps.items():
    for kind in ['diff','nor_gl','rough']:
        f=source/(name+'_'+kind+'.jpg')
        dst=target/f.name
        if not dst.exists():shutil.copyfile(f,dst)
        assert dst.read_bytes()==f.read_bytes()
        with Image.open(f) as im:
            assert im.size==(1024,1024)
            mean=ImageStat.Stat(im).mean
        data=re.sub('guid: [a-f0-9]+','guid: '+guid(f.name),settings)
        data=data.replace('filterMode: 1','filterMode: 2').replace('aniso: 1','aniso: 8')
        if kind!='diff':data=data.replace('sRGBTexture: 1','sRGBTexture: 0')
        if kind=='nor_gl':data=data.replace('textureType: 0','textureType: 1')
        if kind=='rough':data=data.replace('alphaUsage: 1','alphaUsage: 2')
        dst.with_suffix('.jpg.meta').write_text(data,encoding='utf-8')
        manifest.append(dict(id=f.stem,author=author,widthM=width,license="CC0-1.0",licenseURL="https://polyhaven.com/license",
            accessed="2026-12-27",item="https://polyhaven.com/a/"+name,sha256=hashlib.sha256(f.read_bytes()).hexdigest(),
            url=f"https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/{name}/{name}_{kind}_1k.jpg",
            source=f.relative_to(root).as_posix(),player=dst.relative_to(root).as_posix(),
            meanChannelValues=mean,importer="sRGB" if kind=='diff' else "linear tangent normal" if kind=='nor_gl' else "linear alpha from grayscale, inverted HDRP smoothness remap",
            edits="None. 1024 square source JPEG, Unity compressed mipmaps, trilinear, aniso 8. Layer gain in RoadFinish.cs.",
            credit="Optional, see NOTICE.txt",review="Reports/Phase4/Road.md"))
Path(__file__).with_name('maps.json').write_text(json.dumps(manifest,indent=2)+'\n')
# Serialise real texture references, as runtime-only keywords get stripped at player build.
mat=(target.parent/'BankLayer.mat').read_text()
mat=mat.replace('m_Name: BankLayer','m_Name: Alluvium').replace('6e4ae4064600d784cac1e41a9e6f2e59','81d02e8644315b742b154842a3a2f98c')
keys=['_DISABLE_SSR_TRANSPARENT','_LAYEREDLIT_4_LAYERS','_LAYER_MASK_VERTEX_COLOR_ADD']
refs=[]
for i,name in enumerate(list(maps)[:4]):
    keys.extend([f'_MASKMAP{i}',f'_NORMALMAP{i}',f'_NORMALMAP_TANGENT_SPACE{i}'])
    for prop,kind in zip(('BaseColorMap','NormalMap','MaskMap'),('diff','nor_gl','rough')):
        h=guid(name+'_'+kind+'.jpg')
        refs.extend([f'    - _{prop}{i}:',f'        m_Texture: {{fileID: 2800000, guid: {h}, type: 3}}','        m_Scale: {x: 1, y: 1}','        m_Offset: {x: 0, y: 0}'])
mat=mat[:mat.index('  m_ValidKeywords:')]+'  m_ValidKeywords:\n'+''.join('  - '+key+'\n' for key in sorted(keys))+mat[mat.index('  m_InvalidKeywords:'):]
mat=mat[:mat.index('    m_TexEnvs:')]+'    m_TexEnvs:\n'+'\n'.join(refs)+'\n'+mat[mat.index('    m_Ints:'):]
mat=mat.replace('    m_Floats:\n','    m_Floats:\n    - _LayerCount: 4\n    - _VertexColorMode: 2\n    - _UseMainLayerInfluence: 0\n')
(target/'Alluvium.mat').write_text(mat)
(target/'Alluvium.mat.meta').write_text(re.sub('guid: [a-f0-9]+','guid: '+guid('Alluvium.mat'),(target.parent/'BankLayer.mat.meta').read_text()))
target.with_suffix('.meta').write_text(re.sub('guid: [a-f0-9]+','guid: '+guid('dir'),(target.parent/'Art.meta').read_text()))
