"""Validate standalone evidence and regenerate the measured tables. Standard library only."""
from pathlib import Path
import statistics as stats, json, csv, sys, struct, hashlib, wave
from collections import defaultdict
root=Path(__file__).resolve().parents[1]
folder=root/'evidence/phase0'/sys.argv[1]
link='../evidence/phase0/'+folder.name+'/'
out=[]
def read(name):
 with (folder/(name+'.csv')).open(encoding='utf-8-sig') as f:return list(csv.DictReader(f))
def table(header):out.extend(['','| '+header+' |','|'+'---|'*(1+header.count('|'))])
def row(*values):out.append('| '+' | '.join(str(v) for v in values)+' |')
def col(records,key):return [float(r[key]) for r in records]
def median(records,key):return stats.median(col(records,key))
def avg(records,key):return stats.mean(col(records,key))
def group(records,*keys):
 result=defaultdict(list)
 for r in records:result[tuple(r[k] for k in keys)].append(r)
 return result
def doc(s):out.extend(['',s])
def raw(name):return '['+name+']('+link+name+')'
def check(cond,msg):
 if not cond:errors.append(msg)
errors=[]
runs=[json.loads(x) for x in (folder/'results.ndjson').read_text().splitlines()]
first=runs[0]
build=first['build']
check(build==(root/'Test/Assets/Resources/Revision.txt').read_text().strip(),'wrong source')
planned=json.loads((root/'Test/Assets/StreamingAssets/lab.json').read_text())['cases']
check(len(runs)==len(planned)+sum(r.get('inject',0)>0 for r in planned),'case count')
check({r['config']['name'] for r in runs}=={r['name'] for r in planned},'case names')
out.append('# Measured results · Windows test')
doc(f"{first['cpu']} · {first['memoryMiB']} MiB system · {first['gpu']} · {first['gpuCapacityMiB']} MiB capacity · {first['api']} · {first['os']} · Unity {first['unity']}. Source digest `{build}`. The template was extracted outside Git. See "+raw("hashes.json")+" for player and code hashes.")
doc('## P04 · Native and upscaled 1440p')
doc('Separate standalone captures at 2560 × 1440. Native renders the full output. Upscaled renders 1706 × 960 into a bilinear render texture. No frame generation. VSync off, uncapped, D3D11, dashboard hidden. Performance uses HDRP Performant with FXAA. Cinematic uses High Fidelity with TAA. A merges trees and rocks, B instances the same population. Both use two tiers of tree geometry. Seed 711, clear, starting z 36 m. 120 warm-up frames, 1,800 samples per row at 60 simulated ticks per second. A fixed simulation pace holds road workload comparable while wall-clock frame durations measure actual throughput. This is a short synthetic benchmark. The output time column measures elapsed sample seconds.')
doc('Frame times and average CPU/GPU samples in ms. CPU is FrameTimingManager frame time, inclusive of waits. Timings may lag a frame. Low is reciprocal mean of the slowest 1% in FPS. Miss counts frames over 8.333 ms. Hitch counts frames over 16.667 ms. Memory is Unity allocation peak in MiB. Chunk is the largest per-frame sum of measured generation costs. GC counts generation-zero collections. The standalone allocation-bytes counter can return −1. No inference of zero allocations or GC pause time.')
table('Trace | s | FPS | Median | P95 | P99 | Low | CPU | GPU | Miss | Hitch | MiB | Chunk ms | GC')
shots=set()
for r in runs:
 c=r['config'];m=r['metrics'];name=m['trace'][:-4];rows=read(name)
 check(r['build']==build and r['restored'] and r['verdict']=='PASS' and all(x.startswith('PASS') for x in r['assertions']),name+' checks')
 check(len(rows)==m['samples'] and abs(1000/avg(rows,'frame_ms')-m['fps'])<.1,name+' timing')
 if r['replayOf']:check(r['matchedReplay'] and r['observed']=='missing-road',name+' replay')
 if c['group']=='bench':
  check(m['samples']==1800 and m['gpuSamples']>0 and m['cpuSamples']>0 and r['vsync']==0,name+' timing coverage')
  row(raw(name+'.csv'),f"{m['seconds']:.2f}",round(m['fps']),*[f"{m[k]:.2f}" for k in ('median','p95','p99','onePercentLow','cpuAvgMs','gpuAvgMs')],sum(t>1000/120 for t in col(rows,'frame_ms')),m['hitches'],round(m['maxMemoryMiB']),f"{m['maxChunkMs']:.2f}",m['gcCollections'])
 for path in r['captures']:
  shot=json.loads((folder/path).read_text())
  check(shot['valid'] and shot['renderFrame']==shot['state']['frame']>shot['requestFrame'] and shot['range']>=3 and shot['state']['build']==build,path+' render')
  img=folder/shot['path']
  with img.open('rb') as f:head=f.read(24)
  check(head[:8]==b'\x89PNG\r\n\x1a\n' and struct.unpack('>II',head[16:24])==(2560,1440),path+' pixels')
  shots.add(shot['path'])
