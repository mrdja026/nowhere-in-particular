# Fell independent QA

**Talus passes the wet two-lap drive, sampled winter vegetation, contact and Unity regression checks. Both 1440p modes fail strict frame timing. Native also fails the streaming limit.** Memory attribution remains unresolved. These findings apply to Test at commit `5f68252`, player `e0584a4c6ed0d133a2615a6d816d72be45a0387c77be51cf8dd898b328b791ba`.

## Talus verification

I reread 550,535 rows from 18 drives using a separate Python reader. All runs share the same fingerprint and have consecutive frame numbers, finite metrics, four wheel contacts throughout, successful exits and no logged assertion failures. Across the full set there are **475 intervals over 8.33 ms and 22 calls at or above 4 ms**. The first six crossings alone score primary frame timing. Reruns, a second route and accelerated drives remain separate.

[Independent results and hashes](../../evidence/phase41/qa/talus/summary.json) · [Slow intervals and streaming calls with adjacent frames](../../evidence/phase41/qa/talus/events.csv) · [Ordered gate checks](../../evidence/phase41/originalGates/gates.md) · [Hardware, settings and costs](Performance.md)

**PASS** in [Edit Mode](../../evidence/phase41/Talus/EditMode.xml) 36/36 and [Play Mode](../../evidence/phase41/Talus/PlayMode.xml) 14/14. Full-name comparison retained all 41 Watershed cases. The additions exercise four biome seeds, four panel payloads including unit normals, and snow population stability with diesel restart. The four reader tests also passed.

### Real-time Cinematic 2560 × 1440

Each primary run reached the settled driving pose at frame 281. In [launch order](../../tools/phase41/series.json) the six miss counts were 27, 9, 10, 63, 52 and 36. Intervals are pooled by mode before computing 1% lows. Each mode records about 361 seconds. Positive CPU durations cover every primary interval.

| Sample | Frames | FPS | 1% low | Above 8.33 ms | Peak ms | Wait majority | GPU nearby over budget | Positive GPU samples | Stream peak ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Native | 76,731 | 212.68 | 129.31 | 142 | 15.557 | 138 | 53 | 60,524 | 5.225 |
| Scaled | 110,132 | 305.27 | 147.51 | 55 | 27.611 | 52 | 24 | 87,004 | 3.526 |
| Separate Alder route, native | 37,978 | 203.47 | 124.63 | 113 | 19.676 | 109 | 45 | 27,165 | 4.366 |
| Separate Alder route, scaled | 52,985 | 283.86 | 148.83 | 31 | 9.891 | 29 | 6 | 50,547 | 3.893 |

**PASS** on average FPS. **FAIL** on frame time in every row. Against [Watershed](../Phase4/QA.md), the primary miss counts fell from 209 and 126. The worst scaled interval rose from 14.178 to 27.611 ms. The Alder route also has fewer misses but its worst native frame rose from 11.914 to 19.676 ms.

All 18 runs independently minimised the CPU duration alignment error at +3 rows. At that offset, CPU duration matched the interval within 0.1 ms at 138 native and 50 scaled primary misses. The table counts waits above half the CPU duration. Median main work / present wait at misses was 2.696 / 5.984 ms native and 2.894 / 6.550 ms scaled. Every primary miss had a positive GPU reading at +1 or +2. The GPU columns indicate proximity only.

- At [scaled 4819](../../evidence/phase41/scaled4819/frames.csv) frame 30,528 the 27.611 ms interval followed another 20.892 ms interval. At +3, CPU measured 27.508 ms with 23.757 ms waiting and 3.742 ms on main work. The prior stream call took 0.0017 ms with an empty queue.
- At [native 711](../../evidence/phase41/native711/frames.csv) frame 11,851 the 15.557 ms interval had 10.888 ms waiting within 13.826 ms of CPU time at +3. The mismatch limits attribution. Only three primary misses directly followed a tile change. None showed a Gen 0 increment at the interval or prior row. Prior audio callback peaks at misses reached 1.884 ms native and 1.782 ms scaled.
- **FAIL** on streaming in [native 4819](../../evidence/phase41/native4819/frames.csv) frame 20 with 5.2249 ms and 14 queued, and [Alder native](../../evidence/phase41/alderNative/frames.csv) frame 24,928 with 4.3662 ms, five queued and a collection increment. The following intervals were 8.1109 and 6.9639 ms. Both scaled routes passed the streaming limit. The telemetry measures the streaming call only, excluding later plant drawing.

