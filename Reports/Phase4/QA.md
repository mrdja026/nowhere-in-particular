# Alder independent QA

**Watershed passed all 41 Unity tests. Both 1440p modes failed the strict timing target.** One reference-route streaming call exceeded 4 ms. The repeated main circuit failed during its second lap. These are separate findings.

## Coverage

[Glen](../../evidence/phase4/qaGlen01/cases.json) retained the 22 Edit Mode and 11 Play Mode cases from Headland by full NUnit name. All 22 Edit Mode cases passed. One Play Mode case failed. The [original failure](../../evidence/phase4/Glen/PlayMode.xml) records the left wheel envelope at station 543.52 m on road 4. The reported deck is about 75 mm below the reference plane, at the limit of the existing check. The log rounds both heights and does not include the face normal, so the failed predicate cannot be isolated from this message alone.

Added [six Edit Mode cases](../../Test/Assets/Tests/EditMode/AlderChecks.cs) check centreline indexing and surface order every three metres from 60 to 2,490 m on five seeds, the lodge and pool, and distinct decoded walking imports. Waveform hashes catch exact duplicates. They cannot establish clean recording provenance or perceptual variety. [Two Play Mode cases](../../Test/Assets/Tests/PlayMode/AlderRuns.cs) exercise pace and bus validation, two complete shuffles per ground type, dirt to mud to snow transitions at one sole position, deck support and layered material after leaving and revisiting the region, timber boundaries and the physical door opening. Selection is tested at zero weight. Playback and timing require the standalone recordings.

**PASS** in Watershed [Edit Mode](../../evidence/phase4/Watershed/EditMode.xml) 28/28 and [Play Mode](../../evidence/phase4/Watershed/PlayMode.xml) 13/13, no skips or inconclusive cases. [Name comparison](../../evidence/phase4/qaWatershed/cases.json) accounts for all 33 Headland cases including the previous deck failure and all eight new cases.

## Watershed timing

The [independent trace summaries](../../evidence/phase4/qaPerf/summary.json) cover 467,302 frame rows across 17 runs with fingerprint c1f07ba8. Only the first six crossings score the primary modes. Each reports 280 frames from startup to the driving pose, matching the 120 + 160 protocol. Pooling all intervals within each mode preserves the original alternating order and failures. The other 11 runs remain separate. See [raw event windows](../../evidence/phase4/qaPerf/windows.csv) for the sample offsets below.

| Cinematic 1440p | Frames | FPS | 1% low | >8.33 ms | Worst ms | Positive GPU samples | Peak stream ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| Native crossings | 71,516 | 198.2 | 121.7 | 209 | 47.158 | 58,028 | 3.166 |
| Bilinear crossings | 101,118 | 280.3 | 141.9 | 126 | 14.178 | 73,954 | 2.816 |
| Native Alder 711 | 33,522 | 179.6 | 111.6 | 192 | 11.914 | 23,578 | 2.319 |
| Bilinear Alder 711 | 46,533 | 249.3 | 129.6 | 97 | 26.604 | 35,740 | 4.972 |

**FAIL** on frame intervals in all four rows, despite passing the average rate. The primary series had 335 misses against four in Headland. Each primary run supplied a distinct positive frame-start timestamp on every row. At every primary miss the CPU duration three rows later also exceeded 8.33 ms and differed from the slow interval by at most 0.084 ms. That alignment is empirical for these traces. A CPU frame timer includes waiting.

