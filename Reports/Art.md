# P07 · Field props, material study and reference register

Specialist **/root/art** proposed and implemented this test-only art family for D035, D064–067, D074–077 and D090. Production treatment remains open. Reference lookup and Blender export took place on 2026-12-27 local time.

## Reference-only register

Each link below points to the item's source page. All credits are given for traceability. No third-party geometry, images, material maps or sounds from these pages are incorporated, modified or stored locally. The licences are as stated by the listed sources. The Commons photos and the spec table establish object categories, context and proportions. The free-model catalogues offered alternatives, but the project needed consistent metre units, a tightly constrained triangle budget, a matching palette, a clear cockpit and door access.

| ID | Source and author | Licence | Question and use |
| --- | --- | --- | --- |
| R01 | [1980 Hardtop, Jeremy, Sydney](https://commons.wikimedia.org/wiki/File:1980_Toyota_Land_Cruiser_(FJ40)_hardtop_(26042130985).jpg) | CC BY 2.0 | Reference for period hardtop category, no logos or traced panels |
| R02 | [Vehicle lineage, Toyota Motor Corporation](https://www.toyota-global.com/company/history_of_toyota/75years/vehicle_lineage/car/id60012611/) | Corporate reference, no redistribution | Family lengths 3.84–4.63 m, wheelbases 2.285–2.65 m. Test vehicle uses a wider body, 2.68 m wheelbase and roof basket to frame the cockpit and silhouette |
| R03 | [Mountain spruce, Randi Hausken](https://commons.wikimedia.org/wiki/File:Picea_abies_(454263076).jpg) | CC BY-SA 2.0 | Alpine conifer habit. Compressed irregular tiers for distance legibility. An artistic evergreen proxy, no exact species claim |
| R04 | [Lauchernalp huts, Christian David](https://commons.wikimedia.org/wiki/File:Cabanes_sur_la_pente,_Lauchernalp,_Valais.jpg) | CC BY-SA 4.0 | Timber huts on an alpine slope. Deep eaves, beam ends, sheltered threshold, broad contrast against trees |
| R05 | [Boulder 01, Rico Cilliers, Poly Haven](https://polyhaven.com/a/boulder_01) | CC0 | Weathered fractured rock and lichen, scan-level detail too naturalistic beside planar foliage |
| R06 | [Pickup Truck, Quaternius](https://poly.pizza/m/qn4grQgHm8) | Listed CC0 | Bed layout differs from enclosed wagon and instrument mounting requirement |
| R07 | [Pine Trees, Quaternius](https://poly.pizza/m/oYtDty0fR6) | Listed CC0 | Low-poly foliage option. Chose own exact three-material hierarchy with dark undersides |
| R08 | [Cabin, SinaiCreta36](https://poly.pizza/m/uAR7KqQgxC) | Listed CC0 | Model listing did not establish aligned, traversable 1.4 m doorway and interior space |

Stock searches also included Kenney. The search service blocked access, so no licence or asset from that site was assumed. Research used catalogue descriptions, photo metadata, dimensions and visual search. No reference file was imported.

## Incorporated register

All outputs below are original to this prototype, authored by /root/art in [props.py](../tools/art/props.py), [Props.blend](../tools/art/Props.blend) and [ArtField.cs](../Test/Assets/Lab/ArtField.cs). No external licence, attribution requirement, paid dependency or external source URL applies. No licence is granted on the owner's behalf. Local paths and preview links are the sources and evidence.

| ID | Asset | Construction and changes | Review |
| --- | --- | --- | --- |
| P07-1 | [truck](../Test/Assets/Resources/Art/truck.bytes) | 8,768 triangles. Amber field wagon, separate spare, roof basket and luggage, enamel, vent slots, steel trim and signal lenses. Includes fixed interior seats. Drive wheels, dash and interaction logic belong to lead | [front](../tools/art/Front.png), [rear](../tools/art/Rear.png), R01–02, R06 |
| P07-2 | [pine](../Test/Assets/Resources/Art/pine.bytes) | 392 triangles. Trunk buried 0.8 m, top 10.98 m, seven skewed crowns and 23 subsidiary boughs | [scenery](../tools/art/Scenery.png), R03, R07 |
| P07-3 | [rock](../Test/Assets/Resources/Art/rock.bytes) | 240 triangles, three warped solids with a common shear and broken cap | [scenery](../tools/art/Scenery.png), R05 |
| P07-4 | [cabin](../Test/Assets/Resources/Art/cabin.bytes) | 2,484 triangles. 7 × 5 m footprint with eaves, side light, timber courses, shutters, internal furniture, open threshold | [scenery](../tools/art/Scenery.png), R04, R08 |
| P07-5 | [surface finishes and atmosphere](../Test/Assets/Lab/ArtField.cs) | Unity HDRP Lit with generated grain for wood, stone and foliage, per-family metallic and smoothness, wetness and snow tint. Both looks share geometry, camera, sky model and fixed base exposure | Compare paired player captures from looks suite |

## Model verification

[First pass](../tools/art/first/Scenery.png) showed upright secondary needles, visible timber through the roof, empty side elevations and light-starved interiors. Reworked boughs to cant out from the trunk, inset the gable, introduced casement openings, contrasting shutters, awning, and refined the truck with a hollow cabin, vents and lighting details. An intermediate mesh scan found 144 degenerate truck triangles. Limited bevel width to 45% of each part's smallest dimension and reran export, QC and validation. [Final payload checks](../tools/art/check.txt) show zero degenerate triangles, positive aggregate signed volumes and <65,536 indices per export. [Export log](../tools/art/export.log) contains a non-fatal failure writing an OS thumbnail outside the workspace. Blender successfully saved and reopened the actual file for [Cycles checks](../tools/art/check.log).

Reproduce from the package root using Blender 5.3.1 and Python 3.12. Blender MCP on localhost was unavailable so modelling took place in an isolated background instance. Cycles checks use temporary simple wheels at the contract positions and a neutral floor to inspect proportions, separate from actual player evidence.

~~~powershell
$bl = 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe'
& $bl -b --factory-startup --python-exit-code 1 --python tools/art/props.py
& $bl -b --factory-startup tools/art/Props.blend --python-exit-code 1 --python tools/art/check.py
python -I -B tools/art/validate.py
~~~

## Treatment experiment

A uses amber raking light, ACES, saturated fir, gloss enamel and a clear-weather mean free path of 178 m. B uses a cooler light, neutral tonemapper, lower saturation, 69% of dry polish, and 133 m clear-air mean free path. Rain pulls both to 63 m and softens direct light. Hold engine, framing, hour, cloud, weather and location fixed across each pair. Assess near-field trim readability, middle-distance separation of asphalt and structures, distant ridge separation, and retention of detail after dark. Changes are bundled looks, so a preference cannot be attributed to a single parameter. Neither treatment is approved for production. Neither the simulated moon light nor the simple gradient sky is a calibrated atmosphere. The truck has open window apertures and fixed panels. No dynamic glass reflections, moving panels or per-needle wind simulation are represented. Repeated props can reveal the single source silhouette. Independent review and rendered evidence belong in the handoff index.

## P06 · camera prop addendum

On 2026-12-27 /root/art built an original field SLR with an eyepiece, prism, hot shoe, ridged shutter dial, rewind crank, film advance lever, thumb rest, film memo holder, fluted focus barrel and amber shutter release. [Authoring source](../tools/art/camera.py), [Blender object](../tools/art/camera.blend), [incorporated payload](../Test/Assets/Resources/Art/camera.bytes). No third-party components or licensing obligations, no licence granted on the owner's behalf.

| ID | Reference only, accessed 2026-12-27 | Licence and use |
| --- | --- | --- |
| R09 | [Canon Inc., Camera Museum](https://global.canon/en/c-museum/product/film93.html) | Manufacturer specifications, no rights assumed. The AE-1 body measures 141 × 87 × 48 mm. The field camera uses similar physical scale with enlarged controls and no branding |
| R10 | [Nikon N70 camera body, Hazmunkey, Wikimedia Commons](https://commons.wikimedia.org/wiki/File:Nikon_N70.jpg) | Search listing indicates unrestricted permission, body type reference only. No photo reused |
| R11 | [Classic video camera, Jason Toff, Poly Pizza](https://poly.pizza/m/4fIwIHGRsAn) | CC Attribution, version unconfirmed. Considered for stock availability, unsuitable for film SLR silhouette |

[Payload check](../tools/art/camera_check.txt) shows 7,240 triangles, seven materials and no degenerate faces. The first modelling attempt used invalidated bevel vertices. Shaping the prism before any bevel resolved it. The rear side was dark in the [raking-light check](../tools/art/camera.png), so a second [daylight check](../tools/art/camera-day.png) verified dial and eyepiece detail. Cycles previews only. As for other props, Blender could not cache its external shell thumbnail but saved and reopened the file. Controls and lens are fixed visual geometry. In-game interaction and actual optical effects are separate runtime responsibilities. Regenerate with the commands above substituting camera.py, camera.blend and camera_check.py respectively. Blender rear previews reverse the horizontal orientation relative to the Unity +Z camera.

