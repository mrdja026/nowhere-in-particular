# Archipelago vegetation and roadside landmarks

**Author** /root/flora, 01a2b639-3d7e-7f80-8235-028794d95d7a. All new meshes, placement code and modelling studies below are original test assets, authored 2026-12-27. The lead integrates the biome scalar fields, discovery, site grading and gameplay. The owner retains visual acceptance.

## Design

[The Blender scene](../../tools/art/botany.blend) contains a timber observatory on a cross-braced trestle, a steel windpump with an iron-bound stave cistern, and a red and white light with a copper-coloured patinated lantern cap. Upper structures, ladders and doors serve as exterior details. The observatory's cups and the windpump rotor respond to wind via [BotanyVane](../../Test/Assets/Lab/BotanyVane.cs). The lamp has a fixed emissive lens. Mesh colliders cover the stationary structures. The observatory and light have closed doors. These three additions are photographic subjects, without new interior, climbing or water systems.

[Botany.cs](../../Test/Assets/Lab/Botany.cs) reads indexed meshes with UVs, authored normals and the local material palette. The new landscape meshes are an asymmetric wind-bent conifer, a tall ribbed cactus with rounded elbows and flower buds, its young form, and a low rosette. The frosted trees in the uplands have less than a third of the corresponding unfrosted height. Lower slopes mix fir types, with the taller forest canopy taking density from moisture. Exposed coastlines favour salt-bent pines and straw. Dry slopes acquire ochre rocks, scattered columns and leaf rosettes. The sparse canopy, near-road grasses and roadside collision vary by site. Existing [Phase 1](../Land1.md) rocks, fir meshes, grass and branch textures carry through. Tints, wind exposure, slope and plant stature signal changes in elevation without a fixed biome boundary.

**Placement proposal** for evaluation only. Use jittered cells during terrain generation. A seed per tile selects ground candidates, branching follows the local field, and only the final matrices and a short collider list reach the main thread. A thread-local scratch list per species avoids cross-tile shared random state. Publish instances in bounded batches of at most 492 matrices per species per tile. Sample the same triangles that carry the vehicle. Keep main stems over 7 m from the road centre, apply extra space for the leaning crown, and respect the 20 m exclusion around building pads. Trunks and larger rocks within 23 m of a road receive approximate capsule collision. Far vegetation is visual. Fir detail follows a 42 m road corridor. Larger silhouettes stay as long as the fine terrain tile. Ground tufts, rosettes and shadow casters have range cutoffs, with residual risk of visible transitions. Fine tiles alone own vegetation. Distant base landforms are separate.

## Evidence

The [geometry and spacing audit](../../tools/art/botany_check.py) reads all nine exported streams. [Results](../../evidence/phase2/botany03/spacing.json) show finite vertices, normalized normals, legal material and index ranges, positive triangle areas, and landmark footprints within a radius of 14 m. Observatory and cup meshes have 4,018 and 408 triangles, well and rotor have 5,096 and 944, and the light has 8,948. The tall and young column meshes have 926 and 178 triangles. The light's finial reaches 26.86 m. The rotor clears the ground by more than 8 m. These are geometry checks before Unity integration.

Two candidate samplers shared nine adjacent tiles of 96 m, 256 initial points per tile, two variates per point and a curved road exclusion. Before slope, canopy or moisture rejection, pairs with centres less than 1.8 m apart were counted across cell and tile edges. The distance is the 30% margin across a shared 6 m cell edge. This measures trunk crowding. It does not test canopy clipping or runtime frame cost.

| Seed | Uniform points / close pairs | Stratified points / close pairs |
| --- | --- | --- |
| 711 | 2189 / 331 | 2191 / 0 |
| 1823 | 2186 / 304 | 2189 / 0 |
| 4819 | 2184 / 302 | 2197 / 0 |
| 9931 | 2184 / 300 | 2188 / 0 |
| 87943 | 2201 / 302 | 2187 / 0 |

