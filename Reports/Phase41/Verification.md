# Fell acceptance matrix

The Windows results refer to Talus and its fresh extraction RidgeCopy. [All launch settings and player logs](../../evidence/phase41/launch-index/players.md) · [Visual comparison](Fell.html) · [Independent QA](QA.md) · [Visual review](Visual.md) · [Listening](Listening.md) · [Performance](Performance.md) · [Earlier failures](History.md). The names link to original evidence. A functional result covers the exercised behaviour. Artistic and timing decisions have their own rows.

## Interactive and automated behaviour

| Criterion | Result | Evidence and limits |
|---|---|---|
| Unity Edit and Play Mode | PASS | [36 Edit](../../evidence/phase41/Talus/EditMode.xml) and [14 Play](../../evidence/phase41/Talus/PlayMode.xml) in the clean build. [Cairn](../../evidence/phase41/Cairn/PlayMode.xml) remains as the failed timeout case. |
| Park, exit, enter and drive away | PASS | [711 forest](../../evidence/phase41/bay711/checks.tsv), [712 snow](../../evidence/phase41/bay712/checks.tsv), [715 mountain](../../evidence/phase41/bay715/checks.tsv), [1823 desert](../../evidence/phase41/bay1823/checks.tsv), [4819 coast](../../evidence/phase41/bay4819/checks.tsv) |
| Departure and reversal across a sector boundary | PASS | [24.88 m/s forward and −23.12 m/s in reverse](../../evidence/phase41/brake09/checks.tsv) |
| Controls, seats, timed hands, maps, doors, cabin, photography and fresh trip state | PASS | [Walk and controls](../../evidence/phase41/walk09/checks.tsv), [regional interaction](../../evidence/phase41/survey09/checks.tsv), [hinges, materials and probe](../../evidence/phase41/garage09/checks.tsv), [mesh inventory](../../evidence/phase41/garage09/vehicle.tsv). These are sampled poses and interactions. |
| Six lighting conditions in four viewpoints | PASS | [Alder Pass](../../evidence/phase41/pilot09/) and [other roads](../../evidence/phase41/lodgeVista9/). Weather changes and seeds are intentional. |
| Body, depth, deposits, drying and glass | PASS | [Body](../../evidence/phase41/body09/checks.tsv), [depth](../../evidence/phase41/snow09/checks.tsv), [blades and shedding](../../evidence/phase41/pane09/checks.tsv), [loaded contact](../../evidence/phase41/loaded09/checks.tsv) and [walking](../../evidence/phase41/wear09/checks.tsv) |
| Wildlife, events and prolonged environmental state | PASS | [Dense wildlife and approach](../../evidence/phase41/herd09/checks.tsv), [sky and forecast](../../evidence/phase41/sky09/checks.tsv), [catchments](../../evidence/phase41/soak09/checks.tsv). Accelerated clock advances are distinct from elapsed observation. |
| Shallow water, wading, active wakes, deep stall and recovery | PASS | [Talus](../../evidence/phase41/pool09/checks.tsv) and [tide timing](../../evidence/phase41/pool09/tide.csv). [Moraine](../../evidence/phase41/pool08/checks.tsv) failed the same crest assertion. |
| Visible and physical deck interruption | PASS | [Fault injection and recovery](../../evidence/phase41/deck09/checks.tsv) and [video run](../../evidence/phase41/video09/checks.tsv) |
| Slope, turning, reverse, threshold and return | PASS | [0.90 m grade change](../../evidence/phase41/grade09/checks.tsv), [lodge walk](../../evidence/phase41/lodge09/checks.tsv), [contacts](../../evidence/phase41/lodge09/contacts.csv). The outward walk shows the boot crossing. The return camera faces ahead. |
| Distinct captured contacts and field assets | PASS | [11 surface banks](../../evidence/phase41/contact09/checks.tsv), [mixer output](../../evidence/phase41/contact09/audio.txt) and [register](Provenance.md). Playback of six per material was tested. |
| Continuous six-weather walk and drive | PASS | [Walking](../../evidence/phase41/ramble09/checks.tsv), [driving](../../evidence/phase41/storm09/checks.tsv), [spatial turn](../../evidence/phase41/turn09/checks.tsv). See [film offsets](../../evidence/phase41/stereo09/screening.md). |

## Appearance and sound

