"""Bundle just the Windows test player, then verify all payloads and extract for replay."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import hashlib
base=Path(__file__).resolve().parents[1]
build=base/'Builds/Test'
zipname=build/'Nowhere-Phase0-Windows-x64.zip'
dest=build/'ReplayCheck'
files=[]
for name in ('Nowhere.exe','UnityPlayer.dll','UnityCrashHandler64.exe','Nowhere_Data','D3D12','MonoBleedingEdge','START.txt'):
 f=build/name
 assert f.exists()
 files.extend([f] if f.is_file() else sorted(p for p in f.rglob('*') if p.is_file()))
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert not dest.exists()
with ZipFile(zipname,'x',ZIP_DEFLATED,compresslevel=4) as z:
 for f in files:z.write(f,f.relative_to(build).as_posix())
with ZipFile(zipname) as z:
 assert z.testzip() is None
 z.extractall(dest)
for f in files:assert digest(f)==digest(dest/f.relative_to(build))
proof=base/'evidence/phase0/delivery/archive.txt'
proof.write_text(f'{zipname.name} — {zipname.stat().st_size} bytes, {len(files)} files verified after extraction\nSHA256 {digest(zipname)}\n',encoding='utf8')
print(proof.read_text(encoding='utf8'))
