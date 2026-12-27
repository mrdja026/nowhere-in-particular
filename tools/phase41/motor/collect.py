"""Collect the two freely shared BigSoundBank lossless diesel recordings and CC0 evidence."""
import requests,json,datetime,hashlib,re
from pathlib import Path
from urllib.parse import urljoin
from bs4 import BeautifulSoup
root=Path(__file__).resolve().parents[3]
out=root/'evidence/phase41/motor'
out.mkdir(exist_ok=True,parents=True)
base='https://bigsoundbank.com/'
def get(url):
    res=requests.get(url,timeout=30)
    res.raise_for_status()
    return res.content
lic=get(base+'licenses.html')
assert b'CC0' in lic
(out/'license.html').write_bytes(lic)
for name,path in [('1145','truck-engine-s1145.html'),('1146','truck-engine-small-accelerations-s1146.html')]:
    page=base+path
    listing=get(page)
    (out/(name+'.html')).write_bytes(listing)
    text=BeautifulSoup(listing,'html.parser').get_text(separator=' ',strip=True)
    assert 'CC0' in text and 'Free and royalty-free' in text and 'SARDIN' in text and 'Iveco' in text
    links=re.findall(r'[^\s\"\'<>]*114[56]\.(?:flac|wav)',listing.decode('utf8'))
    print(name,links[:8],flush=True)
    for link in sorted(set(links),key=lambda x:(not x.endswith('.flac'),'bwf-en' not in x)):
        uri=urljoin(base,link)
        if not uri.startswith(base+'UPLOAD/') or name not in uri:continue
        try:
            buf=get(uri)
        except requests.HTTPError:continue
        if buf[:4] not in (b'RIFF',b'fLaC'):continue
        file=out/(name+Path(uri).suffix)
        file.write_bytes(buf)
        record=dict(author='Joseph SARDIN',accessed=datetime.datetime.now(datetime.timezone.utc).isoformat(),page=page,
          source=uri,licence='CC0 1.0 Universal',terms=base+'licenses.html',evidence=name+'.html',credit='optional',
          path=file.relative_to(root).as_posix(),sha256=hashlib.sha256(buf).hexdigest())
        (out/(name+'.json')).write_text(json.dumps(record,indent=2)+'\n')
        print(record,flush=True)
        break

