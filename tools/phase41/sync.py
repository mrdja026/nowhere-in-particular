"""Conform the same run's real-time screen frames to the stereo callback clock. No scene cuts."""
from pathlib import Path
import csv, json, sys, subprocess, hashlib, wave
import numpy as np
base=Path(__file__).resolve().parents[2]/'evidence/phase41'
src=base/sys.argv[1]
out=base/sys.argv[2]
assert src.resolve().parent==out.resolve().parent==base
out.mkdir()
rows=list(csv.DictReader((src/'sync.csv').open()))
wall,tap,dsp=np.array([[float(r[k]) for k in ('wallSec','tapSec','dspSec')] for r in rows]).T
assert np.all(np.diff(wall)>0) and np.all(np.diff(tap)>=0)
assert [int(r['frame']) for r in rows]==list(range(len(rows)))
audio=src/'live-mix.wav'
with wave.open(str(audio)) as w:
    assert w.getnchannels()==2 and w.getsampwidth()==2
    hz=w.getframerate()
    data=np.frombuffer(w.readframes(w.getnframes()),'<i2').reshape(-1,2)/32768.
    assert len(data)/hz>=tap[-1]-.001
# The callback is block-based. Fit a smooth monotonic estimate locally, retain raw offsets.
offset=tap-wall
clock=wall+np.array([np.median(offset[max(0,i-10):i+11]) for i in range(len(wall))])
clock=np.maximum.accumulate(clock)
rate=30
timeline=np.arange(clock[0],min(clock[-1],len(data)/hz),1/rate)
picks=np.searchsorted((clock[1:]+clock[:-1])*.5,timeline)
movie=out/'play.mp4'
cmd=['ffmpeg','-v','error','-n','-f','image2pipe','-framerate',str(rate),'-c:v','mjpeg','-i','pipe:0',
    '-ss',str(clock[0]),'-i',str(audio),'-t',str(len(timeline)/rate),'-c:v','libx264','-threads','6','-pix_fmt','yuv420p','-preset','fast','-crf','15','-c:a','aac','-b:a','256k','-movflags','+faststart',str(movie)]
with subprocess.Popen(cmd,stdin=subprocess.PIPE) as enc, (out/'alignment.csv').open('x') as log:
    log.write('output,source,wallSeconds,tapSeconds,audioSeconds,errorMs\n')
    for n,i in enumerate(picks):
        enc.stdin.write((src/'motion'/('%05d.jpg'%i)).read_bytes())
        log.write(f'{n},{i},{wall[i]},{tap[i]},{timeline[n]:.6f},{(tap[i]-timeline[n])*1000:.3f}\n')
assert enc.returncode==0
subprocess.run(['ffmpeg','-v','error','-xerror','-i',str(movie),'-f','null','-'],check=True)
data=data[round(hz*clock[0]):round(hz*clock[-1])]
dur=len(data)/hz
rms=lambda x: (20*np.log10(np.sqrt(np.mean(x*x,axis=0))+1e-14)).tolist()
stats=dict(source=src.name,output=movie.name,wallSeconds=wall[-1],duration=dur,inputFrames=len(rows),encodedFrames=len(timeline),
           maxWallGapMs=max(np.diff(wall))*1000,firstTapSec=clock[0],lastTapSec=clock[-1],
           absoluteSyncMs_p50_p95_max=np.percentile(np.abs(tap[picks]-timeline)*1000,[50,95,100]).tolist(),
           deltaDspWallMs=1000*((dsp[-1]-dsp[0])-(wall[-1]-wall[0])),rmsDBFS=rms(data),diffDBFS=rms(data[:,0]-data[:,1]),
           peak=np.max(abs(data),axis=0).tolist(),fullScale=np.sum(abs(data)>=32767/32768,axis=0).tolist(),
           zero10ms=int(np.sum(np.max(abs(data[:len(data)//480*480].reshape(-1,960)),axis=1)==0)),
           verifiedDecode=True,sha256=hashlib.sha256(movie.read_bytes()).hexdigest())
print(stats)
(out/'sync.json').write_text(json.dumps(stats,indent=2))
