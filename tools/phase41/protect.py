"""Read-only audit of every previous build, evidence run and game profile."""
import hashlib,json,os,zipfile,sys,subprocess,re
from pathlib import Path
run=sys.argv[1]
assert re.fullmatch('[a-zA-Z0-9_-]+',run)
base=Path('evidence/phase41')
out=base/run
out.mkdir(exist_ok=True)
def sha(f):
 with f.open('rb') as h:return hashlib.file_digest(h,'sha256').hexdigest()
read=lambda f:json.loads(Path(f).read_bytes())
files={}
for root,skip in [(Path('Builds'),'Test/Phase41'),(Path('evidence'),'phase41'),(Path.home()/'AppData/LocalLow/NIPLab','NowherePhaseFourOneTest')]:
 assert root.is_dir()
 for f in sorted(root.rglob('*')):
  if f.is_relative_to(root/skip) or not f.is_file():continue
  k=f.as_posix() if not root.is_absolute() else 'NIPLab/'+f.relative_to(root).as_posix()
  files[k]=sha(f)
 print(root.name,len(files),flush=True)
with (out/'protected.json').open('x') as h:json.dump(files,h,indent=1)
old=read('evidence/phase3/finish/protected.json')
assert all(files[k]==v for k,v in old.items())
hist=Path('Reports/Phase3/History.md').read_text(encoding='utf8')
for item in ['f841de9','a32b0fb']:
 rev=subprocess.check_output(['git','rev-parse',item],text=True).strip()
 subprocess.run(['git','merge-base','--is-ancestor',rev,'HEAD'],check=True)
 print(rev)
 if item=='a32b0fb':assert rev in hist and rev==Path('evidence/phase3/Headland/head.txt').read_text().strip()
p=read('evidence/phase2/latest-continuity/promotion.json')
fp=Path('evidence/phase3/Headland/fingerprint.txt').read_text(encoding='utf-16' if Path('evidence/phase3/Headland/fingerprint.txt').read_bytes().startswith(b'\xff\xfe') else 'utf8').strip()
assert fp in hist and fp.startswith('e80893c5') and p['fingerprint'] in hist and p['fingerprint'].startswith('ff21779d')
print(fp,p['fingerprint'])
for prefix,name,folders in [('Builds/Latest/','Soundings-Windows-x64.zip',['Builds/Latest/','Builds/Test/Phase2/Breakwater/']),('Builds/Test/Phase3/','Rime-Test-x64.zip',['Builds/Test/Phase3/Headland/','Builds/Test/Phase3/FieldCopy/'])]:
 assert files[prefix+name] in hist
 with zipfile.ZipFile(prefix+name) as z:
  assert len(z.namelist())==158
  for n in z.namelist():
   with z.open(n) as fh: digest=hashlib.file_digest(fh,'sha256').hexdigest()
   for folder in folders:assert files[folder+n]==digest,folder+n
   if 'Rime' in name and n in ['Nowhere.exe','Nowhere_Data/data.unity3d','Nowhere_Data/Managed/NIP.dll']:assert digest in hist
  print(name,files[prefix+name],len(z.namelist()))
old4=read("evidence/phase4/restored/protected.json")
assert all(files[k]==v for k,v in old4.items())
a=read("evidence/phase4/Alder-Test-x64/archive.json")
assert files[a['zip']]==a['sha256']=='28fcc8ae87419be2d26970cac2e53bf65ee1ad0f9c7d09c5b4c1093934d64bcb'
for part,h in a['files'].items():
 for d in (a['build'],a['extraction']):assert files['Builds/Test/Phase4/'+d+'/'+part]==h
print('Alder matched',len(a['files']))
if run!='start':
 ref=read(base/'start/protected.json')
 differences=[k for k in set(ref)|set(files) if ref.get(k)!=files.get(k)]
 assert not differences,differences[:30]
print('PASS',len(files))