The stratified sampler preserves spacing and approximate density. It may expose regularity on large flat slopes. Ecological masks and sparse pockets break up this pattern. The [first alpine modelling review](../../evidence/phase2/botany01/Alpine.png) showed the platform rail covering the ladder top. The [revised alpine study](../../evidence/phase2/botany02/Alpine.png) opens the rail, extends the posts to ground, and ties the stiles back. The next pass also added [fluting and a young cactus](../../evidence/phase2/botany02/Cacti.png), [door fixtures and a masonry skirt](../../evidence/phase2/botany02/Sea.png). See also [windpump](../../evidence/phase2/botany02/Dry.png). These are Blender author checks with studio lights. Unity captures, timing, wind response, player walkability and independent assessment belong to the lead's integration evidence. Blender reported an out-of-workspace thumbnail cache error while saving. The saved scene reopened and rendered all four studies.

## Provenance

All external references below were consulted on 2026-12-27 using listing metadata and descriptions, before authoring. No reference file, stock texture or third-party geometry was copied, modified or redistributed. The URLs provide attribution and licensing context for the source works only.

| Reference, author and licence | Use |
| --- | --- |
| [Winter in the Swiss Alps](https://commons.wikimedia.org/wiki/File:Winter_in_the_Swiss_Alps.jpg), BrainEEack, CC BY-SA 4.0 | Roof snow and mountain hut scale |
| [Fire lookout towers](https://historicwyoming.org/profiles/fire-lookout/), Alliance for Historic Wyoming, individual image reuse rights unverified, reference only | Blackhall lookout image description, cab, parapet and aerials |
| [Windpump](https://commons.wikimedia.org/wiki/File:Windpump.jpg), Ben Franske, CC BY-SA 4.0 | Operating pump reference |
| [Frontier Windpump](https://tevy.dev/models/frontier-windpump), tevy catalogue, CC0 1.0 | 9.27 m stock tower with rotor. Chose a larger original assembly for a legible roadside silhouette, cistern, trough and matching palette |
| [Portland Bill Lighthouse](https://commons.wikimedia.org/wiki/File:Portland_Bill_Lighthouse_in_Dorset.jpg), Jim, CC BY 2.0 | Coastal banding, gallery and relative height |
| [Clam Beach windswept conifer](https://commons.wikimedia.org/wiki/File:Windswept_conifer_on_the_coastal_bluff_near_Clam_Beach,_Humboldt_County,_California.jpg), Z3lvs, CC0 1.0 | Shared direction of lean and asymmetrical crown |
| [Saguaro in bloom](https://commons.wikimedia.org/wiki/File:Saguaroinbloom.jpg), Dan Hiris / Ehiris at English Wikipedia, CC BY-SA 3.0 | Column form and tip buds |
| [Cheiridopsis succulent](https://polyhaven.com/a/cheiridopsis_succulent), James Ray Cock and Jenelle van Heerden, CC0 | Inspected the 199K triangle source listing. Used a 184-triangle original rosette for mass instancing |

[Authoring source](../../tools/art/botany.py) exports BotanyObservatory, BotanyCups, BotanyWell, BotanyRotor, BotanyLight, BotanyColumn, BotanyYoung, BotanyRosette and BotanyFlag under [Test/Assets/Resources](../../Test/Assets/Resources) with the .bytes extension. [Preview source](../../tools/art/botany_preview.py) applies temporary studio lighting. Reproduce from the Git root using an unused evidence folder.

```powershell
$blender='C:/Program Files/Blender Foundation/Blender 5.3/blender.exe'
New-Item -ItemType Directory evidence/phase2/botany04 -ErrorAction Stop
& $blender --background --factory-startup --python-exit-code 1 --python tools/art/botany.py
python -B tools/art/botany_check.py
& $blender --background tools/art/botany.blend --python-exit-code 1 --python tools/art/botany_preview.py -- botany04
```
