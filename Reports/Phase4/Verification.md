# Phase 4 acceptance matrix

[Back to Alder](../../PHASE_4.md) · [Controlling brief](../../GOAL_PHASE_4.md) · [Review decisions](Decisions.md)

A PASS here applies to the stated observation in Test. It confers no production, artistic or release approval. FAIL includes visible shortcomings even when the associated feature functions. BLOCKED identifies unavailable measurements. NOT RUN identifies scope without a direct test.

## Recovery and controls

| Criterion | Result | Evidence and limit |
|---|---|---|
| Owner scope, local recovery and milestone before implementation | PASS | [Plan](Plan.md), [history](History.md) and NIP-0104 onward. Separate Test identifier, data store and fresh run names. No promotion. |
| Automatic parent and specialist delivery, discovery, synthetic checks, compaction continuity | PASS | [Original receipts and final checks](History.md). Discovery required a host retry. No forced event or trust edit. |
| Protected identities, previous builds, archives, extraction, evidence and personal files | PASS | [Initial hashes](../../evidence/phase4/start/protected.json) and [final comparison](../../evidence/phase4/restored/protection.txt). Original bytes restored. |
| Initial Unity editor profile isolation | FAIL | [First comparison](../../evidence/phase4/finish/protection.txt) detected editor outputs in the old profile. [Recovery](History.md) preserves the failure and explains the correction. |
| Real reference searches, free source tracking, notices | PASS | [Per-item audit](../../evidence/phase4/licences03/audit.json). 138 third-party inputs, 144 derived imports and 18 checked original resources. [Sources and exceptions](Provenance.md). |
| Independent authorship and repeated reviews | PASS | [Visual](VisualReview.md), [listening](Listening.md), [QA](QA.md). Initial pilot, corrections, subsequent captures, final ZIP and both new seeds. |
| Matched baseline, route, climate plates and live controls | PASS | [Comparison](Experiments.md), [command list](Runner.md), [original baseline](../../evidence/phase4/start/baseline.jpg). Original and new scenarios can differ slightly in pose and clock. |
| Isolated cost of each lighting component or art change | NOT RUN | [Controls](Light.md) compare grouped systems. Geometry counts, player timings and room for improvement are in the specialist reports. |
| Per-frame free camera yaw in the water turn | FAIL | [Frames and audio](Listening.md) change direction but the logged yaw stays at 317.29°. Use numbered frames. |
| Unobstructed normal-renderer media and offline guide | PASS | [Offline test](../../evidence/phase4/guide01/result.json), [large](../../evidence/phase4/guide01/cover.png) and [narrow](../../evidence/phase4/guide01/narrow.png). File links need the local ignored evidence. |

## Functional coverage

**FAIL for the full predefined series.** The [64-launch audit](../../evidence/phase4/qualification/validation.json) identifies double07 as the only failed run. The validator rejects its nonzero exit before accepting a duration. Its [process record](../../evidence/phase4/double07/process.log) and [partial trace](../../evidence/phase4/double07/frames.csv) are retained. The [successful subset only](../../evidence/phase4/playable07/validation.json) has 63 independent journeys, 710 successful assertions and 268 checked PNGs including restarted copies. [Complete parameters](../../tools/phase4/series.json) and [index of the 63](../../evidence/phase4/launch-index/players.md). The failed drive and later diagnostics are separate in [Endurance](Endurance.md).

