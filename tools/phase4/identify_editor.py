"""Identify Unity Play Mode side effects using two inventories and NUnit timestamps."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib, json, xml.etree.ElementTree as ET
from validate import BASE,load,sha,require
before,after=[load(BASE/k/'protected.json') for k in ('start','finish')]
key='NIPLab/NowherePhaseZeroTest/TestResults.xml'
require([k for k,v in before.items() if after.get(k)!=v]==[key],'only Unity test report may differ')
require(before[key]==sha(Path('evidence/phase3/Headland/PlayMode.xml')),'original')
require(after[key]==sha(BASE/'Brake12/PlayMode.xml'),'last run')
intervals={}
for build in ('Glen','Basin','Summit','Watershed','Brake12'):
    doc=ET.parse(BASE/build/'PlayMode.xml').getroot()
    intervals[build]=[datetime.fromisoformat(doc.attrib[k]).astimezone().replace(tzinfo=None) for k in ('start-time','end-time')]
items=[]
dest=BASE/'editorProof'
dest.mkdir()
for k in sorted(after.keys()-before.keys()):
    p=Path(k)
    require(p.parent.parent.as_posix()=='NIPLab/NowherePhaseZeroTest/FieldNotes' and p.name in ('catalogue.json','commands.ndjson'),'unexpected path')
    dt=datetime.strptime(p.parent.name,'%Y%m%d-%H%M%S-%f')
    builds=[name for name,(start,end) in intervals.items() if start<=dt and (dt-end).total_seconds()<1]
    require(len(builds)==1,'out of test scope')
    source=Path.home()/'AppData/LocalLow'/p
    require(sha(source)==after[k],'contents changed')
    require(abs(source.parent.stat().st_ctime-dt.timestamp())<.1 and intervals[builds[0]][0].timestamp()<=source.stat().st_ctime<intervals[builds[0]][1].timestamp()+1,'creation timestamp')
    items.append(dict(folder=p.parent.name,name=p.name,sha256=after[k],build=builds[0]))
require(len(items)==153 and len(set(i['folder'] for i in items))==98,'unexpected file count')
with (dest/'plan.json').open('x') as f:
    json.dump(dict(items=items,original=before[key],result=after[key]),f,indent=2)
print('Matched all 153 files by hash, creation time, directory timestamp and NUnit test interval. Matched both XML files.')
