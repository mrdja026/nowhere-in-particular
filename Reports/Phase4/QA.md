# Alder independent QA

## Coverage

[Glen](../../evidence/phase4/qaGlen01/cases.json) retained the 22 Edit Mode and 11 Play Mode cases from Headland by full NUnit name. All 22 Edit Mode cases passed. One Play Mode case failed. The [original failure](../../evidence/phase4/Glen/PlayMode.xml) records the left wheel envelope at station 543.52 m on road 4. The reported deck is about 75 mm below the reference plane, at the limit of the existing check. The log rounds both heights and does not include the face normal, so the failed predicate cannot be isolated from this message alone.

Added [six Edit Mode cases](../../Test/Assets/Tests/EditMode/AlderChecks.cs) check centreline indexing and surface order every three metres from 60 to 2,490 m on five seeds, the lodge and pool, and distinct decoded walking imports. Waveform hashes catch exact duplicates. They cannot establish clean recording provenance or perceptual variety. [Two Play Mode cases](../../Test/Assets/Tests/PlayMode/AlderRuns.cs) exercise pace and bus validation, two complete shuffles per ground type, dirt to mud to snow transitions at one sole position, deck support and layered material after leaving and revisiting the region, timber boundaries and the physical door opening. Selection is tested at zero weight. Playback and timing require the standalone recordings.

## Independent measurement control

[Headland results](../../evidence/phase4/qaControl03/summary.json) and [event windows](../../evidence/phase4/qaControl03/windows.csv) reproduce both native and both scaled primary misses. The separate 4819 diagnostics reproduce zero native and one scaled miss. The earlier loop02 stress case has eight slow intervals and three streaming overruns. One physical return to the start was found in each of loop02 and trip08. An earlier [partial control](../../evidence/phase4/qaControl02/windows.csv) stopped on loop02 because that older trial lacked a water timer. The rerun keeps the absent field empty.

Native 4819 grew 155.95 MiB in sampled working set and 3.20 MiB in Unity allocation. An independent check filtered Windows counter samples to the approximate driving period, anchored to the initial state file timestamp. The resulting 93 samples show a 155.22 MiB working-set rise, 113.58 MiB private-byte rise and 25.87 MiB dedicated GPU rise. The counters overlap. They corroborate the process growth without identifying a particular heap or driver cause. Without the sampler the native trace grew 90.05 MiB.

## Reproduction

Run from the nested project root with Python 3.11 or newer. Give every invocation a fresh output beginning with qa. For candidate diagnostics omit the baseline flag and pass the Phase 4 run folders by name.

```powershell
python -B -m unittest discover -s tools/phase4/qa -v
python -I -B tools/phase4/qa/cases.py Glen qaCompareGlen
python -I -B tools/phase4/qa/neighbours.py --baseline qaCompareHeadland trip08 loop02 native711 scaled711 scaled1823 native1823 native4819 scaled4819 diagNative diagScaled
```

[Case comparison](../../tools/phase4/qa/cases.py) returns nonzero for missing or failing cases. [Frame diagnostics](../../tools/phase4/qa/neighbours.py) preserve all raw intervals, record the trace digest, and retain four rows before through six rows after each interval over 8.33 ms or stream call at least 4 ms. A slow interval at row i follows work at i−1. FrameTimingManager values can arrive several rows late. A main-thread present wait cannot establish actual display scanout. CPU, GPU and presentation times may overlap. The managed byte delta includes CSV instrumentation and excludes allocations on other threads. A sampled audio timer is the most recently completed callback and may repeat. The stereo tap cursor stops at buffer capacity. Neither counter measures speaker latency.

Memory uses every 120th row for working set and all rows for Unity. Delta compares equal floor-sized first and last tenths. The displayed ten medians use all positive samples with integer boundaries. Repeated laps require moving at least a kilometre away and returning within ten metres, then split at nearest approach. Complete runs include the finish tail. This spatial check supplements the gate sequence and cannot certify driving on its own.
