# Talus frame times and memory

**FAIL in both modes.** All six runs exceeded 120 FPS on average. Each also missed at least one 8.33 ms deadline. Native missed the 4 ms streaming limit. Scaled passed the streaming check on the primary route, but its slowest frame took nearly twice as long as in Alder.

[Detailed primary measurements](../../evidence/phase41/timing/details.md) · [Every measured miss](../../evidence/phase41/timing/hitches.csv) · [Stream misses](../../evidence/phase41/timing/stream-misses.csv) · [All counters](../../evidence/phase41/crossings/metrics.json) · [Independent QA](QA.md) · [Definitions and sampling](../Phase4/Metrics.md)

## Same machine and original crossing

Windows x64, Intel Core i9-14900KS, [NVIDIA GeForce RTX 4080 SUPER](../../evidence/phase41/native711/player.log), 16,047 MB reported VRAM, driver 32.0.16.2147 (621.47). Unity 6000.3.20f1, HDRP 17.3.0, D3D11 feature level 11.1. Talus e0584a4c. This is a single machine. Background scheduling, cache warmth and thermals were uncontrolled. No physical presentation latency or other GPU was tested.

[Launch settings](../../tools/phase41/series.json), [initial pose](../../evidence/phase41/native711/initial.json), [telemetry](../../Test/Assets/Lab/AtlasTrial.cs). Cinematic cockpit, 65° starting field of view, TAA, live weather, full primary shadows and atmosphere, new water, recorded mixer, staggered mirrors, default queue depth, worker preparation and staged publication. VSync off, no frame generation or photo effect. Output 2560 × 1440. Native renders that resolution. Bilinear scales 1706 × 960. Each trial retains all elapsed intervals after 120 initial and 160 settling frames. Start metadata arrived after 6.51–9.13 s and initial driving poses after 8.93–11.91 s. Each mode covers about 361 seconds at real-time speed.

| Version | Frames | FPS | 1% low FPS | Median / p95 / p99 ms | Worst ms | Above 8.33 ms | Miss rate |
|---|---:|---:|---:|---|---:|---:|---:|
| Alder native | 71,516 | 198.2 | 121.7 | 4.90 / 6.39 / 7.27 | 47.16 | 209 | 0.292% |
| **Talus native** | 76,731 | **212.7** | 129.3 | 4.63 / 5.66 / 6.76 | 15.56 | **142** | 0.185% |
| Alder scaled | 101,118 | 280.3 | 141.9 | 3.43 / 4.77 / 5.73 | 14.18 | 126 | 0.125% |
| **Talus scaled** | 110,132 | **305.3** | 147.5 | 3.16 / 4.27 / 5.03 | 27.61 | **55** | 0.050% |

[Original pooled results](../../evidence/phase4/timing/pooled.json) · [Talus pooled results](../../evidence/phase41/timing/pooled.json) · [Six individual crossings in order](../../evidence/phase41/crossings/table.md). The [Phase 3 baseline](../Phase3/Performance.md) still leads at 331.3 and 479.9 FPS, two misses in each mode. Many scene and simulation costs changed across versions. These averages describe whole builds.

## Where time went

CPU timings cover all 186,863 primary frames. Positive GPU samples cover 60,524 of 76,731 native frames and 87,004 of 110,132 scaled frames. Recorded GPU means span 4.58–4.77 ms native and 3.14–3.32 ms scaled. Main work averaged 2.39–2.65 ms, while presentation wait averaged 2.05–2.15 ms native and 0.80–0.88 ms scaled. Physics averaged about 0.02 ms. The regional timer averaged 0.010–0.016 ms including wildlife. Coating and water each averaged about 0.02 ms. Latest audio callback readings averaged 1.39–1.41 ms with a 3.83 ms peak, on another thread. Callback readings can repeat between frames. The timers overlap.

