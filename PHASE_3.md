# Nowhere in Particular · Phase 3 · Environmental Depth

**Rime · Headland e80893c5 · Windows x64 · Test only**

[Launch the player](Builds/Test/Phase3/Headland/Nowhere.exe) &nbsp; · &nbsp; [Portable ZIP](Builds/Test/Phase3/Rime-Test-x64.zip) &nbsp; · &nbsp; [Launch the verified fresh extraction](Builds/Test/Phase3/FieldCopy/Nowhere.exe)

[Watch the 26-second film](evidence/phase3/screen08/Rime-field-notes.mp4) &nbsp; · &nbsp; [Open the offline field guide](Reports/Phase3/FieldGuide.html) &nbsp; · &nbsp; [Controls and test commands](Reports/Phase3/Runner.md) &nbsp; · &nbsp; [Acceptance matrix](Reports/Phase3/Verification.md)

**The walking body is visible.** Stop, press **Q**, hold the right mouse button and look down. At rest you can see the laces, legs, jacket and both hands. Step forward and turn to see the opposite arm swing and the prints behind you. Return within 3.7 m and press Q to get back in.

![Boots, trousers, coat and hands from the player's viewpoint](evidence/phase3/snow08/boots.png)

## Play

Extract the entire ZIP into a new folder or open either local executable above. Keep all files together. No installation required. The direct build and extracted package share the separate Phase 3 profile. A normal launch starts a fresh journey. For the captured start, run `.\Nowhere.exe -nipSeed 711` inside the player directory in PowerShell. Allow time for the region to load.

WASD drives or walks. The first pedal releases the initial brake. Space brakes, B parks, C studies the dash, Tab adjusts the seat, V changes driving view, F recentres, P focuses the GPS and R recovers. Use E or click for controls. G cycles weather, T advances time and J operates wipers. Press 1 for the camera, use the wheel for zoom, X for focus, Y for print tilt-shift and click to export. Esc opens the guide. [Complete control list and album location](Reports/Phase3/Runner.md) · [Plain-text launch sheet](Builds/Test/Phase3/FieldCopy/START.txt).

### Choose a journey

| Start | Suggested trip |
|---|---|
| [711 · Silver Inlet](evidence/phase3/network/route-711.svg) | Follow the first gold branch for the forest lodge, lake and falls. The straight paved option reaches the bridge and tunnel. |
| 712 · Rime Sound, or 715 · mountain verge | Take the snowy pass by the observatory. At night leave the vehicle and face north. |
| [1823 · Red Basin](evidence/phase3/network/route-1823.svg) | Take road 6 through the basin. Look for the wind pump, then try the same track in rain. |
| [4819 · Cape Dory](evidence/phase3/network/route-4819.svg) | Follow road 7 to the coastal light and return along the strait. |

The maps are optional test aids. The in-car map withholds unobserved places. There are four connected islands and eight roads. On 711 the main circuit grew from 5.19 to 10.37 km and the route taking every pass grew from 10.19 to 19.82 km. The landmark spacing on those passes is about 5½ minutes at 15 m/s. The world is finite. [Measured network, biome lengths and cadence](evidence/phase3/network/lengths.md).

## Try the new systems

Use **F1** to enter one command at a time and click Run. Close the panel before walking or driving. A scripted trial resets the current journey. [Scenario and replay instructions](Reports/Phase3/Runner.md) · [Live command catalogue](evidence/phase3/survey08/catalogue.json) · [PowerShell runner](tools/phase3/ride.ps1).

| Demonstration | Reproduce it | Actual evidence |
|---|---|---|
| Leave tracks | Start 711. Enter `weather snow`, `temp -8`, `advance 48`, `weather clear`, `temp -7`. Walk away from the car across the shoulder. Turn around. | [Stride](evidence/phase3/snow08/stride.png) · [trail](evidence/phase3/snow08/prints.png) · [after unload and return](evidence/phase3/snow08/return.png) |
| Melt, mud and water | `run depth` reproduces the full pressure, thaw and drying sequence. `run ab` compares runoff, trees and water, then exercises the ford. | [Tyres](evidence/phase3/snow08/ruts.png) · [wading](evidence/phase3/tide08/wade.png) · [ford](evidence/phase3/tide08/ford.png) · [comparisons](evidence/phase3/env08/table.md) |
| Cold start | `weather snow`, `temp -7`, `coat 0.78 0.85 0.65`. Use J, inspect the car outside, then drive. `run glass` compares clearing and tests cold shedding and warm rinse. | [Exterior](evidence/phase3/glass08/snowcoat.png) · [before](evidence/phase3/glass08/fine-ice.png) · [wiped](evidence/phase3/glass08/fine-clear.png) · [rinse](evidence/phase3/glass08/wash.png) |
| Watch wildlife | `route 4 240`, `wildlife deer`, `wildlife watch`, `wildlife alert`. Restore with `mode drive`, `wildlife auto`. Use `run wild` for both approach tests. | [Roe](evidence/phase3/roe08/deer.png) · [hare](evidence/phase3/roe08/hare.png) · [gull](evidence/phase3/roe08/gull.png) · [flight](evidence/phase3/roe08/walk-away.png) |
| Photograph the sky | `island 1`, `weather clear`, `time 23`, `rare aurora`. Look up to the north. Restore `rare auto`. `run sky` exercises all five and a forecast-selected print. | [Aurora](evidence/phase3/sky08/aurora.png) · [meteors](evidence/phase3/sky08/meteor.png) · [rainbow](evidence/phase3/sky08/rainbow.png) · [lenticular](evidence/phase3/sky08/lenticular.png) · [halo](evidence/phase3/sky08/halo.png) |

![A low rainbow across the crossing](evidence/phase3/sky08/rainbow.png)

### Film, prints and sound

* [Chapter-cut film with player sound](evidence/phase3/screen08/Rime-field-notes.mp4), [silent 780-frame master](evidence/phase3/feature08/Rime.mp4), [edit record](evidence/phase3/screen08/edit.json). Separate runs from the same build and seed were aligned by chapter. This film uses staged locations. The continuous drives have their own logs.
* [Unedited player audio](evidence/phase3/tune08/live-mix.wav) and [cue times](evidence/phase3/tune08/cue.csv). Listen for the boots at 1.26 s, blades at 7.25 s, rain at 10.28 s, wildlife at 13.80 s, bridge at 17.37 s, falls at 28.94 s and surf at 36.93 s.
* Four actual exported photos show [the falls](evidence/phase3/survey08/prints/20261227-101907-3067300-68a20555.png), [Red Basin in tilt-shift](evidence/phase3/walk08/prints/20261227-101831-6690381-26863ed7.png), [a forecast-selected aurora](evidence/phase3/sky08/prints/20261227-101738-2504363-01ef1526.png) and [the coastal stop after the circuit](evidence/phase3/trip08/prints/20261227-102314-5060852-cc665a16.png).
* Compare the [Phase 2 falls](evidence/phase2/survey07/finder.png) with [Rime](evidence/phase3/survey08/finder.png), [previous cockpit](evidence/phase2/survey07/wheel.png) with [revised gloves and dash](evidence/phase3/survey08/wheel.png), and [earlier coastline](evidence/phase2/survey07/rise7.png) with [Cape Dory](evidence/phase3/survey08/rise7.png). Seed 711 is shared. Camera and geography change. Use the divider in the [field guide](Reports/Phase3/FieldGuide.html).

## Qualification

**PASS for functional tests.** [22 Edit Mode](evidence/phase3/Headland/EditMode.xml), [11 Play Mode](evidence/phase3/Headland/PlayMode.xml) and [468 assertions across 37 Windows launches](evidence/phase3/player-index/players.md). Six [continuous circuits](evidence/phase3/gates/gates.md) covered 91.55 km with changing weather and no rescue or teleport after placement. The [fresh extraction](evidence/phase3/Rime-Test-x64/archive.json) matched all 158 payload files. Headland was built at `a32b0fb`. ZIP SHA-256 `73e0fb198a7dd8c5f7dac752b4655524a044187ef148e786438d98e27315e4a1`.

**FAIL for strict 120 FPS in both modes.** At 2560 × 1440, native averaged 331.3 FPS with a 212.9 FPS 1% low. Bilinear upscaling averaged 479.9 with a 267.9 FPS 1% low. Each had two intervals over 8.33 ms. A native working-set increase of 155.95 MiB also crossed the investigation threshold. Main-thread streaming stayed below 4 ms in the measured crossings and circuits. [Performance and diagnostic repeats](Reports/Phase3/Performance.md) · [Six primary traces](evidence/phase3/profile-detail/details.md) · [Endurance traces](evidence/phase3/stress-detail/details.md).

The [fault history](Reports/Phase3/Regression.md) retains the original failed detector. The corrected probe distinguished the bank 17 cm below the road from the disabled deck, verified a second open-water gap, restored support and [drove across](evidence/phase3/repair08/Crossing.mp4). [Fresh extraction replay](evidence/phase3/replay08/checks.tsv).

### Known limits

* Soil deformation is visible geometry over stable wheel support. Snow and water are normalized in 96 m cells. Runoff, puddles, the channel, wake contacts, angular ice sectors and shedding are approximations. Old impressions can be replaced in very busy patches. Snow boundaries and parallel tyre bands remain visible.
* The sky uses directional effects. The unusual cloud stack is regular. Near-water foam can look sharply cut. Some foliage transitions, repetition, angular coast edges and close-range rock contacts still merit inspection. The connected region has no endless continuation or hour-long biome.
* Three species use local movement and distance scheduling. Individuals recycle outside the neighbourhood. The deer alarm can sound like a knock. Walking sounds like a brisk jog. The first reel frames blur. The sampled exit clears the door, with tight spaces and turning on steep ground still open for human review.
* The album previews the latest photo. Original PNGs and JSON remain available. Human comfort testing and other hardware are **NOT RUN**. The Unity MCP path was **BLOCKED** in this session. Unity CLI and the real player supplied the test evidence.

## Owner playtest

- [ ] Check door clearance, sole planting, jacket and arm framing while looking down, turning, walking uphill and returning to the cockpit.
- [ ] Compare cold, wet and dry grip, the trail after a detour, the wiper arc from both sides and visibility through a tunnel at night.
- [ ] Try both seat extremes, mirrors, the parking lever, switch targets, GPS and the three map functions.
- [ ] Observe a landmark without a test override. Enter the lodge, change the light, leave and return. Watch for animals moving through ground or trunks.
- [ ] Make a print, begin a fresh journey and check the old photo and its sidecar. Listen for abrupt changes at the shore and bridge.
- [ ] Compare native and scaled modes in motion. Decide whether the frame-time misses, water, gait and sound are acceptable for another test round.

## Records and recommendations

[Acceptance and endurance](Reports/Phase3/Verification.md) · [Performance](Reports/Phase3/Performance.md) · [All player runs](evidence/phase3/player-index/players.md) · [Benchmark protocol](Reports/Phase3/Protocol.md) · [Regression record](Reports/Phase3/Regression.md) · [Visual review](Reports/Phase3/VisualReview.md) · [Audio review](Reports/Phase3/AudioReview.md) · [Asset provenance and licences](Reports/Phase3/Provenance.md) · [Proposed decisions](Reports/Phase3/Decisions.md) · [Git history, hashes, hook and checkpoint verification](Reports/Phase3/History.md) · [ZIP and payload digests](evidence/phase3/Rime-Test-x64/archive.json) · [Protection audit](evidence/phase3/finish/protected.json).

For a future owner-authorized Phase 4, first capture GPU and presentation traces around the isolated slow frames. Check repeated traversal on a second machine. Then test local refinement of wet soil, tread edges and shallow-water blending at a few high-visibility sites before adding more geography. Compare on-foot turns at the doors, wildlife contact on slopes and less regular calls against the existing clips. Keep the longer discovery intervals as a regression case if the region expands.

**Stopped at Phase 3 Test.** Latest remains the owner's Phase 2 build ff21779d. Stable was untouched. No production approval, promotion, push, distribution or Phase 4 work.