* At offset +3, present wait occupied over half the reported CPU time in 196/209 native and 125/126 scaled misses. Median wait reached 6.73 and 6.62 ms at misses against 2.25 and 0.86 ms across the respective modes. Median main-thread work at misses was 2.62 and 2.39 ms. A GPU reading exceeded budget at +1 or +2 in 138 native and 19 scaled events. Every event had at least one positive reading in that pair. The two-row search captures proximity, without exact GPU frame attribution.
* The worst [native 4819](../../evidence/phase4/native4819/frames.csv) interval at row 402 measured 47.158 ms. Row 405 reported 47.157 CPU, 2.942 main, 2.087 render and 44.214 present wait, in ms. GPU was unavailable at +1 and 5.132 ms at +2. Prior streaming was 0.0018 ms, queue empty, callback 1.294 ms and GC unchanged. By contrast [scaled 4819](../../evidence/phase4/scaled4819/frames.csv) row 19,688 measured 14.178 ms with a 14.17 ms GPU reading at +1 and 10.78 ms present wait at +3. The repeated waits warrant a trace of CPU scheduling, GPU queue submission and presentation. The available evidence cannot distinguish driver, compositor and application delays.
* Six native and four scaled misses followed a load or eviction. Just one in each mode had a Gen 0 increment at either boundary. Prior audio callback medians were 1.289 and 1.261 ms, with peaks of 2.148 and 1.592 ms at those prior rows. Neither mode set a new lifetime callback peak at a miss. The latest completed callback can repeat across frames, so this cannot exclude contention or audio dropouts. The allocation recorder yielded −1 and the cumulative managed byte counter remained zero throughout all 17 traces despite collection activity. **BLOCKED** on per-frame allocation attribution.
* Main-thread streaming **PASS** in the six crossings. On [scaled Alder](../../evidence/phase4/alderScaled/frames.csv) it **FAILS** at row 20,602. Load 227 left five jobs queued, streaming reached 4.9716 ms, and the following interval measured 9.7435 ms. Its delayed main-thread time reached 9.7073 ms with just 0.0052 ms of present wait. This is a different pattern from the worst 26.604 ms interval at row 1,651, which had a 23.799 ms delayed wait and only 0.0010 ms of prior stream work.

## Working set and external counters

The first six rows compare the same seed 4819 crossing. The last row is a separate accelerated inland drive on seed 1823. All deltas are MiB. Windows columns use samples within the approximate driving period. Dashes indicate disabled counters.

| Run | Misses | Worst ms | Game RSS Δ | Windows RSS Δ | Private Δ | Dedicated GPU Δ | Unity Δ |
|---|---:|---:|---:|---:|---:|---:|---:|
| native4819 | 73 | 47.16 | +190.70 | +190.73 | +193.46 | +16.68 | +1.80 |
| diagNative | 87 | 11.27 | +88.60 | — | — | — | +2.80 |
| countNative | 86 | 11.12 | +173.00 | +172.35 | +188.98 | +21.49 | +2.40 |
| scaled4819 | 37 | 14.18 | +28.50 | +29.59 | −0.84 | +11.54 | +2.60 |
| diagScaled | 59 | 14.94 | +25.10 | — | — | — | +2.40 |
| countScaled | 59 | 16.93 | +173.10 | +171.28 | +190.38 | +22.89 | +0.70 |
| ridge07 | 9 | 15.34 | +144.70 | +178.50 | +116.53 | +35.59 | +5.30 |

Working-set medians by tenth for each trace above the 100 MiB investigation boundary follow. The full histories of all 17 traces are in the summaries.

| Run | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| native4819 | 1573.9 | 1586.2 | 1593.3 | 1621.6 | 1725.9 | 1754.8 | 1672.6 | 1764.7 | 1764.4 | 1764.6 |
| countNative | 1601.4 | 1620.8 | 1645.0 | 1650.6 | 1664.1 | 1765.2 | 1764.9 | 1769.9 | 1771.0 | 1774.3 |
| countScaled | 1571.9 | 1572.1 | 1605.9 | 1612.1 | 1637.1 | 1671.1 | 1672.8 | 1738.0 | 1740.7 | 1745.0 |
| ridge07 | 1606.5 | 1672.3 | 1693.6 | 1691.2 | 1703.3 | 1707.9 | 1729.7 | 1734.0 | 1740.6 | 1751.2 |

All six 4819 crossings balanced 261 loads and evictions with 81 peak near tiles. Both instrumented native runs ended around 1,765–1,774 MiB and the unsampled repeat ended at 1,676 MiB. Removing the sampler did not eliminate misses. The two instrumented scaled runs differed sharply in growth, so the sampler alone cannot explain it. Private memory rose with RSS in the larger cases, while Unity and dedicated GPU growth were much smaller. These counters overlap. The native plateau is encouraging, but ridge07 still rises late despite 2,262 balanced loads and evictions. The Windows and in-game medians use different sampling rates and time anchors. A longer same-process run with native heap and graphics residency capture is still needed to test sustained growth.

## Accelerated traversal

