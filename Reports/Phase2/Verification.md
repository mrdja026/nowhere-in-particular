# Phase 2 acceptance

This matrix applies to the isolated **Breakwater** Windows player, fingerprint **ff21779d**. [Protocol](Protocol.md) records the numerical gates chosen before qualification. [Regression record](Regression.md) distinguishes earlier problems from the final runs. PASS means the indicated test met its stated criterion in these samples. A subjective visual or handling judgment still belongs to the owner.

## Foundations

| Criterion | Status | Result and evidence |
|---|---|---|
| Real startup, agent delivery and trust | PASS | [Recovery](Protocol.md) recorded the current session, timing, trusted discovery and the report count change with the matching unique marker. No synthetic event entered the live store. |
| Natural compaction | PASS | Two parent pairs and two specialist pairs, all five files checked against recorded lengths and SHA-256 for every manifest. Automatic recovery pointers appeared in the parent conversation. [Snapshot audit](../../evidence/phase2/thread-final/manifest.json). No restarts. |
| Separate product, runner and previous deliveries | PASS | org.niplab.phasetwo.test and NowherePhaseTwoTest. Previous release builders refuse replacement. Six protected executable, library and ZIP hashes matched in [independent checks](../../evidence/phase2/beacon-check/validation.json). |
| Regression baseline | PASS | Original 12 Edit and 7 Play before integration. Previous players passed 18, 41 and 6 checks. [Evidence](Regression.md) includes solver method hashes and source differences. |
| Editor tests | PASS | [19 Edit](../../evidence/phase2/Breakwater/EditMode.xml) in 0.738 s and [10 Play](../../evidence/phase2/Breakwater/PlayMode.xml) in 18.195 s, zero skipped. Play Mode loads actual scenes. [QA scope](QA.md). |
| Windows x64 player | PASS | [Build log](../../evidence/phase2/Breakwater/build.log) and [survey](../../evidence/phase2/survey07/checks.tsv) with full tank, shoulder support, precision, eight road contacts and shore export. No editor FPS inferred from these tests. |
| Unity and Blender MCP calls | BLOCKED | Unity MCP unavailable in this session and Blender's local service unavailable. [Runner](Runner.md) describes the CLI, registry and Blender batch fallback. |
| Reference and asset documentation | PASS | [Register](Provenance.md) links original Blender sources and licences. The road reference search could access descriptions but several previews were unavailable. No unverified asset was incorporated. |

## Driving and generation

| Criterion | Status | Result and evidence |
|---|---|---|
| One connected region and route choice | PASS | Four islands, four straits, eight junctions, a lined tunnel and eight roads. [Survey](../../evidence/phase2/survey07/roads.csv) and [maps](Archipelago.md). |
| Seed variation and deterministic replay | PASS | Test seeds 711, 1823, 4819 plus −16057 and 936229. Rebuild in different order and compare the graph, landmark names and positions and sampled relief. [Edit tests](../../evidence/phase2/Breakwater/EditMode.xml), [paired network exports](../../evidence/phase2/geography/network.json) and [256-seed study](Civil.md). Topology is fixed. |
| Engineering and collision | PASS | Both alignments below 12% in the stress survey. No detected endpoint or joint gaps. Analytic 5 m strip plus Play Mode support rays at three offsets about every 7.65 m, overhead clearance up to 4 m. Shoulders and drainage treatment are visual approximations. [Roads](Civil.md), [tests](QA.md). |
| Origin precision | PASS | [6,289 points](../../evidence/phase2/survey07/precision.csv) within 0.073 mm in local metres, below 1 mm. A synthetic absolute-float translation fails the same test by 100 km. No claim of driving beyond the finite region. |
| Continuous return trips | PASS | [Four circuits](../../evidence/phase2/endurance/table.md) total 30.96 km at 1920 × 1080. All 157,818 sampled frames recorded four contacts. Zero crashes, rescues or damage. Largest adjacent position step 1.47 m. No repositioning after the starting pose. |
| Both directions and branches | PASS | [Ordered 3D checks](../../evidence/phase2/itineraries/gates.json) recorded all 17 gates per drive at the overlapping strait station, junctions and the chosen road midpoints. Worst path error 2.21 m. A nearest-road ID can flicker at a fork including one frame on R5 in the main forward lap. |
| Conditions and surfaces | PASS | Time swept across darkness with lights and wipers and through snow, fog, rain and clearing. The [inland drive](../../evidence/phase2/inland07/frames.csv) recorded all five biomes and asphalt, gravel, dirt, snow and mud. The alpine track is a road class with dirt or snow grip. No objective markers. |
| Bounded streaming | PASS | [Four laps](../../evidence/phase2/endurance-detail/details.md) recorded 2,996 loads, 2,996 evictions, 934 reloaded keys/events, 81 peak near tiles, 14 peak pending and at most four active jobs. Largest p95 dispatch-to-publication latency 33.66 ms. [Events](../../evidence/phase2/endurance/metrics.json) reconcile. |
| Long-distance scale and cadence | FAIL | At 15 m/s the passes place major subjects about 2.8 minutes apart. Consecutive measured pass midpoints in the slower [physical drives](../../evidence/phase2/itineraries/gates.json) span 240–380 simulated seconds. Several are below five minutes. No hour-long biome or endless world. |
| Every seam, LOD and terrain feature invisible in motion | NOT RUN | Shared vertices, approximate normals, terrain support and captures were checked at sampled locations. No exhaustive visibility proof across all seeds or graphics devices. Foliage distance transitions and material changes remain visible. |

## Player experience

