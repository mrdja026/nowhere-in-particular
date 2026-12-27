"""Independent fixed-gain stereo excerpts matched to full-take BS.1770 loudness.
Original WAV files remain untouched. Invoke only outside primary benchmarks.
"""
from pathlib import Path
import json, subprocess, sys, csv, re, hashlib, wave, math
import numpy as np
base=Path(__file__).resolve().parents[3]/'evidence/phase41'
assert all(re.fullmatch('[A-Za-z0-9_-]+',r) for r in sys.argv[1:])
out=base/'audition'/sys.argv[1]
out.mkdir()
result={}
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
for run in sys.argv[2:]:
    src=base/run
    wav=src/'live-mix.wav'
    probe=subprocess.run(['ffmpeg','-nostdin','-hide_banner','-nostats','-threads','1','-i',str(wav),'-filter_threads','1','-af','ebur128=peak=true:framelog=verbose','-f','null','-'],capture_output=True,text=True,check=True).stderr.rsplit('Summary:',1)[1]
    (out/(run+'.txt')).write_text(probe)
    values=[float(re.search(r'\b'+s+r':\s+([-0-9.]+)',probe).group(1)) for s in ('I','LRA','Peak')]
    gain=min(-24-values[0],-1-values[2])
    rows=list(csv.DictReader((src/'sync.csv').open()))
    marks=list(csv.DictReader((src/'contacts.csv').open()))
    with wave.open(str(wav)) as s:
        assert s.getnchannels()==2 and s.getsampwidth()==2 and s.getframerate()==48000
        hz=s.getframerate()
        pcm=np.frombuffer(s.readframes(s.getnframes()),dtype='<i2').reshape((-1,2))
    first=float(rows[0]['tapSec'])
    def changes():
        for j,r in enumerate(marks):
            if j and marks[j-1]['surface']!=r['surface']:
                yield {'step':j+1,'s':float(r['plantSec']),'surface':r['surface']}
    rec=result[run]=dict(sha=sha(wav),LUFS=values[0],LRA=values[1],dBTP=values[2],gain=round(gain,1),start=first,frames=len(rows),contacts=len(marks),stepIssues=sum(r['status']!='ok' for r in marks),fullScaleSamples=int((np.abs(pcm.astype('i'))>=32767).sum()),changes=list(changes()),duration=len(pcm)/hz)
    print(run,values,rec['gain'],rec['start'],len(marks),rec['stepIssues'],rec['fullScaleSamples'],rec['changes'][:6])
    dst=out/(run+'.wav')
    with wave.open(str(dst),'wb') as w:
        w.setnchannels(2);w.setsampwidth(2);w.setframerate(hz)
        v=np.rint(pcm.astype('f')*10**(gain/20))
        assert abs(v).max()<32767
        w.writeframes(v.astype('<i2').tobytes())
    rec['matchedSha']=sha(dst)
(out/'loudness.json').write_text(json.dumps(result,indent=2)+'\n')