The high share of wait time warrants a joint trace of CPU scheduling, presentation and GPU queues. The data cannot distinguish the driver, compositor, graphics workload or scheduling. The 91 ms stress outlier below has a different signature.

### Counter and memory checks on seed 4819

| Mode | External counters | Misses | Peak ms | RSS growth MiB | Unity growth MiB | Windows working / private / dedicated growth MiB |
|---|---|---:|---:|---:|---:|---:|
| Native | Original | 52 | 10.562 | 158.30 | 2.2 | 161.68 / 144.73 / 23.30 |
| Native | Off | 12 | 9.308 | 15.60 | 2.1 | — |
| Native | Restored | 37 | 19.068 | 60.55 | 1.8 | 61.60 / 97.07 / 26.36 |
| Scaled | Original | 36 | 27.611 | 71.70 | 7.2 | 72.18 / 106.11 / 32.47 |
| Scaled | Off | 6 | 27.603 | 80.30 | 6.2 | — |
| Scaled | Restored | 2 | 8.793 | 68.50 | 6.5 | 69.48 / 89.69 / 33.19 |

All four replay runs also **FAIL** strict timing. Disabling external counters preserved a 27.603 ms scaled stall at frame 988, with 25.521 ms of present wait at +3. The restored scaled run had only two misses. These uncontrolled repetitions cannot isolate the effect of monitoring.

The [1,658 player samples with nearest Windows observations](../../evidence/phase41/qa/retention/samples.csv) separate two changes in residency. Original native frame 13,800 and scaled frame 19,920 rose by 141.5 and 139.4 MiB near route index 730. Both fell again. Scaled without counters also rose from 1,990.1 to 2,095.9 MiB near that index and recovered. All three events occurred at 81 resident tiles, 265 cumulative loads and 294 collections.

Native frame 19,200 at index 1,000 rose from 2,001.4 to 2,140.9 MiB. All remaining samples stayed above 2,123 MiB. The jump straddled two observations with 81 tiles, an empty queue, 319 loads, 238 evictions, 301 collections and Unity moving from 760.6 to 760.5 MiB. Median RSS jumped from 1,999.35 to 2,124.55 MiB between tenths seven and eight. Neither native replay reproduced the sustained increase. The 100 MiB investigation threshold also triggered on the long 711 double for external working set (+101.09 MiB), with player RSS +98.50, private −2.40 and Unity +3.80 MiB. A leak remains unproven.

**BLOCKED** on allocation attribution. All 18 traces report −1 for the allocation recorder and zero cumulative managed bytes despite collection activity. A memory trace with allocation stacks around route indices 720–760 and 985–1,020 would distinguish temporary resources from retained pages. Nearest external samples can straddle an event. Check the signed time difference before comparing them.

### Accelerated circuits and the wet bend

**PASS** on route continuity. The independent nearest returns agree with the ordered gate counts, including 33/33 gates on each double. All six drives retained four wheel contacts. The time columns are elapsed and simulated seconds respectively. These 1080p captures use accelerated simulation and never enter the 1440p score.

| Run | Returns | Distance km | Time s | Peak step m | Peak offset m | Frame misses / peak ms | Stream misses / peak ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| trip09 | 1 | 10.422 | 48.47 / 762.36 | 1.409 | 0.52 | 0 / 8.122 | 0 / 3.957 |
| return09 | 1 | 10.998 | 50.12 / 798.24 | 1.409 | 0.60 | 5 / 31.162 | 1 / 4.359 |
| inland09 | 1 | 19.870 | 114.92 / 1,866.90 | 1.402 | 0.68 | 5 / 18.684 | 0 / 3.823 |
| ridge09 | 1 | 20.021 | 120.81 / 1,960.44 | 1.402 | 0.63 | 4 / 20.663 | 4 / 4.120 |
| long711 | 2 | 20.798 | 91.13 / 1,427.82 | 1.415 | 0.63 | 4 / 28.841 | 7 / 4.438 |
| double09 | 2 | 21.950 | 100.97 / 1,512.12 | 1.413 | 1.91 | 59 / 91.412 | 8 / 5.963 |

