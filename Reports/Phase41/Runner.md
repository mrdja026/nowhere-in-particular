# A first drive in Fell

[Playable Windows x64 Test](../../Builds/Test/Phase41/Moraine/Nowhere.exe) · [Extracted Test](../../Builds/Test/Phase41/FellCopy/Nowhere.exe) · [Portable ZIP](../../Builds/Test/Phase41/Fell-Test-x64.zip) · [Controls](../../Builds/Test/Phase41/Moraine/START.txt) · [Pictures, films and stereo](Fell.html)

Run one player at a time. For the ZIP, extract the entire folder first. An ordinary launch starts a fresh trip, parked with the brake on. To reproduce the forest start, use this command from the nested project root.

```powershell
.\Builds\Test\Phase41\Moraine\Nowhere.exe -nipSeed 711
```

## First five minutes

1. Stay parked. Look down with **C** and check the dials. Use **V** for the chase camera. Step out with **Q**. Walk around the spare wheel, check the strap over the duffel and try the doors, boot and bonnet with **E** or a click. The local reflection takes a moment to update after applying the handbrake. Close the panels and return with **Q**.
2. Press **F7**, choose Alder start and close **F7**. The ordinary 711 spawn is on road 0. This shortcut starts the measured drive on road 4. Release the initial brake with **W**. Give the driver a moment to operate it. Use **WASD** to drive. Listen at about 100 m for asphalt giving way to gravel. Follow road 4 to the cabin on the right, roughly another 1.55 km. **Space** brakes. Use **B** to park. For a shortcut use **F7**, choose Alder lodge, then close **F7**.
3. Turn the engine off with **I**. In **F1**, enter `weather rain` and `advance 45` separately. Click Run each time. Dismiss **F1**, exit, hold the right mouse button and look at your boots. Cross behind the truck toward the cabin. Listen for gravel, mud and planks at each step. Stand clear of the swing and use **E** inside, aiming away from the light switch. Open the door again to leave.
4. Turn toward the waterfall. **1** raises the camera, the wheel changes zoom and **X** focuses. Click to expose. **Esc** shows the last print. Personal photographs and sidecars live under `%USERPROFILE%\AppData\LocalLow\NIPLab\NowherePhaseFourOneTest\Fell\Prints`. They outlive the trip. The automated runner redirects its own album. The Test identifier is `org.niplab.phasefourone.test`.
5. For the snow check, use `weather snow`, `temp -7` and `advance 50`. Look back at the footprints. Try **J** for wipers, **H** for lamps. Drive the gold GPS roads at lower speed when wet. Use **R** to recover if needed. This is a finite four-island test with no objectives.

## Developer panel

**F1** accepts one command per invocation. Relocations and test suites can interrupt a trip. Save any prints first. The [command list for Alder](../Phase4/Runner.md) describes the inherited shortcuts. One developer panel replay hint still points to the previous runner. Use the Phase 4.1 path below.

| Purpose | Commands |
|---|---|
| Select a world | `seed 711`, `seed 1823`, `seed 4819`. For the lodge and coast comparison use `seed 63817`. Other review seeds include 97531, 35479 and 84203. |
| Inspect | `alder start`, `alder bend`, `alder lodge`, `alder lookout`, `alder dirt`, `pilot 12`, `pilot 0`. F2 and F5 show the last contact and graphics information. F6 toggles the free camera. F8 saves a diagnostic image. |
| Listen | Use headphones or two speakers at a comfortable level. `mix boots`, `mix field`, `mix legacy` isolate sounds. `mix all` restores normal playback. Compare `pace 0.9` and `pace 1.42`. |
| Change conditions | `weather clear`, `time 18`, `soil 0 0.92 0.62`, `coat 0.78 0.85 0.65`, `climate auto`. |
| Reproduce tests | `run garage`, `run winter`, `run stride`, `run passage`. Use a separate launch for a recorded run. |

## Reproduce from PowerShell

Use [ride.ps1](../../tools/phase41/ride.ps1) at the nested project root. The first argument is a build folder and the second a **new** evidence folder. A replay uses prior settings and fresh simulation. Exact frame timing, contact clocks and pixels vary.

```powershell
.\tools\phase41\ride.ps1 Moraine ownerSnow winter 1920 1080 711
.\tools\phase41\ride.ps1 FellCopy ownerTruck garage 2560 1440 35479
.\tools\phase41\ride.ps1 FellCopy ownerWet -Replay double08
.\tools\phase41\ride.ps1 FellCopy ownerPrint -Replay returnprint08
```

[Series](../../tools/phase41/series.json) lists 77 launches in five groups. Execution order was safety, journeys, profiles, extra and external. Profiles are the six scored runs on the original crossing. Extra reuses 4819, adds an Alder pair and the wet two-lap stress run. External runs use the unpacked ZIP, including restarts with isolated copies of saved PNG and JSON pairs. [Launch catalogue](../../evidence/phase41/launch-index/players.md) links the actual command settings, logs, PCM and checks. The controlled [fault test](../../tools/phase41/faults.ps1) is separate and expects two nonzero exits. The no-trial launches use [plain.ps1](../../tools/phase41/plain.ps1). Neither chooses a journey seed.

The runner stores files beneath `evidence/phase41/<run>`. Do not reuse names. For a new source build the [builder](../../tools/phase41/build.ps1) accepts a fresh name and `-Tests`. The [packager](../../tools/phase41/package.py) requires a build that has never been packaged and fresh ZIP and extraction names. The delivered copies are already complete.
