# Performance · Watershed

**FAIL in both modes.** The average exceeds 120 FPS. All six primary crossings have intervals above 8.33 ms. Even the faster mode misses 126 times. The new pass also fails, with one measured streaming overrun. The complete cohort, including the 47 ms frame, remains in these numbers.

[Primary data](../../evidence/phase4/crossings/metrics.json) · [Full timings, queue, memory and environment](../../evidence/phase4/timing/details.md) · [Misses](../../evidence/phase4/timing/hitches.csv) · [Independent windows](../../evidence/phase4/qaPerf/windows.csv) · [Analysis](QA.md) · [Circuits and investigation](Endurance.md)

## Conditions

Windows x64 standalone, [D3D11 feature level 11.1](../../evidence/phase4/native711/player.log), i9-14900KS, RTX 4080 SUPER, 16,047 MB reported by Unity, NVIDIA 621.47 / 32.0.16.2147. Unity 6000.3.20f1, HDRP 17.3.0, c1f07ba8. One machine, uncontrolled OS scheduling and caches. No thermals or physical display timings. No extrapolation to other GPUs.

[Cinematic cockpit](../../evidence/phase4/native711/initial.json), full 2560 × 1440 window, native or bilinear 1706 × 960 to 1440p. No frame generation. VSync off. Shadows, volume sky, new water, stereo mix, atmospheric and regional treatments, worker preparation and staged publication enabled. Ordinary solver, clear crossing start, 24 m/s pilot limit, 65° camera, no photo effect. [Exact launches](../../tools/phase4/series.json) · [quality controls](../../Test/Assets/Lab/Skylight.cs) · [driver and telemetry](../../Test/Assets/Lab/AtlasTrial.cs). Initial 120 frames and 160 pose-settling frames as in [Phase 3](../Phase3/Performance.md). Measured from release through arrival, every frame retained. First startup records 6.18–6.25 s after harness launch and ready records 8.62–8.86 s. Total process duration also includes teardown.

## Primary crossings in launch order

[Definitions](Metrics.md). Times in milliseconds except elapsed drive seconds. 1% low uses the mean duration of the slowest 1%. Pooled rates use all frames and seconds. Each run crossed all four [ordered gates](../../evidence/phase4/originalGates/gates.md) with four-wheel support. [Bridge and tunnel spans](../../evidence/phase4/timing/crossings.csv) contain 50 and 13 misses respectively.

| Run | Frames | Seconds | FPS | 1% low | Median / p95 / p99 | Worst | >8.33 | Stream peak |
|---|---:|---:|---:|---:|---|---:|---:|---:|
| Native 711 | 23,266 | 117.11 | 198.67 | 123.27 | 4.89 / 6.34 / 7.21 | 10.77 | 70 | 2.04 |
| Scaled 711 | 32,609 | 117.11 | 278.44 | 140.37 | 3.44 / 4.86 / 5.89 | 10.54 | 45 | 2.82 |
| Scaled 1823 | 33,319 | 119.17 | 279.59 | 141.50 | 3.44 / 4.75 / 5.66 | 14.03 | 44 | 2.23 |
| Native 1823 | 23,577 | 119.20 | 197.80 | 122.58 | 4.91 / 6.42 / 7.32 | 10.53 | 66 | 3.17 |
| Native 4819 | 24,673 | 124.49 | 198.19 | 119.48 | 4.89 / 6.39 / 7.28 | 47.16 | 73 | 2.59 |
| Scaled 4819 | 35,190 | 124.49 | 282.67 | 144.51 | 3.40 / 4.72 / 5.60 | 14.18 | 37 | 2.33 |
| **Native pooled** | 71,516 | 360.80 | 198.2 | 121.7 | 4.896 / 6.385 / 7.273 | 47.158 | **209** | 3.17 |
| **Scaled pooled** | 101,118 | 360.78 | 280.3 | 141.9 | 3.428 / 4.774 / 5.732 | 14.178 | **126** | 2.82 |

[Phase 3](../../evidence/phase3/profile-detail/pooled.json) measured 331.3 and 479.9 FPS, with two slow frames in each mode. Throughput fell 40.2% and 41.6% respectively. Several features and the instrumentation changed together. [Real 1:1 crops](../../evidence/phase4/panel07.png) show the cost of scaling. On the right, the dead limbs, bridge ties and foliage edges are softer. Narrow verticals break up on the [native frame](../../evidence/phase4/native4819/arrival.png) too. [Scaled](../../evidence/phase4/scaled4819/arrival.png) · [Overview with the darker pass and failed drive](../../evidence/phase4/speedReview.jpg).

## Miss investigation

