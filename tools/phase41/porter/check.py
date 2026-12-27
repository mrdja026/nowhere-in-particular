"""python tools/phase41/porter/check.py -- validate ReadCoach records offline."""
from pathlib import Path
import hashlib, math, struct, json

root = Path(__file__).resolve().parents[3]
proof = root/'evidence/phase41/porter'
report = json.loads((proof/'mesh.json').read_text())
for path, expected in report['sha256'].items():
    src = root/path
    if src.is_file() or path.startswith('Test/'):
        assert hashlib.sha256(src.read_bytes()).hexdigest() == expected, path

data = (root/'Test/Assets/Resources/Porter/Carrier.bytes').read_bytes()
offset = 0

def unpack(fmt):
    global offset
    v = struct.unpack_from(fmt,data,offset)
    offset += struct.calcsize(fmt)
    return v

out = {}
for part in report['records']:
    name,x,y,z,slots = unpack('<16s3fi')
    assert name.rstrip(b'\x00').decode() == part['id']
    assert [x,y,z] == part['pivot_mm']
    assert slots == len(part['slots'])
    pts = []
    inverted = 0
    degenerate = 0
    for tag in part['slots']:
        token,n = unpack('<7si')
        assert token.decode() == tag and n>0 and n%3 == 0
        for _ in range(n//3):
            rows = [unpack('<8f') for _ in range(3)]
            for row in rows:
                assert all(map(math.isfinite,row)) and .999<math.hypot(*row[3:6])<1.001
                pts.append(tuple(v+o for v,o in zip(row,(x,y,z))))
            a,b,c=rows
            ab=[p-q for p,q in zip(b,a[:3])]
            ac=[p-q for p,q in zip(c,a[:3])]
            face=[ab[i-2]*ac[i-1]-ab[i-1]*ac[i-2] for i in range(3)]
            if math.hypot(*face)<1e-5: degenerate+=1
            if sum(sum(row[i+3]*face[i] for i in range(3)) for row in rows)<0: inverted+=1
    assert not degenerate and not inverted, (part['id'],degenerate,inverted)
    assert len(pts)==3*part['triangles']
    limits=[[round(min(v),3),round(max(v),3)] for v in zip(*pts)]
    out[part['id']]={'bounds_mm':limits,'degenerate':degenerate,'opposed_normals':inverted}
    if part['id']=='Porter':
        assert limits[1][1]<2500
        for x in (-700,700):
            for z in (-1720,-770,190):
                pad=[p[1] for p in pts if abs(p[0]-x)<50 and abs(p[2]-z)<75 and p[1]<2030]
                assert min(pad)<2015<max(pad)
        assert min(p[1] for p in pts if abs(p[0])<650)>2043
assert offset==len(data)
print(json.dumps(out,indent=2))
(proof/'audit.json').write_text(json.dumps(out,indent=2)+'\n')
