# Kestrel in rain, snow and mud

Weatherref, 2026-12-27. Test proposal. See [references W01–02, W05–06 and W08–09](WeatherReferences.md), [glass state](../../Test/Assets/Lab/VehicleWeather.cs), [panel geometry](../../Test/Assets/Lab/VehicleWeatherPanels.cs) and [integration](../../Test/Assets/Lab/IslandGlass.cs). All overlay meshes, masks and behaviour are original procedural work over the existing project-owned [Kestrel](../../tools/art/kestrel.py) and [CabCoach](../../tools/art/cab.py). The materials clone the project's existing HDRP cutout and painted finishes. No outside asset was bundled.

## How to reproduce

Use F1 in the Phase 3 archipelago, parked in daylight with the windscreen visible. Run each command separately and wait a frame after a change before inspecting values.

1. Set `weather snow`, `temp -6`, `rate 0`, `glass fine`, `coat 0.75 0.88 0.55`. The coat command sets mud, snow and frost in that order. Inspect both the driver's view and the roof, bonnet and spare from outside. Open a door and the bonnet while stopped. Check that the deposits move with the panel.
2. Use `interact wipers`. Weather is frozen, the crank still runs. Watch the curved clearing boundary from both sides. The unswept corners should remain coated. Toggle off and allow 1.3 s to park. Repeat the same setup with `glass coarse` for the midstroke alternative, then return to `glass fine`.
3. Use `weather rain`, `temp 12`, `rate 1` and leave the blades off. Large beads slide lower than small ones. Water washes the paint and thaws the glass. Compare after switching the blades on. Set `weather clear` and `advance 90` for drying. The next late frame applies elapsed weather to the vehicle.
4. Drive a dirt pass in rain and compare the lower panels with dry asphalt. Stop in snow and let powder build, then drive away and watch the roof in chase view. A fresh journey clears all stores. Inspect `vehicleMud`, `vehicleDirt`, `vehicleSnow`, `frost`, `glass`, `glassFine` and `coatMs`. The last value measures CPU simulation and draw submission, excluding GPU completion.

## Evidence for the proposed default

The two arms share a 5 rad/s crank. Their rubber spans radii 69.5–462.5 mm from pivots at x = −702 and +82 mm, y = 1340 mm. An independent grid check over the 224 × 80 glass texture counted 41.077% of pixel centres inside the two swept annuli. At seat x = −420 mm and y = 1635 mm the forward ray passes 408 mm from the driver pivot. The target is inside the swept area.

| Candidate | Mean angular discrepancy | Peak discrepancy | Median CPU per step |
|---|---:|---:|---:|
| Coarse, one swept store and one outside | 17.534° | 47.398° | 0.030 µs |
| Fine, 96 swept stores and one outside | 0.602° | 1.135° | 0.856 µs |

These are isolated model checks. They exclude Unity, drawing, texture upload and vehicle panel updates. PowerShell compiled the source of `UpdateFilm` through the assignment to `CoatFrost` in memory with optimized Add-Type, System.MathF and a [0,1] clamp. For the first stroke, initialise all rain to one, freeze weather and evaluate crank phase 5i/120 for i = 1…75. Count swept bins with rain below 0.5 and take the absolute difference from 48(1−cos(phase)) degrees. The coarse result jumps at midstroke. For timing, reset phase to 5(i mod 151)/120 and call UpdateFilm(1/120,0,0.9,0,0.8,0,0.003) at each of 30,000 steps per batch. Discard the first batch for warmup. The next five means in µs were 0.02993, 0.02960, 0.02956, 0.02955, 0.02985 for coarse and 0.85657, 0.86593, 0.85170, 0.85615, 0.85141 for fine. The table uses the median of these means. Prefer fine for its agreement with visible blade travel. Player profiling and captures are separate acceptance gates.

An independent NumPy pass parsed each Art/*.bytes triangle batch and tested face centroids and normals against the panel rules. Matching snow and spray counts were 800 and 1,864 on Kestrel, 155 and 268 per door, 96 and 36 on Bonnet, and 563 and 968 on Tailgate. This checks that all moving groups have geometry. Some triangles may be occluded. An in-memory Roslyn check against the cached Editor response file caught a duplicate field name. After renaming it the check reported zero errors on 50 Lab sources.

## Limits

The stores are normalized art controls. Driving sheds powder according to squared speed. The visual fragments follow short local arcs, with no individual collisions. Spray follows exposed faces with fixed spatial noise and a height bias. Coverage changes with soil, wetness, road speed and wheel contact. Mud dries to a lighter crust. Rain washes both, while tunnel cover blocks precipitation. This model treats opening panels as rigid carriers. It does not solve airflow or redistribute snow when a hinge rotates.

The windshield uses a two-sided cutout with a denser cold rim and faceted moving beads. Wipers remove loose snow and liquid more effectively than frost. The frost field reports maximum remaining frost including corners. The glass field is an area-weighted obstruction estimate, independent of scene brightness and the driver's precise aim. Liquid motion, refreezing and ignition heat are approximations. A large time jump uses the current conditions for the whole interval. The legacy forest scene retains its original glass and both paths retain their mirror cameras.
