"""Install only the four verified, existing Test resources."""
from hashlib import sha256
from pathlib import Path
import struct,json

base=Path(__file__).resolve().parents[3]
out=base/'evidence/phase41/body'
dest=base/'Test/Assets/Resources/Art'
expected=json.loads((out/'metrics.json').read_text())
names=('Kestrel','Bonnet','LeftLeaf','RightLeaf')
assert sorted(expected)==sorted(names)
stage={}
for name in names:
    target=dest/(name+'.bytes')
    assert target.is_file()
    buf=(out/target.name).read_bytes()
    assert sha256(buf).hexdigest()==expected[name]['sha256']
    offset=4
    count=0
    for i in range(struct.unpack_from('<i',buf)[0]):
        tag,n=struct.unpack_from('<7si',buf,offset)
        assert tag.decode()==expected[name]['slot'][i]
        offset+=11+36*n
        count+=n
    assert len(buf)==offset and count==expected[name]['triangles']
    stage[target]=buf
for target,buf in stage.items():
    if target.read_bytes()!=buf:
        target.write_bytes(buf)
    assert target.read_bytes()==buf
    print(target.name,sha256(buf).hexdigest())

