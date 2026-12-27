"""Read local handoff links and report missing files without opening external URLs."""
from pathlib import Path
from urllib.parse import unquote
import re,sys,json
from validate import ROOT,BASE,require
name=sys.argv[1]
require(re.fullmatch('[A-Za-z0-9_-]+',name),'new output required')
dest=BASE/name
dest.mkdir()
sources=[ROOT/'PHASE_4.md',*sorted((ROOT/'Reports/Phase4').glob('*.md'))]
sources.extend(sorted(f for f in BASE.glob('*/*.md') if f.parent.name in ('climates','launch-index','stereo07','endurance','timing','costs','allGates','map07','circuits','crossings','guestTrips','diagnostic','events07','paired07','longDrive','retry07','rainDrive','rainGates','originalGates')))
results={}
errors=[]
for path in sources:
    key=path.relative_to(ROOT).as_posix()
    if not path.is_file():
        errors.append(key)
        continue
    local=[]
    for url in re.findall(r'\]\(([^)]+)\)',path.read_text(encoding='utf-8-sig')):
        url=unquote(url.split('#',1)[0]).strip('<>')
        if not url or '://' in url:continue
        target=(path.parent/url).resolve()
        if not target.is_relative_to(ROOT.resolve()) or not target.exists():
            errors.append(f"{key} -> {url}")
        local.append(url)
    results[key]=local
data=dict(pages=len(results),count=sum(map(len,results.values())),errors=errors,links=results)
(dest/'links.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf8')
print(data['pages'],'documents,',data['count'],'links,',len(errors),'errors')
for error in errors: print(error)
require(not errors,'unresolved links')
