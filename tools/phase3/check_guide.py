"""Offline UI smoke test with a new browser context and a fresh local report."""
import json, re, sys
from pathlib import Path
from playwright.sync_api import sync_playwright
from validate import ROOT,BASE,require
run=sys.argv[1]
require(re.fullmatch("[A-Za-z0-9_-]+",run),"fresh name")
out=BASE/run
out.mkdir()
errors=[]
cancelled=[]
def failed(request):
    info=[request.url,request.failure]
    if request.resource_type=="media" and request.failure=="net::ERR_ABORTED":
        cancelled.append(info)
    else:
        errors.append(info)
with sync_playwright() as pw:
    browser=pw.chromium.launch(channel="msedge",headless=True,args=["--mute-audio","--disable-background-networking"])
    page=browser.new_page(viewport={"width":1440,"height":960},offline=True)
    page.set_default_timeout(7000)
    page.on("pageerror",lambda e: errors.append(str(e)))
    page.on("requestfailed",failed)
    page.goto((ROOT/"Reports/Phase3/FieldGuide.html").as_uri())
    page.screenshot(path=out/"cover.png")
    def images(selector):
        page.eval_on_selector_all(selector,'''async nodes => {
          for (const n of nodes) { n.loading='eager'; await n.decode(); if (!n.naturalWidth) throw Error(n.src); }
        }''')
    images('#maps img')
    frames=0
    for tab in page.locator("#scenes button").all():
        tab.click()
        images("#photos img")
        frames+=page.locator("#photos img").count()
    pairs=page.locator("#pair option").count()
    for i in range(pairs):
        page.locator("#pair").select_option(index=i)
        images("#comparison img")
    page.locator("#wipe").focus()
    page.keyboard.press("ArrowRight")
    require(page.locator("#comparison").evaluate("el=>el.style.getPropertyValue('--split')")=="51%","slider")
    page.locator("#seek button").last.click()
    page.wait_for_function("document.querySelector('video').currentTime>22.15")
    page.locator("#cues button").nth(5).click()
    page.wait_for_function("document.querySelector('video').paused && document.querySelector('#mix').currentTime>17.5")
    durations=page.eval_on_selector_all("video,audio",'''async media => {
        for(const m of media){
          m.muted=true
          await new Promise((resolve,reject)=>{
            const timer=setTimeout(()=>reject(Error(m.src)),5000)
            m.onerror=()=>reject(Error(m.src))
            m.ontimeupdate=()=>{
              if (m.currentTime>0.1 && m.readyState>=2) {
                clearTimeout(timer); m.ontimeupdate=null; m.pause(); resolve()
              }
            }
            m.currentTime=0
            m.play().catch(reject)
          })
          if (m.error) throw Error(m.src)
        }
        return media.map(m=>m.duration)
    }''')
    require(all(1<t<70 for t in durations),"media lengths")
    for width in (390,1280):
        page.set_viewport_size({"width":width,"height":840})
        require(page.evaluate("document.documentElement.scrollWidth <= innerWidth"),f"overflow {width}")
    media=page.eval_on_selector_all("video,audio","nodes=>nodes.map(m=>m.src)")
    require(len(media)==5 and all(url in media for url,_ in cancelled),"unknown media request")
    browser.close()
data=dict(photos=frames,comparisons=pairs,seconds=durations,errors=errors,cancelledMediaRanges=cancelled)
(out/"checks.json").write_text(json.dumps(data,indent=2),encoding="utf8")
print(data)
require(not errors and pairs==11 and frames==47,"guide coverage")
