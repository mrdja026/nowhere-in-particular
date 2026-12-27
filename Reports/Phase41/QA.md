# Fell independent QA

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
