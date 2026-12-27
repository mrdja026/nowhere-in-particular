"""Prepare the on-foot bank from local, verified PCM sources. Run from the repository root."""
from pathlib import Path
import hashlib
import json
import sys

import numpy as np
from scipy import signal, ndimage
import soundfile as sf

from audition import archive, audit, base, db, mono, write, z

RATE = 48000
K = np.array([[1.53512485958697, -2.69169618940638, 1.19839281085285, 1., -1.69065929318241, 0.73248077421585],
              [1., -2., 1., 1., -1.99004745483398, 0.99007225036621]])
# Numbering is the author's file suffix, not a pitch or speed variation.
selection = {
    'gravel': ('Gravel_Walk', [2,3,4,5,6,7,9,10]),
    'dirt': ('DirtyGround_Walk', [1,2,3,4,5,6,8,9]),
    'grass': ('Walk_Grass_Mono', [1,2,4,5,6,7,8,9]),
    'leaves': ('Leaves_Walk', [1,2,3,4,5,6]),
    'stone': ('Rock_Walk', [1,2,3,4,5,6,7,8]),
    'mud': ('Mud_Walk', [1,2,3,5,6,7,8,9]),
    'snow': ('Snow_Walk', [1,2,3,5,6,7,8,11]),
    'timber': ('Wood_Walk', [1,2,3,4,5,7,8,10]),
    'water': ('WaterV1_Walk', [1,2,4,5,6,7,8,10]),
    'sand': ('Sand_Walk', [1,2,3,5,6,7,8,9]),
}
windows = [(1265,1530), (1810,2080), (2345,2620), (2880,3140),
           (3980,4250), (4535,4790), (5080,5360), (6160,6420)]
source_dir = base/'road01'
sha = lambda b: hashlib.sha256(b).hexdigest()

def prepare_road():
    path = source_dir/'402801.wav'
    entry = json.loads((source_dir/'source.json').read_bytes())
    assert sha(path.read_bytes()) == entry['sha256']
    x, sr = sf.read(path)
    assert x.ndim == 1 and sr == 44100
    x = signal.resample_poly(x, 160, 147)
    x = signal.sosfilt(signal.butter(2, 60, 'highpass', fs=RATE, output='sos'), x)
    # Treetop wind is nearly stationary between contacts. Attenuate bins with
    # energy near that floor and leave stronger heel and grit transients intact.
    _, _, spectrum = signal.stft(x, fs=RATE, nperseg=960, noverlap=840)
    power = abs(spectrum)**2
    floor = np.median(power, axis=1, keepdims=True)
    relative = ndimage.gaussian_filter(power/(floor+1e-19), (3., 1.5))
    gain = .20 + .80*np.clip((relative-1.35)/(relative+.15), 0., 1.)
    gain = ndimage.gaussian_filter(gain,(2., 1.5))
    _, y = signal.istft(spectrum*gain, fs=RATE, nperseg=960, noverlap=840)
    for lo, hi in windows:
        cut = y[lo*48:hi*48].copy()
        cut[-3840:] *= np.linspace(1,0,3840)**2
        yield 'asphalt', cut, dict(source=entry['member'], originalSha256=entry['sha256'],
                                   intervalMs=[lo,hi], license=entry['license'], author=entry['uploader'],
                                   url=entry['source'], archive=entry['archive'], acquired=entry['time'])

def sources():
    pack = json.loads((archive.parent/'archive.json').read_bytes())
    assert pack['sha256']=='0df9a98cc8d0499787cb3c29f3e278fdacd75ca3e94106828ea8b5c115ae8d3d'
    with archive.open('rb') as f:
        assert hashlib.file_digest(f,'sha256').hexdigest()==pack['sha256']
    for surface,(group,suffixes) in selection.items():
        for number in suffixes:
            filename = '/Footsteps_%s_%02d.wav' % (group,number)
            member, = [k for k in z.namelist() if k.endswith(filename)]
            assert '_Walk' in member and '_Run' not in member and 'Jump' not in member
            x = mono(member)
            yield surface, x, dict(source=member,originalSha256=sha(z.read(member)),
                                   license='https://creativecommons.org/publicdomain/zero/1.0/',
                                   author=pack['creator'],url=pack['url'],archive=archive.as_posix(),acquired=pack['date'])
    yield from prepare_road()

def level(x):
    # K-weighted energy of a single contact referred to 250 ms. Not programme LUFS.
    y=signal.sosfilt(K,x)
    return db(np.linalg.norm(y)/np.sqrt(.25*RATE))

def trim(x):
    x = signal.sosfilt(signal.butter(2, 40, 'highpass', fs=RATE, output='sos'), x)
    _, first, attack, _, last, _, _ = audit(x)
    lo = max(0,first-3,attack-14)
    hi = min(len(x), (last+73)*48)
    x = x[lo*48:hi].copy()
    x[:36] *= np.linspace(0,1,36)
    x[-760:] *= np.linspace(1,0,760)
    gain_db = min(.9*(-26-level(x)), -3.25-db(np.max(abs(x))))
    x *= 10**(gain_db/20)
    return x, dict(trimStartMs=lo,trimEndSample=hi,gainDB=round(gain_db,3))

def meta(f):
    guid = sha(('FieldSteps-v1/'+f.name).encode())[:32]
    content = f"""fileFormatVersion: 2
guid: {guid}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: 0
    sampleRateSetting: 0
    sampleRateOverride: 48000
    compressionFormat: 0
    quality: 1
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {{}}
  forceToMono: 0
  normalize: 0
  loadInBackground: 0
  ambisonic: 0
  3D: 1
  userData:
  assetBundleName:
  assetBundleVariant:
"""
    Path(str(f)+'.meta').write_text(content,encoding='utf8')

def build():
    run = base/sys.argv[1]
    run.mkdir()
    install = '--install' in sys.argv
    out = Path('Test/Assets/Resources/FieldSteps') if install else run/'bank'
    out.mkdir()
    reels={}
    records=[]
    for material,raw,source in sources():
        sounds = reels.setdefault(material,[])
        filename = out/f'{material}_{len(sounds)+1:02}.wav'
        x, edits = trim(raw)
        assert not filename.exists()
        write(filename,x)
        if install:
            meta(filename)
        y, sr = sf.read(filename)
        duration,first,attack,peak,last,dbpeak,rms=audit(y)
        assert sr==48000 and dbpeak<=-3 and attack<=20
        records.append(dict(surface=material,**source,**edits,output=filename.as_posix(),sha256=sha(filename.read_bytes()),
                            milliseconds=duration,attackMs=attack,peakMs=peak,peakDBFS=dbpeak,equivalentDB=round(level(y),2)))
        sounds.append(np.pad(y,(0,max(0,29000-len(y)))))
    assert len(records)==len({r['sha256'] for r in records})==86
    for material,sequence in reels.items():
        write(run/(material+'.wav'),signal.resample_poly(np.concatenate(sequence),1,3),16000)
        items=[r for r in records if r['surface']==material]
        print(material,len(items),'onsets',[r['attackMs'] for r in items], 'levels',[r['equivalentDB'] for r in items])
    (run/'contacts.json').write_text(json.dumps(records,indent=2)+'\n')
    if install:
        Path(__file__).with_name('contacts.json').write_text(json.dumps(records,indent=2)+'\n')
if __name__=='__main__':
    build()


