"""Independent same-player listening windows and sole-contact frames."""
import csv, json, hashlib, sys, wave
from pathlib import Path
from PIL import Image, ImageDraw
import numpy as np

base=Path(__file__).resolve().parents[3]
assert sys.argv[1].replace('_','').isalnum()
out=base/'evidence/phase41/audition'/sys.argv[1]
out.mkdir()
d={}
def sha(path):
    with path.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
manifest=json.loads((base/'evidence/phase41/motor/register.json').read_text())
for k in ('1145','1146','import'):
    assert sha(base/manifest[k]['path'])==manifest[k]['sha256']
def db(x):return round(float(20*np.log10(max(1e-8,x))),3)
def spectral(x,hz):
    mono=x.mean(axis=1)
    n=hz//2
    z=mono[:len(mono)//n*n].reshape(-1,n)*np.hanning(n)
    power=(np.abs(np.fft.rfft(z))**2).mean(axis=0)
    f=np.fft.rfftfreq(n,1/hz)
    scale=2/n**2/(3/8)
    result={'rms':db(np.sqrt((x*x).mean())),'peak':db(abs(x).max())}
    for a,b in [(35,180),(180,650),(650,2200),(2200,6000),(6000,15000)]:
        result[f'{a}-{b} Hz']=db(np.sqrt(scale*power[(f>=a)&(f<b)].sum()))
    result['peakBassHz']=int(f[18+np.argmax(power[18:90])])
    return result
def lines(v,hz):
    m=v if v.ndim==1 else v.mean(axis=1)
    p=20*np.log10(abs(np.fft.rfft(m*np.hanning(len(m))))*2/len(m)+1e-10)
    f=np.fft.rfftfreq(len(m),1/hz)
    peaks=np.where((p[1:-1]>p[:-2])&(p[1:-1]>p[2:]))[0]+1
    top=[]
    for j in peaks[np.argsort(p[peaks])[::-1]]:
        if len(top)>=6:break
        if all(abs(f[j]-a)>4 for a,b in top):
            top.append((round(float(f[j]),1),round(float(p[j]),1)))
    return top
def source_peaks():
    for name in ('pull','lift','idle'):
        with wave.open(str(base/'evidence/phase41/motor'/(name+'.wav'))) as w:
            v=np.frombuffer(w.readframes(w.getnframes()),dtype='<i2').astype('f')/32768
            yield name,lines(v,w.getframerate())
def inspect(p):
    sync=list(csv.DictReader((p/'sync.csv').open()))
    with wave.open(str(p/'live-mix.wav')) as w:
        assert w.getnchannels()==2 and w.getsampwidth()==2
        hz=w.getframerate()
        x=np.frombuffer(w.readframes(w.getnframes()),dtype='<i2').astype('f').reshape(-1,2)/32768
    start=float(sync[0]['tapSec'])
    stamp={'path':p.relative_to(base).as_posix(),'start':start,'hz':hz,'audiosha256':sha(p/'live-mix.wav'),
           'peak':db(abs(x).max()),'fullScaleSamples':int((abs(x)>=32767/32768).sum()),'length':len(x)/hz}
    c=list(csv.DictReader((p/'contacts.csv').open()))
    if c:
        stamps=[j for j,r in enumerate(c) if j and r['surface']!=c[j-1]['surface']]
        stamp['steps']=len(c)
        stamp['badSteps']=sum(r['status']!='ok' for r in c)
        stamp['boundary']=[]
        page=Image.new('RGB',(3*496,2*304))
        pen=ImageDraw.Draw(page)
        for row,i in enumerate((stamps[0],stamps[-1])):
            for col,j in enumerate((i-1,i,i+1)):
                hit=c[j]
                frame=min(sync,key=lambda w:abs(float(w['tapSec'])-float(hit['plantSec'])))
                path=p/'motion'/('%05d.jpg'%int(frame['frame']))
                with Image.open(path) as shot:
                    page.paste(shot.resize((496,279)),(496*col,row*304))
                pen.text((496*col+6,row*304+282),f"{j+1}. {hit['surface']} {hit['foot']} {hit['plantSec']} s / frame {frame['frame']}")
                stamp['boundary'].append(dict(hit,index=j+1,picture=frame['frame'],frameTime=frame['tapSec']))
        page.save(out/(p.name+'.jpg'),quality=94)
    else:
        stamp['strongestCabinLines']=lines(x[hz*11:hz*16],hz)
        stamp['windows']={}
        for key,a,b in [('acceleration',0,3.5),('cab',10,15),('chase',20,25),('steady',25,30)]:
            v=x[round(hz*(a+start)):round(hz*(b+start))]
            stamp['windows'][key]=spectral(v,hz)
        flip=next(r for r in sync if r['cockpit']=='False')
        t=float(flip['tapSec'])
        stamp['switchSec']=t
        for a,b in [(-.5,0),(0,.5)]:
            stamp['switch'+str(a)]=spectral(x[round((t+a)*hz):round((t+b)*hz)],hz)['rms']
    return stamp
d['sources']=dict(source_peaks())
for r in sys.argv[2:]:
    p=base/'evidence'/r
    d[r]=inspect(p)
    print(r,{k:v for k,v in d[r].items() if k not in ('audiosha256','boundary')})
(out/'audit.json').write_text(json.dumps(d,indent=2)+'\n')
