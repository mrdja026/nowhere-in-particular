"""Make randomized listening cards from individual player callback intervals."""
import csv,sys,json,random
from pathlib import Path
import numpy as np
import soundfile as sf
base=Path('evidence/phase41')
run=base/sys.argv[1]
dest=base/"audition"/sys.argv[2]
assert dest.resolve().parent==(base/"audition").resolve() and run.resolve().parent==base.resolve()
dest.mkdir()
y,hz=sf.read(run/'live-mix.wav')
rows=list(csv.DictReader((run/'contacts.csv').open()))
assert all(r['status']=='ok' for r in rows) and len(rows)==66 and y.shape[1]==2
order=list(range(0,len(rows),6))
random.SystemRandom().shuffle(order)
keys={}
for j,i in enumerate(order):
    group=rows[i:i+6]
    assert len(set(r['clip'] for r in group))==6
    start=max(0,int(hz*(float(group[0]['onsetSec'])-.025)))
    end=int(hz*(float(group[-1]['onsetSec'])+.52))
    key=chr(65+j)
    sf.write(dest/(key+'.wav'),y[start:end],hz)
    keys[key]=dict(actual=group[0]['surface'],samples=[start,end],clips=[r['clip'] for r in group])
(dest/'key.json').write_text(json.dumps(keys,indent=2))
print('cards',len(order))