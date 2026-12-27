from pathlib import Path
import hashlib
p=Path("Test/Assets")
files=sorted([*p.rglob("*.cs"), *p.rglob("*.compute"),*p.rglob("*.bytes"),*p.rglob("*.json"),Path("Test/Packages/packages-lock.json")])
h=hashlib.sha256()
for f in files:
 h.update(f.as_posix().encode());h.update(f.read_bytes())
(p/"Resources/Revision.txt").write_text(h.hexdigest())
print(h.hexdigest())
