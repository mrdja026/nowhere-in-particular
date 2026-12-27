"""Reversible, test-driver-only speed control for the failed second circuit.
Run from nested root with the normal player closed. Leaves the delivery untouched.
"""
import sys,re,hashlib,json,subprocess
from pathlib import Path
def require(test,msg):
    if not test:raise RuntimeError(msg)
name,speed=sys.argv[1:]
require(re.fullmatch('Brake[A-Za-z0-9]+',name) and speed in ('12','9'),'name or control speed')
out=Path('evidence/phase4')/name
require(not out.exists() and not (Path('Builds/Test/Phase4')/name).exists(),'reused name')
a=Path('Test/Assets/Lab/AtlasTrial.cs')
b=Path('Test/Assets/Resources/Revision.txt')
digest=lambda x:hashlib.sha256(x).hexdigest()
source=a.read_bytes()
old=b.read_bytes()
require(old.decode().strip()=='c1f07ba80fdffea831cb76b4d4258c30ce30b3d9d3724027050231a8317c0881','use Watershed')
require(not subprocess.check_output(['git','status','--porcelain','--','Test']),'uncommitted inputs')
marker=b'AutoTarget=trial=="sound"?22:24;'
control=marker.replace(b':24;',b':trial=="repeat"?'+speed.encode()+b':24;')
require(source.count(marker)==1,'unexpected source')
variant=source.replace(marker,control)
try:
    a.write_bytes(variant)
    subprocess.run(['pwsh','-NoProfile','-File','tools/phase4/build.ps1',name,'-Tests'],check=True)
finally:
    require(a.read_bytes()==variant,'concurrent driver change, inspect')
    a.write_bytes(source)
    f=out/'fingerprint.txt'
    if b.read_bytes()!=old:
        require(f.exists() and f.read_text(encoding='utf-8-sig').strip()==b.read_text().strip(),'unexpected revision')
        b.write_bytes(old)
    if out.is_dir():
        data=dict(before=digest(source),after=digest(a.read_bytes()),control=digest(variant),
                  replaced=marker.decode(),withLine=control.decode(),delivery=old.decode().strip(),
                  restored=b.read_text().strip(),maxSpeed=int(speed))
        with (out/'control.json').open('x') as h:json.dump(data,h,indent=2)
    require(not subprocess.check_output(['git','status','--porcelain','--','Test']),'review project changes')
