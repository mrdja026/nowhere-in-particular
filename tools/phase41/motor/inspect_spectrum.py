import numpy as np,soundfile as sf
from pathlib import Path
from scipy.signal import find_peaks
p=Path(__file__).resolve().parents[3]/'evidence/phase41/motor'
for name in ['1145','1146']:
    x,fs=sf.read(p/(name+'.flac'),always_2d=True)
    print(name,x.shape,fs)
    x=x.mean(axis=1)
    for n in range(0,len(x)-fs//2,fs//2):
        t=x[n:n+fs//2]
        a=abs(np.fft.rfft(t*np.hanning(len(t)),fs))[:350]
        pk=find_peaks(a,distance=8)[0]
        print(f'{n/fs:4.1f}',round(20*np.log10(np.std(t))),*sorted(pk,key=lambda j:-a[j])[:4])

