# Alder measurement notes

## Reading a result

Use the standalone Test player. Report native and bilinear-scaled crossings separately, with output and internal dimensions from the player. The primary 2560 × 1440 crossing requires an average of at least 120 FPS and **zero** intervals above 8.33 ms. Every measured main-thread streaming call must stay below 4 ms. A valid trace may fail both gates. The analyzer marks other routes and resolutions as unscored for 1440p. Keep replays, ablations, stress laps and builds separate from the primary cohort.

[AtlasTrial](../../Test/Assets/Lab/AtlasTrial.cs) records after 120 initial frames and 160 pose-settling frames. Start and ready seconds use sidecar times relative to harness launch. OS caching is uncontrolled. Sum unscaled frame intervals for elapsed drive time. Simulated time measures travel in the world and can advance much faster on stress laps. FPS is frame count divided by elapsed seconds. The 1% low inverts the average duration of the slowest 1%, rounding the sample count up. Percentiles use nearest rank and the median averages the middle pair for even counts.

* FrameTimingManager CPU, render and GPU samples can overlap or arrive late. Summaries use positive samples and give GPU coverage. Physics measures the most recent controller step including pilot work. It omits engine solver time.
* Regional time includes weather, trails and wildlife. Wildlife is a subset. Vehicle deposits and water have separate timers. Missing counters appear as n/a. Surface columns are normalized states. Impressions and animals are live counts.
* Stream time measures main-thread work per frame. In staged mode, preparation and collision publication can fall on separate frames. Per-tile publication time can span both. Worker latency runs from dispatch to activation and excludes queue wait. Live tile counts cover near terrain. Timing windows use the interval **following** a load or eviction. Open road excludes these intervals and flagged crossings.
* Unity allocations, process working set and PID-specific Windows GPU memory cover different allocations. Process samples include startup and shutdown. Working set is sampled every 120 frames. Compare first and last tenth medians and investigate a rise above 100 MiB using the decile history. Gen 0 counts track collection deltas. A missing byte recorder supplies no allocation evidence.

## Reproducing the reports

Run from the workspace containing Test. Replace output names with fresh folder names under evidence/phase4. Provide all primary crossing names together after the analyzer output name. Use another output pair for a different build or diagnostic cohort.

```powershell
python -B tools/phase4/analyze.py measure-example inland07
python -B tools/phase4/digest.py detail-example measure-example
python -B tools/phase4/transit.py gates-example trip07 inland07
python -X utf8 -B tools/phase4/geography.py network-example trip07 inland07
```

[Analysis](../../tools/phase4/analyze.py) checks physical traces, tile events, sidecars, arrival and process exit. Inspect invalid rows in metrics.json before interpreting performance. [Detail](../../tools/phase4/digest.py) verifies frame hashes and pools eligible crossing samples by mode, excluding replays. Inspect hitches.csv and stream-misses.csv together. The delayed GPU sample two frames later and the nearby maxima supply leads for investigation. Timing alignment alone cannot identify causes.

[Transit](../../tools/phase4/transit.py) checks ordered gates and adjacent steps in world coordinates with a 5 m limit. Travel sums 3D chords. [Geography](../../tools/phase4/geography.py) measures sampled road centrelines, including both 352 m approaches per scenic route. Midpoint cadence assumes 15 m/s. Compare this estimate with actual simulated times and visual observations separately.