[Wet 4819](../../evidence/phase41/double09/checks.tsv) returned at frames 13,114 and 25,169 after 10.953 and 10.952 km. The second lap crossed [indices 5,960–6,220](../../evidence/phase41/qa/talus/bend.csv) in rain at 11.54 m/s on entry and 11.65 on exit. Of 774 rows, 699 recorded asphalt and 75 snow. No row touched mud. Residual snow peaked at 0.713 and deviation at 0.79 m. The highest deviation over the drive was 1.9132 m, below the unchanged 5 m guard. The automatic driver approached more slowly than the failed Watershed pass described below. This verifies the revised driver at its chosen pace. Player-controlled high-speed grip remains unverified.

The wet run missed 45 frame deadlines on lap one and 14 on lap two. A cluster well before the second-lap rain bend accounts for 42 of 59 misses. At snowy coastal indices 4,019-4,055 in fog, frames 10,176-10,280 took 2.203 seconds and contained all 35 intervals over 16.67 ms. Of those, 23 spent more than half the aligned CPU duration waiting. GPU samples reached 78.257 ms. The peak stream call (5.963 ms) immediately preceded the cluster at 10,175. Within it the peak was 2.215 ms and collections held at 364. Proximity alone cannot establish a tile upload as the cause.

At frame 10,246 the 91.412 ms interval aligned with 91.354 ms of main work and only 0.004 ms of presentation wait. Prior streaming was 0.0021 ms with no queue, the callback was 1.6924 ms and the GC count was unchanged. **FAIL** on stress timing. Attribution of this main-thread stall remains open.

### Winter, ground and vehicle checks

[Independent component and support counts](../../evidence/phase41/qa/vehicle09/components.json) · [Source and extraction launch settings](../../tools/phase41/series.json)

| Player and seed | Junipers before / after return | Gravel | Mud | First mud range m |
|---|---:|---:|---:|---:|
| [Talus 711](../../evidence/phase41/winter09/checks.tsv) | 1,569 / 1,569 | 109 | 224 | 4.105–4.755 |
| [Talus 97531](../../evidence/phase41/winterD9/checks.tsv) | 1,684 / 1,684 | 116 | 217 | 4.235–4.885 |
| [RidgeCopy 35479](../../evidence/phase41/winterA/checks.tsv) | 1,671 / 1,671 | 98 | 235 | 3.975–4.755 |
| [RidgeCopy 84203](../../evidence/phase41/winterC/checks.tsv) | 1,400 / 1,400 | 90 | 243 | 4.105–4.625 |

**PASS** on the sampled vegetation and support assertions. All four trials checked a basin, mountain and return after eviction. All twelve checks found zero cactus slots, active snow and unchanged loaded populations during snowfall. No support class differed from the top collider across 1,332 rays. All 36 stations transitioned once from gravel to mud. These checks cover the sampled areas. They cannot rate plant variety, pigment blending or audible material response.

**PASS** on inventory and hinge assertions. The fitted [Talus inventory](../../evidence/phase41/garage09/vehicle.tsv) and both extracted inventories on [35479](../../evidence/phase41/guestCab/vehicle.tsv) and [84203](../../evidence/phase41/guestCabB/vehicle.tsv) match byte for byte, including 995,291 vertices, 1,041,357 indices and 262 material slots. The [stock comparison](../../evidence/phase41/glassB9/vehicle.tsv) has 930 more triangles and nine more slots. Five rubber meshes and matching material and submesh counts are present throughout. These totals include disabled renderers under active objects. The two extraction view probes on [35479](../../evidence/phase41/guestCoast/checks.tsv) and [84203](../../evidence/phase41/guestRidge/checks.tsv) also passed road, precision, overlook and export checks. See [visual review](Visual.md) for remaining perceptual limits.

### Extracted RidgeCopy drives

**PASS** on physical returns and four-wheel contact in all five drives. **FAIL** on frame and streaming limits in each. These 95,845 additional accelerated intervals are separate from the 18 Talus traces. Every player fingerprint matched. [Results and source hashes](../../evidence/phase41/qa/ridgeCopy/summary.json) · [Event windows](../../evidence/phase41/qa/ridgeCopy/events.csv) · [Fixed route comparisons](../../evidence/phase41/qa/paired/samples.csv)

| Drive and seed | Returns | Distance km | Peak offset m | Frame misses / peak ms | Stream misses / peak ms | RSS growth MiB |
|---|---:|---:|---:|---:|---:|---:|
| reDouble 4819 | 2 | 21.951 | 1.85 | 3 / 20.307 | 6 / 5.247 | 46.70 |
| repass09 711 | 1 | 19.870 | 0.69 | 13 / 28.798 | 9 / 4.537 | 82.35 |
| guestC 741893 | 1 | 10.379 | 0.42 | 6 / 17.697 | 3 / 5.083 | 74.55 |
| driveA 63817 | 1 | 11.028 | 0.42 | 27 / 27.648 | 2 / 5.713 | 33.70 |
| driveB 97531 | 1 | 11.310 | 0.54 | 3 / 19.208 | 3 / 4.253 | 42.90 |

