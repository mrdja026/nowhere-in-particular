"""Check the local handoff package. Run from the repository after test captures and packaging."""
from pathlib import Path
from xml.etree import ElementTree as ET
import json,hashlib,re,struct,wave,csv
root=Path('evidence/phase1')
def load(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def image_size(p):
 with p.open('rb') as f:
  assert f.read(8)==b'\x89PNG\r\n\x1a\n'
  f.seek(16)
  return struct.unpack('>II',f.read(8))
def checks(case):
 rows=(root/case/'checks.tsv').read_text().splitlines()
 assert rows and all(x.startswith('PASS\t') for x in rows),case
 return len(rows)
for item in load(root/'baseline.json'):
 p=Path(item['Path'])
 assert p.exists() and digest(p)==item['Hash'].lower()
print("Phase 0 executable and gameplay DLL match pre-development hashes")
for mode in ('EditMode','PlayMode'):
 report=ET.parse(root/'candidate'/(mode+'.xml')).getroot()
 assert report.attrib['result']=='Passed'
 print(mode,report.attrib['passed'],'passed')
build=Path('Builds/Test/Phase1')
record=load(root/'archive.json')
assert digest(build/record['zip'])==record['sha256']
for name,expected in record['files'].items():
 assert digest(build/name)==expected==digest(root/'extracted'/name)
print(len(record['files']),"archive payloads byte-identical in extracted replay")
revision=Path('Test/Assets/Resources/Revision.txt').read_text().strip()
folder=root/'journey'
shots=list(folder.glob('*.png'))
assert len(shots)>=24
for p in shots:
 assert image_size(p)==(2560,1440)
 if p.stem=='reach':continue
 assert load(p.with_suffix('.json'))['build']==revision
for p in (folder/'prints').glob('*.png'):
 print_metadata=load(p.with_suffix('.json'))
 assert print_metadata['build']==revision and image_size(p)==(print_metadata['width'],print_metadata['height'])
assert print_metadata['journey'] and print_metadata['tool']=='camera'
print('Screens',len(shots),'photo',image_size(p),'checks',checks('journey'),'restart checks',checks('restart'))
html=Path('Phase-1.html').read_text(encoding='utf-8-sig')
for name in re.findall(r'(?:src|href)="([^"]+)"',html):
 if name.endswith('/'):continue
 assert Path(name).is_file(),name
for name in re.findall(r'\["([a-z0-9]+)","[^"]+",',html):
 assert (folder/(name+'.png')).exists(),name
print('Viewer files present')
runs=load(root/'benchmark.json')
assert len(runs)==6
for r in runs:
 path=root/r['run']
 info=load(path/'initial.json')
 assert r['build']==revision and r['display']==[2560,1440]
 assert r['z']>=614 and r['damage']==0 and r['chunks']==[14] and not r['crashed']
 assert 'gravel' in r['surfaces'] and 'asphalt' in r['surfaces']
 assert checks(r['run'])>=2
 for entry in load(path/'hashes.json'):
  assert digest(Path(entry['Path']))==entry['Hash'].lower()
 with wave.open(str(path/'live-mix.wav')) as f:assert f.getnframes()>f.getframerate()*30
 print('route',info['seed'],r['scale'],r['frames'],'frames verified')
for p in [root/k/'player.log' for k in ('journey','restart',*(r['run'] for r in runs))]:
 assert not re.search(r'Exception:|^Error:|^Crash!!!',p.read_text(errors='ignore'),re.M),p
print('No error signatures in final player logs')
