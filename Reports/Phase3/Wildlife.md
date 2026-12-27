# Fell and tidewater wildlife

The fauna specialist authored the meshes, rig, behaviour, calls and study. The lead owns the scene hooks, mixer insertion, trial entry point and standalone validation. See [the reference record](WildlifeReferences.md) for the photo, audio and behavioural studies. These are prototype choices and remain subject to owner review.

## Field use

At dawn and dusk, look along moist wood margins for a roe doe. Hares favour the alpine and snow transition and are more active by night. Gulls prefer daylight around the shore. Heavy precipitation reduces the chance of new visits. A stationary camera can wait for an animal to look up. Moving closer will startle it. There are no icons, awards, bait or collisions with animals.

Use F1 in the Test player. For a controlled portrait, park with `route 4 240`, allow the nearby terrain to finish streaming, then run `wildlife deer` followed by `wildlife watch`. Repeat in drive mode for `wildlife hare` or `wildlife gull`. The camera is stationary after framing and flying birds soon leave the frame. These test spawns override habitat checks but retain land and occupancy checks. Use `wildlife alert` to exercise flight immediately, `wildlife dense` to request up to 24, `wildlife off` to clear the area, and `wildlife auto` to restore native distribution. V returns from the free camera. Normal walking and driving do not require developer commands.

## Implementation and evidence

- [Wildlife.cs](../../Test/Assets/Lab/Wildlife.cs) rolls a seed and cell hash in a 5 × 5 window over 96 m cells. The system checks one resident cell per scouting turn and retires animals beyond 315 m. Each species has eight reusable slots. Trees and rocks use existing physics proxies near roads. Animals sample published terrain triangles, reject excessive slopes and deep water, and steer away from the road. They react first by turning and watching, then by running or climbing away. Vehicle speed increases the reaction distance. Individuals can be re-created when a site streams back. The site is repeatable but the exact gait, movement history and time of appearance can change.
- [WildlifeRig.cs](../../Test/Assets/Lab/WildlifeRig.cs) binds one mesh with a point-sampled palette per species to pooled skeletons, one material per animal. Pitch follows two ground probes. The leg cycles, grazing angles, head scans, ear twitches, flight arcs, wing flexion and banking are procedural. Hooves have no individual terrain solver. Some sliding or clipping can occur on slopes. Far from roads, vegetation lacks complete collision proxies. No flock navigation, individual seasonal moulting or population ecology is simulated.
- The mono mixer receives synthetic, distance-attenuated calls and movement rustles, with cabin attenuation and a shared cooldown. The gull alternates short pitched sweeps, the doe gives a coarse short alarm and the hare gets two soft impacts. Listen to the standalone live mix. The model does not reproduce a recording or simulate directional acoustics.
- [WildlifeStudy.cs](../../Test/Assets/Lab/WildlifeStudy.cs) supplies a trial for the lead’s `wild` scenario. `faunatick fixed` uses distance thresholds of 23, 73 and 156 m to limit simulation and pose updates to at most 90, 36, 16 and 8 Hz. `faunatick full` updates every rendered frame. The paired study repopulates the same stationary view for each method and records 240 frames per method with a fixed simulation delta of 1/120 s. The `wildlifeMs` column in `wildlife.csv` is measured elapsed CPU time for wildlife updates only. It excludes skinning, rendering and audio, and the simulated seconds column cannot establish FPS. The second part approaches an unprovoked staged doe with normal collision-checked steps and again by applying the vehicle pedal. Check the run’s `checks.tsv` for the actual outcomes. Forced alert observations alone cannot validate either approach.

## Original assets and checks

All geometry and colours originated in [fauna.py](../../tools/art/fauna.py), executed with Blender 5.3.1 in a factory-startup background session. [fauna.blend](../../tools/art/fauna.blend) contains the labelled source parts. Runtime assets are [roe](../../Test/Assets/Resources/WildlifeRoe.bytes), [hare](../../Test/Assets/Resources/WildlifeHare.bytes) and [gull](../../Test/Assets/Resources/WildlifeGull.bytes). All animation and synthesis are project code. No external wildlife media is incorporated. Blender reported a failure to write a user-profile thumbnail. The blend and the three exported files were created in the workspace.

Run `python -B tools/art/fauna_check.py` from the nested repository. The geometry check caught inverted signed volumes after an axis swap and an initial hare grazing height of −38 mm. Reversing each exported triangle and reducing the hare neck pitch from 71° to 52° corrected those errors. The check passed on the regenerated resources. These measurements describe the neutral model at unit scale, before terrain variation, movement or head nod.

| Species | Triangles | Bones | Width × height × length in metres | Grazing head minimum |
|---|---:|---:|---|---:|
| Doe | 2,712 | 13 | 0.322 × 1.157 × 1.052 | 11 mm |
| Hare | 2,104 | 13 | 0.244 × 0.438 × 0.538 | 10 mm |
| Gull | 1,924 | 6 | 1.418 × 0.198 × 0.581 | In flight |

The geometry check also verifies stream length, parent indices, palette capacity and flat-ground standing height. It is separate from runtime captures, independent review, audio quality and frame performance.