| Criterion | Result | Evidence and limit |
|---|---|---|
| Actual Unity Edit Mode and Play Mode | PASS | [28 Edit](../../evidence/phase4/Watershed/EditMode.xml), [13 Play](../../evidence/phase4/Watershed/PlayMode.xml), [case crosswalk](../../evidence/phase4/qaWatershed/cases.json). All 22 + 11 Phase 3 names retained, six + two added. |
| Windows x64, ZIP, fresh extraction and unscripted startup | PASS | [Source and copy verification](../../evidence/phase4/seal07/verified.json). Normal entry with redirected diagnostics and album, no pilot. Scripted departure separately. |
| Park, exit, hold brake, re-enter and depart | PASS | [Forest 711](../../evidence/phase4/bay711/checks.tsv), [snow 712](../../evidence/phase4/bay712/checks.tsv), [mountain 715](../../evidence/phase4/bay715/checks.tsv), [desert 1823](../../evidence/phase4/bay1823/checks.tsv), [coast 4819](../../evidence/phase4/bay4819/checks.tsv), [ZIP](../../evidence/phase4/fresh07/checks.tsv). |
| Handling, clearance, wheel contact, reversal and recovery | PASS | [Reverse](../../evidence/phase4/brake07/checks.tsv) from 24.88 to −23.12 m/s. [Field](../../evidence/phase4/walk07/checks.tsv) includes roll recovery and bridge exit. [Corrected deck](Experiments.md) retains prior wheel tests. |
| Cockpit and chase, seat positions, GPS, discovery, doors and timed hand contacts | PASS | [80 checks](../../evidence/phase4/walk07/checks.tsv) include 15 aimed controls at three seat positions, GPS and lodge lighting after unload. [Driving cut](../../evidence/phase4/drive/play.mp4). |
| Personal camera, focus, exposure, PNG, settings, reopening and new journey | PASS | [Survey](../../evidence/phase4/survey07/checks.tsv), [walk](../../evidence/phase4/reopen07/checks.tsv), [loop](../../evidence/phase4/returnprint07/checks.tsv), [aurora](../../evidence/phase4/northern07/checks.tsv). Separate launches compare exact PNG and JSON bytes, fresh identity and hidden discoveries. |
| On-foot body at rest, motion, turning, reverse, arm and tool visibility | PASS | [Body](../../evidence/phase4/body07/), [grade and steep bank](../../evidence/phase4/grade07/checks.tsv), [door and return](../../evidence/phase4/lodge07/checks.tsv). Camera can obscure the feet. Repair and filling remain immediate actions. |
| Multiple full stair flights, measured sole slide and full tool clearance at all camera limits | NOT RUN | Lodge sill, cabin, hill and bank were exercised. A threshold is insufficient to prove extended stairs. |
| Connected 2–3 km forest passage, road types, parking, falls, lodge and lookout | PASS | [Route](Runner.md), [gates](../../evidence/phase4/allGates/gates.md), [survey](../../evidence/phase4/survey07/). Real-time 2.467 km paired traversal. Both directions and all four branches also tested on longer circuits. |
| Ordinary roads, prior and preselected new seeds, long physical journeys | PASS | [Eight complete circuits](Endurance.md), no post-start jump or rescue, 136 gates. [Holdouts](../../evidence/phase4/returnPlates.jpg). World is finite. |
| Two full laps with the shipped stress pilot on 4819 | FAIL | [Original](../../evidence/phase4/double07/checks.tsv), [ZIP replay](../../evidence/phase4/reDouble/checks.tsv). Both reached the same limit in the wet second lap. No offset tolerance change. |
| Missing road and wrong recording detected, replayed and repaired | PASS | [Break](../../evidence/phase4/break01/checks.tsv) and [replay](../../evidence/phase4/repeat02/checks.tsv) exited 2. Both mapped gravel to timber_06 and hid supporting road. [Repair](../../evidence/phase4/repair02/checks.tsv), [Watershed](../../evidence/phase4/check07/checks.tsv) and [extraction](../../evidence/phase4/match07/checks.tsv) use gravel_06 and visible support. |
| Existing deck interruption, isolated restoration and drive under power | PASS | [Deck](../../evidence/phase4/deck07/checks.tsv), [video test](../../evidence/phase4/video07/checks.tsv), [extracted replay](../../evidence/phase4/replay07/checks.tsv). Open water plus terrain 0.17 m below the disabled road. |
| Soil lifecycle, deposits, tyre loading and persistent impressions | PASS | [Sequence](Experiments.md), [11.12 mm restored](../../evidence/phase4/snow07/checks.tsv), [663 loaded wheel samples](../../evidence/phase4/loaded07/checks.tsv). Collision stays fixed, bounded stamp history. |
| Snow, shedding, wipers, rinse, rapid climate changes and rare forecasts | PASS | [Glass](../../evidence/phase4/pane07/checks.tsv), [six stages driving](../../evidence/phase4/squall/play.mp4), [phenomena and forecast](../../evidence/phase4/sky07/checks.tsv). The 30-minute clock remains. |
| Unforced full-day exposure and flicker measurement | NOT RUN | A long accelerated forecast and scripted cuts do not measure a complete natural day at real time. |
| Prolonged climate, wading, ford, stall, recovery and wakes | PASS | [72 freeze and thaw cycles per model](../../evidence/phase4/climates/table.md), [water interaction](../../evidence/phase4/pool07/checks.tsv). Each six-hour run is simulated. No fluid solver around individual stones. |
| Wildlife habitat, activity, dense scheduling, calls and avoidance | PASS | [30 checks](../../evidence/phase4/herd07/checks.tsv), [cost comparison](../../evidence/phase4/climates/table.md). No claim for encounter frequency over many natural days. |

