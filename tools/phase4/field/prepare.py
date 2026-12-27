"""Rebuild FieldBeds from preserved author downloads. Use a new output folder."""
import argparse
import hashlib
import io
import json
import zipfile
from pathlib import Path

import numpy as np
import soundfile as sf
from scipy import signal

raw = Path("evidence/phase4/field")
pack = Path("evidence/phase4/foley/nox04")
resources = Path("Test/Assets/Resources/FieldBeds")
rate = 48000
# Positive IDs refer to Nox archive members. Negative IDs refer to BigSoundBank recordings.
# Source, offset, duration, overlap length (0 for transients), high-pass Hz.
takes = {
    "wind": (871, 3, 20.17, 1.6, 55),
    "forest": (-905, 2, 26.89, 2.1, 290),
    "rain": (874, 7, 17.2, 1.1, 85),
    "glass": (-1295, 14, 9.39, .51, 160),
    "roof": (-1293, 18, 13.6, 1.1, 65),
    "falls": (869, 2, 14.32, 1.13, 45),
    "stream": (867, 3, 11.67, .69, 70),
    "surf": (-1445, 1, 22.16, 1.39, 38),
    "room": (-1714, 2, 12.8, .93, 49),
    "idle": (1029, 1, 6.7, .32, 48),
    "load": (939, 0, 7.41, .32, 39),
    "coast": (938, 1, 7.96, .32, 52),
    "tyres": (1020, .3, 7.4, .65, 230),
    "gravel": (-1285, 3, 10.6, .56, 230),
    "door": (1013, .022, .45, 0, 50),
    "shut": (1007, 0, .54, 0, 41),
    "switch": (996, 0, .36, 0, 120),
    "bump": (1019, 3.205, .35, 0, 42),
    "wiper": (972, 0, .796, 0, 45),
    "bird": (-2573, 2.36, .47, 0, 310),
    "bird2": (-2573, 5.69, .49, 0, 310),
    "bird3": (-2573, 7, .43, 0, 310),
    "cabinopen": (-377, 5.978, .99, 0, 62),
    "cabinshut": (-377, 2.23, .98, 0, 62),
    "start": (961, 0, .868, 0, 60),
    "stop": (962, 0, 1.6, 0, 59),
    "brake": (949, .31, .78, 0, 85),
    "horn": (952, 0, .46, 0, 80),
    "locker": (945, .08, .54, 0, 44),
    "latch": (947, 0, .30, 0, 54),
}

def sha(data):
    return hashlib.sha256(data).hexdigest()

def source(idx, archive, archive_info):
    if idx > 0:
        member = archive_info["names"][idx]
        data = archive.read(member)
        return data, dict(author=archive_info["creator"], page=archive_info["url"],
                          accessed=archive_info["date"], evidence=str((pack/"license.txt").as_posix()),
                          download=Path(archive.filename).as_posix(), archive_sha256=archive_info["sha256"],
                          member=member)
    meta, = raw.glob("nature*/*s%04d.json" % -idx)
    record = json.loads(meta.read_bytes())
    f = meta.with_suffix(Path(record["source"]).suffix)
    data = f.read_bytes()
    assert sha(data) == record["sha256"]
    return data, dict(author=record["author"], page=record["page"], url=record["source"],
                      accessed=record["at"], evidence=meta.with_suffix(".html").as_posix(),
                      terms=meta.with_name("license.html").as_posix(), download=f.as_posix())

def prepare(out):
    out.mkdir(parents=True, exist_ok=False)
    archive_info = json.loads((pack/"archive.json").read_bytes())
    file, = pack.glob("*.zip")
    with file.open("rb") as f:
        assert hashlib.file_digest(f,"sha256").hexdigest() == archive_info["sha256"]
    result = {}
    with zipfile.ZipFile(file) as archive:
        for name,(idx, start, length, overlap, cutoff) in takes.items():
            data, info = source(idx, archive, archive_info)
            with sf.SoundFile(io.BytesIO(data)) as f:
                assert f.samplerate == rate
                f.seek(round(start * rate))
                y = f.read(round(length * rate),always_2d=True).mean(axis=1)
            y = signal.sosfiltfilt(signal.butter(2, cutoff, 'highpass', fs=rate, output='sos'),y)
            if name == "bump":
                y = signal.sosfiltfilt(signal.butter(3, 550, fs=rate, output='sos'),y)
                info.update(low_pass_hz=550)
            if name in ("rain","gravel","stream"):
                # Tame sporadic close-mic droplets and stone strikes.
                threshold=np.sqrt(np.mean(y*y))*7
                y = threshold*np.tanh(y/threshold)
                info.update(soft_limit_rms_multiple=7)
            n = round(overlap * rate)
            if n:
                # For periodic material, a correlated overlap of opposite phase cancels
                # engine pulses. Find the nearest coherent end before crossfading.
                if name in ('idle','load','coast'):
                    extra = 1920
                    offset = np.argmax(signal.correlate(y[-n-extra:],y[:n],mode="valid"))
                    y = y[:len(y)-extra+offset]
                a = np.linspace(0,np.pi/2,n)
                y[:n] = y[-n:]*np.cos(a) + y[:n]*np.sin(a)
                y = y[:-n]
            else:
                fade = 960 if name.startswith("bird") or name=="bump" else 65
                y[:fade] *= np.linspace(0,1,fade)
                y[-2400:] *= np.linspace(1,0,2400)
            rms = lambda x: np.sqrt(np.mean(x*x))
            db = lambda x: round(float(20*np.log10(x)),3)
            gain = min(10**(-4/20)/max(abs(y)), 10**(-19/20)/rms(y) if n else 100)
            y *= gain
            target = out/(name+".wav")
            sf.write(target,y,rate,subtype="PCM_16")
            info.update(sha256=sha(data),license="CC0 1.0 Universal",attribution="Optional",
                        start_s=start,read_s=length,crossfade_s=overlap,high_pass_hz=cutoff,
                        gain_db=db(gain),frame_count=len(y),peak_db=db(max(abs(y))),rms_db=db(rms(y)),
                        runtime=(resources/target.name).as_posix(),runtime_sha256=sha(target.read_bytes()))
            result[name]=info
            print(name, len(y)/rate, info["peak_db"],info["rms_db"])
    (out/"register.json").write_text(json.dumps(result,indent=2)+"\n", encoding="utf-8")

if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("out",type=Path)
    prepare(parser.parse_args().out)

