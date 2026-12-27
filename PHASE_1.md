# Nowhere in Particular • Silver Inlet

**Phase 1 Windows x64 test build** · [Play](Builds/Test/Phase1/Nowhere.exe) · [Portable ZIP](Builds/Test/Phase1/Silver-Inlet-Windows-x64.zip) · [Compare the two phases](Phase-1.html) · [All controls](tools/phase1/START.txt)

![Kestrel driver's view](evidence/phase1/journey/wheel.png)

## First drive

The truck starts with the engine running. Use **Tab** to set seat distance, eye height, tilt and field of view while watching the road. Press **C** to move the right hand down and see the centre controls. Click the ignition, transmission, lamps or other switches. A hand reaches to the selected part before it responds. Press **C** again to face the road. Hold right mouse to look freely and **F** to recenter. The left stalk operates the high beams.

Use **WASD** to drive and **Space** to brake. Cross the inlet and tunnel, then look for a gravel fork on the right after the station. Stop at the lake. **Q** gets you out at rest and back in beside the truck. Click the handles to inspect both doors, bonnet and rear gate. Walk into the lodge or head towards the bench. Use **1** to raise the camera, wheel to zoom, **X** to focus and click to export. **Esc** opens the guide and the newest print. **G** changes weather and **T** advances time. There is no score, quest or destination.

The test-only player stores photos and JSON in `%USERPROFILE%\AppData\LocalLow\NIPLab\NowherePhaseOneTest\Silver Inlet\Prints`. A new journey resets the vehicle and geography. Seat adjustments apply for the running session. Keep the data and runtime folders alongside the executable. Extract the ZIP before playing.

## Acceptance record

| Requirement | Observed result and local evidence |
|---|---|
| Preserve driving | [Wheel solver](Test/Assets/Lab/Chassis.cs) retained. Phase 0 executable and NIP.dll match the [pre-development hashes](evidence/phase1/baseline.json). [Unity Play Mode](evidence/phase1/candidate/PlayMode.xml) includes the original scenes, actual driving, weather and grip. |
| Forest island | One seeded, finite landmass with coastal road, bridge, tunnel, station, gravel fork, lodge, lake and falls. [Island study](Reports/Land1.md) and [overlook](evidence/phase1/journey/inlet.png). The route layout is authored with seeded variation. |
| Driver and controls | [41 player checks](evidence/phase1/journey/checks.tsv) include 12 contacts at both 33 and 69 cm, plus four panel hinges. [Glove contact](evidence/phase1/journey/reach.png), [cockpit](evidence/phase1/journey/controls.png), [seat](evidence/phase1/journey/adjust.png), [glovebox](evidence/phase1/journey/locker.png) and [bonnet](evidence/phase1/journey/panels.png). |
| Camera and walking | Play Mode walks a capsule through the doorway and tests a solid jamb. Standalone exports [PNG](evidence/phase1/journey/prints/20261227-060956-2678615-38002bd2.png) and [metadata](evidence/phase1/journey/prints/20261227-060956-2678615-38002bd2.json). A second process [reopened the image and regenerated seeds](evidence/phase1/restart/checks.tsv). |
| Weather | [Rain](evidence/phase1/journey/rain.png), [snow](evidence/phase1/journey/snow.png), [night](evidence/phase1/journey/night.png). Wipers sweep a field of drops, while precipitation affects the surface model. |
| Visual and audio review | [Visual findings and revisions](Reports/Phase1/VisualReview.md), [listening and measurement](Reports/Phase1/AudioReview.md), [provenance](Reports/Phase1/Provenance.md). Revisions addressed opaque foliage, switch visibility, mirrors, nighttime lighting, the obscured falls, tunnel intrusion and wiper tone. |
| Reproduction | [Protocol](Reports/Phase1/Protocol.md), [verification](Reports/Phase1/Verification.md), [frame results](evidence/phase1/benchmark.json), [archive inventory](evidence/phase1/archive.json), [Edit Mode](evidence/phase1/candidate/EditMode.xml). |
| Governance | [Recommendations](Reports/Phase1/Decisions.md), [ledger](Game_Decisions.json), [manual status](.codex/memory/state.json). The parent project reports the four approved hooks enabled. No live checkpoint was observed during execution. |

## Known limits

The shoulders advance on long reaches and fingers press the gear and parking levers without fully grasping them. The driver model covers the in-car arms and hands. The beam stalk can sit behind the cuff. Mirrors use a shared feed. The waterfall still shows some seams, rock texture stretches on steep faces and rain beads can appear dark. The engine remains synthetic at steady speed and the receiver plays static. The latest-print viewer is the extent of album browsing. These test results do not cover every seat, steering angle, seed or device.

The build is ready for owner playtesting. No production architecture decision, promotion, asset approval, Phase 2 or change to stable/latest is included.
