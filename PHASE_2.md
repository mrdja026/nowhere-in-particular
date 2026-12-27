# Nowhere in Particular · Soundings

**[Play Latest on Windows x64](Builds/Latest/Nowhere.exe)** · [Latest portable ZIP](Builds/Latest/Soundings-Windows-x64.zip) · [Play the verified extraction](Builds/Test/Phase2/Portable/Nowhere.exe) · [Browse the offline field guide](Reports/Phase2/FieldGuide.html)

**Latest · Phase 2 · Breakwater ff21779d**. After the initial handoff, the owner requested “promote it to latest, next phase goes into test”. NIP-0075 records that instruction. The [promotion audit](evidence/phase2/latest-continuity/promotion.json) matched the ZIP and 158 files against the [original player](Builds/Test/Phase2/Breakwater/Nowhere.exe) package. The [Latest launch](evidence/phase2/latest-start/checks.tsv) passed all eight checks. The unchanged player retains the Phase 2 profile and original test labelling.

Launch Nowhere.exe for a new journey. For portable use extract the entire ZIP first and leave the executable beside its data folder and libraries. The field guide uses local captures outside the ZIP. [Watch the restored crossing](evidence/phase2/crossing-movie/Crossing.mp4) in a silent 17.8-second player recording.

![Silver Inlet from the driving seat](evidence/phase2/survey07/wheel.png)

## First drive

From PowerShell in this repository, start in Silver Inlet with a reproducible landscape.

```powershell
& ".\Builds\Latest\Nowhere.exe" -nipSeed 711
```

1. Adjust the seat with **Tab**. Look down with **C** and try a switch. **F** returns your eyes to the road. Hold **W** for a moment while the driver reaches for the parking brake.
2. Keep straight at the first fork, about 62 m from the bay. Cross the water and listen for the joints and the change in the motor sound inside the tunnel. Follow the pale roads back around the four islands for **5.19 km**.
3. Return by the gold roads for a **10.19 km** circuit. Slow before the snowy descent. Look at a structure from nearby to remember it. Pull over, set **B**, step out with **Q** and explore. Find the place again with **Z**. There is no required stop.
4. Change the seed to **712** for snow, **715** for a mountain start, **1823** for desert or **4819** for the coast. A fresh journey clears the car state, lamp and discovered places. Photographs retain their original journey metadata.

[Road maps, distances, coverage and photographic examples](Reports/Phase2/Archipelago.md) · [Receiver and discovery rules](Reports/Phase2/Chart.md) · [Road engineering](Reports/Phase2/Civil.md) · [Planting and landscape](Reports/Phase2/Botany.md)

## Controls

| Activity | Controls |
|---|---|
| Drive or walk | WASD, Space to brake, B for the handbrake after initial release, Q to leave or return, R for road recovery |
| View | Hold right mouse to look, F to centre, V for chase view, C for the dash, Tab for seat distance, height, tilt and field of view |
| Operate | Click or E at a control. I ignition, H lamps, J wipers, K radio, N horn, L differential lock, M transmission, brackets to shift |
| Navigate | P to study the receiver, O for scale, Y for orientation, Z for discovered places, F to look forward |
| Photograph | 1 to raise or lower the camera, wheel to zoom, X for focus, comma and period to fine-tune, minus and plus for exposure, Y for optional print tilt-shift, click to expose |
| Other | 2 wrench, 3 fuel can, G weather, T time, U display, Esc for last print, quality, new journey or quit, F1 for developer tools |

[Packaged controls](tools/phase2/START.txt) · [Commands, test scenarios, complete crossing, lap and replay instructions](Reports/Phase2/Runner.md) · [Example scenario](evidence/phase2/native711/scenario.json)

Personal test photographs go to `%USERPROFILE%\AppData\LocalLow\NIPLab\NowherePhaseTwoTest\Soundings\Prints`. Automated rides use separate folders. The viewer shows the last print. The full album remains outside this phase.

## What was verified