The four complete 1920 × 1080 circuits recorded 2, 3, 4 and 9 misses in trip07, return07, inland07 and ridge07 respectively. Peak main-thread streaming was 3.8833 ms. They are outside the real-time 1440p cohort.

**FAIL** on the seed 4819 double circuit. The [trace](../../evidence/phase4/double07/frames.csv) contains 12,783 rows, 12.319 km, 49.93 elapsed seconds and 766.92 simulated seconds. Every sample retained four wheel contacts. The first return within 0.24 m of the physical start at row 11,790 came after 45.46 elapsed seconds, 707.40 simulated seconds and 1,061 loads and evictions each. Both misses were on that first circuit. Peak streaming was 2.730 ms throughout the partial test.

On the second pass the car drifted off road 0 in rain. The last logged row at path index 6,159 shows mud, 16.15 m/s and 5.01 m offset. The corresponding first-lap index 682 at row 1,032 had dry asphalt, 21.00 m/s and only 0.51 m offset. The last ten intervals stayed under 5.58 ms. The [trial](../../Test/Assets/Lab/AtlasTrial.cs) yields during [failure capture](../../evidence/phase4/double07/failure.png) before reporting the [final assertion](../../evidence/phase4/double07/checks.tsv) at 6,168/10,984 with peak deviation 5.010939 m. The second lap was incomplete, so the partial −39.3 MiB RSS change cannot establish repeat stability.

## Independent measurement control

[Headland results](../../evidence/phase4/qaControl03/summary.json) and [event windows](../../evidence/phase4/qaControl03/windows.csv) reproduce both native and both scaled primary misses. The separate 4819 diagnostics reproduce zero native and one scaled miss. The earlier loop02 stress case has eight slow intervals and three streaming overruns. One physical return to the start was found in each of loop02 and trip08. An earlier [partial control](../../evidence/phase4/qaControl02/windows.csv) stopped on loop02 because that older trial lacked a water timer. The rerun keeps the absent field empty.

Native 4819 grew 155.95 MiB in sampled working set and 3.20 MiB in Unity allocation. An independent check filtered Windows counter samples to the approximate driving period, anchored to the initial state file timestamp. The resulting 93 samples show a 155.22 MiB working-set rise, 113.58 MiB private-byte rise and 25.87 MiB dedicated GPU rise. The counters overlap. They corroborate the process growth without identifying a particular heap or driver cause. Without the sampler the native trace grew 90.05 MiB.

## Reproduction

Run from the nested project root with Python 3.11 or newer. Give every invocation a fresh output beginning with qa. For candidate diagnostics omit the baseline flag and pass the Phase 4 run folders by name.

```powershell
python -B -m unittest discover -s tools/phase4/qa -v
python -I -B tools/phase4/qa/cases.py Glen qaCompareGlen
python -I -B tools/phase4/qa/cases.py Watershed qaCompareWatershed
python -I -B tools/phase4/qa/neighbours.py --baseline qaCompareHeadland trip08 loop02 native711 scaled711 scaled1823 native1823 native4819 scaled4819 diagNative diagScaled
python -I -B tools/phase4/qa/neighbours.py qaComparePlayer native711 scaled711 scaled1823 native1823 native4819 scaled4819 diagNative diagScaled countScaled countNative alderNative alderScaled trip07 return07 inland07 ridge07 double07
```

[Case comparison](../../tools/phase4/qa/cases.py) returns nonzero for missing or failing cases. [Frame diagnostics](../../tools/phase4/qa/neighbours.py) preserve all raw intervals, record the trace digest, and retain four rows before through six rows after each interval over 8.33 ms or stream call at least 4 ms. A slow interval at row i follows work at i−1. FrameTimingManager values can arrive several rows late. A main-thread present wait cannot establish actual display scanout. CPU, GPU and presentation times may overlap. The managed byte delta includes CSV instrumentation and excludes allocations on other threads. A sampled audio timer is the most recently completed callback and may repeat. The stereo tap cursor stops at buffer capacity. Neither counter measures speaker latency.

Memory uses every 120th row for working set and all rows for Unity. Delta compares equal floor-sized first and last tenths. The displayed ten medians use all positive samples with integer boundaries. Repeated laps require moving at least a kilometre away and returning within ten metres, then split at nearest approach. Complete runs include the finish tail. This spatial check supplements the gate sequence and cannot certify driving on its own.