The [extracted wet run](../../evidence/phase41/reDouble/checks.tsv) returned at frames 13,112 and 25,167 with a 1.413 m maximum step and 1.850736 m maximum deviation. The [bend](../../evidence/phase41/qa/ridgeCopy/bend.csv) matched the source run on all 774 rainy samples by count, including 699 asphalt and 75 snow, zero mud, 11.54 m/s entry, 11.65 exit and 0.79 m peak deviation. Both runs stayed under 8.33 ms there.

The coastal stall did **not** repeat. Comparing all rows with indices 4,019 through 4,055 includes two extra boundary frames in the original cluster count above. Talus had 43 misses in 107 rows, taking 2.219 seconds. RidgeCopy had zero in 104, taking 0.357 seconds, with a 5.135 ms worst interval and 1.674 ms peak streaming. Both recorded snow under fog throughout. The three replay misses came later on lap two. The worst at frame 20,250, index 7,668, had 17.705 ms waiting at +3 and a 20.568 ms GPU reading at +2. This run cannot establish a fix for the earlier cluster.

The player working set grew by 46.70 MiB on replay versus 45.70 MiB originally, with respective peaks of 2,044.0 and 1,987.4 MiB. Unity growth fell from 8.90 to 4.35 MiB. The approximate external working-set change fell from 45.27 to 22.48 MiB. No extracted drive crossed the 100 MiB investigation threshold.

### Reproduce Talus checks

Use fresh output names. The retention reader verifies the source hashes in the named trace audit.

```powershell
python -B tools/phase41/qa/test_trace.py
python -B tools/phase41/qa/trace.py talusAgain native711 scaled711 scaled1823 native1823 native4819 scaled4819 diagNative diagScaled countScaled countNative alderNative alderScaled double09 trip09 return09 inland09 ridge09 long711 --tests Talus
python -B tools/phase41/qa/retention.py talusAgain retentionAgain
python -B tools/phase41/qa/physical.py vehicleAgain garage09 glassB9 winter09 winterD9 winterA winterC guestCab guestCabB
python -B tools/phase41/qa/trace.py copyAgain reDouble repass09 guestC driveA driveB
python -B tools/phase41/qa/paired.py talusAgain copyAgain pairedAgain
```

## Pilot history

The Press two-lap pilot returned safely twice. Estuary retained all 41 Alder Unity cases and passed eight new Edit Mode cases. Knoll2 passed the sampled snow and shoulder checks. Timing remains unresolved in these preliminary trials. The 1440p uploads run at three times simulation speed over 758 m, so neither can stand in for the scored crossings.

## Reproduce the independent checks

Run in the repository root, with fresh report names under [evidence/phase41/qa](../../evidence/phase41/qa). These tools read completed captures. They do not launch the game or change the project.

```powershell
python -B tools/phase41/qa/test_trace.py
python -B tools/phase41/qa/trace.py pilotAgain 4/double07 rain01 clear02 mirror02 --tests Estuary
python -B tools/phase41/qa/physical.py physicalAgain stock01 steel01 steel02 steel03 freeze03
```

The [trace reader](../../tools/phase41/qa/trace.py) checks frame numbering, finite data and SHA-256 hashes and compares NUnit cases by full name. It measures the median absolute error between observed intervals and CPU durations at offsets zero to six, then reports present wait and main work at the best offset. It also retains rows −4 through +6 for each interval over 8.33 ms or stream call at least 4 ms. GPU readings one or two rows later indicate nearby activity. Missing GPU readings are excluded from cost estimates. Audio callback timing can recur across frames. The measurements overlap.

Memory growth compares medians of equal-size end tenths, sampling the player's working set once per 120 rows. Ten medians describe the whole trajectory. External Windows samples use the initial metadata file time and summed frame durations as an approximate window. Fewer than ten valid samples leave growth unavailable. The [four reader checks](../../tools/phase41/qa/test_trace.py) passed locally, covering threshold strictness, lap counting and memory windows.

## Wet approach and lap continuity

[Press and Alder traces](../../evidence/phase41/qa/pilot/summary.json) · [Bend samples](../../evidence/phase41/qa/pilot/bend.csv) · [Ordered gates](../../evidence/phase41/rainGates01/gates.md)

