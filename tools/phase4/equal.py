"""Constant-gain AB of whole lodge walks from uncompressed device taps."""
from validate import BASE,load,require,sha
import json,re,sys,subprocess
import soundfile as sf
import numpy as np
name=sys.argv[1]
require(re.fullmatch('[A-Za-z0-9_-]+',name),'label')
out=BASE/name
out.mkdir()
def meter(y):
    data=subprocess.run(['ffmpeg','-hide_banner','-nostats','-f','f32le','-ar','48000','-ac','2','-i','-',
         '-filter:a','ebur128=peak=true:framelog=verbose','-f','null','-'],input=y.astype('<f4').tobytes(),capture_output=True,check=True)
    msg=data.stderr.decode().split('Summary:')[-1]
    return [float(re.search(k+r':\s+([-0-9.]+)',msg)[1]) for k in ('I','Peak')]
summary={}
for label in ('synthetic','threshold'):
    s=load(BASE/label/'sync.json')
    source=BASE/s['source']/'live-mix.wav'
    y,sr=sf.read(source)
    require(sr==48000 and y.shape[1]==2,'format')
    start=round(sr*s['firstTapSec'])
    stop=round(sr*s['lastTapSec'])
    x=y[start:stop]
    loud,pk=meter(x)
    gain=-24-loud
    z=x*10**(gain/20)
    require(np.max(abs(z))<1,'would clip')
    f=out/(label+'.wav')
    sf.write(f,z,sr,subtype='PCM_24')
    after,peak=meter(sf.read(f)[0])
    require(abs(after+24)<.2 and peak<-1,'match')
    summary[label]=dict(source=s['source'],sourceHash=sha(source),start=start,stop=stop,originalLUFS=loud,
        beforeDbTP=pk,dbAdded=gain,finalLUFS=after,afterDbTP=peak,hash=sha(f))
(out/'meter.json').write_text(json.dumps(summary,indent=2))
print(summary)