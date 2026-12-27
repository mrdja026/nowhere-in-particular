# Breakwater · Windows profiling

**Native failed the strict frame-time test by one frame. Upscaled passed all three primary drives.** Both modes averaged over 360 FPS. There was no frame above 8.33 ms on any of the twelve timed bridge and tunnel crossings. A separate accelerated stress test recorded one 17.27 ms interval. The maximum main-thread streaming time also missed its 4 ms target once in the four stress drives.

## Real-time qualification

Windows x64, Intel Core i9-14900KS, NVIDIA GeForce RTX 4080 SUPER, driver 32.0.16.2147, Direct3D 11.0 feature level 11.1. Unity 6000.3.20f1, HDRP 17.3.0, build ff21779d. Standalone window, cinematic preset, TAA, cockpit, VSync off, no frame generation. Native internal and output size 2560 × 1440. Scaled internal size 1706 × 960 with a bilinear stretch to 2560 × 1440. The 120 FPS gate allows **zero frames over 8.33 ms**. Averages do not waive that requirement.

[All measured frames and per-run counters](../../evidence/phase2/profile-detail/details.md) · [Pooled results](../../evidence/phase2/profile-detail/pooled.json) · [Raw measurement records](../../evidence/phase2/profiles/metrics.json) · [Stage definitions](Metrics.md)

| Setting | Samples | Seconds | FPS | 1% low | Median / p95 / p99 ms | Worst ms | Over 8.33 | Verdict |
|---|---:|---:|---:|---:|---|---:|---:|---|
| Native | 70,301 | 190.61 | 368.8 | 227.4 | 2.65 / 3.40 / 3.95 | 15.38 | 1 | FAIL |
| Bilinear | 105,993 | 190.63 | 556.0 | 298.3 | 1.70 / 2.24 / 2.62 | 5.74 | 0 | PASS |

The same automatic driver followed R0 for 365 m from the test pose toward R1, crossed the strait, drove through the bore and reached the far side. Clear weather and the same daytime clock were used. The only requested visual setting difference within each pair was scaling. Pairs alternated order. [Independent route checks](../../evidence/phase2/crossing-proof/gates.json) found all four gates on each drive. Paired distances differed by less than half a metre. All wheels stayed in contact and there was no damage.

| Run and trace | Metres | Seconds | FPS | Low 1% | p99 ms | Mean CPU / GPU ms | Stream peak ms | Dedicated MiB |
|---|---:|---:|---:|---:|---:|---|---:|---:|
| [711 native](../../evidence/phase2/native711/frames.csv) | 1,364 | 62.11 | 369.8 | 227.4 | 3.90 | 2.70 / 2.68 | 3.31 | 1,617 |
| [711 scaled](../../evidence/phase2/scaled711/frames.csv) | 1,365 | 62.13 | 553.3 | 284.0 | 2.79 | 1.81 / 1.76 | 2.84 | 1,634 |
| [1823 scaled](../../evidence/phase2/scaled1823/frames.csv) | 1,335 | 62.49 | 555.9 | 306.4 | 2.56 | 1.80 / 1.75 | 3.11 | 1,639 |
| [1823 native](../../evidence/phase2/native1823/frames.csv) | 1,335 | 62.49 | 367.2 | 224.2 | 4.03 | 2.72 / 2.70 | 3.49 | 1,621 |
| [4819 native](../../evidence/phase2/native4819/frames.csv) | 1,445 | 66.01 | 369.4 | 231.6 | 3.88 | 2.71 / 2.68 | 3.21 | 1,628 |
| [4819 scaled](../../evidence/phase2/scaled4819/frames.csv) | 1,445 | 66.01 | 558.7 | 308.7 | 2.56 | 1.79 / 1.75 | 3.01 | 1,643 |

- **Startup.** Each run started a new process. Elapsed launch to first startup file was 4.02–4.05 s. The first fine tile appeared at engine time 3.36–3.38 s. After 120 frames at spawn and 160 at the test pose, the initial sidecar was written at 5.62–5.77 s. These are process starts with uncontrolled OS file caching. A cold boot or deliberately flushed disk cache was not tested. Peak pre-drive tile latency ranged from 659 to 786 ms including synchronous priming and setup.
- **Moving window.** Each crossing run loaded and evicted 133–135 tiles. Peak near count was 81, peak pending nine. Worker generation p95 ranged from 22.97 to 24.32 ms, publication p95 2.68–2.76 ms, dispatch through publication p95 32.78–33.74 ms. Worst dispatch through publication was 37.61 ms. Waiting for dispatch is separate. The p99 frame after a tile change ranged from 5.12 to 5.76 ms. Open road p99 ranged from 2.54 to 4.08 ms.
- **Every crossing.** [Individual times and loads](../../evidence/phase2/profile-detail/crossings.csv) cover six complete 470 m bridge transits and six roughly 106 m tunnel transits. Worst frame 5.74 ms on a bridge and 6.81 ms inside a tunnel. No loading screen, crash or recovery.
- **Work and memory.** FrameTimingManager samples overlap and can lag. The most recent control step averaged about 0.02 ms. This excludes the full PhysX solve. The player returned no usable GC allocation-byte samples. Gen 0 collections were 40–56 per run. Peak engine allocations were 471–474 MiB, peak sampled working sets 1,100–1,208 MiB. Median growth between first and last tenths ranged from −58.4 to +54.4 MiB, below the 100 MiB investigation level. WDDM dedicated process memory peaked at 1,643 MiB, shared at 75 MiB. Private process bytes, render thread, valid GPU counts and process CPU seconds are in the linked details. No display-latency measurement was available.

