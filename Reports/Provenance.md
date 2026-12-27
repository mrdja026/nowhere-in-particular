# Asset register · 27 December 2026

Use [the Blender and material register](Art.md) for R01–R11 and P07-1 through P07-5 and the camera addendum, including all five incorporated meshes. [World register](World.md) covers W1–W7, landscape, road construction, station and cascade. Those registers supply the item URLs, authors, access date, modelling changes, local files and review artifacts. This page completes the register. The two [visual](VisualReview.md) and [audio](AudioReview.md) reviews are linked against actual captures. The project uses original geometry, generated textures and generated sound. No stock file, licensed music, paid media or user library is in the player.

## Reference only

All references below were consulted on 2026-12-27. No local copies, modifications or distribution. The licence field records the source statement or uncertainty. No permission is inferred from a search filter.

| ID | Credit and source | Licence | Detail evaluated |
|---|---|---|---|
| C1 | [1971 SWB dashboard, Motor Museum of Western Australia](https://commons.wikimedia.org/wiki/File:MMWA_1971_Toyota_Landcruiser_FJ40_SWB-Dashboard.jpg) | Photographer and licence unconfirmed, excluded | Period instruments, simple fascia. The simulated amber controls use a new arrangement |
| C2 | [Shixart1985, wiper](https://commons.wikimedia.org/wiki/File:Car_windshield_wiper_displayed.jpg) | CC BY 2.0 | Upright blade proportions, simplified to one sweep |
| C3 | [Charlotte Baglioni and Dario Barresi, Asphalt 01](https://polyhaven.com/a/asphalt_01) | CC0 | Aggregate and roughness. Preferred consistent generated grain instead of a scan |
| S1 | [qubodup, Truck Engine Idle Loops](https://freesound.org/people/qubodup/sounds/187564/) | CC0 | Heavy vehicle idle. Construction machinery is a poor exact match to the petrol wagon |
| S2 | [Nox_Sound, Peugeot exterior idle](https://freesound.org/people/Nox_Sound/sounds/522225/) | CC0 | Modern exterior idle loop offered no matched acceleration layer |
| S3 | [dmacara, Car Sounds Passenger Seat](https://freesound.org/people/dmacara/sounds/318884/) | CC0 | Open window gravel with traffic baked in. A solitary journey needs isolated surface control |
| S4 | [daveincamas, Oregon storm](https://freesound.org/people/daveincamas/sounds/45480/) | CC BY 4.0 | Raindrops and tree gusts as distinct layers |

References informed construction, material response and recording conditions from page descriptions, metadata and available imagery. No claim of auditioning the reference recordings. The reviewer listened to the project's own generated sweeps and player tap. Radio is tuning and static only, with no bundled stations or tracks.

## Additional incorporated originals

| ID | Author and path | Changes and verification |
|---|---|---|
| C4 | Lead, [chassis](../Test/Assets/Lab/Chassis.cs), [cabin](../Test/Assets/Lab/Cabin.cs) | Runtime wheels, treads, switch assembly, dials, lamp lenses, wiper and interaction targets. Original unit geometry. [Cockpit](../evidence/phase0/menu/instruments.png) |
| C5 | Lead, [field effects](../Test/Assets/Lab/FieldEffects.cs), [test bed](../Test/Assets/Lab/Bed.cs), [interface](../Test/Assets/Lab/FieldUI.cs) | Weather instances, changing local mesh, menu and overlays. [Field view](../evidence/phase0/menu/playground.png) |
| S5 | Lead, [motor mixer](../Test/Assets/Lab/MotorSound.cs) | Original procedural combustion pulses, load and speed response, filtered road, droplet impulses and tuner. [Offline sweep](../evidence/phase0/delivery/motor.wav), [player DSP tap](../evidence/phase0/delivery/live-mix.wav) |
| E1 | Unity Technologies, local Unity 6000.3.20f1 installation, [package lock](../Test/Packages/packages-lock.json) | Bundled HDRP template settings and Lit material, Unity primitive meshes, built-in UI font, editor and player runtime under the installed Unity software and package terms. No sample artwork. No new licence acceptance |

C4, C5 and S5 are project originals dated above with local sources, no external asset URL, no additional stock attribution and no grant of rights on behalf of the owner. Evidence captures are the project's own rendered output. The test executable requires its adjacent Unity runtime files.

