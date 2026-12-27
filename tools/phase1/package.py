"""Package a new isolated player and compare every extracted payload. Refuse to overwrite evidence."""
from pathlib import Path
from zipfile import ZipFile,ZIP_DEFLATED
from hashlib import sha256
import json,shutil
root=Path(__file__).resolve().parents[2]
build=root/'Builds/Test/Phase1'
proof=root/'evidence/phase1'
out=build/'Silver-Inlet-Windows-x64.zip'
replay=proof/'extracted'
assert not out.exists() and not replay.exists()
shutil.copyfile(Path(__file__).with_name('START.txt'),build/'START.txt')
files=[]
for item in ('D3D12','MonoBleedingEdge','Nowhere_Data','Nowhere.exe','UnityCrashHandler64.exe','UnityPlayer.dll','START.txt'):
 p=build/item
 assert p.exists()
 files.extend([p] if p.is_file() else sorted(f for f in p.rglob('*') if f.is_file()))
def digest(p):return sha256(p.read_bytes()).hexdigest()
with ZipFile(out,'x',compression=ZIP_DEFLATED,compresslevel=5) as z:
 for p in files:z.write(p,p.relative_to(build).as_posix())
with ZipFile(out) as z:
 assert z.testzip() is None
 z.extractall(replay)
inventory={p.relative_to(build).as_posix():digest(p) for p in files}
assert all(digest(replay/path)==h for path,h in inventory.items())
info={'zip':out.name,'sha256':digest(out),'bytes':out.stat().st_size,'verified_files':len(files)}
print(info)
(proof/'archive.json').write_text(json.dumps(dict(info,files=inventory),indent=2)+'\n')

