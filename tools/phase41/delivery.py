"""Recheck byte identity, successful ordinary launches and the active source tree."""
from validate import ROOT,BASE,BIN,require,load,sha,payload,text
import hashlib,json,sys,re,zipfile,subprocess
from datetime import datetime,timezone
name,first,second=sys.argv[1:]
for n in (name,first,second):require(re.fullmatch('[a-zA-Z0-9_-]+',n),'name')
out=BASE/name
out.mkdir()
doc=load(BASE/'Fell-Test-x64/archive.json')
arch=ROOT/doc['zip']
require(sha(arch)==doc['sha256'] and arch.stat().st_size==doc['bytes'],'ZIP')
require(doc['verified_files']==len(doc['files'])>=150,'count')
with zipfile.ZipFile(arch) as z:
    require(z.namelist()==sorted(doc['files']) and z.testzip() is None,'members')
    for k,expected in doc['files'].items():
        with z.open(k) as f:require(hashlib.file_digest(f,'sha256').hexdigest()==expected,k)
for player,run in [('Moraine',first),('FellCopy',second)]:
    require(payload(BIN/player)==doc['files'],player)
    start=load(BASE/run/'startup.json')
    require(start['build']==player and start['ready'] and start['responding'] and start['exited'] and start['exitCode']==0,run)
    require('-nipTrial' not in start['parameters'] and '-nipSeed' not in start['parameters'],'plain')
    playerLog=text(BASE/run/'player.log')
    for phrase in ('Silva loaded. 11 meshes','Cutbank: 15 road maps loaded','FieldBeds loaded 30/30','Engine41 loaded idle, pull and lift','Input System module state changed to: Shutdown.'):
        require(phrase in playerLog,phrase)
    require(not re.search('Exception:|Fatal error|Assertion failed|CollisionMeshData|Shader error',playerLog),'player log')
head=text(BASE/'Moraine/head.txt').strip()
require(subprocess.run(['git','merge-base','--is-ancestor',head,'HEAD']).returncode==0,'head')
require(not subprocess.check_output(['git','status','--porcelain','--','Test']),'workspace changes')
fingerprint=text(BASE/'Moraine/fingerprint.txt').strip()
require(fingerprint==text(ROOT/'Test/Assets/Resources/Revision.txt').strip(),'resource')
require(fingerprint==subprocess.check_output([sys.executable,'-B','tools/phase41/revision.py'],text=True).strip(),'inputs')
require(not subprocess.check_output(['git','status','--porcelain','--','Test']),'source variance')
require(sha(ROOT/'tools/phase41/START.txt')==doc['files']['START.txt'],'controls')
for run in ('survey08','fresh08','listenA','listenB','driveB','double08','reDouble','long711','winter08','garage08'):
    require(load(BASE/run/'startup.json')['build']==fingerprint,run)
report=dict(utc=datetime.now(timezone.utc).isoformat(),source=head,revision=fingerprint,
            plain=[first,second],archive=doc['sha256'],members=len(doc['files']),crc=True,byteMatch=True)
(out/'verified.json').write_text(json.dumps(report,indent=2))
print(report)