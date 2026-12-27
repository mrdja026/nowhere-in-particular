# Rime • field manual

[Play](../../Builds/Test/Phase3/Headland/Nowhere.exe) · [Portable package](../../Builds/Test/Phase3/Rime-Test-x64.zip) · [Captured catalogue](../../evidence/phase3/survey08/catalogue.json) · [Trial harness](../../tools/phase3/ride.ps1)

## Starting a journey

Keep the whole directory together. For a ZIP, extract to a new folder first. Launch Nowhere.exe on Windows x64. A normal start chooses a random journey. To reproduce Silver Inlet, run `.\Nowhere.exe -nipSeed 711` in PowerShell inside the player folder. The first view takes a few seconds while Unity sets up HDRP, the islands and the first terrain window. On this test profile, look in `%USERPROFILE%\AppData\LocalLow\NIPLab\NowherePhaseThreeTest\Rime\Prints` for the original PNGs and JSON. Keep the pairs together. A new journey discards discoveries, switches, tracks, weather and vehicle state. The on-screen album previews the most recent print.

### First five minutes

1. With the car stopped press **Q**. Hold the right mouse button and look straight down. Take a few steps and turn. The coat hem, buttons, hands, trousers and boots follow the walker. Press F to level the view.
2. Step within 3.7 m of the car and press Q again. Press **C** to look at the dash. Click the controls, or use the keys below. Let the hand finish reaching. Press F, then W to move off. The first pedal action releases the parking brake.
3. Follow the paved road across the red bridge. Use P to study the map when stationary. The map shows roads before landmarks. Keep the view on an interesting structure to learn its name. There is no destination prompt.
4. Try the gold spur at the fork for the longer forest route. Stop beside the lodge, walk across the road and look down towards the falls. Use 1 to lift the camera. Change focus and exposure, then click to print.

### Complete player controls

| Input | Use |
|---|---|
| W S, A D, Space | Accelerate and reverse, steer, brake. WASD walks on foot. |
| Right mouse held and mouse motion, F or Home | Look around and recenter. F levels pitch while walking. |
| V, C, left Shift, wheel | Toggle cockpit or chase view, study the controls, lean left in the cab, adjust driving FOV. |
| Tab | Seat panel. Distance 33–69 cm, eye height 154–171 cm, downward tilt 0–27°, FOV 48–88°. |
| E or left mouse | Use the selected control, latch, lamp switch or held tool. With right mouse held, aim at screen centre. Wait for reach and release. |
| B I H J K N | Parking brake, ignition, lamps, wipers, radio switch and horn. Use the separate high-beam control by hand. The radio is a test effect. |
| M, [ and ], L | Toggle manual, gear down or up, toggle differential lock. |
| P O Y Z | Study the GPS, change scale, change orientation and consult observed places. Map keys have a different scope from photo keys. |
| Q, R | Step out below 1 m/s or return nearby. R restores the car to the nearest road, including after submersion. Check brake and ignition. |
| 1, mouse wheel, X | Toggle camera, zoom and focus on the aimed surface. |
| Comma and period, minus and equals, Y | Hold to fine-tune focus, adjust exposure and toggle miniature blur on the exported print. E or left click takes the photograph. |
| 2, 3 | Toggle wrench and emergency fuel can respectively. Use beside the car. |
| G, T, U | Cycle clear, rain, snow and fog, advance six hours, toggle HUD. A day passes in 30 real minutes at the normal rate. |
| Esc | Guide, last print, quality, fresh journey or quit. Close the seat panel first. |

### Reproducible locations

Use **F1**, enter a single command and click Run. Close the panel to drive. F2–F5 expose world, vehicle, weather and rendering. F6 detaches the camera. F7 shows scenarios, F8 captures, F9 profiles and F10 shows replay. In free view hold right mouse to look, use WASD, Space and left Ctrl for elevation and left Shift for speed. V returns to the driver. F1 trials reset the current journey. They write separate Diagnostics folders. Automated suites have their own print directories.

| Place | Directions |
|---|---|
| Silver Inlet | Seed 711 starts near the pump. `site lake` places the car on the pass between the lodge and the plunge pool. |
| Rime Sound | `island 1` visits the snow pass. `route 1 10` starts at the bridge approach. Follow the main through the tunnel. |
| Red Basin | `island 2` for a dry spur and wind pump. `route 6 240` for a muddy drive after rain. |
| Cape Dory | `island 3` visits the headland and light. Turn out to sea, then take the return road home. |
| Mountain shoulder | `biome mountain` searches for a high roadside start. Also try forest, snow, desert and coast. |