## Perceptual review

| Criterion | Result | Evidence and limit |
|---|---|---|
| Road treatment visible in play, including ordinary forests, alpine, snow, desert and coast | PASS | [12 before/after views](FieldGuide.html), [independent moving and still review](VisualReview.md). Old longitudinal stripes absent in the sampled roads. This does not certify all angles. |
| Seamless shoulder, transitions, fine cracks, drainage and long-range variety | FAIL | Sharp pale strips and repeating patches remain. Crown and fades work at selected junctions. Abrupt treatment persists on the boot-height edge. No physically cut channels. |
| Natural ruts, mud, tread and visual/audio agreement at every step | FAIL | [63817 frame 208](../../evidence/phase4/listenA/motion/00208.jpg) versus [223](../../evidence/phase4/listenA/motion/00223.jpg). Same one-step discrepancy on 711. The [sole classifier](../../Test/Assets/Lab/FieldSteps.cs) tests width and cell moisture. The visible transition also depends on shoulder geometry and shading. They do not sample an identical boundary. |
| Terrain strata, cliffs, realistic slopes and contacts | FAIL | [Four cuts](../../evidence/phase4/cliffs07.jpg). Two revisions reduced oversize rocks and embedded smaller stones but repeated ledges still look suspended. [63817](../../evidence/phase4/wildA/mark4.json) reports clear, forest, snow zero. The bright wedge cannot be explained by an intended snowstorm. Cause unresolved. |
| Forest variety, ground cover and wind | PASS | [Forest study](Silva.md), [six-stage motion](../../evidence/phase4/ramble/play.mp4), [new seeds](../../evidence/phase4/returnPlates.jpg). Transient bending only. No branch simulation or moving rocks. |
| Seamless temporal detail and uninterrupted convincing horizon | FAIL | [Review](VisualReview.md) reports sparse high slopes and repeated crowns, hard edges and faceting at distance. Shadow swaps and thin-edge shimmer cannot be excluded between frames. |
| Credible moving light and darkness, cloud shade and interiors | FAIL | [Light](Light.md) and [final climates](../../evidence/phase4/pilot07/). Exposure and glass were revised. Boots in deep shadow remain hard to read. Sun doubles as a night key. Moon phases, measured indoor indirect transport and full cloud-shadow agreement remain unproven. |
| Tunnel, bridge, lodge and headlights in changing weather | PASS | Functional coverage in [crossings](../../evidence/phase4/timing/crossings.csv), [night and rain](../../evidence/phase4/squall/play.mp4), [occupied cabin](../../evidence/phase4/threshold/play.mp4). |
| Quantified tunnel exit adaptation and reflection accuracy across all views | NOT RUN | Frame costs and sampled transitions are available. No calibrated exposure or reflection reference sweep. |
| Water direction, wet edges, foam, varied fall and believable sea | FAIL | The depth treatment and directed disturbance improve the ford. A uniform curtain, angular shoreline and [vertical green reflection artifacts](../../evidence/phase4/wildB/mark7.png) remain after refinement. |
| Vehicle, body, wildlife and animation at photographic fidelity | FAIL | [Coach](Coach.md), [fauna](Fauna.md), [review](VisualReview.md). More plausible tread, panel lines, hands and fabrics. Faceted body parts, blocky cargo, simplistic suspension articulation and overt joint motion remain. |
| Solitude, road choices and ordinary rendering | PASS | No traffic, objectives, human NPCs or racing systems added. [Maps](../../evidence/phase4/map07/lengths.md) are finite, with deliberately compressed spacing. Optional photographic effects stay out of the score. |
| Requested reference-game quality | FAIL | Look at the moving comparisons first. No copied scenes or assets. The remaining defects are visible without magnification. Owner acceptance is pending. |

