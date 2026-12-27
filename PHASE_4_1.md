# Nowhere in Particular · Phase 4.1 · Fell

**Windows x64 Test** · [Launch Talus](Builds/Test/Phase41/Talus/Nowhere.exe) · [Portable ZIP](Builds/Test/Phase41/Fell-Rev2-x64.zip) · [Fresh extraction](Builds/Test/Phase41/RidgeCopy/Nowhere.exe) · [Controls](Builds/Test/Phase41/Talus/START.txt) · [Open the offline field guide](Reports/Phase41/Fell.html)

**Functional checks passed. Photorealism and strict frame timing remain below target.** All 50 Unity tests and 77 standalone runs passed. The previously failing wet two-lap drive completed in both copies with maximum deviations of 1.91 and 1.85 m against a 5 m limit. The automated driver slows earlier in rain and snow. All four winter checks found zero cactus or agave placements and all 1,332 sampled boot contacts agreed with physical support.

[Acceptance matrix](Reports/Phase41/Verification.md) · [Ordered driving gates](evidence/phase41/allGates/gates.md) · [Circuit metrics](evidence/phase41/endurance/details.md) · [Build and ZIP verification](evidence/phase41/seal09/verified.json) · [Preserved file check](evidence/phase41/finish/protection.txt) · [Hooks](evidence/phase41/endHooks/discovery.txt)

![Kestrel in Talus, including the new body, cabin, spare, dashboard, wet shoulder and snowy basin](evidence/phase41/TalusTour.jpg)

## Take a drive

Extract the **whole ZIP** or run the local executable. Start with **W**, brake with **Space**, park with **B**, change view with **V** and get out with **Q**. For the exact test route, use **F1** to enter `seed 711`, then **F7** and Alder start. The normal spawn is on road 0. The shortcut puts you on road 4. Listen for the gravel at 100 m, then stop by the lodge on the right another 1.55 km ahead. Use stereo at a comfortable level. Cross behind the truck toward the doorway with the engine off. **1** raises the camera, **X** focuses and a click prints.

[First five minutes, profile, mixer and replay instructions](Reports/Phase41/Runner.md) · [Developer command source](Test/Assets/Lab/DevConsole.cs) · [Launch catalogue](evidence/phase41/launch-index/players.md) · [Route map](evidence/phase41/map09/route-711.svg) · [Road lengths](evidence/phase41/map09/lengths.md)

## Why the car looked artificial

The older truck had flat roof blocks, sharp seams with little light roll-off, simple instruments and glazing that could disappear. Highlights did not consistently describe the surroundings. A more detailed stock mesh also had to fit existing wheels, mirrors, doors, suspension and controls. The [parallel survey](Reports/Phase41/Body.md) found no complete model that met those constraints as supplied.

The team rebuilt the [body](Reports/Phase41/Body.md), [interior](Reports/Phase41/Cab.md) and [carrier](Reports/Phase41/Porter.md) in Blender. Inspect the [hinges and bonnet](evidence/phase41/garage09/open.png), [load](evidence/phase41/garage09/rack.png), [seats](evidence/phase41/garage09/step.png), [tread](evidence/phase41/garage09/frontaxle.png) and [wet panels](evidence/phase41/garage09/rain.png). Coated paint, pane reflections, lamps, contact detail and a local reflection capture improve close views. The capture runs when stopped with the handbrake on. Motion still relies on the sky. The wheels need convincing loaded contact, the lamps need internal optical depth and road dirt should follow the wheel spray paths. [Visual review](Reports/Phase41/Visual.md) explains each limitation. Free-camera inspection angles are identified separately from driving views.

## Inspect the world at walking speed

- Compare [the earlier lodge wall](evidence/phase4/wildA/mark4.png) with [the new cutting](evidence/phase41/lodgeVista9/mark4.png). Compare [the earlier coast](evidence/phase4/wildA/mark7.png) and [the same headland](evidence/phase41/lodgeVista9/mark7.png). The tall reflection streaks are gone in that shot. [Seed 97531 before and after](evidence/phase41/TalusCoast.jpg) also shows the replacement of the hovering rock chain. The [ford](evidence/phase41/pool09/ford.png) still exposes the underlying surface boundary.
- Cacti and agave occupied dry-region slots that persisted when snow arrived. The [new planting](Reports/Phase41/Forest.md) leaves those slots empty year-round. Compare [dry basin](evidence/phase41/winter09/dry.png), [snowfall](evidence/phase41/winter09/basin.png) and [return after eviction](evidence/phase41/winter09/return.png). Repeated tree shapes and sharp snow edges remain. [The two new seeds](evidence/phase41/winterTest.jpg) also show inconsistent white patches at the wet verge on 35479.
- [Before and after at boot height](evidence/phase41/optics/TalusEdge.jpg) shows the darker shoulder. Ground sound follows the upper supporting mesh at the landing point. In the [continuous lodge film](evidence/phase41/threshold9/play.mp4), listen around **8.33 s** for mud and **14.60 s** for boards. The return reaches gravel at **31.17 s**. The lip still has a gloss discontinuity.
- For earlier matched comparisons and references, use the [Phase 3 to Phase 4 guide](Reports/Phase4/FieldGuide.html) and the [Phase 4 to Phase 4.1 guide](Reports/Phase41/Fell.html). Both use local player evidence and require the workspace evidence folders. The portable ZIP contains the game and credits.

## Listen and inspect the prints

