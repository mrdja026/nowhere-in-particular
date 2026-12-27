# Measured results · Windows test

Intel(R) Core(TM) i9-14900KS · 65301 MiB system · NVIDIA GeForce RTX 4080 SUPER · 16047 MiB capacity · Direct3D 11.0 [level 11.1] · Windows 11  (10.0.26300) · Unity 6000.3.20f1. Source digest `606995519a905800d43d059cf5b635a3737f7830cb1b292c598c0abc117c99f6`. The template was extracted outside Git. See [hashes.json](../evidence/phase0/delivery/hashes.json) for player and code hashes.

## P04 · Native and upscaled 1440p

Separate standalone captures at 2560 × 1440. Native renders the full output. Upscaled renders 1706 × 960 into a bilinear render texture. No frame generation. VSync off, uncapped, D3D11, dashboard hidden. Performance uses HDRP Performant with FXAA. Cinematic uses High Fidelity with TAA. A merges trees and rocks, B instances the same population. Both use two tiers of tree geometry. Seed 711, clear, starting z 36 m. 120 warm-up frames, 1,800 samples per row at 60 simulated ticks per second. A fixed simulation pace holds road workload comparable while wall-clock frame durations measure actual throughput. This is a short synthetic benchmark. The output time column measures elapsed sample seconds.

Frame times and average CPU/GPU samples in ms. CPU is FrameTimingManager frame time, inclusive of waits. Timings may lag a frame. Low is reciprocal mean of the slowest 1% in FPS. Miss counts frames over 8.333 ms. Hitch counts frames over 16.667 ms. Memory is Unity allocation peak in MiB. Chunk is the largest per-frame sum of measured generation costs. GC counts generation-zero collections. The standalone allocation-bytes counter can return −1. No inference of zero allocations or GC pause time.

| Trace | s | FPS | Median | P95 | P99 | Low | CPU | GPU | Miss | Hitch | MiB | Chunk ms | GC |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| [performance-native-A.csv](../evidence/phase0/delivery/performance-native-A.csv) | 3.17 | 567 | 1.67 | 2.15 | 2.48 | 163.49 | 1.76 | 1.70 | 6 | 0 | 159 | 10.25 | 5 |
| [performance-native-B.csv](../evidence/phase0/delivery/performance-native-B.csv) | 3.17 | 568 | 1.70 | 2.14 | 2.48 | 266.04 | 1.76 | 1.73 | 0 | 0 | 146 | 4.23 | 5 |
| [performance-upscaled-A.csv](../evidence/phase0/delivery/performance-upscaled-A.csv) | 2.32 | 777 | 1.21 | 1.60 | 1.96 | 198.06 | 1.29 | 1.23 | 3 | 0 | 161 | 10.71 | 5 |
| [performance-upscaled-B.csv](../evidence/phase0/delivery/performance-upscaled-B.csv) | 2.48 | 726 | 1.31 | 1.85 | 2.11 | 305.68 | 1.38 | 1.30 | 0 | 0 | 149 | 3.92 | 5 |
| [cinematic-native-A.csv](../evidence/phase0/delivery/cinematic-native-A.csv) | 4.12 | 437 | 2.19 | 2.68 | 3.10 | 159.46 | 2.29 | 2.23 | 6 | 0 | 220 | 10.02 | 5 |
| [cinematic-native-B.csv](../evidence/phase0/delivery/cinematic-native-B.csv) | 4.02 | 447 | 2.17 | 2.63 | 3.19 | 221.57 | 2.24 | 2.20 | 0 | 0 | 207 | 4.26 | 5 |
| [cinematic-upscaled-A.csv](../evidence/phase0/delivery/cinematic-upscaled-A.csv) | 2.80 | 643 | 1.46 | 1.90 | 3.03 | 156.81 | 1.56 | 1.50 | 6 | 0 | 216 | 11.57 | 6 |
| [cinematic-upscaled-B.csv](../evidence/phase0/delivery/cinematic-upscaled-B.csv) | 2.77 | 650 | 1.46 | 1.92 | 2.95 | 248.89 | 1.54 | 1.49 | 0 | 0 | 209 | 4.82 | 5 |

