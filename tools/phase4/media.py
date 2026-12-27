"""Offline same-take checks. Original levels and stereo, no normalization in film."""
import numpy as np
import soundfile as sf
import json,csv,sys,re,hashlib,subprocess
from pathlib import Path
from collections import Counter
from validate import ROOT,BASE,require,load,sha
name=sys.argv[1]
require(re.fullmatch('[a-zA-Z0-9_-]+',name),'label')
out=BASE/name
out.mkdir()
catalogue={}
lines=['# Same-take recordings','','The original WAV begins at player initialization. Film time starts at the first captured frame. Offset is the difference between the recorded sample head of the chosen source frame and each output frame on the fitted clock. This is independent of the boot trigger latency. The headset and DAC are outside both measurements.','','| Take | Video s | Source frames | Offsets p50 / p95 / max ms | Peak L / R dBFS | RMS L / R dBFS | Correlation | Full scale L / R | Silent 10 ms |','|---|---:|---:|---:|---:|---:|---:|---:|---:|']
def db(x):
    return np.round(20*np.log10(np.maximum(1.e-10,x)),2).tolist()
def stereo(y):
    return dict(peak=db(np.max(abs(y),axis=0)),rms=db(np.sqrt(np.mean(y*y,axis=0))),
        correlation=round(float(np.corrcoef(y.T)[0,1]),4),
        difference=db(np.sqrt(np.mean((y[:,0]-y[:,1])**2))),
        fullScale=np.sum(abs(y)>=32767/32768,axis=0).tolist(),
        silence10=int(np.sum(np.max(abs(y[:len(y)//480*480].reshape(-1,960)),axis=1)==0)))
def joined(a):return ' / '.join(str(round(x,2)) for x in a)
rows=['','## Foot plants','','Intervals use the player tap inside the uninterrupted take only. Additional steep bank probes after the grade film are reported separately in the CSV. A longer pause during door use is intentional.','','| Take | Total | L / R | Surface count | Contact interval min / median ms | Callback latency median / p95 / max ms | Status |','|---|---:|---:|---|---:|---:|---|']
for ident in sys.argv[2:]:
    require(re.fullmatch('[a-zA-Z0-9_-]+',ident),'folder')
    folder=BASE/ident
    meta=load(folder/'sync.json')
    src=BASE/meta['source']
    movie=folder/'play.mp4'
    require(sha(movie)==meta['sha256'] and meta['verifiedDecode'],'changed media')
    streams=load(src/'scenario.json')
    start=meta['firstTapSec']
    wav=src/'live-mix.wav'
    y,hz=sf.read(wav,dtype='float32')
    require(hz==48000 and y.shape[1]==2,'audio format')
    segment=y[round(start*hz):round(meta['lastTapSec']*hz)]
    stats=stereo(segment)
    if ident in ('drive','returnB'):
        stats['steadyCab']=stereo(segment[hz*11:hz*15])
        stats['steadyChase']=stereo(segment[hz*17:hz*24])
    if ident=='water':
        stats['turns']=[stereo(segment[a*hz:b*hz]) for a,b in [(0,2),(4,6),(9,11),(15,16)]]
    if ident in ('threshold','returnA','synthetic'):
        stats['door']=[stereo(segment[a*hz:b*hz]) for a,b in [(16,18),(19,21),(22,24)]]
    packet=json.loads(subprocess.check_output(['ffprobe','-v','error','-show_streams','-of','json',movie]))
    video,audio=packet['streams']
    require(audio['channels']==2 and abs(float(video['duration'])-float(audio['duration']))<.055,'A/V mux')
    require(int(video['nb_frames'])==meta['encodedFrames'],'count')
    require(load(src/'pose.json')['build']==load(BASE/'survey07'/'startup.json')['build'],'source')
    lines.append(f"| [{ident}](../{ident}/play.mp4) · [PCM](../{src.name}/live-mix.wav) · [sync](../{ident}/alignment.csv) | {meta['duration']:.2f} | {meta['inputFrames']} | {joined(meta['absoluteSyncMs_p50_p95_max'])} | {joined(stats['peak'])} | {joined(stats['rms'])} | {stats['correlation']} | {joined(stats['fullScale'])} | {stats['silence10']} |")
    allSteps=list(csv.DictReader((src/'contacts.csv').open()))
    steps=[r for r in allSteps if start<=float(r['plantSec'])<=meta['lastTapSec']]
    summary=dict(contacts=len(steps),other=len(allSteps)-len(steps))
    if steps:
        times=np.array([float(r['plantSec']) for r in steps])
        latency=np.array([float(r['latencyMs']) for r in steps])
        summary.update(surfaces=Counter(r['surface'] for r in steps),feet=Counter(r['foot'] for r in steps),
            intervals=np.percentile(1000*np.diff(times),[0,50]).tolist(),latency=np.percentile(latency,[50,95,100]).tolist(),
            statuses=Counter(r['status'] for r in steps),
            repeats=sum(a['clip']==b['clip'] for a,b in zip(steps,steps[1:])))
        surfaces=', '.join(f'{k} {v}' for k,v in summary['surfaces'].items())
        rows.append(f"| [{ident}](../{src.name}/contacts.csv) | {len(steps)} | {summary['feet']['L']} / {summary['feet']['R']} | {surfaces} | {joined(summary['intervals'])} | {joined(summary['latency'])} | {dict(summary['statuses'])} |")
    catalogue[ident]=dict(info=meta,measure=stats,step=summary,wavHash=sha(wav),scenario=streams)
    print(ident,stats['fullScale'],stats['silence10'],summary.get('statuses'))
(out/'media.json').write_text(json.dumps(catalogue,indent=2,allow_nan=False))
(out/'media.md').write_text('\n'.join(lines+rows+['','[Window measurements, scenario details and SHA-256](media.json)','']),encoding='utf8')