- [Independent traces](../../evidence/phase4/qaPerf/summary.json) include CPU and present values on every primary row. Positive GPU coverage was 58,028 of 71,516 native and 73,954 of 101,118 scaled. Missing samples cannot be treated as zero work. Main-thread means were 2.55–2.79 ms, reported presentation waits 0.96–2.28 ms and sampled audio callbacks 1.27–1.34 ms. Timers overlap. Audio samples can repeat across frames. These are callback durations, independent of the speaker buffer.
- On [native 4819](../../evidence/phase4/native4819/frames.csv) frame 402 the interval rose to 47.158 ms. The prior streaming call was 0.0018 ms with no queue, tile change or collection. Audio was 1.294 ms. Three rows later the CPU record reads 47.157 ms, including 44.214 ms in present wait. GPU time at +1 is missing and +2 reads 5.132 ms. The delayed wait localizes the stall but does not separate driver, scheduling and GPU causes. Many smaller misses also coincide with high waits. Only ten primary misses immediately follow tile changes. Two adjoin a Gen 0 boundary.
- Controller work averaged about 0.02 ms. Region, wildlife, coat and water are individually tabulated in the primary details. Streaming peaked below 4 ms for this cohort, with 81 live tiles, queue peak 9 and 261 loads and evictions apiece per crossing. Worker-to-active p95 was 77–117 ms, maximum 139.51 ms. Queue wait is additional. Gen 0 counts were 30–40 per crossing. **BLOCKED** for byte attribution. The recorder reports −1 and the per-thread counter remains zero despite collections. No zero-allocation claim.
- Sampled primary peaks reached 1,788.3 MiB process working set, 554.4 MiB Unity allocation, 2,411.02 MiB dedicated GPU, 205.15 MiB shared and 4,134.28 MiB private. These measures overlap. Sub-frame peaks may be higher.

## 4819 control pairs

[Full replay measurements and deciles](../../evidence/phase4/costs/details.md) · [Diagnostic misses](../../evidence/phase4/costs/hitches.csv) · [Per-run summaries](../../evidence/phase4/paired07/table.md). The two controls remove the external Windows sampler then restore it in reverse order. Internal timers and working-set sampling stay on. Both conditions still fail.

| Run | FPS | >8.33 | Worst ms | Working-set increase MiB |
|---|---:|---:|---:|---:|
| Primary native | 198.19 | 73 | 47.16 | **190.70** |
| Primary scaled | 282.67 | 37 | 14.18 | 28.50 |
| Without sampler, native | 199.60 | 87 | 11.27 | 88.60 |
| Without sampler, scaled | 268.54 | 59 | 14.94 | 25.10 |
| With sampler again, scaled | 282.11 | 59 | 16.93 | **173.10** |
| With sampler again, native | 194.48 | 86 | 11.12 | **173.00** |

Phase 3 native 4819 rose 155.95 MiB. The current native run grew from decile medians of 1,574 to 1,765 MiB despite only +1.8 MiB in Unity allocation. Growth was discontinuous around the fifth and eighth deciles and leveled near the end. A similar step occurs in both sampled repeats. Without counters the native peak still reached 1,824.5 MiB. Equal tile counts and the smaller endpoint delta alone cannot establish a leak, clear one or blame the sampler. See [independent Windows comparisons](QA.md).

## Separate real-time pass, seed 711

Both passes covered 2,467 m of the planned 2,480 m path through six gates, four wheels grounded, maximum deviation under 0.13 m. The driver stops measuring six path indices before the endpoint. Same settling, cinematic modes and thresholds. The generic analyzer labels this route unscored for the original crossing. Applying the gate separately gives **FAIL** in both modes.

| Mode | Seconds | Frames | FPS | Low 1% | Median / p95 / p99 ms | Worst ms | >8.33 | Stream peak ms |
|---|---:|---:|---:|---:|---|---:|---:|---:|
| Native | 186.66 | 33,522 | 179.59 | 111.59 | 5.39 / 7.09 / 7.84 | 11.91 | 192 | 2.32 |
| Scaled | 186.64 | 46,533 | 249.32 | 129.57 | 3.82 / 5.59 / 6.51 | 26.60 | 97 | **4.97** |

At [scaled frame 20602](../../evidence/phase4/costs/stream-misses.csv) speed was 14.15 m/s with six operations previously queued and five remaining. Main-thread streaming took 4.972 ms, followed by a 9.744 ms interval. Native had no such overrun. Both made 288 loads with 81 resident tiles and queue peak 9. Peaks of 1,867 and 1,873.8 MiB working set, growth +74.45 and +87.85 MiB. [Route traces](../../evidence/phase4/paired07/metrics.json) and [feature comparisons](Experiments.md) are separate evidence. No lowered preset, retiming or generated frames enter the score.
