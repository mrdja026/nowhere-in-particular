# Rime · Windows performance

**Both 1440p modes failed the strict 120 FPS test.** Each had two isolated intervals over 8.33 ms. All measured main-thread streaming calls in the six primary drives and six endurance drives stayed below 4 ms. One primary working-set trace exceeded the 100 MiB investigation threshold.

[Primary runs](../../evidence/phase3/profiles/table.md) · [Pooled samples](../../evidence/phase3/profile-detail/pooled.json) · [CPU, GPU, streaming, regional work and memory](../../evidence/phase3/profile-detail/details.md) · [Definitions](Metrics.md) · [Phase 2 baseline](../Phase2/Performance.md)

## Real-time crossings

Windows x64, [Intel Core i9-14900KS](../../evidence/phase3/source/processor.txt), RTX 4080 SUPER, driver 32.0.16.2147, D3D11 feature level 11.1. Unity 6000.3.20f1, HDRP 17.3.0. Cinematic cockpit view with VSync off and no frame generation. Native 2560 × 1440 or 1706 × 960 with bilinear scaling to 2560 × 1440. Separate processes, alternating mode order on 711, 1823 and 4819. Start 5.28–5.35 s and ready 6.95–7.19 s from harness launch. Process cold starts include uncontrolled Windows caching. Each measurement follows 120 settle frames and 160 at the initial pose.

| Player | Mode | Frames | Seconds | FPS | 1% low | Median / p95 / p99 ms | Worst ms | >8.33 ms | Gate |
|---|---|---:|---:|---:|---:|---|---:|---:|---|
| Phase 2 | Native | 70,301 | 190.61 | 368.8 | 227.4 | 2.65 / 3.40 / 3.95 | 15.38 | 1 | FAIL |
| Phase 3 | Native | 119,527 | 360.81 | 331.3 | 212.9 | 2.96 / 3.79 / 4.38 | 13.86 | 2 | FAIL |
| Phase 2 | Bilinear | 105,993 | 190.63 | 556.0 | 298.3 | 1.70 / 2.24 / 2.62 | 5.74 | 0 | PASS |
| Phase 3 | Bilinear | 173,151 | 360.80 | 479.9 | 267.9 | 2.00 / 2.71 / 3.31 | 16.60 | 2 | FAIL |

Mean rates fell 10.2% native and 13.7% scaled. The route follows the corresponding roads with expanded geography, longer exposure and revised scenery. A single feature's cost cannot be isolated from this comparison. The longest primary interval remained below 16.67 ms. The [driving record](../../evidence/phase3/crossing-proof/gates.md) covers 24 ordered gates, all four wheels in contact. The paired distances differ by under 0.3 m. [Bridge and tunnel windows](../../evidence/phase3/profile-detail/crossings.csv) include one missed frame on a bridge and none in tunnels.

## Where the time went

* Native mean CPU frame timings were 2.99–3.07 ms and GPU 2.97–3.04 ms. Scaled means were 2.03–2.16 and 1.99–2.08 ms. The positive GPU samples covered 91,766 native and 146,668 scaled frames. CPU and GPU overlap. The latest controller step including pilot work averaged about 0.02 ms with p99 up to 0.05 ms. The engine's solver is outside this timer.
* Regional work averaged 0.0059–0.0114 ms, including wildlife at 0.0018–0.0027 ms. Vehicle coating averaged 0.0143–0.0154 ms and nearby water 0.0257–0.0290 ms. The primary route was clear. See [accelerated weather laps](../../evidence/phase3/stress-detail/details.md), [six-hour climate runs and dense wildlife](../../evidence/phase3/env08/table.md) for heavier cases.
* In the [early stress builds](Metrics.md) single-stage publication reached 4.59 and 5.09 ms. Splitting preparation from activation reduced peak main-thread cost in [two matched comparisons](Decisions.md), with higher dispatch-to-activation latency. On Headland the primary peak was 2.87 ms. Per-run p95 latency ranged from 52.20 to 79.38 ms excluding queue wait, maximum 90.04 ms. Each traversal saw 261 loads and 261 evictions. At most 81 near tiles and nine queued. Frame p99 after a tile change reached 5.48 ms versus up to 4.52 ms on open road. No primary miss immediately followed a change.