| Criterion | Result | Evidence and limit |
|---|---|---|
| No cacti or agave in snow | PASS | [Basin](../../evidence/phase41/winter09/checks.tsv), [97531](../../evidence/phase41/winterD9/checks.tsv). The [placement code](../../Test/Assets/Lab/Botany.cs) retires these species throughout the year. Revisit tests include eviction and population stability. |
| Vehicle meets photographic reference | FAIL | [Contact sheet](../../evidence/phase41/TalusTour.jpg). Improved body seams, gear, cab, glass and light response. Uniform mud spatter, clean rubber, unloaded-looking tyres, lamp reflectors and moving reflections still betray the model. |
| Visible gravel to mud continuity | FAIL | [Colour study](../../evidence/phase41/optics/TalusShoulder.csv). Substantially less contrast in daylight. The wet glint cuts off sharply. |
| Correct outward boot transition | PASS | [Ground inspection](../../evidence/phase41/optics/TalusSole.png). Last gravel at frame 226 and first mud at frame 241. [Alignment](../../evidence/phase41/threshold9/alignment.csv). |
| Visual inspection of each returning boot at the lip | NOT RUN | The return framing obscures the feet. Only contact records and location checks are available there. |
| Native cliff and coast appearance | FAIL | [Lodge](../../evidence/phase41/lodgeVista9/mark4.png), [lighthouse](../../evidence/phase41/lodgeVista9/mark7.png), [ford](../../evidence/phase41/pool09/ford.png). Foreground reflection streaks improved. Upper rock stretches, repetitive ripples and a sharply stepped shoreline persist. |
| Convincing forest and snow at all distances | FAIL | [Winter](../../evidence/phase41/winterD9/mountain.png) and [approach](../../evidence/phase41/lodgeVista9/road4.png). Cloned crown shapes and a sharp snow adhesion boundary remain. |
| Walking, driver and animal movement indistinguishable from live action | FAIL | [Walk](../../evidence/phase41/threshold9/play.mp4), [approaches](../../evidence/phase41/herd09/). Fabric, pose transitions and animation retain prototype motion. |
| Correctly identify every recorded surface | FAIL | [Listening notes](Listening.md). Nine of eleven identified. Stone and asphalt were confused. The reviewer had previous exposure. |
| Engine and perspective fully convincing | FAIL | [Matched level](../../evidence/phase41/audition/gain09/loudness.json). The diesel is clearer, but the steady tone and abrupt wind change remain. [Legacy comparison](../../evidence/phase41/synthetic9/play.mp4) is a mono control in two channels. |
| Human playtest, speaker and display latency | NOT RUN | The tests use captured gameplay, callback timing and independent AI reviewers. Owner acceptance remains open. |


## Extraction and unresolved timing

| Criterion | Result | Evidence and limits |
|---|---|---|
| Free content register, credits and packaging | PASS | [140 stock originals](Provenance.md), [portable inventory](../../evidence/phase41/Fell-Rev2-x64/archive.json), all 160 files checked |
| Ground grid and resident vegetation after streaming | PASS | [Independent component audit](../../evidence/phase41/qa/vehicle09/components.json), [two holdouts](../../evidence/phase41/winterTest.jpg). 1,332 positions across 711, 97531, 35479 and 84203 agreed. The expected surface on this grid comes from physical support. It does not measure the rendered texel. |
| Wet visual state matches local weather on every holdout | FAIL | [35479](../../evidence/phase41/winterA/edge.png) shows white patches despite [12 °C, zero local snow](../../evidence/phase41/winterA/edge.json). [84203](../../evidence/phase41/winterC/edge.png) does not. [Mantle](../../Test/Assets/Lab/Mantle.cs) samples mesh centres, while [the forced soil command](../../Test/Assets/Lab/Catchments.cs) changes the car's local cell. This is a possible explanation. The exact draw owner was not instrumented. |
| Holdout inspection | PASS | [Vehicles and scenery](../../evidence/phase41/TalusHoldouts.jpg). [Independent review](Visual.md) identifies the subset actually inspected. Seeds 35479 and 84203 were reserved before evaluation. |
| Restart, metadata and fresh trip isolation | PASS | [Afternoon](../../evidence/phase41/reopen09/checks.tsv), [coastal](../../evidence/phase41/returnprint09/checks.tsv) and [night](../../evidence/phase41/northern09/checks.tsv) restarts each used a separate album. |
| Average ≥120 FPS native and scaled | PASS | [Primary sample](../../evidence/phase41/timing/pooled.json) |
| Zero intervals over 8.33 ms per mode | FAIL | 142 native and 55 scaled. [Miss details](../../evidence/phase41/timing/hitches.csv) |
| Main-thread streaming below 4 ms | FAIL | Native 4819 reached 5.2249 ms. Scaled primary stayed below 4 ms. [Counters](../../evidence/phase41/timing/details.md) |
| Original 4819 resident growth ≤100 MiB | FAIL | Native +158.30 MiB. [Investigation](Performance.md) complete, attribution uncertain |
| GC allocation bytes per frame | BLOCKED | The byte recorder returned unavailable values. Collection deltas, managed totals and process sampling remain available. |
| Cockpit, weather and fidelity at sustained road speed | FAIL | [Supplemental paired test](../../evidence/phase41/costs/details.md), [visual review](Visual.md). Functional traversal passed but timing and appearance still fall short. |


## Playback and evidence

**PASS.** [Offline Edge check](../../evidence/phase41/guide10/result.json) · [Desktop](../../evidence/phase41/guide10/cover.png) · [Narrow layout](../../evidence/phase41/guide10/narrow.png). The first [guide run](../../evidence/phase41/guide09/result.json) surfaced a pending play request interrupted by switching films. Intentional cancellation is handled, and the [repeat](../../tools/phase41/check_fell.py) advanced playback at all five cues, decoded 52 photos and ten pairs and played ten videos and seven audio selections with networking disabled.

