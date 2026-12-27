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
    page.goto((ROOT/'Reports/Phase41/Fell.html').as_uri())
    def images(selector):
        return page.eval_on_selector_all(selector,'''async all => {
          for (const n of all) { await n.decode(); if(n.naturalWidth<1280)throw Error(n.src) }return all.length
        }''')
    pairs=page.locator('#views option').count()
    for i in range(pairs):
        page.locator('#views').select_option(index=i)
        require(images('#pair img')==2,'comparison')
        if not i:
            page.screenshot(path=out/'cover.png')
            page.locator('#wipe').focus()
            page.keyboard.press('ArrowRight')
            require(page.locator('#pair').evaluate("el=>el.style.getPropertyValue('--cut')")=='44%','slider')
    plates=0
    for button in page.locator('#sets button').all():
        button.click()
        plates+=images('#photos img')
        for plate in page.locator('#photos button').all():
            plate.click()
            require(images('#hero')==1,'photo')
            for item in ('#facts','#original'):
                file=page.locator(item).get_attribute('href')
                require((ROOT/'Reports/Phase41'/file).exists(),file)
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
        require(duration>(.5 if 'motor/' in m.get_attribute('src') else 5),'duration')
        durations[m.get_attribute('src')]=duration
    for n,button in enumerate(page.locator('#movies button').all()):
        button.click()
        for item in ('#sync','#source'):
            file=page.locator(item).get_attribute('href')
            require((ROOT/'Reports/Phase41'/file).exists(),file)
        play('video')
        if n==0:
            require(page.locator('#cues button').count()==5,'lodge contacts')
            for j,stamp in enumerate((1.27,8.33,14.60,24.37,31.17)):
                page.locator('#cues button').nth(j).click()
                page.wait_for_function('t=>{const v=document.querySelector("video");return !v.paused && !v.seeking && v.currentTime>t-.84 && v.currentTime<t+.5}',arg=stamp)
    for button in page.locator('#tapes button').all():
        button.click()
        play('audio')
    page.set_viewport_size({'width':390,'height':844})
    page.evaluate('window.scroll(0,0)')
    page.screenshot(path=out/'narrow.png')
    width=page.evaluate('document.documentElement.scrollWidth')
    browser.close()
report=dict(errors=errors,plates=plates,pairs=pairs,durations=durations,narrow=width)
(out/'result.json').write_text(json.dumps(report,indent=2))
require(not errors and width<=390 and pairs==10 and plates==52 and len(durations)==17,report)
print('PASS',pairs,plates,len(durations))