### Slow frames

| Run and frame | Interval ms | Prior stream ms | GPU sample two frames later, ms |
|---|---:|---:|---:|
| native711 / 4376 | 10.640 | 0.0012 | 10.622 |
| scaled1823 / 14776 | 16.597 | 0.0006 | 16.765 |
| native4819 / 15188 | 13.864 | 0.0010 | 13.851 |
| scaled4819 / 1298 | 11.831 | 0.0009 | 12.311 |

The [four locations and timing neighbourhoods](../../evidence/phase3/profile-detail/hitches.csv) differ. There were no preceding loads, evictions or queued tiles, and no Gen 0 delta at either boundary. Nearby CPU readings were also elevated. Delayed GPU readings track the long intervals closely. These samples cannot establish whether rendering, presentation or system scheduling caused the delays. The next useful measurement would align a GPU queue trace with CPU scheduling and presentation.

## Memory and repeatability

Across the primary runs, maximum reported Unity allocation was 571.4 MiB, working set 1,630.8 MiB, process dedicated GPU memory 1,821.12 MiB, shared GPU memory 107.95 MiB and private memory 3,567.34 MiB. These counters cover overlapping and differently sampled resources. Gen 0 collection deltas ranged from 59 to 85 per drive. The per-frame allocation byte recorder returned −1. No zero-allocation claim is supported.

Native 4819 exceeded the investigation threshold. The first and last working-set decile medians were 1,394.45 and 1,550.40 MiB, a rise of 155.95 MiB. The last three medians were 1,547.80, 1,553.00 and 1,550.40 MiB. Scaled 4819 rose just 1.40 MiB. Both completed with balanced loads and evictions and no stored impressions.

I repeated both 4819 runs with the external Windows counter job disabled. [Both passed the functional checks](../../evidence/phase3/diag-check/validation.json). The [repeat native run](../../evidence/phase3/diagnostic-detail/details.md) peaked at 7.59 ms with no misses, the scaled run at 11.12 ms with [one miss](../../evidence/phase3/diagnostic-detail/hitches.csv) at a different position. Removing the sampler did not eliminate the issue. The repeats are separate from the scored data.

Native working set rose 90.05 MiB on repeat and ended at a similar median of 1,549.40 MiB from a higher start. Scaled rose 47.70 MiB. Unity allocation medians rose only 3.2 MiB in each native run, using the same first-to-last tenth comparison in the [original](../../evidence/phase3/profiles/metrics.json) and [repeat](../../evidence/phase3/diagnostics/metrics.json). The similar endpoints and small Unity changes argue against continuous growth in tracked game allocations over this route. The cause of the process increase remains unresolved. A longer repeated route with native heap and graphics residency traces is needed to exclude a leak.

## Endurance

[Six accelerated drives](../../evidence/phase3/endurance/table.md) · [Frame and memory detail](../../evidence/phase3/stress-detail/details.md) · [Slow frames](../../evidence/phase3/stress-detail/hitches.csv) · [Gate sequence and travel](../../evidence/phase3/gates/gates.md)

Three 20 ms simulation steps per rendered frame at 1920 × 1080 stressed streaming and weather. The four original circuits recorded four intervals over budget. The longest was 33.018 ms on inland08, following 1.328 ms of streaming and a load, with a 33.111 ms delayed GPU sample. The other three included two with low nearby GPU readings. No single cause explains the set. The extracted inland replay and new-seed circuit recorded zero slow frames. These trials are excluded from the real-time 1440p score.

Peak queue depth was 17 and peak streaming 3.63 ms. The longest reverse pass recorded 2,257 loads and evictions. Regional p99 reached 0.6904 ms and retained impressions peaked at 9,007. Working-set changes ranged from −99.20 to +47.80 MiB. These runs support bounded residency over the tested trips. Multi-hour real-time stability remains unverified.
