from pathlib import Path
import io
import json
import wave
import zipfile

import numpy as np
from scipy.signal import resample_poly
import soundfile as sf

base = Path('evidence/phase4/foley')
archive = base/'nox04'/'Essentials_Series_NOX_SOUND.zip'
z = zipfile.ZipFile(archive)
def mono(file):
    x,rate=sf.read(io.BytesIO(z.read(file)))
    assert x.ndim==1 and rate==48000
    return x
def db(x):
    return float(20*np.log10(np.maximum(x, 1e-10)))
def write(name,samples,sr=48000):
    with wave.open(str(name),'wb') as output:
        output.setparams((1,2,sr,len(samples),'NONE','not compressed'))
        output.writeframes(np.rint(np.clip(samples,-1,1)*32767).astype('<i2').tobytes())
def audit(x):
    ms=48
    p=np.max(abs(x))
    t=np.argmax(abs(x))
    frames=np.sqrt(np.mean(x[:(len(x)//ms)*ms].reshape(-1,ms)**2,1))
    active=np.nonzero(frames>max(frames)*.024)[0]
    attack=np.nonzero(frames>max(frames)*.126)[0][0]
    return [len(x)//ms,int(active[0]),int(attack),int(t//ms),int(active[-1]),round(db(p),2),round(db(np.sqrt(np.sum(x*x)/12000)),2)]
if __name__=='__main__':
    import sys
    out=base/sys.argv[1]
    out.mkdir()
    groups={}
    for f in sorted(z.namelist()):
        if '_Walk' in f and f.lower().endswith('.wav'):
            groups.setdefault(Path(f).stem.rsplit('_',1)[0],[]).append(f)
    for key,files in groups.items():
        print(key,len(files),[audit(mono(f)) for f in files[:3]])
        seg=[]
        for f in files:
            x=mono(f)
            y=resample_poly(x,1,3)
            seg.extend([.7*y/np.max(abs(y)),np.zeros(1800)])
        write(out/(key+'.wav'),np.concatenate(seg),16000)
    (out/'measurements.json').write_text(json.dumps({Path(file).name:audit(mono(file)) for files in groups.values() for file in files}))
