# Rime measurement notes

## Reading a result

Use the standalone Test player. Report native and bilinear-scaled crossings separately, with output and internal dimensions from the player. The primary 2560 × 1440 crossing requires an average of at least 120 FPS and **zero** intervals above 8.33 ms. Every measured main-thread streaming call must stay below 4 ms. A valid trace may fail both gates. The analyzer marks other routes and resolutions as unscored for 1440p. Keep replays, ablations, stress laps and builds separate from the primary cohort.

[AtlasTrial](../../Test/Assets/Lab/AtlasTrial.cs) records after 120 initial frames and 160 pose-settling frames. Start and ready seconds use sidecar times relative to harness launch. OS caching is uncontrolled. Sum unscaled frame intervals for elapsed drive time. Simulated time measures travel in the world and can advance much faster on stress laps. FPS is frame count divided by elapsed seconds. The 1% low inverts the average duration of the slowest 1%, rounding the sample count up. Percentiles use nearest rank and the median averages the middle pair for even counts.

* FrameTimingManager CPU, render and GPU samples can overlap or arrive late. Summaries use positive samples and give GPU coverage. Physics measures the most recent controller step including pilot work. It omits engine solver time.
* Regional time includes weather, trails and wildlife. Wildlife is a subset. Vehicle deposits and water have separate timers. Missing counters appear as n/a. Surface columns are normalized states. Impressions and animals are live counts.
* Stream time measures main-thread work per frame. In staged mode, preparation and collision publication can fall on separate frames. Per-tile publication time can span both. Worker latency runs from dispatch to activation and excludes queue wait. Live tile counts cover near terrain. Timing windows use the interval **following** a load or eviction. Open road excludes these intervals and flagged crossings.
* Unity allocations, process working set and PID-specific Windows GPU memory cover different allocations. Process samples include startup and shutdown. Working set is sampled every 120 frames. Compare first and last tenth medians and investigate a rise above 100 MiB using the decile history. Gen 0 counts track collection deltas. A missing byte recorder supplies no allocation evidence.

## Reproducing the reports

Run from the workspace containing Test. Replace output names with fresh folder names under evidence/phase3. Provide all primary crossing names together after the analyzer output name. Use another output pair for a different build or diagnostic cohort.

```powershell
python -B tools/phase3/analyze.py measure-example pass03
python -B tools/phase3/digest.py detail-example measure-example
python -B tools/phase3/transit.py gates-example loop02 pass03
python -X utf8 -B tools/phase3/geography.py network-example loop02 pass03
```

[Analysis](../../tools/phase3/analyze.py) checks physical traces, tile events, sidecars, arrival and process exit. Inspect invalid rows in metrics.json before interpreting performance. [Detail](../../tools/phase3/digest.py) verifies frame hashes and pools eligible crossing samples by mode, excluding replays. Inspect hitches.csv and stream-misses.csv together. The delayed GPU sample two frames later and the nearby maxima supply leads for investigation. Timing alignment alone cannot identify causes.

[Transit](../../tools/phase3/transit.py) checks ordered gates and adjacent steps in world coordinates with a 5 m limit. Travel sums 3D chords. [Geography](../../tools/phase3/geography.py) measures sampled road centrelines, including both 352 m approaches per scenic route. Midpoint cadence assumes 15 m/s. Compare this estimate with actual simulated times and visual observations separately.

## Early stress findings

[loop02](../../evidence/phase3/metrics3-loop-analysis/details.md) used variable steps at triple speed. [pass03](../../evidence/phase3/metrics3-pass-analysis/details.md) advanced 0.06 simulation seconds per captured step. These are distinct builds and resolutions with single-stage publication. Neither qualifies as a primary crossing.

| Run | Frame misses | Stream calls ≥4 ms | Peak stream ms | p99 after tile / open road ms | RSS change MiB |
|---|---:|---:|---:|---:|---:|
| loop02 | 8 | 3 | 4.59 | 6.70 / 3.56 | +135.5 |
| pass03 | 3 | 3 | 5.09 | 7.46 / 3.91 | −78.7 |

Three [loop02 misses](../../evidence/phase3/metrics3-loop-analysis/hitches.csv) followed residency changes. Two coincided with a collection at a frame boundary. Its 47.15 ms worst interval had no residency change and a 46.60 ms GPU reading two samples later. In [pass03](../../evidence/phase3/metrics3-pass-analysis/hitches.csv), frame 748 followed 5.09 ms of streaming. Its 15.94 ms worst interval also had no tile activity, with a 16.34 ms delayed GPU reading. Separate preparation from publication and compare matched routes before attributing remaining spikes.

The [loop02 memory trace](../../evidence/phase3/metrics3-loop-v2/metrics.json) warrants follow-up. Working set rose about 80 MiB near frame 64,320 and then levelled off over roughly 25,000 frames. Unity allocation growth was about 6.8 MiB. The longer pass drive ended lower after 2,236 loads. A repeat on the same build is needed to establish sustained growth.

Both drives [reached 17 gates](../../evidence/phase3/metrics3-gates/gates.md) with four wheel contacts throughout. The [survey](../../evidence/phase3/metrics3-atlas/lengths.md) predicts four intervals of 5.47–5.54 minutes. Three measured pass intervals took 527.2, 557.9 and 390.5 simulated seconds.
