"""Exercise the local capture index offline in a fresh headless browser."""
from pathlib import Path
from playwright.sync_api import sync_playwright
import argparse, re, json

arg=argparse.ArgumentParser(description=__doc__)
arg.add_argument('out')
name=arg.parse_args().out
if not re.fullmatch(r'[a-zA-Z0-9_-]+',name):raise ValueError(name)
root=Path(__file__).resolve().parents[2]
out=root/'evidence/phase2'/name
out.mkdir()
sheets=root/'Reports/Phase2/FieldGuide.html'
checks=[]
with sync_playwright() as api:
    browser=api.chromium.launch(headless=True)
    for width,height in [(1440,950),(390,844)]:
        page=browser.new_page(offline=True)
        errors=[]
        page.on("pageerror",lambda err:errors.append(str(err)))
        page.on("requestfailed",lambda r:errors.append((r.url,r.failure)))
        page.set_viewport_size(dict(width=width,height=height))
        page.goto(sheets.as_uri())
        assert page.evaluate('document.body.scrollWidth<=innerWidth')
        page.screenshot(path=str(out/f'view{width}.png'),full_page=True)
        page.click('#next')
        page.keyboard.press('ArrowLeft')
        assert page.locator('#count').inner_text().startswith('1 /')
        page.click('summary')
        page.click('#spoilers')
        urls=[]
        for button in page.locator('#strip button').all():
            button.click()
            page.locator('#large').evaluate('(img)=>img.decode()')
            src=page.locator('#large').get_attribute('src')
            assert (sheets.parent / src).is_file() and src not in urls
            assert page.locator('#meta').get_attribute('href').endswith(src[:-4]+'.json')
            f=(sheets.parent/src).with_suffix('.json')
            m=json.loads(f.read_bytes())
            assert m['seed']==711 and m['build']==(root/'evidence/phase2/Breakwater/fingerprint.txt').read_text().strip()
            urls.append(src)
        for button in page.locator('#seeds button').all():
            button.click()
            page.locator('#map').evaluate('(img)=>img.decode()')
            assert page.locator('#map').get_attribute('src').endswith(button.inner_text()+'.svg')
        player=page.locator('video')
        player.evaluate('(v)=>{v.muted=true;return v.play()}')
        page.wait_for_function("document.querySelector('video').currentTime>.2",timeout=5000)
        info=player.evaluate('(v)=>{v.pause();return [v.videoWidth,v.videoHeight,v.duration]}')
        assert info[:2]==[960,540] and abs(info[2]-535/30)<.01,info
        assert len(urls)==20 and not errors,errors
        checks.append(dict(width=width,images=urls,maps=3,video=info))
        print(width,len(urls),'captures and three maps verified')
    browser.close()
(out/'checks.json').write_text(json.dumps(checks,indent=2))