if (folder/'process-memory.csv').exists():
 mem=read('process-memory')
 doc(f"Windows process counters, {len(mem)} samples across the suite. Peak dedicated {max(col(mem,'dedicated_bytes'))/1048576:.1f} MiB, shared {max(col(mem,'shared_bytes'))/1048576:.1f} MiB, process working set {max(col(mem,'working_set'))/1048576:.1f} MiB. Labels indicate the most recent logged scenario and may lag. See "+raw('process-memory.csv')+'.')
doc('## P01 and P02 · Geography and civil works')
world=read('world')
check(len(world)==80,'world coverage')
check(all(r['bridge_wet']=='True' and r['open_sea_edges']=='640' and float(r['branch_gap_m'])<1e-5 and all(int(r[k])==0 for k in ['breaks','replay_mismatch','seam_errors','shoulder_penetrations']) for r in world),'world invariants')
doc('Ten initial seeds for regression, ten further held out. Every combination samples 25,921 elevations per seed, then recomputes in reverse order. Grid payload 103,684 bytes before overhead. Allocation delta −1 means unsupported. Terrain and routing times are medians. Outlet, sink and cut/fill entries are means. Grade and curvature proxy are maxima. '+raw('world.csv')+' and [method](World.md).')
table('Cohort | Geo | Road | n | Terrain ms | Route ms | Outlet cells | Sinks | Cut/fill m | Grade | Curve | Breaks | Seam errors | Replay differences')
for (co,g,r),part in group(world,'cohort','geo','road').items():
 row(co,'AB'[int(g)],'AB'[int(r)],len(part),f"{median(part,'terrain_ms'):.3f}",f"{median(part,'route_ctor_ms'):.4f}",round(avg(part,'strict_outlet_cells')),round(avg(part,'local_sinks'),1),round(avg(part,'mean_cut_fill_m'),2),f"{max(col(part,'grade_max')):.2%}",max(col(part,'curvature_max')),*[int(sum(col(part,k))) for k in ['breaks','seam_errors','replay_mismatch']])
doc('## P03 · Fixed-step dynamics')
doc(raw('dynamics.csv')+' uses 640 scripted 20 ms physics steps per row. Idle brake for 40 steps, full input for 200, brake for 400. Speeds sampled immediately before step 240. Braking distance uses z displacement to first speed below 0.5 m/s. Median step includes physics simulation, excludes file output. Surface overrides isolate grip. The separate live crossing and mud tests add a water sheet or deformable collider.')
table('Solver | Surface | Speed m/s | Brake m | Contact mean | Travel range m | Peak gear | Step µs')
for (s,k),part in group(read('dynamics'),'solver','surface').items():
 stop=next((r for r in part[240:] if abs(float(r['speed']))<.5),None)
 check(len(part)==640 and stop is not None and float(part[239]['speed'])>3,s+k)
 row(s,k,part[239]['speed'],round(float(stop['z'])-float(part[239]['z']),2) if stop else 'unresolved',round(avg(part[40:],'contacts'),2),f"{min(col(part[40:],'drop')):.3f}–{max(col(part[40:],'drop')):.3f}",max(col(part,'gear')),round(median(part,'stepUs'),1))