## Audio and timing

| Criterion | Result | Evidence and limit |
|---|---|---|
| Real walking recordings, minimum six distinct contacts per surface | PASS | [86 takes](FootageAudio.md), six leaf-litter and eight each asphalt, gravel, dirt, grass, stone, mud, snow, timber, water and sand. No running or jumping mixed into the walking banks. The asphalt takes are cuts from one recording. |
| Player boot trigger, weight, shuffle, starts, full stride, reverse, pivot, stops, slope and threshold | PASS | [443 logged events](../../evidence/phase4/events07/events.md) across 64 runs. All ok, 77 unique IDs exercised. [Real-time ascent](../../evidence/phase4/ascent/play.mp4) and [lodge](../../evidence/phase4/threshold/play.mp4). The same boot position requests audio and marks. This does not guarantee visual alignment. |
| Natural variation and cadence across all tests | FAIL | The six-climate gravel pulse grows familiar. Scripted frame-stepped walk07 can queue several steps in one block. In the two real-time lodge films minimum intervals were 341 and 363 ms. |
| Every imported variant individually heard through the player | NOT RUN | 77 IDs logged. The [isolated library test](../../evidence/phase4/contact07/contacts.csv) plays six per surface. Distinct waveform and import checks cover the full library. |
| Free field, vehicle and interior recordings, stereo positioning and obstruction | PASS | [30 field imports](Field.md), [left/right reversal](../../evidence/phase4/water/play.mp4), [cabin closure](../../evidence/phase4/threshold/play.mp4), [independent analysis](Listening.md). About 6 dB side advantage each way. |
| Fully natural engine, wildlife and long quiet beds | FAIL | Steady engine takes approximate lift and load. No matched overrun or isolated shock recording. Deer and hare, transmission, part of combustion, tyres, weather and other effects still use DSP. Noticeable whistles, drone, abrupt chase change and undersized waterfall sound. |
| Optional generated clothing effect | BLOCKED | Sound plugin generation succeeded. The transfer failed twice. No generated file entered the project. |
| Blind identification and loudness comparison | PASS | [First and second rounds](Listening.md). 9/11, then 11/11 with the same informed listener. [Control and candidate measurement](../../evidence/phase4/sameLevel/meter.json). New independent human panel NOT RUN. |
| Continuous same-take stereo driving and walking, level and offset checks | PASS | [Nine films](../../evidence/phase4/stereo07/media.md). No full-scale samples or silent 10 ms bins in film windows. 1,261 silent bins in full taps include 960 in isolated contacts and the short leading silences of the other 63 files. Silence between solo strikes is expected. |
| Exact sub-frame audiovisual placement and physical output latency | BLOCKED | [Independent clock comparison](Listening.md). Maximum fitted error 40.09 ms. Independent initial-offset measurement reaches 53.12 ms on the extracted walk. The output device was not measured. |
| Performance capture and prior cohort retention | PASS | [Primary, diagnostic and pass results](Performance.md). Native and scaled separate, no frame generation, no discarded slow intervals. |
| Average at least 120 FPS per mode | PASS | 198.2 and 280.3. Separate Alder 179.6 and 249.3. |
| Zero intervals above 8.33 ms | FAIL | 209 native and 126 scaled. Separate pass 192 and 97. |
| All streaming calls below 4 ms | FAIL | Crossings pass. [Scaled Alder](../../evidence/phase4/costs/stream-misses.csv) reached 4.972 ms. |
| Working set investigations above 100 MiB | PASS | [Deciles and repeats](Performance.md) and [longer drives](Endurance.md). Cause remains unresolved. |
| Allocation bytes and exact hitch attribution | BLOCKED | [Independent QA](QA.md). CPU, GPU, presentation, memory, Gen 0 and callback data retained. Allocation samples unavailable. |
| Other GPUs, headsets, long-term soak on real roads and owner judgment | NOT RUN | No extension of this machine's results to a wider audience. |
