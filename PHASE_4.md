# Nowhere in Particular · Alder Pass

**Phase 4 / Photorealism & Immersion / Windows x64 Test**

27 December 2026 · Watershed · c1f07ba8 · local owner playtest only

[Launch the Test player](Builds/Test/Phase4/Watershed/Nowhere.exe) · [Portable ZIP](Builds/Test/Phase4/Alder-Test-x64.zip) · [Launch the verified extraction](Builds/Test/Phase4/AlderCopy/Nowhere.exe) · [Open the interactive field guide](Reports/Phase4/FieldGuide.html)

Keep the whole player folder together. Windows may require opening the executable in Explorer. The field guide runs offline in a browser from this checkout. Keep the ignored evidence tree beside the reports. The portable game contains its controls and notices. The review archive stays in this checkout.

**The strongest change is audible.** Gravel crunches, wet soil pulls away from the sole and the cabin boards give a lower hollow knock. The real-time lodge take contains 65 recorded plants. All reached the mixer without a logged duplicate, drop, mismatch or late start. The listener scored 9/11 initially and 11/11 after hearing the materials before. Short loops and engine drone remain audible.

**Photorealism and stable 120 FPS both fail.** The uniform wheel stripes are gone from the sampled ordinary roads. A climb, irregular wear, loose stone and changing forest cover help at road speed. At boot height some edges remain abrupt. Compare [two new seeds](evidence/phase4/returnPlates.jpg) and [the cut behind the cabin](evidence/phase4/cliffs07.jpg). The repeated slabs, white wedge on 63817, stretched slopes, coastal reflections, angular shores, segmented animals and overly regular waterfall fall well short of the requested visual references. The first mud plant can precede the visible edge by about one step. No parity claim.

| Cinematic 1440p | Average | 1% low | >8.33 ms | Worst | Result |
|---|---:|---:|---:|---:|---|
| Native 2560 × 1440 | 198.2 FPS | 121.7 | 209 | 47.16 ms | FAIL |
| Bilinear from 1706 × 960 | 280.3 FPS | 141.9 | 126 | 14.18 ms | FAIL |

All 28 Edit Mode and 13 Play Mode tests passed. Both main and both inland circuits finished without a rescue or crash. The separate 4819 two-lap stress driver exceeded the 5 m safety limit on lap two. The full series therefore fails. Both laps finished on seed 711 and in a separate slower diagnostic build on 4819. Both real-time Alder journeys finished, but the scaled drive also missed the 4 ms streaming target once. Native 4819 working set rose 190.7 MiB. [All results, including failures](Reports/Phase4/Verification.md) · [Timing](Reports/Phase4/Performance.md) · [Physical travel and second-lap investigation](Reports/Phase4/Endurance.md).

## First five minutes

1. [Controls](Builds/Test/Phase4/Watershed/START.txt) · [Commands and route](Reports/Phase4/Runner.md). Start parked. Use W to depart, Space to brake, B for the handbrake, right mouse to look and V for chase. Use P to look at the GPS. The gold branches reconnect. The map has four islands and is finite.
2. For the comparison, open F1, enter `seed 711`, click Run and close F1. Use F7 to select Alder start. Close F7. Follow road 4 from paving onto gravel. Continue about 1.55 km beyond the change. Try the hill under light throttle and listen as the grade changes. The cabin is on the right, the pool opposite. F7 also offers the lodge directly.
3. Stop completely on the broad shoulder. B to set the brake, I to silence the engine, Q to get out. Look down, turn and walk behind the car. Try F1 commands `weather rain` and `advance 45` separately. Cross the wet verge and threshold. Stand clear of the door swing, look away from the switch and use E near the door. Listen before opening it again.
4. Face the falls, turn your back and stand still. Use 1, right mouse, wheel, X and left click to save a print. Return to the vehicle. Try 1823 or 4819 for a different start, and 63817 or 97531 to inspect the holdouts. Expect a fresh journey on relaunch. Prints use the separate NowherePhaseFourTest profile.
5. Use headphones or stereo speakers at low initial volume. F1 accepts `mix boots`, `mix field`, `mix legacy` and `mix all`. Restore all for normal play. The foot pace is 1.42 m/s. Try `pace 0.9` for a slower approach.