Windows process counters, 56 samples across the suite. Peak dedicated 1256.4 MiB, shared 43.5 MiB, process working set 789.5 MiB. Labels indicate the most recent logged scenario and may lag. See [process-memory.csv](../evidence/phase0/delivery/process-memory.csv).

## P01 and P02 · Geography and civil works

Ten initial seeds for regression, ten further held out. Every combination samples 25,921 elevations per seed, then recomputes in reverse order. Grid payload 103,684 bytes before overhead. Allocation delta −1 means unsupported. Terrain and routing times are medians. Outlet, sink and cut/fill entries are means. Grade and curvature proxy are maxima. [world.csv](../evidence/phase0/delivery/world.csv) and [method](World.md).

| Cohort | Geo | Road | n | Terrain ms | Route ms | Outlet cells | Sinks | Cut/fill m | Grade | Curve | Breaks | Seam errors | Replay differences |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| regression | A | A | 10 | 29.411 | 0.1516 | 8077 | 33.3 | 2.81 | 5.22% | 0.004188 | 0 | 0 | 0 |
| regression | B | A | 10 | 34.529 | 0.1849 | 8801 | 32.8 | 2.81 | 5.22% | 0.004188 | 0 | 0 | 0 |
| regression | A | B | 10 | 29.248 | 0.0024 | 8056 | 36.1 | 3.35 | 5.22% | 0.00421 | 0 | 0 | 0 |
| regression | B | B | 10 | 34.470 | 0.0026 | 8781 | 35.6 | 3.35 | 5.22% | 0.00421 | 0 | 0 | 0 |
| holdout | A | A | 10 | 29.212 | 0.1498 | 8041 | 34.1 | 2.53 | 5.22% | 0.005437 | 0 | 0 | 0 |
| holdout | B | A | 10 | 34.447 | 0.1845 | 8678 | 33.9 | 2.53 | 5.22% | 0.005437 | 0 | 0 | 0 |
| holdout | A | B | 10 | 29.201 | 0.0025 | 7929 | 36.5 | 3.17 | 5.22% | 0.004216 | 0 | 0 | 0 |
| holdout | B | B | 10 | 34.539 | 0.0024 | 8567 | 36.3 | 3.17 | 5.22% | 0.004216 | 0 | 0 | 0 |

## P03 · Fixed-step dynamics

[dynamics.csv](../evidence/phase0/delivery/dynamics.csv) uses 640 scripted 20 ms physics steps per row. Idle brake for 40 steps, full input for 200, brake for 400. Speeds sampled immediately before step 240. Braking distance uses z displacement to first speed below 0.5 m/s. Median step includes physics simulation, excludes file output. Surface overrides isolate grip. The separate live crossing and mud tests add a water sheet or deformable collider.

| Solver | Surface | Speed m/s | Brake m | Contact mean | Travel range m | Peak gear | Step µs |
|---|---|---|---|---|---|---|---|
| wheel | asphalt | 16.848 | 24.65 | 4.0 | 0.160–0.167 | 3.0 | 29.7 |
| wheel | gravel | 14.016 | 28.21 | 4.0 | 0.160–0.165 | 2.0 | 29.9 |
| wheel | mud | 8.635 | 23.19 | 4.0 | 0.149–0.173 | 2.0 | 30.3 |
| wheel | snow | 6.444 | 17.72 | 4.0 | 0.153–0.166 | 1.0 | 30.3 |
| wheel | water | 9.318 | 18.94 | 4.0 | 0.161–0.163 | 2.0 | 30.1 |
| ray | asphalt | 16.812 | 14.11 | 4.0 | 0.224–0.281 | 3.0 | 28.1 |
| ray | gravel | 16.573 | 18.81 | 4.0 | 0.232–0.281 | 3.0 | 27.9 |
| ray | mud | 13.908 | 20.3 | 4.0 | 0.238–0.311 | 2.0 | 28.0 |
| ray | snow | 11.358 | 16.88 | 4.0 | 0.240–0.298 | 2.0 | 27.9 |
| ray | water | 13.264 | 13.86 | 4.0 | 0.242–0.276 | 2.0 | 27.7 |

