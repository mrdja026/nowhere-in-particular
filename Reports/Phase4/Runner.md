# Alder field guide

[First five minutes and controls](../../tools/phase4/START.txt) · [Launch parameters](../../tools/phase4/series.json) · [Windows runner](../../tools/phase4/ride.ps1) · [Instrumentation](../../Test/Assets/Lab/DevConsole.cs)

The game starts parked with a full tank and handbrake. Press W to leave or use B to operate the brake. Give the driver's hand time to move. Stop fully before Q. If the door will not open, move onto a flatter, wider shoulder. The front door has a swing arc. Go behind the vehicle to cross the road. In the lodge stand inside, close to the threshold but clear of the door, and look away from the lamp switch. E toggles the door. After returning outside take a photograph using 1, aim with right mouse, X for focus, wheel for zoom, then click. The Esc guide shows the last print.

Normal prints go to `Alder/Prints` in the NowherePhaseFourTest profile. Relaunching generates a new journey. For evidence the harness redirects both diagnostics and prints into each fresh run folder. A restart copies the source prints there before launch. Nothing reads a Phase 2 or Phase 3 album. The executable uses org.niplab.phasefour.test. See [isolated builder](../../Test/Assets/Editor/AtlasBuild.cs).

## Explore the region

Roads 0–3 make the paved loop. At 352 m into each there is a pass, roads 4–7. Each reconnects 352 m before the end of its parent. There are four islands. The finite layout compresses the time between discoveries. The gold GPS lines are choices. Start with 711. Also try 1823 and 4819. The two new review seeds are 63817 and 97531. Avoid full throttle in tight mountain bends.

F1 opens and closes the developer panel. Type one command and click Run. F7 includes shortcuts for five positions on road 4. Close the panel with F7. F2 and F5 expose scans, nearest material at the left boot, last sample and rendering information. F3 shows suspension and grip, F4 climate, F6 toggles free camera, F8 captures and F9 inspects timing. U hides the driving overlay.

| Task | Commands, one at a time |
|---|---|
| Journey | `seed 711`, `island 2`, `route 4 240`, `gps map`, `gps drive`, `inspect` |
| Forest trial | `alder start`, `alder bend`, `alder lodge`, `alder lookout`, `alder dirt`. The quiet shoulder opposite the lodge faces the falls. `pilot 12` resets to the start and follows the road at up to 12 m/s. `pilot 0` stops the pilot. |
| Sound and boots | `mix all`, `mix boots`, `mix field`, `mix legacy`, `pace 0.8`, `pace 1.42`, `lodge closed`, `lodge open`. The last two require standing near the door. Field solos the recorded bed and effects bus. Legacy uses the procedural voice. |
| Climate and time | `weather snow`, `temp -7`, `advance 48`, `wind 11`, `time 23`, `rare aurora`, `rare auto`, `climate auto`. The natural cycle is 30 minutes. `rate 0` freezes weather progression. Resume with `rate 1`. |
| Soil and glass | `soil 0 0.92 0.62` sets snow, wetness and mud. `coat 0.78 0.85 0.65` sets mud, snow and frost. Compare `glass coarse` with `glass fine`, `hydrology local` with `hydrology routed`. |
| Wildlife | `wildlife dense`, `wildlife alert`, `wildlife deer`, `wildlife hare`, `wildlife gull`, `wildlife auto`, `faunatick full`, `faunatick fixed` |
| Camera | `mode walk`, `tool camera`, `zoom 42`, `focus 82`, `exposure 0`, `camera -4 6 -7 13 22 60` for absolute x y z, pitch yaw and FOV. Use actual camera controls for personal prints. `photo` saves a diagnostic capture. |
| Streaming and quality | `tile -5 -6 load`, `tile -5 -6 unload`, `lod 1`, `preset cinematic native`, `preset performance upscaled`. The renderer's LOD bias does not override all hand-coded distance cutoffs. |

## Repeat a measurement

Run from the nested Git root. Always use fresh output names. A sample with the delivery build follows. Keep a single standalone open and close it before changing players.

```powershell
./tools/phase4/ride.ps1 Watershed newWalk stride 1920 1080 711
./tools/phase4/ride.ps1 Watershed newCross cross 2560 1440 4819 -Scaled
./tools/phase4/ride.ps1 AlderCopy newReplay -Replay newWalk
python -B tools/phase4/sync.py newWalk newFilm
```

The runner records the seed, camera settings, output, weather, player hash, trial and alternate flags. Replay reuses launch parameters with a fresh journey. Scheduling, wind phase, physics timing and pixels can differ. `-PilotOnly` keeps old roads outside road 4. `-LayerSky` compares cloud layers with volumetric clouds. `-OldWater` restores opaque water. `-Settle` applies only in the wear study. `-NoCounters` skips Windows process sampling. `-Atomic` and `-Sync` control tile publication and worker use. `-OldMix` selects the earlier procedural motor variation. Use nostalgia to hear the former step voice on the same crossing. In-game run commands can change the journey and cannot reproduce launch-only audio and counter setup. Use the external runner for measurements.

To make a separate Test build, use `./tools/phase4/build.ps1 MyLocalBuild -Tests` with the Unity CLI. Keep Test closed in the editor. The build script rejects reused names. Package and verify in fresh locations with `python -B tools/phase4/package.py MyLocalBuild MyLocalArchive MyLocalCopy`. Nothing in this sequence promotes a build.
