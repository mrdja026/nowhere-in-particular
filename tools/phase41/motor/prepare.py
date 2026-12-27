"""Build a diesel idle and order-tracked power / lift bands from real recordings at 48 kHz."""
from pathlib import Path
import json,struct,hashlib
import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfiltfilt, hilbert, fftconvolve
from scipy.ndimage import gaussian_filter1d,uniform_filter1d

base=Path(__file__).resolve().parents[3]
src=base/'evidence/phase41/motor'
output=base/'Test/Assets/Resources/Engine41'
output.mkdir(parents=True,exist_ok=True)
fs=48000
register={}
def filt(x,l,h,n=3):
    return sosfiltfilt(butter(n,[l,h],btype='bandpass',fs=fs,output='sos'),x)
def read(name):
    m=json.loads((src/(name+'.json')).read_text())
    f=base/m['path']
    assert hashlib.sha256(f.read_bytes()).hexdigest()==m['sha256']
    x,s=sf.read(f)
    assert x.ndim==1 and s==fs
    register[name]=m
    return x
def join(a,b,N):
    w=.5-.5*np.cos(np.linspace(0,np.pi,N))
    return np.r_[a[:-N],a[-N:]*(1-w)+b[:N]*w,b[N:]]
def close(x,N):
    return join(x,x[:N],N)[N:]
def condition(x):
    env=np.sqrt(np.maximum(1e-7,uniform_filter1d(x*x,fs//5,mode='wrap')))
    clean=x/np.maximum(.6*env.mean(),env)
    clean=np.tanh(clean*.202)
    return clean-np.mean(clean)
idle=read('1145')
blips=read('1146')
# Align the idle seam by normalized waveform correlation over a long overlap.
n=fs//3
ref=idle[fs*9:fs*9+n]
tail=idle[fs*23:fs*25]
score=fftconvolve(tail,ref[::-1],mode='valid')
end=23*fs+np.argmax(score)+n
x=condition(close(filt(idle,38,6400)[fs*9:end],n))
register['1145'].update(trim=[9,end/fs],crossfade=n/fs,highpass=38,lowpass=6400)
# Follow the real firing phase on the noisy sweep. Smooth the estimates and
# interpolate in the original waveform, retaining combustion, rattles and hiss.
pulse=filt(blips,34,83,5)
phase=np.unwrap(np.angle(hilbert(pulse)))/(2*np.pi)
# A 14 ms standard deviation removes cycle jitter from the *clock* only.
stride=48
phase_smooth=gaussian_filter1d(phase[::stride],14)
clock=np.interp(np.arange(len(phase))/stride,np.arange(len(phase_smooth)),phase_smooth)
wave=filt(blips,46,260)
# Retain the high mechanical noise at original speed. Warping the whole
# recording made the 680 Hz fan resonance sweep on each power stroke.
from scipy.signal import iirnotch,filtfilt
noise=filt(blips,290,5300)
noise=filtfilt(*iirnotch(684,8,fs),noise)
ranges=[[(14.02,14.25),
    (15.89,16.11),(16.42,16.62),(17.30,17.58),(17.94,18.29),(19.32,19.62),
    (20.05,20.36),(24.20,24.45),(25.16,25.39),(26.36,26.58),
    (27.09,27.33),(28.03,28.25),(29.89,30.08),(30.37,30.58),(30.88,31.18)],
    [(16.64,16.96),(17.57,17.89),(18.30,18.96),(19.58,19.96),(20.39,20.95),
     (21.35,21.73),(24.45,24.87),(25.38,25.69),(26.57,26.94),(27.33,27.82),
     (28.29,28.72),(30.54,30.82),(31.18,31.69)]]
# Each normalised cycle is 800 samples, giving 60 Hz (1800 rpm on this four).
def band(segments):
    waves=[]
    textures=[]
    for start,end in segments:
        i,j=int(start*fs),int(end*fs)
        if np.min(np.diff(clock[i:j]))*fs<31: continue
        a,b=int(np.ceil(clock[i])),int(np.floor(clock[j]))
        if b-a<8:continue
        w=np.interp(np.arange((b-a)*800)/800+a,clock[i:j],wave[i:j])
        waves.append((start,end,w/np.std(w)))
        textures.append(noise[i:j])
    result=waves[0][2]
    for _,_,w in waves[1:]:
        result=join(result,w,3200)
    result=close(result,3200)
    # Overlap non-transposed mechanical texture across power/lift transitions.
    texture=0.
    for offset in (0,3,5):
        srcs=textures[offset:]+textures[:offset]
        residual=srcs[0]
        for w in srcs[1:]:residual=join(residual,w,2000)
        residual=close(residual,2000)
        cut=np.resize(residual,len(result)+3200)
        texture+=np.roll(close(cut,3200),offset*12314)
    texture=condition(texture)
    blend=condition(result)*.80+texture*.57
    return condition(blend),[(start,end,len(w)) for start,end,w in waves]
y,up=band(ranges[0])
z,down=band(ranges[1])
register['1146'].update(power=up,lift=down,crossfade_samples=3200,period=800,highpass=46,lowpass=260,mechanical=[290,5300],notch=684)
pack=bytearray(struct.pack('<4siii',b'E411',len(x),len(y),len(z)))
metrics={}
for name,clip in zip(['idle','pull','lift'],[x,y,z]):
    pcm=np.rint(np.clip(clip,-.98,.98)*32767).astype('<i2')
    pack.extend(pcm.tobytes())
    sf.write(src/(name+'.wav'),pcm,fs)
    metrics[name]=dict(samples=len(clip),duration=len(clip)/fs,peak_db=20*np.log10(max(abs(clip))),
        rms_db=20*np.log10(np.std(clip)),seam_delta=abs(clip[-1]-clip[0]),median_delta=np.median(abs(np.diff(clip))))
    print(name,metrics[name])
    assert len(clip)>fs and abs(clip[-1]-clip[0])<.14
path=output/'Clatter.bytes'
path.write_bytes(pack)
register['import']=dict(path=path.relative_to(base).as_posix(),sha256=hashlib.sha256(pack).hexdigest(),format='E411, three lengths i32le, mono at 48000 Hz PCM16 little endian',metrics=metrics)
(src/'register.json').write_text(json.dumps(register,indent=2)+'\n')
sf.write(src/'solo.wav',np.r_[x[:fs*2:3],y[::3],z[::3]],16000)

