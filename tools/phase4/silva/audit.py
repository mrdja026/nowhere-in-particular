"""Offline source + mesh audit and orthographic foliage envelope comparison."""
import json, hashlib, pathlib, struct
import numpy as np
from PIL import Image, ImageDraw
P=pathlib.Path
ev=P("evidence/phase4/silva")
src=ev/"source"
res=P("Test/Assets/Resources")
dst=res/"Silva"
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def channels(p):return np.array(Image.open(p).convert("RGB"))
def record(p):return dict(path=p.as_posix(),sha256=sha(p),bytes=p.stat().st_size)
audit={"access_date":"2026-12-27","terms":"https://polyhaven.com/license","license":"CC0 1.0","attribution":"optional, included in NOTICE.txt","sources":[],"assets":[],"controls":[]}
expected={line.split()[1]:line.split()[0] for line in (ev/"source.sha256").read_text().splitlines()}
assert len(expected)==9
for s,d,creator,width in [("pine_bark","Bark","Dimitrios Savva",2),("rock_ground","Talus","Rob Tuytel",1.5),("forrest_ground_01","Litter","Rob Tuytel",2)]:
    for slot in ("diff","nor_gl","rough"):
        p=src/f"{s}_{slot}_1k.jpg"
        assert expected[p.name]==sha(p)
        item=record(p)
        pixels=channels(p)
        assert pixels.shape==(1024,1024,3)
        target=dst/(d+".jpg" if slot=="diff" and d!="Litter" else d+"Relief.png")
        if target.suffix==".jpg":assert sha(p)==sha(target)
        else:
            packed=np.array(Image.open(target))
            assert packed.shape==(1024,1024,4)
            if slot=="nor_gl":assert np.array_equal(packed[:,:,[3,1]],pixels[:,:,:2])
            if slot=="rough":assert np.array_equal(packed[:,:,2],255-pixels[:,:,0])
            if slot=="diff":
                v=pixels[:,:,1].astype(float)
                assert np.array_equal(packed[:,:,0],np.clip(128+(v-v.mean())*1.68,0,255).astype("uint8"))
        item.update(creator=creator,item_url="https://polyhaven.com/a/"+s,width_metres=width,download=f"https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/{s}/{p.name}",runtime=target.as_posix(),mean_rgb=pixels.mean((0,1)).round(3).tolist(),color_space="sRGB" if slot=="diff" else "linear")
        audit["sources"].append(item)
models={}
for p in sorted(dst.glob("*"))+[res/f"Grove{name}.bytes" for name in ("Fir","FirFar","Tuft","Basalt")]:
    if p.suffix==".meta":continue
    item=record(p)
    if p.suffix==".bytes":
        data=p.read_bytes()
        nv,nf,ns=struct.unpack_from("<3i",data)
        assert len(data)==12+32*nv+16*nf
        vertices=np.frombuffer(data,"<f4",count=nv*8,offset=12).reshape(nv,8)
        faces=np.frombuffer(data,"<i4",offset=12+32*nv).reshape(nf,4)
        assert np.isfinite(vertices).all() and np.min(faces)>=0
        assert np.max(faces[:,:3])<nv and set(faces[:,3])==set(range(ns))
        geom=vertices[faces[:,:3],:3]
        cross=np.cross(geom[:,1]-geom[:,0],geom[:,2]-geom[:,0])
        assert np.min(np.linalg.norm(cross,axis=1))>0
        item.update(vertices=nv,triangles=nf,slots=ns,size_m=np.ptp(vertices[:,:3],axis=0).round(2).astype(float).round(2).tolist())
        models[p.stem]=(vertices,faces)
    else:
        meta=P(str(p)+".meta").read_text()
        assert "enableMipMap: 1" in meta and "aniso: 8" in meta
        item.update(size=Image.open(p).size,color_space="sRGB" if "sRGBTexture: 1" in meta else "linear")
    audit["assets" if p.parent==dst else "controls"].append(item)
print(json.dumps(audit,indent=2))
# Binary silhouettes from the exported topology, with no HDRP lighting or alpha sampling.
sheet=Image.new("RGB",(1200,830),"#f6f5f3")
draw=ImageDraw.Draw(sheet)
for col,name in enumerate(("GroveFir","Spruce","Hemlock","Pine","Ridge","Snag")):
    vertices,faces=models[name]
    for row,angle in enumerate([0,1.16]):
        for a,b,c,slot in faces:
            coords=vertices[[a,b,c],:3]
            u=coords[:,0]*np.cos(angle)+coords[:,2]*np.sin(angle)
            draw.polygon(list(zip(200*col+100+u*18,410*row+386-coords[:,1]*18)),fill="#30503e" if slot else "#583629")
    draw.text((200*col+48,805),name,fill="#202823")
sheet.save(ev/"envelopes.png")
