from pathlib import Path
import hashlib, json, zipfile, sys
root=Path('Builds')
def sha(f):
 with f.open('rb') as h: return hashlib.file_digest(h,'sha256').hexdigest()
p=json.loads(Path('evidence/phase2/latest-continuity/promotion.json').read_bytes())
files={str(f.as_posix()):sha(f) for f in root.rglob('*') if f.is_file() and 'Phase3' not in f.parts}
latest=root/'Latest'
archive='Soundings-Windows-x64.zip'
assert files[str((latest/archive).as_posix())]==p['archive']==files['Builds/Test/Phase2/'+archive]
assert files['Builds/Latest/Nowhere.exe']==p['exe']
with zipfile.ZipFile(latest/archive) as z:
 assert len(z.namelist())==p['filesMatched']
 for name in z.namelist():
  with z.open(name) as fh: assert hashlib.file_digest(fh,'sha256').hexdigest()==files['Builds/Latest/'+name],name
print(len(files),'protected files',p['archive'],p['fingerprint'])
out=Path('evidence/phase3')/sys.argv[1]/'protected.json'
with out.open('x') as fp:json.dump(files,fp,indent=2)
assert files==json.loads(Path('evidence/phase3/start/protected.json').read_bytes())