## See and hear the changes

[Phase 3 baseline](evidence/phase4/start/baseline.jpg) · [Matched comparisons and sound player](Reports/Phase4/FieldGuide.html) · [Camera, time and weather conditions](Reports/Phase4/Experiments.md) · [Six-condition captures](evidence/phase4/pilot07/)

- [Walk to the cabin and return](evidence/phase4/threshold/play.mp4) · [Foot and surface log](evidence/phase4/lodge07/contacts.csv). Listen at 7.3 s for mud, 14.6 s for timber, 18–21 s for the closed room, 24.4 s for mud and 31.7 s for gravel.
- [Asphalt to gravel in the cab and chase](evidence/phase4/drive/play.mp4) · [Slope, reverse and turns](evidence/phase4/ascent/play.mp4) · [Facing and turning away from water](evidence/phase4/water/play.mp4).
- [Six weather stages walking](evidence/phase4/ramble/play.mp4) · [Six stages driving](evidence/phase4/squall/play.mp4). Each stage lasts about 12 seconds. Weather presets change while movement continues.
- [ZIP walk on 63817](evidence/phase4/returnA/play.mp4) · [ZIP drive on 97531](evidence/phase4/returnB/play.mp4) · [Previous procedural step comparison on the same route](evidence/phase4/synthetic/play.mp4).
- At matched **−24 LUFS** compare [A, synthetic](evidence/phase4/sameLevel/synthetic.wav) and [B, recorded blend](evidence/phase4/sameLevel/threshold.wav). [Gain and true peaks](evidence/phase4/sameLevel/meter.json). The films retain original levels. [Earlier Headland mono](evidence/phase3/tune08/live-mix.wav) is a different run.
- [Boots isolated](evidence/phase4/contact07/live-mix.wav) · [66 contact labels](evidence/phase4/contact07/contacts.csv) · [Recorded stream](Test/Assets/Resources/FieldBeds/stream.wav) · [Forest](Test/Assets/Resources/FieldBeds/forest.wav) · [Rain on roof](Test/Assets/Resources/FieldBeds/roof.wav) · [Engine under load](Test/Assets/Resources/FieldBeds/load.wav) · [Field bank](Test/Assets/Resources/FieldBeds/). Individual sources are mono. The spatial mix is stereo.
- [All film clocks, levels and PCM](evidence/phase4/stereo07/media.md) · [Full taps and event audit](evidence/phase4/events07/events.md). Pictures and stereo come from each same playthrough. Maximum absolute alignment error was 40.09 ms. The audio callback excludes device latency. The synthetic control deliberately has matching channels.

### Original camera output

| Source | PNG | Metadata |
|---|---|---|
| Shore survey | [Print](evidence/phase4/survey07/prints/20261227-115038-1618681-c3671c74.png) | [Settings](evidence/phase4/survey07/prints/20261227-115038-1618681-c3671c74.json) |
| Walking | [Print](evidence/phase4/walk07/prints/20261227-115528-5088215-49c221fb.png) | [Settings](evidence/phase4/walk07/prints/20261227-115528-5088215-49c221fb.json) |
| Northern lights | [Print](evidence/phase4/sky07/prints/20261227-115250-3745722-12f9db17.png) | [Settings](evidence/phase4/sky07/prints/20261227-115250-3745722-12f9db17.json) |
| After the main loop | [Print](evidence/phase4/trip07/prints/20261227-120343-4565583-63ff825f.png) | [Settings](evidence/phase4/trip07/prints/20261227-120343-4565583-63ff825f.json) |

## Evidence and decisions