[Drive](evidence/phase41/drive9/play.mp4) · [Six skies on foot](evidence/phase41/ramble9/play.mp4) · [Storm drive](evidence/phase41/squall9/play.mp4) · [Water turn](evidence/phase41/water9/play.mp4) · [Grade and turn](evidence/phase41/ascent9/play.mp4) · [63817 walk](evidence/phase41/returnA9/play.mp4) · [97531 drive](evidence/phase41/returnB9/play.mp4) · [Frame offsets and callback statistics](evidence/phase41/stereo09/screening.md)

[Recorded surface sweep](evidence/phase41/contact09/live-mix.wav) · [Engine before](evidence/phase41/audition/gain09/drivePrior9.wav) · [Engine after](evidence/phase41/audition/gain09/drive09.wav) · [Idle](evidence/phase41/motor/idle.wav) · [Pull](evidence/phase41/motor/pull.wav) · [Lift](evidence/phase41/motor/lift.wav) · [Environment recordings](Test/Assets/Resources/FieldBeds/) · [Earlier synthesis control](evidence/phase41/synthetic9/play.mp4) · [Listening review](Reports/Phase41/Listening.md)

The engine comparison uses separate passes with fixed loudness matching. Each film uses the continuous stereo callback of its own run. The legacy synthesis control has identical channels. Two CC0 truck recordings complement the previous field and procedural layers. The diesel cadence improves, but the steady cabin note and wind change remain audible.

| Camera original | Sidecar |
|---|---|
| [Afternoon, optional tilt-shift](evidence/phase41/walk09/prints/20261227-141935-2067928-899e8ede.png) | [19 m focus](evidence/phase41/walk09/prints/20261227-141935-2067928-899e8ede.json) |
| [Night sky](evidence/phase41/sky09/prints/20261227-141652-1557293-967d39e7.png) | [130 m focus](evidence/phase41/sky09/prints/20261227-141652-1557293-967d39e7.json) |
| [Coast after the circuit](evidence/phase41/trip09/prints/20261227-142804-3945064-e37b577e.png) | [48 m focus](evidence/phase41/trip09/prints/20261227-142804-3945064-e37b577e.json) |


## Performance

**Both modes fail the strict requirement.** Each cleared the 120 FPS average. The target allows zero intervals over 8.33 ms. No generated frames were used.

| 1440p mode | FPS | 1% low | Intervals above 8.33 ms | Worst | Streaming peak |
|---|---:|---:|---:|---:|---:|
| Native | 212.7 | 129.3 | 142 / 76,731 | 15.56 ms | 5.22 ms |
| Bilinear from 1706 × 960 | 305.3 | 147.5 | 55 / 110,132 | 27.61 ms | 3.53 ms |

Alder recorded 209 and 126 misses respectively. The scaled worst frame got worse. Native 4819 grew 158.3 MiB in resident memory. The large jump did not repeat on two diagnostic crossings. Allocation attribution is unresolved. [Measurements and investigation](Reports/Phase41/Performance.md) · [Raw frame and hardware details](evidence/phase41/timing/details.md) · [Independent review](Reports/Phase41/QA.md)

## Owner playtest

1. With the handbrake set, orbit the truck at low sun and open the panels. Drive away and judge how the reflection changes. Look especially at the lamps, panel thickness, tyre contact and splatter.
2. Walk the wet threshold. Try to identify asphalt, stone and gravel by sound alone. The listener identified nine of eleven shuffled materials and confused asphalt with stone. Check whether the engine masks the tyres at a steady speed.
3. In 63817 and 97531, inspect the lodge cliff, tree crowns and water at the coast. In 35479 and 84203, try rain and snow, leave and return. Check the edge underfoot.
4. Try 4819 in wet weather at your own speed. The revised automatic test driver reduces its target on wet or snowy approaches. The player still needs to brake early. Actual stopping distance depends on speed and surface conditions.

The next decisions for owner review are whether the fictional shape and diesel suit the game, whether to invest in loaded tyre deformation and moving reflections, and whether to prioritise a graphics capture of the scaled stall and a native memory trace before further world detail. Cliff meshes, species silhouettes, shallow-water intersection and locally consistent snow coverage still warrant focused work. No subsequent phase has begun.

[Asset register](Reports/Phase41/Provenance.md) · [Distribution credits](Builds/Test/Phase41/Talus/NOTICES.txt) · [Proposed decisions](Reports/Phase41/Decisions.md) · [Git history and failures](Reports/Phase41/History.md) · [Decision ledger](Game_Decisions.json)


## Delivery identity

Use **Talus** or **RidgeCopy**. The first Moraine archive is superseded. All changes are local. The player comes from `5f6825247c848842d72834d8aafc31bf05fce013`. [Source input fingerprint](evidence/phase41/Talus/fingerprint.txt) and [160-member portable inventory](evidence/phase41/Fell-Rev2-x64/archive.json) verify the shipped contents.

- Player input SHA-256 `e0584a4c6ed0d133a2615a6d816d72be45a0387c77be51cf8dd898b328b791ba`
- ZIP SHA-256 `467e8363f7830b61353d48d4464b714541e60c36be203fa03d5ee50a36500bef`

[Before](evidence/phase41/start/protection.txt) · [After](evidence/phase41/finish/protection.txt) · [Recovery and agent receipts](evidence/phase41/delivery/manifest.json) · [Test profile](Reports/Phase41/Runner.md) · [Offline media verification](evidence/phase41/guide10/result.json) · [Local link check](evidence/phase41/finalLinks/)

**Protection exception.** [48,396 of 48,397 earlier hashes matched](evidence/phase41/finish/discrepancy.json). Only the previous Watershed player’s diagnostic log changed. The launcher is unknown. The log was preserved. All earlier builds, evidence, saves and photographs matched.

Stopped at Phase 4.1 Test. Production approval, promotion, publishing, push and subsequent work remain with the owner.