| Criterion | Status | Result and evidence |
|---|---|---|
| Adjustable cockpit and animated controls | PASS | [80 field assertions](../../evidence/phase2/walk07/checks.tsv) include 15 timed contacts at 33, 52 and 69 cm, corresponding eye heights, tilt and 48°, 65° and 88° fields of view. [Play Mode](QA.md) adds steering offsets, [placement study](Chart.md) adds grasp geometry. |
| GPS, discovery and privacy | PASS | Calibrated map points, scale and heading changes, obstruction and dwell checks. Free camera does not reveal a landmark. [Field evidence](../../evidence/phase2/walk07/) shows four records surviving eviction and clearing with a fresh journey. All four appeared in the forward pass drive. The reverse pass drive saw three. Neither main lap revealed a place. |
| Walk, enter and return | PASS | Shared collision-controlled steps through the lodge opening. Power toggle preserved across other island visits. Tested all panel swings, cockpit and external cameras, barrier-side exit and rolled recovery. [Field](../../evidence/phase2/walk07/checks.tsv). Only the lodge is the tested furnished interior. |
| Physical camera and print | PASS | [Standard, tilt-shift and after-lap examples](Archipelago.md) include state JSON. The final four-second halt measured below 0.001 m/s before stepping out. [Trip](../../evidence/phase2/trip07/checks.tsv). |
| Render and sound iteration | PASS | Independent [sight](VisualReview.md) and [listening](AudioReview.md) reviews with before/after captures. Lead also listened to the bridge run and rain recording and inspected the captures. The reviews record limitations. |
| Perfect close-up finish | FAIL | The main beam gesture is partly masked, a bank rock still appears suspended and the foam has a regular pattern. The cropped rotor in a previous photograph was corrected. The motor is still tonal. Desert and coast are difficult to distinguish by sound alone. |
| Owner input and aesthetic acceptance | NOT RUN | Mouse feel, steering comfort, motion clarity and production suitability await owner playtesting. No owner approval inferred. |

## Recovery, packaging and profiling

| Criterion | Status | Result and evidence |
|---|---|---|
| Roadside departure | PASS | Eight checks per start including wheel support, staying parked on foot and releasing the brake. [Forest 711](../../evidence/phase2/verge711/checks.tsv), [snow 712](../../evidence/phase2/verge712/checks.tsv), [mountain 715](../../evidence/phase2/verge715/checks.tsv), [desert 1823](../../evidence/phase2/verge1823/checks.tsv), [coast 4819](../../evidence/phase2/verge4819/checks.tsv) and [extracted coast holdout 936229](../../evidence/phase2/portable07/checks.tsv). |
| High-speed reversal | PASS | [24.88 m/s outbound and −23.05 m/s back](../../evidence/phase2/reversal07/checks.tsv) across a streaming boundary. |
| Isolated failure, replay and correction | PASS | The test disabled a remote road renderer and collider. Compare [interruption](../../evidence/phase2/deck07/fault.png), [restoration](../../evidence/phase2/deck07/restored.png) and [far side](../../evidence/phase2/deck07/clear.png). [Extraction replay](../../evidence/phase2/replay07/checks.tsv) and [film](../../evidence/phase2/film07/checks.tsv) repeated detection, support and powered crossing. The fault exists only during that test. |
| Print and journey separation | PASS | [Reopen 1823](../../evidence/phase2/reopen07/checks.tsv) and [reopen 4819](../../evidence/phase2/returnprint07/checks.tsv) read copies of the desert and post-lap coast photographs. Both retained PNG and JSON byte for byte. New journey IDs and no revealed places. No personal profile required. |
| Windows ZIP and fresh extraction | PASS | [Archive](../../evidence/phase2/Soundings-Windows-x64/archive.json) passed CRC and SHA-256 comparisons on 158 files including START.txt. [Independent validator](../../evidence/phase2/final-validation/validation.json) passed 20 original and seven extracted runs with 243 assertions, 82 fresh stills, two restored stills and all six previous artifact digests. See [method](Validation.md). |
| Map, scheduling, precision, planting, alignment and sound comparisons | PASS | [Six proposed decisions](Decisions.md) retain the matched alternatives and trade-offs. On the short terrain comparison worker generation reduced p99 frame time from 22.21–22.63 ms to 4.24–4.53 ms at the cost of longer individual tile latency. |
| Native cinematic 1440p | FAIL | [70,301 frames](Performance.md) averaged 368.8 FPS. One 15.38 ms interval in 711 exceeded 8.33 ms. The extracted diagnostic run did not reproduce it. |
| Bilinear cinematic 1440p output | PASS | [105,993 frames](Performance.md) from 1706 × 960 averaged 556.0 FPS. Peak 5.74 ms. No frame generation in either mode. |
| Stress stability and streaming budget | FAIL | [Endurance](Performance.md) includes one 17.27 ms frame on the pass course and one 4.3156 ms streaming call on a separate asphalt lap. The [extracted pass replay](../../evidence/phase2/repeat-detail/details.md) had neither issue. |
| Memory growth and loading | PASS | [Profiles](../../evidence/phase2/profile-detail/details.md) remained under the 100 MiB growth threshold, as did [stress runs](../../evidence/phase2/endurance-detail/details.md). Measured startup after launching a new process, with uncontrolled file caching. No loading screen between islands. |
| Continuous multi-hour soak, true cold boot and other hardware | NOT RUN | Timings describe this machine. Separate accelerated laps cannot establish long-session behaviour. Full PhysX time and GC bytes were unavailable. |
| Offline owner guide | PASS | [Playback checks](../../evidence/phase2/guide04/checks.json) tested maps, photographs, metadata, keyboard navigation, spoiler control and video at two widths. |
| Production selection, promotion and Phase 3 | NOT RUN | Reserved for explicit owner direction. All deliverables remain in the isolated test environment. |
