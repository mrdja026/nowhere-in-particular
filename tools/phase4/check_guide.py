"""Test every comparison, plate, movie and tape on file:// in an offline Edge context."""
from pathlib import Path
import json,sys,re
from playwright.sync_api import sync_playwright
from validate import ROOT,BASE,require
name=sys.argv[1]
require(re.fullmatch('[a-zA-Z0-9_-]+',name),'run label')
out=BASE/name
out.mkdir()
errors=[]; durations={}
def failed(request):
    if request.resource_type=='media' and request.failure=='net::ERR_ABORTED':return
    errors.append((request.url,request.failure))
with sync_playwright() as pw:
    browser=pw.chromium.launch(channel='msedge',headless=True,args=['--mute-audio','--disable-background-networking'])
    page=browser.new_page(viewport={'width':1440,'height':1030},offline=True)
    page.set_default_timeout(12000)
    page.on('pageerror',lambda e:errors.append(str(e)))
    page.on('requestfailed',failed)
    page.goto((ROOT/'Reports/Phase4/FieldGuide.html').as_uri())
    def images(selector):
        return page.eval_on_selector_all(selector,'''async all => {
          for (const n of all) { await n.decode(); if(n.naturalWidth<1280)throw Error(n.src) }return all.length
        }''')
    pairs=page.locator('#pair option').count()
    for i in range(pairs):
        page.locator('#pair').select_option(index=i)
        require(images('figure img')==2,'comparison')
        if not i:
            page.screenshot(path=out/'cover.png')
            page.locator('#wipe').focus()
            page.keyboard.press('ArrowRight')
            require(page.locator('figure').evaluate("el=>el.style.getPropertyValue('--p')")=='39%','slider')
    plates=0
    for button in page.locator('#sets button').all():
        button.click()
        plates+=images('#atlas img')
    def play(selector):
        m=page.locator(selector)
        duration=m.evaluate('''async el=>{
            el.muted=true; await el.play();
            await new Promise((ok,no)=>{
                let h=setTimeout(()=>no(Error(el.src)),8000);
                el.ontimeupdate=()=>{if(el.currentTime>.12){el.ontimeupdate=null;clearTimeout(h);ok()}}
            });
            el.pause();return el.duration;
        }''')
        require(duration>(.5 if 'FieldBeds' in m.get_attribute('src') else 12),'duration')
        durations[m.get_attribute('src')]=duration
    for n,button in enumerate(page.locator('#movies button').all()):
        button.click()
        if n==0:
            page.locator('#cues button').nth(3).click()
            page.wait_for_function('document.querySelector("video").currentTime>17.9')
        play('video')
    for i in range(page.locator('#tape option').count()):
        page.locator('#tape').select_option(index=i)
        play('audio')
    page.set_viewport_size({'width':390,'height':844})
    page.evaluate('window.scroll(0,0)')
    page.screenshot(path=out/'narrow.png')
    width=page.evaluate('document.documentElement.scrollWidth')
    browser.close()
report=dict(errors=errors,plates=plates,pairs=pairs,durations=durations,narrow=width)
(out/'result.json').write_text(json.dumps(report,indent=2))
require(not errors and width<=390 and pairs==12 and plates>=70 and len(durations)==21,report)
print('PASS',pairs,plates,len(durations))