doc('## P05 · Local weather')
doc(raw('weather.csv')+' compares 300 steps of a periodic 32 × 32 grid. Each starts with one liquid unit. Ten seconds of freezing precipitation add 221.184 snow units. Warming then melts snow and permits evaporation. Water values are normalized simulation units. The timer includes GPU readback. It excludes mesh rebuilds. Flux is the sum of absolute incoming differences.')
table('Device | Scheme | Step µs median | Snow at 10 s | Final snow | Final liquid | Peak depression | Flux at 10 s | Grip at 10 s')
groups=group(read('weather'),'device','scheme')
for (device,scheme),p in groups.items():
 check(len(p)==300 and abs(float(p[99]['snow'])-221.184)<.03 and float(p[-1]['snow'])<.001 and max(col(p,'peakRut'))>.01,device+scheme)
 row(device,scheme,round(median(p,'us'),2),p[99]['snow'],p[-1]['snow'],p[-1]['water'],max(col(p,'peakRut')),p[99]['flux'],p[99]['grip'])
for scheme in ['diffuse_stamp','advect_compress']:
 diff=max(abs(float(a[k])-float(b[k])) for a,b in zip(groups['CPU',scheme],groups['GPU',scheme]) for k in ('snow','water','peakRut','flux','grip'))
 doc(f'{scheme} maximum absolute CPU/GPU difference across exported samples = {diff:.6f}.')
 check(diff<.02,scheme+' parity')
doc('## P06 · Controls and capture')
for (kind,),p in group(read('interactions'),'method').items():
 hits=int(sum(col(p,'correct')));check(hits==5000,kind+' hit test')
 doc(f"{kind} hit {hits}/5,000 jittered aim probes on five switches. Mean {sum(col(p,'us'))/5000:.3f} µs/query.")
cap=read('capture')
for (kind,),p in group(cap,'method').items(): doc(f"{kind} median {median(p,'ms'):.2f} ms from {len(p)} full-size reads, excluding PNG compression.")
check(sum(x=='100' for x in [r['match'] for r in cap])==8,'capture parity')
doc(raw('interactions.csv')+' · '+raw('capture.csv')+'. Eight alternating order pairs, 100 RGB probes per pair. A −1 denotes the first read of each pair. ScreenCapture is the export path.')
doc('## Scenario and P07 evidence')
doc(f"{len(runs)} records, {len(shots)} distinct capture files. Open a record for setup, assertions, expected and observed state, replay, cleanup and timings. PNGs have sidecars of the same name. Video capture includes readback overhead. See [independent visual review](VisualReview.md) and [audio review](AudioReview.md).")
table('Record | Outcome | Observation | Frames | Δz m | Peak chunk ms | Evidence')
for r in runs:
 m=r['metrics'];name=m['trace'][:-4];img=json.loads((folder/r['captures'][-1]).read_text())['path']
 row(raw(name+'.repro.json'),r['verdict'],r['observed'],m['samples'],round(r['final']['car']['z']-r['measuredFrom']['car']['z'],1),round(m['maxChunkMs'],2),'[image]('+link+img+')')
for file in ['motor.wav','live-mix.wav']:
 with wave.open(str(folder/file)) as f:
  samples=f.getnframes()
  pcm=struct.unpack('<'+'h'*samples,f.readframes(samples));peak=max(map(abs,pcm))
  doc(f"{raw(file)} · {samples/f.getframerate():.2f} s mono at {f.getframerate()} Hz, PCM peak {peak}/32768.")
  check(100<peak<32767,file)
doc('Validation issues — '+(', '.join(errors) if errors else 'none detected in the checks implemented by tools/summarize.py.'))
(root/'Reports/Measurements.md').write_text('\n'.join(out)+'\n',encoding='utf8')
print(len(runs),'cases',len(shots),'images',errors)
sys.exit(int(bool(errors)))
