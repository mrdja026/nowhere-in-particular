"""Audit the entire shipped player's tap and every contact, including frame-stepped tests."""
from validate import BASE,require,load
from pathlib import Path
from collections import Counter
import soundfile as sf
import numpy as np
import json,sys,csv,re
name=sys.argv[1]
require(re.fullmatch('[a-zA-Z0-9_-]+',name),'output name')
out=BASE/name
out.mkdir()
runs=[spec.split()[0] for group in load(Path(__file__).with_name('series.json')).values() for spec in group]
require(len(runs)==len(set(runs)),'repeat')
stat={}
counts=Counter()
used=set()
issues=[]
total=0
lines=['# Whole-player audio audit','','[Timing in each uninterrupted movie](../stereo07/media.md) uses only its corresponding in-film portion. Here the full diagnostic PCM file includes initialization, stops, scripted jumps and post-film probes. The recorder has a duration cap. 10 ms means 480 consecutive silent frames in both channels on a fixed grid. The last partial bin is excluded. Waveform thresholds alone cannot exclude all audible gaps.','',
'| Player | PCM s | Max absolute L / R | Full scale L / R | Silent 10 ms | Max callback ms | Events | Closest ms | Latest ms | Issues |',
'|---|---:|---:|---:|---:|---:|---:|---:|---:|---|']
def joined(v):return ' / '.join(map(str,v))
for run in runs:
    p=BASE/run
    require((p/'process.log').exists(),run)
    with sf.SoundFile(p/'live-mix.wav') as wav:
        require(wav.channels==2 and wav.samplerate==48000 and wav.subtype=='PCM_16','format')
        clip=np.zeros(2,dtype=int)
        peak=np.zeros(2,dtype=int)
        silent=0
        for block in wav.blocks(blocksize=480000,dtype='int32'):
            a=np.abs(block.astype('int64')>>16)
            clip+=(a>=32767).sum(axis=0)
            peak=np.maximum(peak,a.max(axis=0))
            silent+=int((a[:len(a)//480*480].reshape(-1,960).max(axis=1)==0).sum())
        dur=round(len(wav)/48000,3)
    cb=float((p/'audio.txt').read_text(encoding='utf-8-sig').splitlines()[0].split()[-1])
    rows=list(csv.DictReader((p/'contacts.csv').open()))
    counts.update(r['status'] for r in rows)
    used.update(r['clip'] for r in rows)
    defects=Counter()
    intervals=[]
    for i,r in enumerate(rows):
        if r['status']!='ok':defects[r['status']]+=1
        if not r['clip'].startswith(r['surface']+'_'):defects['surfaceMismatch']+=1
        if not 0<=float(r['latencyMs'])<=42:defects['latency']+=1
        if i:
            prev=rows[i-1]
            if r['frame']==prev['frame'] or r['clip']==prev['clip']:defects['duplicate']+=1
            intervals.append(round((float(r['plantSec'])-float(prev['plantSec']))*1000,3))
    if defects:issues.append(run)
    latest=max([float(r['latencyMs']) for r in rows],default=None)
    gap=min(intervals,default=None)
    total+=len(rows)
    stat[run]=dict(seconds=dur,peak=peak.tolist(),fullScale=clip.tolist(),silent=silent,callback=cb,events=len(rows),shortest=gap,maxLatency=latest,issues=defects)
    values=[f'[{run}](../{run}/contacts.csv)',f'[{dur}](../{run}/live-mix.wav)',joined(peak),joined(clip),silent,cb,len(rows),gap if gap!=None else '-',latest if rows else '-',dict(defects) if defects else 'none']
    lines.append('| '+' | '.join(map(str,values))+' |')
summary=dict(launches=len(runs),events=total,status=counts,problems=issues,takes=len(used),fullScale=sum(sum(a['fullScale']) for a in stat.values()),silent=sum(a['silent'] for a in stat.values()))
lines+=['','## Interpretation','',f"{total} plants across {len(runs)} launches. {len(used)} distinct clip IDs. Status counts {dict(counts)}. {summary['fullScale']} full-scale samples and {summary['silent']} silent bins in complete taps.",'',
'Closest is the shortest request interval on the tap cursor. Latest is the greatest delay from request to voice start on that same clock. This cursor can remain still between mix blocks. A zero delay is compatible with buffered output. Duplicate means adjacent equal clip ID or frame. A turn may plant the same foot again after a pause. The diagnostic walk07 advances a pre-set movement in a handful of frames. Multiple foot requests fall inside one audio block. These bursts are a failure as natural cadence evidence. See the stride, footing and ramble movies for real-time pace.','',
'[All measurements and clip IDs](events.json)']
(out/'events.md').write_text('\n'.join(lines)+'\n',encoding='utf8')
(out/'events.json').write_text(json.dumps(dict(summary=summary,used=sorted(used),runs=stat),indent=2))
print(summary)