The route graph uses roads 0–3 around the ring. At 352 m into each main road there is a branch, numbered 4–7. It rejoins 352 m before the end of that road. Follow the junction markings and slow before sharp turns. Use seeds 1823 and 4819 to vary terrain and the bends between crossings. All four islands share one regional origin.

### Field experiments

Use each row from a fresh parked journey. Issue commands left to right. Developer teleports and forced weather are for inspection. A genuine journey never requires them.

| Experiment | Commands and what to observe |
|---|---|
| Print trail | `seed 711`, `weather snow`, `temp -8`, `advance 48`, `weather clear`, `temp -7`. Step out and walk away from the road. Return to the car, use `island 2` and `island 0`, then look again. `temp 18`, `advance 24` thaws snow. `temp 30`, `advance 600` speeds erosion. |
| Peat and runoff | `route 4 240`, `weather rain`, `temp 14`, `advance 40`, `soil 0 0.92 0.62`. Drive. Try `hydrology local` or `hydrology routed` before a new storm. `rut 0.4` sets the local scalar. Only motion makes a physical trace. |
| Ice and blades | `weather snow`, `temp -7`, `coat 0.78 0.85 0.65`. Toggle J. Compare `glass coarse` and `glass fine`. Use `weather clear`, `temp -8` and drive to shed snow. Try `weather rain`, `temp 15`, `advance 16` to wash it off. |
| Wildlife | `route 4 240`, `wildlife deer`, `wildlife watch`, then `wildlife alert`. Other actions are hare, gull, dense, auto and off. Use `mode drive` after watching. Dense is a scheduling stress case. |
| Night sky | `island 1`, `weather clear`, `time 23`, `rare aurora`. Look up to the north. Try `rare meteor`. Switch back with `rare auto`. |
| Day sky | Clear the sky, then try `time 17.7` with `rare rainbow` away from the sun, `time 11` and `rare halo` towards the sun or `time 16.6` and `rare lenticular` to the north. |
| Clock | `rate 0` freezes weather progression, `rate 1` resumes it. Use `advance 60` to step the environmental clock, `climate auto` for local temperatures. Wind, cloud, precip, snow, mud, wet, time and temp have scalar controls. |
| Inspection | `inspect`, `regenerate`, `survey`, `overlays on`, `canopy off`, `canopy on`, `tile -3 -8 unload`. Nearby safety tiles stay resident. Gaps refill automatically. |
| Driver | `seat 52 164 11 65`, `press horn`, `gps map`, `press scale`, `gps drive`, `discovery 2 show`, `discovery 2 hide`, `roll`, `recover`. Use the position from inspect with `spawn x y z` or `teleport x y z` in metres. |
| Camera | `mode walk`, `look 0 86`, `zoom 42`, `focus 18`, `exposure 1`, `capture`. Use `camera x y z pitch yaw fov` for a positioned inspection. F8 and diagnostic captures are separate from a camera print. |
| Quality | `preset cinematic native`, `preset performance upscaled`. The benchmark enforces cinematic quality and the requested resolution mode. |

### PowerShell runner

At the nested Git root, use a fresh name for every run. These commands create evidence under evidence/phase3 and never use a personal album.

```powershell
./tools/phase3/ride.ps1 Headland ownerLap loop -Width 1920 -Height 1080
./tools/phase3/ride.ps1 FieldCopy ownerAgain -Replay ownerLap
./tools/phase3/ride.ps1 FieldCopy ownerPrint restart -PrintSource ownerLap -Seed 1823
./tools/phase3/ride.ps1 Headland ownerSnow depth -Width 1920 -Height 1080
./tools/phase3/ride.ps1 Headland ownerCross cross -Seed 711 -Scaled
```

[ride.ps1](../../tools/phase3/ride.ps1) accepts park, field, views, survey, brake, fault, video, restart, depth or body, glass, wild, sky, ab, soak, film, listen, upload, sound, cross, loop, reverse, passes and backroads. Use `-Atomic` for one-frame tile publication, `-Sync` for main-thread generation, `-OldMix` for the comparison mixer and `-NoCounters` to isolate overhead from the Windows sampling job. A replay copies scenario parameters into a fresh process with a fresh journey ID. It repeats the route and assertions. Frame scheduling and pixels may vary.

For a new local build run `./tools/phase3/build.ps1 NewLocalName -Tests`. The CLI builds and runs Edit Mode and actual Play Mode. `-OnlyTests` omits the player. After testing a fresh build, `python -B tools/phase3/package.py NewLocalName NewArchive FreshCopy` writes its readme once, checks all CRCs and compares SHA-256 across source and extraction. See [protocol](Protocol.md) for build requirements and [measurement notes](Metrics.md) for analysis commands.