## P05 · Local weather

[weather.csv](../evidence/phase0/delivery/weather.csv) compares 300 steps of a periodic 32 × 32 grid. Each starts with one liquid unit. Ten seconds of freezing precipitation add 221.184 snow units. Warming then melts snow and permits evaporation. Water values are normalized simulation units. The timer includes GPU readback. It excludes mesh rebuilds. Flux is the sum of absolute incoming differences.

| Device | Scheme | Step µs median | Snow at 10 s | Final snow | Final liquid | Peak depression | Flux at 10 s | Grip at 10 s |
|---|---|---|---|---|---|---|---|---|
| CPU | advect_compress | 41.0 | 221.1864 | 0.0000 | 0.7440 | 0.1742 | 0.19851 | 0.87472 |
| CPU | diffuse_stamp | 53.2 | 221.1864 | 0.0000 | 0.0000 | 0.3998 | 0.03696 | 0.87412 |
| GPU | advect_compress | 41.7 | 221.1864 | 0.0000 | 0.7440 | 0.1742 | 0.19851 | 0.87472 |
| GPU | diffuse_stamp | 40.6 | 221.1864 | 0.0000 | 0.0000 | 0.3998 | 0.03696 | 0.87412 |

diffuse_stamp maximum absolute CPU/GPU difference across exported samples = 0.000100.

advect_compress maximum absolute CPU/GPU difference across exported samples = 0.000100.

## P06 · Controls and capture

ray hit 5000/5,000 jittered aim probes on five switches. Mean 0.813 µs/query.

explicit hit 5000/5,000 jittered aim probes on five switches. Mean 0.550 µs/query.

screen median 10.52 ms from 8 full-size reads, excluding PNG compression.

pixels median 7.82 ms from 8 full-size reads, excluding PNG compression.

[interactions.csv](../evidence/phase0/delivery/interactions.csv) · [capture.csv](../evidence/phase0/delivery/capture.csv). Eight alternating order pairs, 100 RGB probes per pair. A −1 denotes the first read of each pair. ScreenCapture is the export path.

## Scenario and P07 evidence

44 records, 45 distinct capture files. Open a record for setup, assertions, expected and observed state, replay, cleanup and timings. PNGs have sidecars of the same name. Video capture includes readback overhead. See [independent visual review](VisualReview.md) and [audio review](AudioReview.md).

