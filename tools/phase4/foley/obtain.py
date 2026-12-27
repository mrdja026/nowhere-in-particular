"""Use only the public zero-price 'No thanks' path. No personal browser state or cookies."""
from pathlib import Path
import requests, bs4, hashlib, sys, zipfile
from urllib.parse import urlsplit
import datetime as dt
import json

source = 'https://nox-sound-design.itch.io/essentials-series-sfx-nox-sound'
out = Path("evidence/phase4/foley") / sys.argv[1]
out.mkdir()
s = requests.Session()
def page(url):
    r=s.get(url,timeout=30)
    print('page',r.status_code,flush=True)
    assert r.ok
    return bs4.BeautifulSoup(r.content, 'html.parser')
listing = page(source)
desc = listing.select_one('.formatted_description').get_text(' ',strip=True)
assert 'CC0' in desc
(out/'license.txt').write_text(source+'\n'+dt.datetime.now(dt.timezone.utc).isoformat()+'\n'+desc+'\n',encoding='utf-8')
buy=page(source+'/purchase')
assert 'No thanks' in buy.select_one('.direct_download_btn').get_text()
headers = {'Origin': 'https://nox-sound-design.itch.io','Referer': source+'/purchase','X-Requested-With': 'XMLHttpRequest'}
skip=s.post(source+'/download_url',data={'csrf_token':buy.select_one('input[name="csrf_token"]')['value']},headers=headers,timeout=30)
print('Free download',skip.status_code, flush=True)
assert skip.ok and 'url' in skip.json()
free=skip.json()['url']
assert free.startswith(source+'/download/')
dl=page(free)
button = dl.select_one('.download_btn')
print('Download',[(k,v) for k,v in button.attrs.items() if k in ('class','data-upload_id','data-upload-id')])
print([i.get_text(' ',strip=True)[:110] for i in dl.select('.upload_name')])
print([x['src'] for x in dl.select('script[src]') if 'static.itch.io' in x['src']])
assert any('Essentials_Series_NOX_SOUND.zip' in i.text for i in dl.select('.upload_name'))
headers['Referer']=free
key=urlsplit(free).path.split('/')[-1]
params={'source':'game_download'}
if any('"key":"'+key+'"' in i.text for i in dl.select('script')):
    params['key']=key
print('Options', list(params))
csrf=dl.select_one('meta[name="csrf_token"]')['value']
request=s.post(source+'/file/'+button['data-upload_id'],params=params,data={'csrf_token': csrf},headers=headers,timeout=30)
print('Asset request',request.status_code,flush=True)
assert request.ok
result=request.json()
print('Fields',list(result),str(result.get('errors','')).replace(key,'[id]')[:80],flush=True)
assert 'url' in result and 'errors' not in result and not result.get('lightbox')
url=result['url']
host=urlsplit(url).hostname
print('CDN',host,flush=True)
assert url.startswith('https://') and host=='itchio-mirror.cb031a832f44726753d6267436f3b414.r2.cloudflarestorage.com'
path = out/'Essentials_Series_NOX_SOUND.zip'
sha=hashlib.sha256()
with requests.get(url,stream=True,timeout=90) as f:
    print('Response',f.status_code,f.headers.get('content-length'),f.headers.get('content-type'),flush=True)
    assert f.ok
    with path.open('xb') as p:
        for i,chunk in enumerate(f.iter_content(1024*1024)):
            if i==0: assert chunk.startswith(b'PK')
            if i%100==0: print(i, 'MiB', flush=True)
            assert i<1100
            p.write(chunk)
            sha.update(chunk)
print(path,sha.hexdigest(),flush=True)
with zipfile.ZipFile(path) as z:
    assert z.testzip() is None
    filenames=z.namelist()
(out/'archive.json').write_text(json.dumps(dict(creator='Nox_Sound_Design',license='CC0',url=source,date=dt.datetime.now(dt.timezone.utc).isoformat(),size=path.stat().st_size,sha256=sha.hexdigest(),names=filenames),indent=2)+'\n')