| Seed 4819 repeat | Lap 2 entry at index 5960 | Samples through index 6220 | Snow samples | Peak deviation in band | Returns |
|---|---:|---:|---:|---:|---:|
| Watershed double07 | 22.97 m/s | 300, stopped at 6159 | 31 | 5.01 m | 1 |
| Press rain01 | 11.54 m/s | 774 | 76 | 0.78 m | 2 |

Every row in this band has rain and four wheel contacts. The earlier driver slid into mud for seven samples. The Press pass crossed residual snow up to 0.714 without touching mud in this band. The local weather cap slows the automatic driver before committing to the bend. The slower pace also changes exposure to seasonal conditions, so the table cannot isolate speed as the sole cause. This change offers no automatic speed protection to a person driving.

The reader independently finds closest returns within 12 m after each departure beyond 1 km. Press returned at rows 13,110 and 25,167 after roughly 10.952 and 10.951 km, respectively. Total motion including the end segment was 21.950 km. Maximum deviation across the entire trace was 1.85 m. The original 5 m safety bound remains in force. During code review I flagged a guard that could trip close enough to the finish for the capture delay to mask the failure. [RunCourse](../../Test/Assets/Lab/AtlasTrial.cs) now latches the guard before waiting for the failure plate.

## Pilot timing

[Event windows](../../evidence/phase41/qa/pilot/events.csv) · [All costs and memory](../../evidence/phase41/qa/pilot/summary.json)

| Trial | Frames | FPS | Slow | Wait over half CPU at slow rows | Nearby GPU over budget | Stream peak ms | RSS growth MiB |
|---|---:|---:|---:|---:|---:|---:|---:|
| Press rain01, 1080p | 25,201 | 237.7 | 80 | 60 | 49 | 3.330 | 61.9 |
| Estuary clear02, 1440p reduced mirror passes | 2,192 | 187.2 | 33 | 29 | 14 | 2.481 | 48.6 |
| Estuary mirror02, 1440p full mirror passes | 2,112 | 180.4 | 32 | 26 | 14 | 2.51 | 43.3 |

The CPU row three samples later matched best in all three runs with median absolute error at most 0.0025 ms. The largest reduced-mirror interval, 19.77 ms at row 324, had an aligned present wait of 17.27 ms. The full-mirror worst was 11.90 ms. Reduced passes raised throughput here, while the pair leaves strict stability unproven. Driver, scheduler, GPU and presentation delays cannot be separated from these observations. The allocation recorder returned −1 and cumulative managed bytes remained zero despite GC events. Per-frame allocation attribution is unavailable.

The [streaming changes](../../Test/Assets/Lab/AtlasStream.cs) move fine terrain UV work to the worker, reduce the coverage mask to a single channel, and cull distant stands beyond 350 m using expanded bounds. These preserve a margin for the short-range rear cameras and parked probe. Verify camera turns, snow colour and streaming work on the candidate. The stream timer ends before drawing vegetation. GPU work and time spent drawing submitted plants do not count as upload time.

## Geometry and ground

[Component reader](../../tools/phase41/qa/physical.py) · [Pilot inventory](../../evidence/phase41/qa/physical/components.json) · [Knoll2 boundary grid](../../evidence/phase41/freeze03/boundary.csv) · [Snow test](../../evidence/phase41/freeze03/checks.tsv)

Each of the four inventories had five wheels, including the spare, and matching material and submesh counts. Press stock-to-fitted cabin changes reduced materials across the vehicle from 268 to 259 and reduced triangles by 930. The revised Knoll2 vehicle lists 1,041,357 indices across 262 slots. These are inventories of meshes under active objects. They include weather renderers that may be disabled. They cannot estimate actual draws. A scan of the original binary data found 43,138 distinct position, normal and UV records per 64,752 wheel indices, and 31,934 per 70,578 on the carrier. Index reuse could save vertex processing if tangent seams are preserved. The gate's weather projection currently depends on sequential triangles.

All 333 shoulder rays matched the recorded upper support class, with 109 gravel and 224 mud. At all nine stations the grid transitioned once, with the first mud reading 4.105–4.755 m from centre. The test checks collider labels independently of visible pigment and audible playback. The snow probe counted 1,569 active junipers at the basin before and after eviction. Loaded succulent slots stayed empty at all three checks. This verifies the tested areas and does not rate the realism of the replacement plants.