| Record | Outcome | Observation | Frames | Δz m | Peak chunk ms | Evidence |
|---|---|---|---|---|---|---|
| [fault.repro.json](../evidence/phase0/delivery/fault.repro.json) | PASS | missing-road | 61 | 10.3 | 0.0 | [image](../evidence/phase0/delivery/fault-194-639339460189851066.png) |
| [fault-replay.repro.json](../evidence/phase0/delivery/fault-replay.repro.json) | PASS | missing-road | 61 | 10.3 | 0.0 | [image](../evidence/phase0/delivery/fault-replay-349-639339460195149551.png) |
| [bridge.repro.json](../evidence/phase0/delivery/bridge.repro.json) | PASS | ok | 390 | 108.5 | 10.3 | [image](../evidence/phase0/delivery/bridge-833-639339460205858258.png) |
| [tunnel.repro.json](../evidence/phase0/delivery/tunnel.repro.json) | PASS | ok | 390 | 110.4 | 7.91 | [image](../evidence/phase0/delivery/tunnel-1316-639339460217437400.png) |
| [cockpit.repro.json](../evidence/phase0/delivery/cockpit.repro.json) | PASS | ok | 48 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/cockpit-1391-639339460221438939.png) |
| [photo.repro.json](../evidence/phase0/delivery/photo.repro.json) | PASS | ok | 48 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/photo-1466-639339460226314026.png) |
| [recovery.repro.json](../evidence/phase0/delivery/recovery.repro.json) | PASS | ok | 48 | 0.0 | 0.0 | [image](../evidence/phase0/delivery/recovery-1541-639339460229817175.png) |
| [repair.repro.json](../evidence/phase0/delivery/repair.repro.json) | PASS | ok | 48 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/repair-1616-639339460233671587.png) |
| [revisit.repro.json](../evidence/phase0/delivery/revisit.repro.json) | PASS | ok | 100 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/revisit-1743-639339460239812722.png) |
| [snowfall.repro.json](../evidence/phase0/delivery/snowfall.repro.json) | PASS | ok | 48 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/snowfall-1818-639339460243588818.png) |
| [thaw.repro.json](../evidence/phase0/delivery/thaw.repro.json) | PASS | ok | 48 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/thaw-1893-639339460247445703.png) |
| [rain.repro.json](../evidence/phase0/delivery/rain.repro.json) | PASS | ok | 48 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/rain-1968-639339460251564430.png) |
| [dry.repro.json](../evidence/phase0/delivery/dry.repro.json) | PASS | ok | 48 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/dry-2043-639339460255176551.png) |
| [traction-mud.repro.json](../evidence/phase0/delivery/traction-mud.repro.json) | PASS | ok | 188 | 14.4 | 0.0 | [image](../evidence/phase0/delivery/traction-mud-2270-639339460261712540.png) |
| [traction-snow.repro.json](../evidence/phase0/delivery/traction-snow.repro.json) | PASS | ok | 188 | 10.7 | 0.0 | [image](../evidence/phase0/delivery/traction-snow-2497-639339460268044361.png) |
| [traction-water.repro.json](../evidence/phase0/delivery/traction-water.repro.json) | PASS | ok | 188 | 17.3 | 0.0 | [image](../evidence/phase0/delivery/traction-water-2724-639339460274456349.png) |
| [extended.repro.json](../evidence/phase0/delivery/extended.repro.json) | PASS | ok | 2200 | 1012.3 | 10.25 | [image](../evidence/phase0/delivery/extended-5017-639339460317079301.png) |
| [corridor.repro.json](../evidence/phase0/delivery/corridor.repro.json) | PASS | ok | 1120 | 395.9 | 8.41 | [image](../evidence/phase0/delivery/corridor-6230-639339460341149820.png) |
| [crossing.repro.json](../evidence/phase0/delivery/crossing.repro.json) | PASS | ok | 240 | 211.2 | 7.24 | [image](../evidence/phase0/delivery/crossing-6509-639339460367097445.png) |
| [day-A.repro.json](../evidence/phase0/delivery/day-A.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/day-A-6572-639339460372330481.png) |
| [night-A.repro.json](../evidence/phase0/delivery/night-A.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/night-A-6635-639339460376406162.png) |
| [weather-A.repro.json](../evidence/phase0/delivery/weather-A.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/weather-A-6698-639339460380118916.png) |
| [cabin-A.repro.json](../evidence/phase0/delivery/cabin-A.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/cabin-A-6761-639339460384101148.png) |
| [inlet-A.repro.json](../evidence/phase0/delivery/inlet-A.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/inlet-A-6824-639339460388007676.png) |
| [day-B.repro.json](../evidence/phase0/delivery/day-B.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/day-B-6887-639339460391724430.png) |
| [night-B.repro.json](../evidence/phase0/delivery/night-B.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/night-B-6950-639339460395705746.png) |
| [weather-B.repro.json](../evidence/phase0/delivery/weather-B.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/weather-B-7013-639339460399364638.png) |
| [cabin-B.repro.json](../evidence/phase0/delivery/cabin-B.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/cabin-B-7076-639339460403265564.png) |
| [inlet-B.repro.json](../evidence/phase0/delivery/inlet-B.repro.json) | PASS | ok | 24 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/inlet-B-7139-639339460407074559.png) |
| [performance-native-A.repro.json](../evidence/phase0/delivery/performance-native-A.repro.json) | PASS | ok | 1800 | 669.2 | 10.25 | [image](../evidence/phase0/delivery/performance-native-A-9062-639339460443339738.png) |
| [performance-native-B.repro.json](../evidence/phase0/delivery/performance-native-B.repro.json) | PASS | ok | 1800 | 668.9 | 4.23 | [image](../evidence/phase0/delivery/performance-native-B-10985-639339460479700509.png) |
| [performance-upscaled-A.repro.json](../evidence/phase0/delivery/performance-upscaled-A.repro.json) | PASS | ok | 1800 | 669.2 | 10.71 | [image](../evidence/phase0/delivery/performance-upscaled-A-12908-639339460507507005.png) |
| [performance-upscaled-B.repro.json](../evidence/phase0/delivery/performance-upscaled-B.repro.json) | PASS | ok | 1800 | 668.9 | 3.92 | [image](../evidence/phase0/delivery/performance-upscaled-B-14831-639339460536159688.png) |
| [cinematic-native-A.repro.json](../evidence/phase0/delivery/cinematic-native-A.repro.json) | PASS | ok | 1800 | 669.2 | 10.02 | [image](../evidence/phase0/delivery/cinematic-native-A-16754-639339460583601513.png) |
| [cinematic-native-B.repro.json](../evidence/phase0/delivery/cinematic-native-B.repro.json) | PASS | ok | 1800 | 668.9 | 4.26 | [image](../evidence/phase0/delivery/cinematic-native-B-18677-639339460628959580.png) |
| [cinematic-upscaled-A.repro.json](../evidence/phase0/delivery/cinematic-upscaled-A.repro.json) | PASS | ok | 1800 | 669.2 | 11.57 | [image](../evidence/phase0/delivery/cinematic-upscaled-A-20600-639339460662120537.png) |
| [cinematic-upscaled-B.repro.json](../evidence/phase0/delivery/cinematic-upscaled-B.repro.json) | PASS | ok | 1800 | 668.9 | 4.82 | [image](../evidence/phase0/delivery/cinematic-upscaled-B-22523-639339460693962271.png) |
| [branch.repro.json](../evidence/phase0/delivery/branch.repro.json) | PASS | ok | 1360 | 253.1 | 4.76 | [image](../evidence/phase0/delivery/branch-23934-639339460721957755.png) |
| [spring.repro.json](../evidence/phase0/delivery/spring.repro.json) | PASS | ok | 820 | 208.6 | 4.0 | [image](../evidence/phase0/delivery/spring-24805-639339460739490274.png) |
| [gpu-mud.repro.json](../evidence/phase0/delivery/gpu-mud.repro.json) | PASS | ok | 196 | 16.8 | 0.0 | [image](../evidence/phase0/delivery/gpu-mud-25052-639339460746523379.png) |
| [manual-lock.repro.json](../evidence/phase0/delivery/manual-lock.repro.json) | PASS | ok | 480 | 97.5 | 3.21 | [image](../evidence/phase0/delivery/manual-lock-25583-639339460757773134.png) |
| [stress.repro.json](../evidence/phase0/delivery/stress.repro.json) | PASS | ok | 4200 | 2005.8 | 4.73 | [image](../evidence/phase0/delivery/stress-29834-639339460835673112.png) |
| [aim-A.repro.json](../evidence/phase0/delivery/aim-A.repro.json) | PASS | ok | 90 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/aim-A-29951-639339460840441522.png) |
| [aim-B.repro.json](../evidence/phase0/delivery/aim-B.repro.json) | PASS | ok | 90 | -0.0 | 0.0 | [image](../evidence/phase0/delivery/aim-B-30068-639339460844439780.png) |

[motor.wav](../evidence/phase0/delivery/motor.wav) · 12.00 s mono at 48000 Hz, PCM peak 11987/32768.

[live-mix.wav](../evidence/phase0/delivery/live-mix.wav) · 12.00 s mono at 48000 Hz, PCM peak 9026/32768.

Validation issues — none detected in the checks implemented by tools/summarize.py.
