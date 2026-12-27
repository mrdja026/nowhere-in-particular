"""Render an index from the verified player report without inferring performance passes."""
from validate import BASE,load,require
import csv,sys,re
name,source=sys.argv[1:]
for token in (name,source):require(re.fullmatch('[A-Za-z0-9_-]+',token),'unsafe name')
report=load(BASE/source/'validation.json')
require(report['result']=='PASS' and report['distinctExtraction'],'needs a completed extraction audit')
rows=report['runs']
out=BASE/name
out.mkdir()
lines=['# Standalone evidence index','',
       f"Player version {report['fingerprint'][:8]}. {len(rows)} independent launches, {sum(r['assertions'] for r in rows.values())} passed assertions, {sum(len(r['captures']) for r in rows.values())} PNG checks including reopened copies.",
       '','Each row links to the exact launch parameters, in-player assertions, player log, recorded PCM and output directory. Duration includes startup and shutdown. PCM covers the initial 130 s at most, 300 s for Alder. Passing here means that the functional and evidence checks passed. See the [timing gates](../../../Reports/Phase41/Performance.md) separately.','',
       '| Run | Test | Build | Seed | Display | Process s | Checks | PNG | PCM s | Replay or source |',
       '|---|---|---|---:|---:|---:|---:|---:|---:|---|']
for run,r in rows.items():
    spec=load(BASE/run/'scenario.json')
    flag=spec.get('replay') or spec.get('printSource')
    if flag:
        require(flag in rows or flag in ['grade06','press05'],flag)
        prev=load(BASE/flag/'scenario.json')
        if spec.get('replay'):
            for key in ('seed','height','width','trial','atomic','oldMix','sync','scaled','dry','noCounters','pilotOnly','layerSky','oldWater','settle','oldMotor','shortQueue','simple','stock','fullMirrors'):
                if key=='noCounters' and run in ('diagScaled','diagNative'):
                    require(spec[key] and not prev[key] and flag==('scaled4819' if run=='diagScaled' else 'native4819'),f'{run} must only remove external counters')
                    continue
                require(spec[key]==prev[key], f'{run} changed {key}')
        else:
            require(flag in r['restoredFrom'], f'{run} wrong print source')
    lines.append(f"| [{run}](../{run}/) | [{r['trial']}](../{run}/scenario.json) | [{r['player']}](../{run}/player.log) | {r['seed']} | {spec['width']} × {spec['height']} | {r['seconds']:.2f} | [PASS {r['assertions']}](../{run}/checks.tsv) | {len(r['captures'])} | [{r['audioSeconds']:.2f}](../{run}/live-mix.wav) | "+(f'[{flag}](../{flag}/scenario.json)' if flag else '—')+' |')
lines+=['','## Weather and ground during uninterrupted circuits','',
        'Counts below are rendered frames. The night count uses hours before 05 or after 20. Surface columns give peak normalized values. Marks count all retained contacts in the journey.','',
        '| Run | Frames | Clear | Rain | Snow | Fog | Night | Max snow | Max wet | Max mud | Peak marks | Peak wildlife | Trace |',
        '|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|']
for run,r in rows.items():
    if r['trial'] not in ('loop','reverse','passes','backroads','repeat'):continue
    with (BASE/run/'frames.csv').open(encoding='utf-8-sig') as fh: frames=list(csv.DictReader(fh))
    def column(key):return [float(f[key]) for f in frames]
    counts=[sum(f['weather']==w for f in frames) for w in ('clear','rain','snow','fog')]
    night=sum(h<5 or h>20 for h in column('hour'))
    require(min(counts)>0 and night and len(frames)==sum(counts),run)
    require(min(column('contacts'))>=3 and set(column('road'))>=set(range(4)),run)
    peaks=[f'{max(column(k)):.3f}' for k in ('snow','wet','mud')]
    vals=[run,len(frames),*counts,night,*peaks,int(max(column('marks'))),int(max(column('animals'))),f'[trace](../{run}/frames.csv)']
    lines.append('| '+' | '.join(map(str,vals))+' |')
(out/'players.md').write_text('\n'.join(lines)+'\n',encoding='utf8')
print(lines[2])
