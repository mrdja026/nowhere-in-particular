"""Local, dependency-free evidence viewer. Paths resolve alongside the project."""
from pathlib import Path
import json,html
root=Path(__file__).resolve().parents[1]
d=root/'evidence/phase0/delivery'
runs=[json.loads(s) for s in (d/'results.ndjson').read_text().splitlines()]
views={}
rows=''
for r in runs:
 n=r['metrics']['trace'][:-4]
 shot=json.loads((d/r['captures'][-1]).read_text())
 views[n]=shot['path']
 if r['config']['group']=='bench':
  m=r['metrics']
  rows+=f"""<tr><td><a href="evidence/phase0/delivery/{n}.csv">{n}</a></td><td>{m['fps']:.0f}</td><td>{m['p95']:.2f}</td><td>{m['p99']:.2f}</td><td>{m['onePercentLow']:.0f}</td><td>{m['gpuAvgMs']:.2f}</td><td>{m['maxChunkMs']:.2f}</td></tr>"""
page="""<!doctype html><html lang=en><meta charset=utf-8><meta name=viewport content="width=device-width, initial-scale=1"><title>Nowhere in Particular · Field trials</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#101e1f;color:#fff5d9;font:16px/1.55 'Segoe UI',sans-serif}main{max-width:1320px;margin:auto;padding:3vw}header,nav,footer,.pair{display:flex;gap:16px;align-items:center;justify-content:space-between;flex-wrap:wrap}small,button,summary{letter-spacing:.07em;font-size:13px;font-weight:650}small,a{color:#ffbd63}a{text-underline-offset:4px}h1{font-size:clamp(42px,6vw,82px);letter-spacing:-.055em;line-height:1.04;margin:22px 0 12px}h2{letter-spacing:-.035em;font-size:32px;margin:48px 0 10px}button{cursor:pointer;border:1px solid #627373;background:none;color:inherit;padding:12px 17px;border-radius:3px}button.on,button:hover{color:#101e1f;background:#ffbd63;border-color:#ffbd63}article,footer{border-top:1px solid #324849;margin-top:32px}img,video{width:100%;display:block;border-radius:4px}nav{justify-content:flex-start;gap:8px;margin:20px 0}figure{margin:0}figure+figure{margin-top:14px}p{max-width:80ch;color:#d2ded8}figcaption,footer{color:#b9cec8;padding:10px 0}.grid{display:grid;grid-template-columns:1fr 1fr;gap:20px}.grid figure{margin:0}table{width:100%;border-collapse:collapse;text-align:right;white-space:nowrap;font-variant-numeric:tabular-nums}td,th{padding:12px;border-bottom:1px solid #31494a}td:first-child,th:first-child{text-align:left}tr:hover{background:#1c3234}th{font-size:12px;text-transform:uppercase}audio{width:100%;max-width:520px}summary{cursor:pointer;padding:15px 0}section{overflow:auto}footer{margin-bottom:36px}@media(max-width:700px){.grid{grid-template-columns:1fr}main{padding:20px}}
</style>
<main><header><small>FIELD TRIALS &nbsp; / &nbsp; 00</small><small>WINDOWS x64 &nbsp; · &nbsp; UNITY HDRP &nbsp; · &nbsp; TEST ONLY</small></header>
<h1>Nowhere in Particular</h1><p>Seven experiments and one shared drive. The test player passed 44 scenario checks and 16 Unity tests. The extracted archive replayed the recorded road fault and recovered.</p>
<nav><a href="Builds/Test/Nowhere-Phase0-Windows-x64.zip">Windows test ZIP</a> &nbsp; <a href="Builds/Test/START.txt">Controls</a> &nbsp; <a href="Reports/Verification.md">Acceptance</a> &nbsp; <a href="Reports/ADRs.md">Proposals</a></nav>
<img src="evidence/phase0/menu/launcher.png" alt="Launcher screenshot">
<article><h2>One route, two treatments</h2><p>Compare matching camera positions. Open either frame for its original 2560 × 1440 capture. The independent reviewer preferred A. Owner review remains open.</p>
<nav id=options></nav><div class=grid><figure><a id=left><img id=a alt="A treatment"></a><figcaption>A &nbsp; / &nbsp; Warm enamel · ACES</figcaption></figure><figure><a id=right><img id=b alt="B treatment"></a><figcaption>B &nbsp; / &nbsp; Cool matte · Neutral</figcaption></figure></div></article>
<article><h2>Coast road</h2><video preload=metadata controls muted poster="evidence/phase0/delivery/POSTER" src="evidence/phase0/delivery/crossing.mp4"></video><p>Ten seconds of instrumented replay at 24 fps. The video is silent. The waterfall is static. The player audio below comes from a separate simulation tap.</p>
<div class=grid><div><small>PLAYER MIX &nbsp; / &nbsp; SCRIPTED RESETS</small><p><audio controls src="evidence/phase0/delivery/live-mix.wav"></audio></p></div><div><small>OFFLINE MIX &nbsp; / &nbsp; IDLE TO GRAVEL, RAIN AND RADIO</small><p><audio controls src="evidence/phase0/delivery/motor.wav"></audio></p></div></div></article>
<article><h2>Frame budget</h2><p>Core i9-14900KS and RTX 4080 SUPER. Each condition measured 1,800 frames after warm-up. All p99 values were below 8.33 ms. B used instancing and recorded zero budget misses in these short runs. A merged vegetation by sector and missed 21 frames across four settings. No frame generation.</p>
<section><table><thead><tr><th>2560 × 1440 output</th><th>FPS</th><th>P95 ms</th><th>P99 ms</th><th>1% low</th><th>GPU ms</th><th>Chunk max ms</th></tr></thead><tbody>ROWS</tbody></table></section><p>Native uses the full frame. Upscaled uses a 1706 × 960 bilinear source. These rates describe a small prototype on one machine. Select a row label to inspect its raw trace.</p></article>
<article><h2>In the player</h2><div class=grid>PROOF</div></article>
<footer><a href="Reports/Measurements.md">Measurements and evidence</a><a href="Reports/VisualReview.md">Visual review</a><a href="Reports/AudioReview.md">Audio review</a><a href="Reports/Provenance.md">Provenance</a><a href="Reports/ForestPlan.md">Forest-island plan</a></footer>
</main><script>
const views=VIEWS,base="evidence/phase0/delivery/",el=s=>document.getElementById(s);
for(const [name,label] of Object.entries({day:"Day",night:"Night",weather:"Snow",cabin:"Cabin",inlet:"Inlet"})){
 let button=document.createElement("button");button.textContent=label;
 button.onclick=()=>{for(const b of el("options").children){b.className=b===button?"on":"";b.setAttribute("aria-pressed",b===button)}
 el("left").href=el("a").src=base+views[name+"-A"];el("right").href=el("b").src=base+views[name+"-B"];};
 el("options").append(button);
}
el("options").firstElementChild.click();
</script></html>"""
proof=''.join(f'<figure><a href="evidence/phase0/menu/{n}.png"><img loading=lazy src="evidence/phase0/menu/{n}.png" alt="{label}"></a><figcaption>{label}</figcaption></figure>' for n,label in [('playground','Shared playground'),('instruments','Cabin controls'),('held-camera','Handheld camera'),('dashboard','Developer dashboard')])
(root/'Phase-0.html').write_text(page.replace('POSTER',views['inlet-A']).replace('ROWS',rows).replace('PROOF',proof).replace('VIEWS',json.dumps(views)),encoding='utf8')
