# Phase 4.1 · Kestrel coachwork

27 December 2026. Test only. This is the author's geometry and source report. Judge presentation in the actual player.

## Model selection

Checked the public listings on 27 December 2026. None of the following models, photographs or textures were downloaded or incorporated into the four resources.

| Candidate | Rights on listing | Fit for Kestrel |
|---|---|---|
| [Grab3D Off-Road 4x4](https://grab3d.com/models/vehicles/off-road-4x4/) | CC0 1.0 | 19,882 triangles, 2K maps, 4.96 m with spare. Strong hardtop match but only the rear door has a working pivot. Existing rack, dimensions and window positions would require rework. |
| [Mint Off-Road Vehicle](https://mint.gg/free-3d-models/off-road-4x4-vehicle) | CC0 1.0 | 19,482 triangles. Its open top and cage would need a full new roof and cab. |
| [Quaternius Pickup Truck](https://poly.pizza/m/qn4grQgHm8) | CC0 | Simplified pickup. An enclosed wagon needs different rear coachwork and seats. |

For historical context the reference listings include Calreyn88's [1971 Series III hardtop](https://commons.wikimedia.org/wiki/File:1971_Land_Rover_Series_III_88_Hardtop_2.3D.jpg) under CC BY-SA 4.0 and Jeremy's [1980 FJ40 hardtop](https://commons.wikimedia.org/wiki/File:1980_Toyota_Land_Cruiser_%28FJ40%29_hardtop_%2825439621823%29.jpg) under CC BY 2.0. Only listing metadata was verified. No photographic tracing, texture extraction, badges or external mesh imports.

## Construction and reproduction

The Kestrel remains original. [Blender source](../../tools/phase41/body/coach.py) uses the project's existing hard points and palette. The script builds wings, returning arch lips and liners, pressed door skins, folded gutters and a crowned roof, plus the shaped bonnet, ribbed engine bay and cross-bracing. The front grille has separate cores and slats. Live headlamps and stop lenses sit inside turned bezels. Raised plates use original stroke geometry. The roof rack belongs to the separate luggage assembly. Existing hardware supplies the moving gate, wheel assemblies, side glass and mirror fittings.

The first [player contact sheet](../../evidence/phase41/steel01Sheet.jpg) exposed flat cushions and wood grain on the seats. The revision adds leather doors, curved crowns, angled backrests, separate pleats, rolled bolsters, piping, map pockets, seat rails and padded headrests. Materials use 8C5538l, 53352Bl and A36B49l. The laminated front screen uses 709399g and the existing side windows retain 334850g. Clear-coat and lamp response depend on the runtime shaders.

| Resource in Test/Assets/Resources/Art | Triangles | Slots |
|---|---:|---:|
| Kestrel.bytes | 43,248 | 12 |
| LeftLeaf.bytes | 3,524 | 9 |
| RightLeaf.bytes | 3,524 | 9 |
| Bonnet.bytes | 1,628 | 4 |

Run the Blender scripts from the repository root with Blender 5.3.1 in background factory-startup mode, auto-execution disabled, and Python exit code 1. Use coach.py first, [travel.py](../../tools/phase41/body/travel.py) second and [proof.py](../../tools/phase41/body/proof.py) third. They write to evidence/phase41/body. [install.py](../../tools/phase41/body/install.py) runs in standard Python and verifies the staged streams before replacing only the four existing Test files. The shell exceeds 65,535 unindexed vertices and requires the new UInt32 path.

## Checks and limits

- **PASS** for valid closed component edges, nondegenerate triangles, finite coordinates and installed byte identity. [Bounds, material tags and SHA-256](../../evidence/phase41/body/metrics.json) and [editable Blender file](../../evidence/phase41/body/Coachwork.blend).
- **PASS** for sampled wheel clearance. Early geometry clipped the inner frame at full steering lock and the arch above the tyres during full compression. The final [32 combinations](../../evidence/phase41/body/travel.json) all had zero overlapping triangle pairs between Kestrel and Rubber. This checks both sides at hub heights 305, 415, 525 and 665 mm, front steering at −31°, 0° and 31°, and straight rear wheels. Wheel rotational phase is fixed. Other running gear, full continuous motion and physics contacts are outside this check. The larger visible static wheel gap accommodates the suspension travel. No collider, axle or spring changes.
- **PASS** for sampled bonnet vertices above 1.32 m clearing the windscreen at every integer degree through 58°. This does not certify every seam during animation.
- [Front](../../evidence/phase41/body/front.png), [rear](../../evidence/phase41/body/rear.png), [profile](../../evidence/phase41/body/profile.png), [hinges](../../evidence/phase41/body/hinges.png) and [seat](../../evidence/phase41/body/seat.png) are Blender Workbench assembly checks. Workbench shows opaque glass and the proof scene omits rack, controls, weather and runtime finishes. Photorealism remains a separate player review.
