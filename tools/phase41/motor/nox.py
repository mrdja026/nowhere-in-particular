from pathlib import Path
import soundfile as sf, numpy as np, zipfile, io, json
from scipy.signal import find_peaks,resample_poly
root=Path(__file__).resolve().parents[3]
p=root/'evidence/phase41/motor'
z=zipfile.ZipFile(root/'evidence/phase4/foley/nox04/Essentials_Series_NOX_SOUND.zip')
samples=[]
for name in z.namelist():
    if any(pattern in name for pattern in ['_RPM_','Truck_Idle_Exterior_']):
        data,fs=sf.read(io.BytesIO(z.read(name)),always_2d=True)
        x=data.mean(axis=1)
        a=abs(np.fft.rfft(x[fs:fs*4]*np.hanning(fs*3)))[:1800]
        pk=find_peaks(a,distance=24)[0]
        print(Path(name).name,fs,len(x)/fs,round(20*np.log10(np.std(x))),np.round(np.array(sorted(pk,key=lambda j:-a[j])[:8])/3,1))
        samples.append(resample_poly(x[fs:fs*5//2]/np.std(x)*.14,16000,fs))
sf.write(p/'study_nox.wav',np.concatenate(samples),16000)
