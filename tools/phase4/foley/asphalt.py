"""Obtain only the CC0 asphalt recording from the published FSD50K archive."""
from pathlib import Path
import sys
import datetime as dt
import hashlib
import struct
import json
import zipfile
import zlib

import requests

base = Path('evidence/phase4/foley')
out = base/sys.argv[1]
out.mkdir()
url = 'https://zenodo.org/records/4060432/files/FSD50K.'
metadata = base/'metadata01.zip'
if not metadata.exists():
    r = requests.get(url+'metadata.zip?download=1', timeout=30)
    r.raise_for_status()
    metadata.write_bytes(r.content)
with zipfile.ZipFile(metadata) as z:
    names = json.loads(z.read('FSD50K.metadata/dev_clips_info_FSD50K.json'))
sound = names['402801']
assert sound['uploader']=='Lisework' and sound['license']=='http://creativecommons.org/publicdomain/zero/1.0/'
assert 'Footsteps on asphalt' in sound['description']
print(sound)

def read(part, offset, size):
    suffix = 'zip' if part==5 else 'z%02d'%(part+1)
    uri=url+'dev_audio.'+suffix+'?download=1'
    span=f'{offset}-{offset+size-1}'
    with requests.get(uri,headers={'Range':'bytes='+span},stream=True,timeout=30) as r:
        print(uri,r.status_code,r.headers.get('Content-Range'),flush=True)
        assert r.status_code==206
        assert r.headers['Content-Range'].startswith('bytes '+span+'/')
        raw = r.content
        assert len(raw)==size
        return raw
# EOCD in the last 22 bytes of the final volume of the public 4060432 release.
end=read(5,2306663305,22)
magic,part,start,n,m,size,offset,comment=struct.unpack('<4s4H2IH',end)
assert magic==b'PK\x05\x06' and n==m and start==5
index=read(5,offset,size)
i=0
for _ in range(m):
    rec = struct.unpack_from('<4s6H3I5H2I',index,i)
    assert rec[0]==b'PK\x01\x02'
    name=index[i+46:i+46+rec[10]].decode()
    i+=46+sum(rec[10:13])
    if name=='FSD50K.dev_audio/402801.wav':
        break
else:
    raise RuntimeError('Missing recording')
print(rec)
compressed_len, size=rec[8:10]
assert 0<compressed_len<=size<4000000 and rec[4] in (0,8)
header=read(rec[13],rec[-1],30)
name_len,extras=struct.unpack_from('<HH',header,26)
data=read(rec[13],rec[-1]+30,name_len+extras+compressed_len)
assert data[:name_len].decode()==name
payload=data[name_len+extras:]
audio=zlib.decompress(payload,-15) if rec[4]==8 else payload
assert audio[:4]==b'RIFF' and len(audio)==size and zlib.crc32(audio)==rec[7]
(out/'402801.wav').write_bytes(audio)
sound.update(sha256=hashlib.sha256(audio).hexdigest(),source='https://freesound.org/people/Lisework/sounds/402801/',
             archive='https://zenodo.org/records/4060432',member=name,part=rec[13]+1,
             metadata_sha256=hashlib.sha256(metadata.read_bytes()).hexdigest(),time=dt.datetime.now(dt.timezone.utc).isoformat())
(out/'source.json').write_text(json.dumps(sound,indent=2)+'\n')
print(sound)