- **Functional checks passed.** 19 Edit Mode and 10 Play Mode tests passed. The [package audit](evidence/phase2/final-validation/validation.json) covered 27 Windows runs, 243 gameplay assertions, 82 original images and two byte-identical reopened prints. All 158 runtime files matched the ZIP and fresh extraction. Six earlier artifact hashes matched.
- **The return routes passed.** Four accelerated drives under normal wheel physics covered 30.96 km in both directions without teleporting after setup. All 68 gates were reached, with four wheels supported throughout the 157,818 samples. The [original driving and grip methods](Reports/Phase2/Regression.md) are unchanged.
- **The strict native performance gate failed.** At 2560 × 1440, native averaged 368.8 FPS with one 15.38 ms frame. Bilinear scaling from 1706 × 960 averaged 556.0 FPS and passed with zero frames above 8.33 ms. No frame generation. Separate stress drives recorded a 17.27 ms interval and one 4.32 ms streaming call against a 4 ms budget. Fresh replays did not reproduce the spikes. The cause remains unresolved.
- **Scale and finish remain limited.** This region has four islands and a fixed connection pattern. Seeds change ridges, alignments and placements. Distant terrain and roads stay resident while close terrain streams. At 15 m/s major subjects average about 2.8 minutes apart on the passes, short of the 5–15 minute design. One lodge has a furnished interior. Distant vegetation changes, regular waterfall foam, a suspended-looking rock, occasional hand occlusion and a tonal engine remain visible or audible.

[Acceptance matrix](Reports/Phase2/Verification.md) · [Unity test coverage](Reports/Phase2/QA.md) · [Failures and corrections](Reports/Phase2/Regression.md) · [Independent package checks](Reports/Phase2/Validation.md)

[Benchmark and baseline comparison](Reports/Phase2/Performance.md) · [Measurement definitions](Reports/Phase2/Metrics.md) · [Raw evidence index](Reports/Phase2/Evidence.md) · [All four circuits](evidence/phase2/endurance/table.md) · [Crossing intervals](evidence/phase2/profile-detail/crossings.csv)

[Independent visual review](Reports/Phase2/VisualReview.md) · [Independent listening review](Reports/Phase2/AudioReview.md) · [Sound design](Reports/Phase2/Sound.md) · [Assets, references and licences](Reports/Phase2/Provenance.md)

## Continuity and release boundary

[Recovery and initial gates](Reports/Phase2/Protocol.md) · [Live receipts and checkpoint audit](evidence/phase2/thread-final/manifest.json) · [Final hook checks](evidence/phase2/thread-final/checks.txt) · [Decision ledger](Game_Decisions.json) · [Six proposed ADRs](Reports/Phase2/Decisions.md)

[Source revision, intermediate commits and package hashes](Reports/Phase2/History.md) · [Full local history and closing revision](evidence/phase2/thread-final/history.txt) · [ZIP inventory](evidence/phase2/Soundings-Windows-x64/archive.json)

The new conversation received automatic startup context and real agent returns. Both parent compactions and two specialist pairs were checked. No trust changes or restarts. The player and raw evidence remain local to this workspace. All commits are local.

## Owner playtest

- [ ] Set a comfortable eye height and try the mirrors, lever, GPS keys and free look while parked.
- [ ] Drive across a bridge and out through the tunnel. Check frame pacing, distant foliage, sound and whether the fork is readable before turning.
- [ ] Take an alpine pass after dark. Check grip, weather visibility, receiver contrast and steering.
- [ ] Discover a place without using a test command. Walk in, change the light and return after visiting another island.
- [ ] Take a photograph, start a fresh journey and check the last print and empty place list.

**Recommendations for a separately authorized phase.** Test longer quiet stretches before increasing landmark density. Compare far vegetation treatments in motion at the same crossings. Investigate rare frame misses with an OS scheduling trace and a single long run. Review hand visibility and the mix in the driving seat before choosing receiver placement or recording new audio.

**Phase 2 is now Latest.** The next phase belongs in Test. Stable remains untouched. No push, production approval or Phase 3 implementation.