The [same-run timing audit](../../evidence/phase41/stereo09/screening.md) covers 404.77 seconds of footage. The largest per-film p95 absolute sync error was 27.30 ms, with one maximum of 40.27 ms. No full-scale PCM samples or all-zero 10 ms blocks were found in the measured sections. This does not rule out every audible artefact. [Capture alignment](../../tools/phase41/sync.py) assigns the nearest available image to a 30 FPS timeline and retains every choice. Neither the drive timing scores nor the playback tests depend on frame interpolation. Across the four recorded walking runs and the isolated contact sweep in that table, all 368 events logged OK with zero consecutive equal clip IDs. The maximum measured callback delay was 0.063 ms.


## Full functional result

**PASS for the 77 scheduled runs.** The [validator](../../evidence/phase41/qualification/validation.json) matched 160 files in the two builds, checked 18 targeted prior artefacts and validated 896 assertions and 427 PNGs including reopened copies. The [catalogue](../../evidence/phase41/launch-index/players.md) includes 55 original launches and 22 fresh-copy launches. The following separate checks do not inflate that total.

- **PASS for normal start.** [Talus](../../evidence/phase41/plainSource/startup.json) and [RidgeCopy](../../evidence/phase41/plainCopy/startup.json) started without a trial or fixed seed. Both reported ready and responsive, accepted a window close and exited with code 0. These unattended checks used hidden windows, 1600 × 900 and isolated logging and albums.
- **PASS for deliberate detection and recovery.** [Source injection](../../evidence/phase41/break09/checks.tsv) and [extracted replay](../../evidence/phase41/repeatBreak09/checks.tsv) each failed exactly twice with exit 2. The missing visible road and timber_06 on gravel were detected. The next two independent launches restored gravel_06 and the visible support in [Talus](../../evidence/phase41/restoreTalus09/checks.tsv) and [RidgeCopy](../../evidence/phase41/restoreRidgeCopy09/checks.tsv). The visible deck replay separately restored its support [under power](../../evidence/phase41/replay09/checks.tsv).
- **PASS for the delivery digest.** [Verification record](../../evidence/phase41/seal09/verified.json). The 118,432,856-byte archive passed member, CRC and SHA-256 comparisons. The full source tree digest agreed with the sampled player metadata and tracked assets were clean.

## Physical traversal

**PASS.** [23 traces](../../evidence/phase41/allGates/gates.md) cover 210.877 measured km, 287 ordered gates, four wheels in contact across the recorded samples and no rescue. Largest adjacent displacement was 1.416 m rounded up. The 11 circuit trials account for 178.597 km and 235 gates, including repeated routes. These are distances travelled, not unique map size. [Main and inland](../../evidence/phase41/mainTrips/details.md) · [Fresh-copy comparisons](../../evidence/phase41/guestTrips/table.md) · [Route and climate data](../../evidence/phase41/launch-index/players.md) · [Nominal intervals](../../evidence/phase41/map09/lengths.md). The 15 m/s map estimate is distinct from time actually spent driving. Circuit stress uses three simulation ticks per rendered frame. The [crossings](../../evidence/phase41/crossings/table.md) and separate Alder drives run in real time.

| Drive | Gates | km | Simulation s | Elapsed driving s |
|---|---:|---:|---:|---:|
| 711 main | 17 | 10.422 | 762.36 | 48.47 |
| 4819 main reverse | 17 | 10.998 | 798.24 | 50.12 |
| 711 inland | 17 | 19.870 | 1866.90 | 114.92 |
| 1823 inland reverse | 17 | 20.021 | 1960.44 | 120.81 |
| 711 two laps | 33 | 20.798 | 1427.82 | 91.13 |
| 4819 wet two laps | 33 | 21.950 | 1512.12 | 100.97 |
| 4819 wet two laps, extraction | 33 | 21.951 | 1512.06 | 95.49 |

**PASS for the earlier failed bend.** [Original failure](../../evidence/phase4/double07/checks.tsv) · [Original repeat failure](../../evidence/phase4/reDouble/checks.tsv) · [Current](../../evidence/phase41/double09/checks.tsv) · [Current replay](../../evidence/phase41/reDouble/checks.tsv). Whole-run maxima of 1.9132 and 1.850736 m are within the original 5 m tolerance. The [test driver](../../Test/Assets/Lab/AtlasTrial.cs) retains a 24 m/s target in good conditions and caps the target between 11.75 and 16 m/s on slippery approaches before further curvature limits. The wheel model and player controls stay unchanged. [Independent QA](QA.md) identifies the rain band and separates a major coastal stall from the steering failure. Neither replay passed strict timing.


## Isolation and stopping point

**PASS** for all previous builds, archives, evidence, saves and photographs. **FAIL** for an exact match across all files. One older diagnostic log changed. [Investigation and hashes](History.md) · [All differences](../../evidence/phase41/finish/discrepancy.json). **PASS** for hooks and local process reconciliation. Production acceptance and promotion were outside this task and remain **NOT RUN**.
