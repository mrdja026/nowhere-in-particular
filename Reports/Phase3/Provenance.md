# Materials and reference register

All new game art and sounds in Rime are original project work. External pictures, preview recordings and scientific articles informed observation only. No third-party image pixels, meshes, samples, songs, paid packs or scraped media were copied into the new resources. No music was added. The radio remains a procedural test switch. No new asset licence grant is asserted for project work.

## Reference-only sources

| Subject | Creator, licence, links and observed details |
|---|---|
| Walking stance, field clothing, knees, boots, glove position and foot contact | [Walker references and modelling decisions](Walker.md). The stock specialist looked at free photographic references before authoring the kit. |
| Forest slopes, erosion, snow, mud, waterfalls, windshield, sound and weather optics | [W01–W14, original links, creator names and terms](WeatherReferences.md). Poly Haven CC0 and attributed Commons references were viewed in context. Research articles and diagrams were read for factual guidance. |
| Wildlife proportions, stance, flight, feeding and sound | [Fauna reference notes](WildlifeReferences.md), [habitat and movement](Wildlife.md). Only original articulated geometry and new synthesised cues in the player. |
| Wheel, switchgear and glove reach | [Cockpit study](Cockpit.md) and [earlier cab and rig credits](../Phase2/Provenance.md). |
| Motor changes, backwash, water and loose grains | [Recording IDs, recordists and CC0 links](Sound.md). The sound specialist listened to free preview clips for comparison. The game's mix comes from C# synthesis. |
| Shallows and crest detail | [Water notes](Water.md), W03 and the water recordings above. The final bank, channel profile and head rocks were adjusted after in-game inspection. |

The reference documents distinguish reuse rights from permission to consult a page. No licence for redistribution is inferred from access to an article or sound preview. Existing engine, material, HDRP and authored dependencies retain their [earlier provenance and terms](../Phase2/Provenance.md).

## Incorporated work

| Author and source | Product and verification |
|---|---|
| stock3 · [walker.py](../../tools/art/walker.py), Blender | [Walker.bytes](../../Test/Assets/Resources/Walker.bytes) holds boot, shin, thigh, coat and hood. [Walker.cs](../../Test/Assets/Lab/Walker.cs) uses these with the existing glove. [Mesh and fitting check](../../evidence/phase3/source/walker.txt), [preview](../../tools/art/walker-fit.png). The preview is an authoring aid. The actual walking evidence is [in the player](../../evidence/phase3/snow08/boots.png). |
| fauna3 · [fauna.py](../../tools/art/fauna.py), [editable Blender source](../../tools/art/fauna.blend) | [Roe](../../Test/Assets/Resources/WildlifeRoe.bytes), [hare](../../Test/Assets/Resources/WildlifeHare.bytes), [gull](../../Test/Assets/Resources/WildlifeGull.bytes). [Geometry checks](../../evidence/phase3/source/fauna.txt). Skeleton motion and voice are in [Wildlife.cs](../../Test/Assets/Lab/Wildlife.cs). |
| lead3 with fauna3 · [Tide](../../Test/Assets/Lab/Tide.cs), [terrain](../../Test/Assets/Lab/Atlas.cs), [shore rocks](../../Test/Assets/Lab/AtlasDetail.cs) | Generated channel, falls, ripple and crest geometry. Existing bank materials and rock meshes are reused. Water isn't a fluid solver. |
| lead3 · [Botany](../../Test/Assets/Lab/Botany.cs), [streamed banks](../../Test/Assets/Lab/AtlasStream.cs), [relief](../../Test/Assets/Lab/Trails.cs), [sky shader](../../Test/Assets/Resources/PolarLight.shader) | Original distribution, density, procedural detail, contact and directional sky work built on Phase 2's templates and vegetation. [Sky rules](../../Test/Assets/Lab/Phenomena.cs). |
| coat3 with lead3 · [weather](../../Test/Assets/Lab/VehicleWeather.cs), [panels](../../Test/Assets/Lab/VehicleWeatherPanels.cs), [audio](../../Test/Assets/Lab/IslandAudio.cs) | Programmatically selected triangles from existing original vehicle parts, generated droplet and ice fields, original filters and noise sources. [Design notes](VehicleWeather.md). |
| stock3 and lead3 · [cockpit](../../Test/Assets/Lab/IslandDrive.cs), [cab](../../Test/Assets/Lab/IslandCab.cs) | Revised interaction positions, hand and human-scale clearance. No vehicle model replacement. |

[New resource digests](../../evidence/phase3/source/art.json) and [build fingerprint](../../evidence/phase3/Headland/fingerprint.txt) identify the files. Offline mesh checks use NumPy. Diagnostic analysis additionally uses Python, Pillow, FFmpeg and ffprobe. These programs are outside the player package.

## Captures

All handoff pictures are actual Windows player frames or exported game prints unless explicitly identified as a Blender preview or a computed map. The [26-second visual master](../../evidence/phase3/feature08/Rime.mp4) contains the original 780 rendered frames at 30 Hz. The [screening copy](../../evidence/phase3/screen08/Rime-field-notes.mp4) uses a second real-time run from the same build and seed. [The edit](../../evidence/phase3/screen08/edit.json) shows source sample offsets, short edge fades and any silence at the chapter boundaries. Video packets are unchanged. Chapter starts align, individual actions may differ by frames. [Original audio](../../evidence/phase3/tune08/live-mix.wav) and [cue sheet](../../evidence/phase3/tune08/cue.csv) are preserved independently. No invented motion or replacement music.
