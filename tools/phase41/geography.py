"""Compute centreline lengths, biome coverage and all-pass discovery cadence."""
from pathlib import Path
import json, csv, argparse, re
from collections import defaultdict

base=Path(__file__).resolve().parents[2]/"evidence/phase41"
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument("out")
parser.add_argument("runs", nargs="+")
args=parser.parse_args()
for name in [args.out,*args.runs]:
    if not re.fullmatch("[a-zA-Z0-9_-]+",name):
        raise ValueError(name)
folder=base/args.out
folder.mkdir()
result={}
lines=["# Surveyed network in kilometres","",
       "Each 3D segment is assigned the dominant biome sampled at its first point. Includes decks above water. Pass travel includes the approaches. The scenic interval column gives the shortest and longest time in minutes between pass midpoints at 15 m/s.","",
       "| Seed | Main | Via passes | Network | Forest | Mountain | Snow | Coast | Desert | Scenic interval |",
       "|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|"]
for name in args.runs:
    src=base/name
    seed=json.loads((src/'scenario.json').read_text(encoding='utf-8-sig'))['seed']
    network=src/f"network-{seed}.csv"
    with network.open(encoding="utf-8-sig") as f:
        rows=list(csv.DictReader(f))
    if not rows or {int(r['seed']) for r in rows}!={seed}:raise ValueError("Bad export")
    if seed in result:
        if (base/result[seed]['source']).read_bytes()!=network.read_bytes():raise ValueError("Layout changed")
        result[seed]['matched'].append(name)
        continue
    lengths=[]
    biomes=defaultdict(float)
    surfaces=defaultdict(float)
    roads=[]
    longest=defaultdict(float)
    for k in range(8):
        points=[r for r in rows if int(r["road"])==k]
        if float(points[0]['s'])!=0:raise ValueError("Missing road origin")
        lengths.append(float(points[-1]['s']))
        stretch=0
        previous=None
        for a,b in zip(points,points[1:]):
            delta=float(b['s'])-float(a['s'])
            if not 0<delta<2.5:raise ValueError("Gap")
            if a['biome']!=previous:
                stretch=0
                previous=a['biome']
            stretch+=delta
            longest[previous]=max(stretch,longest[previous])
            biomes[a['biome']]+=delta
            surfaces[a['type']]+=delta
        roads.append(points)
    seconds=[(.5*(lengths[i+4]+lengths[4+(i+1)%4])+704)/15 for i in range(4)]
    main=sum(lengths[:4])
    travel=sum(lengths[4:])+704*4
    total=sum(lengths)
    result[seed]=dict(source=network.relative_to(base).as_posix(),matched=[],roadMetres=lengths,
        mainMetres=main,passTripMetres=travel,networkMetres=total,biomes=biomes,surfaces=surfaces,intervalSeconds=seconds,meanIntervalMinutes=sum(seconds)/240,
        nominalCadence="PASS" if all(300<=s<=900 for s in seconds) else "FAIL",longestSingleRoadStretchMetres=longest)
    data=[main,travel,total]+[biomes[b] for b in ('forest','mountain','snow','coast','desert')]
    lines.append(f"| {seed} | "+" | ".join(f"{v/1000:.3f}" for v in data)+f" | {min(seconds)/60:.2f}–{max(seconds)/60:.2f} |")
    # A survey diagram with no POI labels. Shape follows the actual decks.
    svg=['<svg xmlns="http://www.w3.org/2000/svg" viewBox="-2920 -2920 5840 5840">',
         '<rect x="-2920" y="-2920" width="5840" height="5840" fill="#112e39"/>',
         '<g fill="none" stroke-linejoin="round" stroke-linecap="round">']
    for k,road in enumerate(roads):
        for col,width,points in [('#d79a46' if k>=4 else '#f2eccf',14 if k>=4 else 22,road),
                ('#4dc9db',20,[p for p in road if float(p['s'])<236 and p['bridge']=='True']),
                ('#4dc9db',20,[p for p in road if float(p['s'])>236 and p['bridge']=='True']),
                ('#be6a63',22,[p for p in road if p['tunnel']=='True'])]:
            if points:
                path=' '.join(f"{float(p['x']):.1f},{-float(p['z']):.1f}" for p in points)
                svg.append(f'<polyline stroke="{col}" stroke-width="{width}" points="{path}"/>')
    svg.append('</g><g fill="#f2eccf" font-family="Segoe UI,sans-serif" font-size="104" text-anchor="middle">')
    for label,x,y in [('RIME SOUND',-1400,-2650),('RED BASIN',1400,-2650),('SILVER INLET',-1400,2710),('CAPE DORY',1400,2710),('N ↑',0,-2650),(str(seed),0,0)]:
        svg.append(f'<text x="{x}" y="{y}">{label}</text>')
    svg.append('</g></svg>')
    (folder/f"route-{seed}.svg").write_text("\n".join(svg),encoding='utf8')
lines.extend(['','## Nominal discovery cadence','',
    'All four intervals include the 352 m departure and arrival links. They describe spacing along the scenic roads between landmark pads. Seeing the landmark is a separate observation check.','',
    '| Map | Minutes between pass midpoints at 15 m/s | Mean minutes | 5–15 min each | Longest single-road biome stretch at 15 m/s |',
    '|---|---|---:|---|---|'])
for seed,m in result.items():
    durations=', '.join(f'{s/60:.2f}' for s in m['intervalSeconds'])
    biome,distance=max(m['longestSingleRoadStretchMetres'].items(),key=lambda p:p[1])
    lines.append(f"| [{seed}](route-{seed}.svg) | {durations} | {m['meanIntervalMinutes']:.2f} | {m['nominalCadence']} | {biome} · {distance/900:.2f} min |")
(folder/'network.json').write_text(json.dumps(result,indent=2)+'\n',encoding='utf8')
(folder/'lengths.md').write_text('\n'.join(lines)+'\n',encoding='utf8')
print('\n'.join(lines[-len(result):]))