- **Scaled 4819.** All 13 primary frames over 16.67 ms occur in [this trace](../../evidence/phase41/scaled4819/frames.csv). Twelve cluster from rows 29301–30528. Around row 30528 the GPU reports about 20.8 ms on adjacent samples. CPU timings arrive later, with 23.76 ms in presentation at row 30531. Nearby streaming cost is about 0.002 ms, audio about 1.38 ms, and the collection count remains 304. The evidence points to a GPU or presentation stall. A driver-level cause is unverified.
- **Native 4819.** Row 20 took 5.2249 ms on the main thread for streaming. The following interval was 8.1109 ms. This is a streaming failure even though that interval stays under the frame limit. Native 711 and 1823 peaked at 3.02 and 3.36 ms. Scaled peak was 3.53 ms. Three primary hitches immediately followed tile changes. None coincided with a Gen 0 boundary. Per-frame allocation bytes were unavailable. No inference of zero allocation is warranted.
- **Tile publication.** Native 4819 peaked at 81 live tiles and 21 queued. Its 282 loads and 261 evictions had a 37.46 ms worker p95, 3.76 ms publication p95 and 163.51 ms dispatch-to-activation p95. The maximum was 1,253.05 ms. Latency is wall time spanning frames. Camera and vehicle state, residency, costs and process telemetry are in the linked tables.

## Working set and replay

[Process samples](../../evidence/phase41/native4819/process-memory.csv) · [Replays and second route](../../evidence/phase41/costs/details.md) · [Raw replay metrics](../../evidence/phase41/diagnostic/metrics.json) · [Event analysis](QA.md)

Primary Unity peak 774.4 MiB, process resident peak 2,150.4 MiB, private peak 4,934.32 MiB and dedicated GPU peak 2,877.51 MiB. These are maxima across launches. Native 4819 alone crossed the primary 100 MiB investigation threshold. Its working-set median rose from 1,970.15 to 2,128.40 MiB. Medians jumped from 1,999.35 to 2,124.55 between tenths seven and eight. Unity's median change was only 2.2 MiB. Around 14:45:21–22 UTC the process sample showed an approximately 142 MiB resident increase and a smaller private increase. Dedicated bytes spiked briefly and returned. These counters cannot identify the allocation owner. On long711 external sampling also crossed the investigation threshold at +101.09 MiB while the player reported +98.50 MiB and private bytes fell 2.40 MiB. See the [retained samples](../../evidence/phase41/qa/retention/samples.csv).

| 4819 run | FPS | Misses | Worst ms | Resident growth MiB |
|---|---:|---:|---:|---:|
| Native original | 212.4 | 52 | 10.56 | +158.30 |
| Native without process counters | 224.4 | 12 | 9.31 | +15.60 |
| Native counters restored | 211.1 | 37 | 19.07 | +60.55 |
| Scaled original | 306.8 | 36 | 27.61 | +71.70 |
| Scaled without process counters | 322.7 | 6 | 27.60 | +80.30 |
| Scaled counters restored | 317.3 | 2 | 8.79 | +68.50 |

The large increase did not repeat on either native replay. The 21.95 km wet double grew 45.70 MiB across 1,146 reloaded tiles. That evidence is insufficient to identify a leak or attribute the jump solely to monitoring. The severe scaled stall recurs without external counters. Keep all original samples and isolate presentation with an OS graphics trace and allocation stacks before selecting a production remedy.

## Separate route and experiments

[Alder route and stress measurements](../../evidence/phase41/diagnostic/table.md). At 2.467 km and 186.65 seconds, the real-time forest pass averaged 203.5 FPS native and 283.9 scaled. It missed 113 and 31 deadlines respectively. Streaming peaked at 4.37 and 3.89 ms. The accelerated double crossed the line twice but had 59 frame misses and eight streaming overruns. Its peak of 91.41 ms makes the distinction important.

The [mirror trial](../../evidence/phase41/speed02/table.md) compares two 11.71 s accelerated samples. Lean secondary views traded distant lighting fidelity for lower mean cost. The [single-frame queue trial](../../evidence/phase41/lead04/table.md) drove misses from 4 to 677 native and 8 to 96 scaled. The default queue was retained. No short sample, replay, stress lap or reduced preset contributes to the original six.
