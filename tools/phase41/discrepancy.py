"""Read both complete manifests and identify the single local log recorded at handoff."""
from pathlib import Path
from datetime import datetime,timezone
from validate import BASE,load,require,sha
from collections import Counter
import json

first=load(BASE/'start/protected.json')
last=load(BASE/'finish/protected.json')
require(first.keys()==last.keys() and len(first)==48397,'paths')
diff=[p for p in first if first[p]!=last[p]]
key='NIPLab/NowherePhaseFourTest/Player.log'
require(diff==[key],diff)
log=Path.home()/'AppData/LocalLow'/key
require(sha(log)==last[key],'log changed since inventory')
record=log.read_text(encoding='utf-8-sig')
player='Builds/Test/Phase4/Watershed/Nowhere_Data/'
require(player in record and 'Input System module state changed to: Shutdown.' in record,'unexpected log')
data=dict(result='FAIL',measured=len(first),identical=len(first)-len(diff),changed=diff,
          matchingByRoot=dict(Counter(k.split('/')[0] for k in first if first[k]==last[k])),
          original=first[key],observed=last[key],logModifiedUTC=datetime.fromtimestamp(log.stat().st_mtime,timezone.utc).isoformat(),
          logBytes=log.stat().st_size,player=player,shutdown=True,launcher='unknown',
          start=sha(BASE/'start/protected.json'),finish=sha(BASE/'finish/protected.json'))
with (BASE/'finish/discrepancy.json').open('x',encoding='utf8') as f:json.dump(data,f,indent=2)
print(data)