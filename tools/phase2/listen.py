"""Audit local Soundings callback taps. Run with unused listen* destination and run names."""
import csv, hashlib, json, re, sys, wave
from pathlib import Path
import numpy as np

BASE=Path(__file__).resolve().parents[2]/"evidence"/"phase2"

def db(power):
    return round(float(10*np.log10(max(1e-14,power))),2)

def stats(samples,rate):
    block=rate//5
    n=len(samples)//block
    data=samples[:n*block].reshape(n,block)
    spectrum=np.abs(np.fft.rfft(data*np.hanning(block),axis=1))**2
    spectrum[:,0]=0
    mean=spectrum.mean(axis=0)
    hz=np.fft.rfftfreq(block,1/rate)
    return dict(
        duration_s=round(len(samples)/rate,4),
        rms_dbfs=db(np.mean(samples**2)),peak_dbfs=db(np.max(abs(samples))**2),
        full_scale=int(np.count_nonzero(abs(samples)>=32767/32768)),
        mean=round(float(np.mean(samples)),6),
        largest_step=round(float(np.max(np.abs(np.diff(samples)))),5),
        dominant_hz=round(float(hz[mean.argmax()]),1),
        peak_bin_share_percent=round(float(mean.max()/mean.sum()*100),2),
        above_2khz_relative_db=db(mean[hz>2000].sum()/mean.sum()),
        rms_span_db_p90_p10=round(float(np.diff(np.percentile(10*np.log10(1e-14+np.mean(data**2,axis=1)),[10,90]))[0]),2))

def audit(name):
    folder=BASE/name
    tap=folder/'live-mix.wav'
    with wave.open(str(tap),'rb') as w:
        rate=w.getframerate()
        assert w.getnchannels()==1 and w.getsampwidth()==2 and w.getcomptype()=='NONE'
        y=np.frombuffer(w.readframes(w.getnframes()),'<i2')/32768.
        assert len(y)==w.getnframes() and len(y)>rate
    result=dict(run=name,sha256=hashlib.sha256(tap.read_bytes()).hexdigest(),rate_hz=rate,
                settings=json.loads((folder/'scenario.json').read_text(encoding='utf-8-sig')),
                build=json.loads((folder/'startup.json').read_text())['build'],
                whole=stats(y,rate),seconds=[stats(y[i:i+rate],rate) for i in range(0,len(y)-rate+1,rate)])
    if (folder/'frames.csv').exists() and result['settings']['trial'] in ['sound','cross']:
        with (folder/'frames.csv').open() as stream:
            rows=list(csv.DictReader(stream))
        elapsed=sum(float(row['ms']) for row in rows)/1000.
        end=len(y)/rate
        t=np.cumsum([float(row['ms']) for row in rows])/1000.+end-elapsed
        result['alignment']=dict(end_of_frames_s=end,elapsed_s=elapsed,first_frame_s=float(t[0]),
                                 first_simTime_s=float(rows[0]['simTime']) if 'simTime' in rows[0] else None)
        times={}
        for k in ['bridge','tunnel']:
            a=t[[r[k]=='True' for r in rows]]
            if a.size:
                times[k]=[float(a[0]),float(a[-1])]
        result['events']=times
        result['windows']={}
        for k,(lo,hi) in times.items():
            for label,start,stop in [('before',lo-3.4,lo-.4),('inside',(lo+hi)/2-1.5,(lo+hi)/2+1.5),('after',hi+.4,hi+3.4),('full',lo+.4,hi-.4)]:
                samples=y[int(start*rate):int(stop*rate)]
                indices=np.where((t>=start)&(t<stop))[0]
                speed=np.mean([float(rows[i]['speed']) for i in indices])
                result['windows'][k+'_'+label]=dict(time_s=[round(start,3),round(stop,3)],speed_mps=round(float(speed),2),**stats(samples,rate))
    return result

if __name__=='__main__':
    target,*names=sys.argv[1:]
    assert re.fullmatch('listen[A-Za-z0-9_-]+',target) and names
    assert all(re.fullmatch('[A-Za-z0-9_-]+',n) for n in names)
    out=BASE/target
    out.mkdir()
    for name in names:
        data=audit(name)
        (out/(name+'.json')).write_text(json.dumps(data,indent=2,allow_nan=False)+'\n')
        print(name,data['whole'])
        if 'events' in data:
            print(data['alignment'],data['events'])
            for key,m in data['windows'].items():print(key,m['speed_mps'],m['rms_dbfs'],m['peak_dbfs'],m['dominant_hz'],m['peak_bin_share_percent'])
