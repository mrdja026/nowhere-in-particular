from pathlib import Path
import hashlib,sys
p=Path("Test/Assets")
files=sorted([*p.rglob("*.cs"), *p.rglob("*.compute"),*p.rglob("*.bytes"),*p.rglob("*.json"),Path("Test/Packages/packages-lock.json")])
if 'phase2' in sys.argv or 'phase3' in sys.argv:
 files=sorted(set(files).union(f for f in p.rglob('*') if f.is_file() and f.name!='Revision.txt' and not f.name.startswith("InitTestScene")))
h=hashlib.sha256()
for f in files:
 h.update(f.as_posix().encode());h.update(f.read_bytes())
(p/"Resources/Revision.txt").write_text(h.hexdigest())
print(h.hexdigest())
