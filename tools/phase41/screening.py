"""Cross-check audio layers, all video mappings and contact timing after the last capture."""
import csv,json,sys,re
from collections import defaultdict
from validate import BASE,load,require,sha
name=sys.argv[1]
require(re.fullmatch('[A-Za-z0-9_-]+',name),'use a new name')
out=BASE/name
out.mkdir()
films={"grade09":"ascent9","lodge09":"threshold9","drive09":"drive9","drivePrior9":"previous9","turn09":"water9","ramble09":"ramble9","storm09":"squall9","synth09":"synthetic9","listenA":"returnA9","listenB":"returnB9"}
rows=['# Fell stereo recordings','','Real elapsed seconds. Sync columns use absolute picture-to-mixer error for the selected source frame. A repeated frame retains its own observed time. The stereo difference is left minus right. Full counts samples at either signed limit. Silence counts all-zero 10 ms blocks. Levels refer to game PCM before encoding.','','| Player | Film | Seconds | Source / output | Median / p95 / max ms | Largest capture gap ms | L / R / difference dBFS | Peak L / R | Full L / R | Silence | Mapping |','|---|---|---:|---:|---|---:|---|---|---|---:|---|']
def fmt(a,n=1):return ' / '.join(f'{v:.{n}f}' for v in a)
contacts=['','## Contact callbacks','','Repeated means consecutive equal clip IDs. Late and missing events are included in the non-OK column. This is timing at the game mixer. The physical device delay is unknown. The isolated contact sweep uses an automatic pace.','','| Log | Plants | Non-OK | Repeat | Max delay ms | Distinct clips by material |','|---|---:|---:|---:|---:|---|']
def events(run):
    with (BASE/run/'contacts.csv').open(encoding='utf-8-sig') as f:items=list(csv.DictReader(f))
    if not items:return
    bank=defaultdict(set)
    for x in items:bank[x['surface']].add(x['clip'])
    non=sum(x['status']!='ok' for x in items)
    reps=sum(x['clip']==y['clip'] for x,y in zip(items,items[1:]))
    delay=max(float(x['latencyMs']) for x in items)
    clips=', '.join(k+' '+str(len(v)) for k,v in sorted(bank.items()))
    contacts.append(f'| [{run}](../{run}/contacts.csv) | {len(items)} | {non} | {reps} | {delay:.3f} | {clips} |')
    if run=='contact09':require(len(bank)==11 and min(map(len,bank.values()))>=6,'recorded surfaces')
for source,film in films.items():
    path=BASE/film
    v=load(path/'sync.json')
    require(v['source']==source and v['verifiedDecode'] and v['sha256']==sha(path/'play.mp4'),film)
    with (path/'alignment.csv').open() as f:m=list(csv.DictReader(f))
    require(len(m)==v['encodedFrames'] and all(int(p['output'])==i and 0<=int(p['source'])<v['inputFrames'] for i,p in enumerate(m)),film)
    require(all(float(a['audioSeconds'])<float(b['audioSeconds']) and int(a['source'])<=int(b['source']) for a,b in zip(m,m[1:])),film)
    require(abs(max(abs(float(a['errorMs'])) for a in m)-v['absoluteSyncMs_p50_p95_max'][2])<.001,film)
    cells=[f'[{source}](../{source}/live-mix.wav)',f'[{film}](../{film}/play.mp4)',f"{v['duration']:.2f}",str(v['inputFrames'])+' / '+str(len(m)),fmt(v['absoluteSyncMs_p50_p95_max']),f"{v['maxWallGapMs']:.1f}",fmt(v['rmsDBFS']+[v['diffDBFS']]),fmt(v['peak'],3),fmt(v['fullScale'],0),str(v['zero10ms']),f'[CSV](../{film}/alignment.csv) · [stats](../{film}/sync.json)']
    rows.append('| '+' | '.join(cells)+' |')
    events(source)
events('contact09')
(out/'screening.md').write_text('\n'.join(rows+contacts)+'\n',encoding='utf8')
print(len(films),'verified')
