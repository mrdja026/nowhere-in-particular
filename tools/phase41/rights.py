"""Audit stock carried into Fell and changes since Watershed against immutable receipts and Git."""
import hashlib, json, re, subprocess, sys, zipfile
from validate import BASE, BIN, ROOT, require, sha

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def git(*args):
    return subprocess.check_output(['git',*args],cwd=ROOT)

name=sys.argv[1]
require(re.fullmatch('[A-Za-z0-9_-]+',name),'new name')
out=BASE/name
out.mkdir()
build=BASE/'Talus'
commit=(build/'head.txt').read_text(encoding='utf-8-sig').strip()
require(re.fullmatch('[0-9a-f]{40}',commit) and not git('diff','--name-only',commit,'--','Test'),'unexpected build')
prior=read(ROOT/'evidence/phase4/licences03/audit.json')
motor=read(BASE/'motor/register.json')
sources=prior['sources'].copy()
require(not prior['failures'] and len(sources)==138,'prior register')
notes=(BIN/'Talus/NOTICES.txt').read_bytes()
require(notes==(BIN/'RidgeCopy/NOTICES.txt').read_bytes(),'fresh copy')
with zipfile.ZipFile(BIN/'Fell-Rev2-x64.zip') as z:
    require(z.read('NOTICES.txt')==notes,'ZIP')
lines=notes.decode('utf8').splitlines()
earlier=(ROOT/'Builds/Test/Phase4/Watershed/NOTICES.txt').read_text(encoding='utf-8-sig').splitlines()
require(all(line in lines for line in earlier[1:]),'lost legacy notice')
for key in ('1145','1146'):
    m=motor[key]
    require(m['page'] in lines and m['licence']=='CC0 1.0 Universal' and
            m['author']=='Joseph SARDIN' and (BASE/'motor'/m['evidence']).is_file(),key)
    sources[m['path']]=dict(sha256=m['sha256'],creator=m['author'],page=m['page'],url=m['source'],
                            receipt='evidence/phase41/motor/register.json',outputs=[motor['import']['path']])
for path,row in sources.items():
    p,member,*extra=path.split('#')+['']
    if member:
        with zipfile.ZipFile(ROOT/p) as z:
            digest=hashlib.sha256(z.read(member)).hexdigest()
    else:
        digest=sha(ROOT/p)
    require(digest==row['sha256'] and (ROOT/row['receipt']).exists(),path)
stock={o for row in sources.values() for o in row['outputs']}
require(len(stock)==145 and len(set(x['sha256'] for x in sources.values()))==140,'distinct stock')
changed=set(git('diff','--name-only','16d7b28',commit,'--','Test/Assets/Resources').decode().splitlines())
changed={p for p in changed if not p.endswith(('.meta','/Revision.txt'))}
require(len(changed)==16 and changed & stock=={motor['import']['path']},'new stock')
log=(build/'build.log').read_text(encoding='utf-8-sig',errors='replace')
packed={'Test/'+p for p in re.findall(r'%\s+(Assets/Resources/[^\r\n]+)',log)}
imports={}
for path in sorted(set(prior['imports'])|changed):
    d=sha(ROOT/path)
    meta=sha(ROOT/(path+'.meta'))
    require(path in packed,path)
    if path in changed:
        for key,value in [(path,d),(path+'.meta',meta)]:
            require(hashlib.sha256(git('show',commit+':'+key)).hexdigest()==value,key)
        if path in stock:
            require(d==motor['import']['sha256'],path)
    else:
        old=prior['imports'][path]
        require(d==old['sha256'] and meta==old['metaSha256'],path)
    imports[path]=dict(sha256=d,metaSha256=meta,stock=path in stock,changed=path in changed)
require(stock<=imports.keys(),'unverified imports')
media={f.relative_to(ROOT).as_posix() for f in (ROOT/'Test/Assets/Resources').rglob('*')
       if f.suffix.lower() in '.wav .mp3 .ogg .flac .jpg .jpeg .png .hdr .exr .tif .tga'.split()}
require(media-imports.keys()==prior['originalGrove'].keys(),'unregistered media')
for p,d in prior['originalGrove'].items():
    require(sha(ROOT/p)==d,p)
report=dict(commit=commit,sources=sources,imports=imports,stock=len(stock),
            notices=sha(BIN/'RidgeCopy/NOTICES.txt'),grove=prior['originalGrove'])
(out/'audit.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf8')
print('PASS',len(sources),'sources',len(stock),'stock imports',len(imports),'packed inputs',len(changed),'changed')