## Endurance and scheduling

[Four drive traces](../../evidence/phase2/endurance/table.md) · [Counters and growth](../../evidence/phase2/endurance-detail/details.md) · [All bridge and tunnel intervals including partial spans](../../evidence/phase2/endurance-detail/crossings.csv) · [Ordered gate positions](../../evidence/phase2/itineraries/gates.json)

These four 1920 × 1080 native cinematic runs use the full wheel solver on seed 711. Weather and daylight change over each course. The two main loops run at 3× simulation speed. The two pass runs additionally force a 20 ms capture delta, advancing about 60 ms of simulation per rendered frame. The reported wall intervals are unscaled frame timings. These accelerated tests do not score the real-time 1440p gate.

| Route | Distance km | Sim s | Wall s | Frames | Loads / evictions | Peak queue | RSS growth MiB | Max frame ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Main forward | 5.240 | 384.11 | 128.04 | 67,684 | 547 / 547 | 9 | +16.25 | 6.66 |
| Main reverse | 5.240 | 301.19 | 100.40 | 52,958 | 538 / 538 | 9 | −36.60 | 6.91 |
| Passes forward | 10.240 | 1,078.74 | 37.85 | 17,980 | 960 / 960 | 13 | −65.00 | 17.27 |
| Passes reverse | 10.239 | 1,151.70 | 40.44 | 19,196 | 951 / 951 | 14 | −65.40 | 7.94 |

The traces cover 2,916 simulated seconds in separate processes. They cannot establish stability over a single multi-hour session. The [scheduling A/B test](Decisions.md) found 205 slow frames for synchronous terrain generation and zero for worker generation on three short native repeats. The earlier [Silver Inlet baseline](../Phase1/Verification.md) measured 394.7 native and 583.1 scaled FPS with no misses. The camera, resolution class and hardware are comparable. The route, scenery, mirrors and residency differ. Silver Inlet performed no on-route strip loads. The difference is descriptive and cannot isolate the cost of one feature.

## Outlier investigation

The [primary timing miss](../../evidence/phase2/profile-detail/hitches.csv) occurred in native711, frame 1,690 at z −312.49 m, on open road before the bridge. The previous streaming cost was 0.0011 ms, no pending jobs, no residency change and no collection. CPU timing later reports 15.38 ms. The [accelerated pass outlier](../../evidence/phase2/endurance-detail/hitches.csv) at frame 3,217 on R5 also shows no tile activity or collection. A later CPU sample reads 17.28 ms. These counters cannot identify the exact cause.

One of the 157,818 stress frames exceeded the 4 ms streaming budget. The [main forward trace](../../evidence/phase2/trip07/frames.csv) recorded 4.3156 ms at sample 65,814. The corresponding [publication](../../evidence/phase2/trip07/tiles.csv) at frame 66,095 was 2.4548 ms. Streaming also includes queue handling, disposal and diagnostics. The maximum complete frame on that lap was 6.66 ms. The separate 4 ms target remains missed.

**Editor.** The [Edit](../../evidence/phase2/Breakwater/EditMode.xml) and [Play](../../evidence/phase2/Breakwater/PlayMode.xml) suites are functional gates. No editor FPS is combined with these player measurements.

## Diagnostic replays from the archive

The [three extracted replays](../../evidence/phase2/repeat-detail/details.md) passed all [25 ordered gates](../../evidence/phase2/repeat-gates/gates.json) with four wheel contacts throughout. No interval in the 75,860 samples exceeded 8.33 ms. No streaming call reached 4 ms.

- **repass07** repeated the inland run with counters enabled. It drove 10,239.66 m, with a worst frame of 7.11 ms over 17,978 samples and a 3.56 ms peak streaming call.
- **quiet711** repeated the native 711 crossing without the external WDDM sampler. It recorded 23,100 frames at 371.89 FPS and a 6.055 ms maximum.
- **quietscaled711** repeated the scaled run under the same conditions. It recorded 34,782 frames at 559.92 FPS and a 5.32 ms maximum.

The original two slow intervals did not recur. Both repeats of the crossing omit process counters, so they cannot establish that sampling caused the primary miss. The pass replay also demonstrates normal timings with counters present. These diagnostics remain separate from qualification. The primary native verdict is still FAIL. Future testing should correlate the main and render thread with OS scheduling at the instant of a missed frame.
