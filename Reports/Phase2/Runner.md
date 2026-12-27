# Soundings test controls

Use PowerShell at the [nested Git root](../../). Unity 6000.3.20f1, HDRP 17.3.0 and the installed Unity CLI 1.4.0 built this Windows player. The Unity MCP connector was unavailable here. The CLI and the shared C# registry drive the real player and Edit and Play Mode tests. The Blender MCP connection on port 9876 was unavailable. Blender 5.3 batch mode produced the new meshes. See [art sources](Provenance.md). Unity workflow guidance used the installed using-unity skill with unity-cli.md and build-run-test.md.

## Live inspection

**F1** toggles the command console. Enter one line at a time and click Run. The controller's [catalogue](../../evidence/phase2/survey07/catalogue.json) and [source](../../Test/Assets/Lab/DevConsole.cs) give argument order and ranges. **F2–F5** cover world, vehicle, weather and rendering. **F6** detaches the camera, **F7** opens scenarios, **F8** captures, **F9** profiles and **F10** opens replay. A developer panel pauses driving input. Close it before using normal controls. The developer replay instruction uses the runner below. Use a fresh test journey for these commands.

| Try | Result |
|---|---|
| `seed 711`, `regenerate`, `inspect` | Generate a fresh journey, repeat the current geography, inspect the car, camera, surface and streaming state |
| `island 1`, `route 1 435`, `site tunnel` | Visit a roadside bay, a station measured from the road origin in metres, or a named test site |
| `teleport 0 8 -700`, `spawn 0 8 -700`, `roll`, `recover` | Move or rebuild the car, roll it, then restore it upright on a road |
| `weather rain`, `time 21`, `temp -4`, `snow 0.6`, `wet 0.7`, `climate auto` | Mix weather, light, temperature and ground conditions. Weather commands set their own defaults. Set temperature afterwards. |
| `seat 52 164 11 65`, `press horn`, `gps map`, `press scale`, `gps drive` | Seat in cm and angles in degrees. Wait for each reach to finish. |
| `discovery 2 show`, `discovery 2 hide` | Override observation in this journey. A sustained clear look can discover it again. |
| `overlays on`, `survey`, `route 0 0`, `tile -3 -8 unload` | Show tile centres, export the sampled graph and terrain heights, reposition, evict a tile. Nearby safety tiles cannot be forced out. The scheduler refills gaps. |
| `inside`, `mode walk`, `mode drive`, `camera -4 13 -707 10 0 60`, `capture` | Inspect the interior, step out, return to driving or take a developer still from a world-space viewpoint |
| `preset cinematic native`, `preset performance upscaled`, `run cross` | Choose display settings or start a scripted drive. Benchmark scripts impose cinematic quality and their specified scale. |

Passing developer arguments starts a diagnostic run independent of ordinary play. The script passes a new output directory and print directory. Use the optional `-NoCounters` switch for a diagnostic repeat without the background WDDM sampling job. Frame, GPU timing and tile logs remain enabled. In interactive play F8 and the developer photo commands target FieldNotes or the current diagnostic output. The ordinary camera saves under **%USERPROFILE%\AppData\LocalLow\NIPLab\NowherePhaseTwoTest\Soundings\Prints**. F1 runs create a Diagnostics folder. The current journey is disposable. Keep personal prints outside the evidence tree.

## Reproduce a journey

This command starts at the strait by Silver Inlet, drives over the bridge into Rime Sound and out through its tunnel. It creates the [scenario file](../../evidence/phase2/native711/scenario.json), assertions, frame and tile traces, audio and end view under a new name. Each run gets a different journey ID.

```powershell
./tools/phase2/ride.ps1 Breakwater ownerCross cross -Seed 711
./tools/phase2/ride.ps1 Breakwater ownerAgain -Replay ownerCross
./tools/phase2/ride.ps1 Breakwater ownerLap loop -Width 1920 -Height 1080
./tools/phase2/ride.ps1 Breakwater ownerReopen restart -PrintSource ownerLap -Seed 1823 -Width 1920 -Height 1080
```

For the full route take road 0 from its start to the next strait, then 1, 2, 3 and 60 m back into 0. To take every pass, leave each main at station 352 m and rejoin 352 m before its end. The final roughly 10 m of the path are steering lookahead. There is one initial pose setup. Steering, engine, gears, friction, suspension and brakes act on the car throughout. The script checks wheels, lateral error, progress, collision and involuntary recovery. Different real-time frame timing can move a control transition or contact by a few ticks. Replay means identical scenario inputs, geometry and check definitions. It does not reproduce a person's keystrokes or exact pixels.

| Trial | Purpose |
|---|---|
| park | Brake hold, exit, re-entry, pedal release and moving off |
| views, survey | Positioned cockpit, GPS, eight roads, overlooks, four landmarks and a photograph. Survey adds 16 matched layout pairs. |
| field | Seat and reach checks, panels, rain, on-foot observation and return, lamp, print, roll, gravel and journey reset |
| brake | Acceleration and reversal over a sector boundary |
| fault, video | Disable the selected remote deck mesh and collider, check the missing hit, capture the gap, restore in a finally block, check support and drive across. Video adds 30 Hz JPEGs. |
| restart | Read the copied photograph and metadata in a new process |
| upload | Short 3× traversal. Use `-Sync` for on-thread generation. |
| cross, sound | Real-time main-road crossing. `-Scaled` selects two-thirds bilinear resolution. `-Dry` selects the comparison sound. |
| loop, reverse | Complete asphalt lap in either direction, 3× simulated time with changing weather. Loop adds a photograph at the finish. |
| passes, backroads | Longer return trips over all four secondary roads. Three 20 ms simulation steps per rendered frame for these accelerated stress trials. |

Use a new folder name for every reproduction. The runner refuses existing runs. Close the ordinary player first. From the repo root, `./tools/phase2/build.ps1 NewLocalName -Tests` creates a new test binary and runs both Unity test modes. Use `-OnlyTests` for tests alone. Existing Phase 0 and Phase 1 packages can be exercised with `./tools/phase2/lab.ps1 newLab smoke` and `./tools/phase2/inlet.ps1 newInlet full`. These write only to fresh Phase 2 evidence folders. Earlier delivery builders are guarded.

See [performance analysis](Metrics.md), [standalone validation](Validation.md) and [Unity tests](QA.md). Run `python -B tools/phase2/package.py NewLocalName NewArchive FreshCopy` only on a tested new build without a START.txt. It adds the readme to that build, excludes debugger files, verifies x64 and checks CRCs and every extracted payload hash.