| Question | Open |
|---|---|
| What passed or failed? | [Acceptance matrix](Reports/Phase4/Verification.md) · [Independent visual review](Reports/Phase4/VisualReview.md) · [Independent listening](Reports/Phase4/Listening.md) · [QA](Reports/Phase4/QA.md) |
| How do I reproduce a trial? | [Runner](Reports/Phase4/Runner.md) · [Launch catalogue](tools/phase4/series.json) · [Player logs and replay sources](evidence/phase4/launch-index/players.md) · [Original series audit](evidence/phase4/qualification/validation.json) |
| How did the world behave? | [Travel](Reports/Phase4/Endurance.md) · [Gates](evidence/phase4/allGates/gates.md) · [Maps](evidence/phase4/map07/lengths.md) · [Weather, wake and habitat controls](evidence/phase4/climates/table.md) · [Timing](Reports/Phase4/Performance.md) |
| What changed and what was rejected? | [Experiments](Reports/Phase4/Experiments.md) · [Road](Reports/Phase4/Road.md) · [Forest](Reports/Phase4/Silva.md) · [Light and water](Reports/Phase4/Light.md) · [Cab and body](Reports/Phase4/Coach.md) · [Animals](Reports/Phase4/Fauna.md) |
| What is real audio? | [Walking takes](Reports/Phase4/FootageAudio.md) · [Field recordings, substitutions and remaining synthesis](Reports/Phase4/Field.md). The optional Sound plugin clothing swish could not be saved after two attempts and is absent. |
| Where did it come from? | [Provenance](Reports/Phase4/Provenance.md) · [Asset register](evidence/phase4/licences03/audit.json) · [Distribution notices](Builds/Test/Phase4/AlderCopy/NOTICES.txt) · [Archive digests](evidence/phase4/Alder-Test-x64/archive.json) |
| What was protected? | [Commits, hashes and hook checks](Reports/Phase4/History.md) · [Before](evidence/phase4/start/protected.json) · [First discrepancy](evidence/phase4/finish/protection.txt) / [Restored](evidence/phase4/restored/protected.json) · [Delivery verification](evidence/phase4/seal07/verified.json) |
| Who decided? | [Invocation](GOAL_PHASE_4.md) · [Plan](Reports/Phase4/Plan.md) · [Contributors and proposed ADRs](Reports/Phase4/Decisions.md) · [Ledger](Game_Decisions.json) |

**Profile recovery.** The first comparison found Unity editor diagnostics in the old editor profile. I preserved those new files, restored the prior test XML from its verified duplicate and isolated the editor defaults. [Details and final checks](Reports/Phase4/History.md).

## Owner playtest

- [ ] Drive Alder in both views. Inspect the shoulder, wheel contact, worn gravel, drainage and edge of the paved junction.
- [ ] Cross the lodge threshold slowly in both directions. Compare mud, boards and the closed room without looking at the labels.
- [ ] Look down while stopped, striding, turning and climbing. Check boot contact, footprints, sleeve motion and door clearance.
- [ ] Stop for a minute near the falls and again by the sea. Listen for repeating birds, noisy loops, changes with direction and sustained engine tone.
- [ ] Return to a marked patch after leaving the area. Check snow and thaw. Inspect the cut behind 63817's cabin, coastal reflections, tunnel transition and nighttime visibility.
- [ ] Take a photo and start a new trip. Confirm the photo survives and the old journey's discoveries do not.

## Recommendations if Phase 5 is authorized

1. Start with the measured presentation waits, the 4.97 ms publication and repeated working-set steps. Capture OS and GPU queue timing alongside a functioning allocation tracer before committing to a renderer budget.
2. Rework the cliff and bank representation against close photographs. Start with the same 63817 and 97531 views. Require continuous perspective changes, shoulder transitions and reliable reflection fallbacks before adding more regions.
3. Align visible mud and tread with the planted sole. Test a new listener on unfamiliar takes. Prioritize longer quiet beds, real matched engine acceleration and deceleration, and less repetitive gravel.

**Stopped at Phase 4 Test.** Phase 2 Soundings remains Latest. Aesthetic acceptance, production decisions and promotion remain with the owner. No Phase 5 work, push or publication.
