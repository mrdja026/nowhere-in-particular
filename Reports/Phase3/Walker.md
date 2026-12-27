# The walker

The same driver who operates the Kestrel can look down at a field parka, canvas trousers, cuffed socks and laced boots. Hold the right mouse button and look down on foot. Maximum downward pitch is 86°. The first-person camera stays at the established 1.65 m eye height. The coat moves with breathing and shoulder rotation. Boot plants follow horizontal displacement, so walking into a wall cannot drive a repeating step cycle.

![Blender fit at the existing 78 degree vertical field of view](../../tools/art/walker-fit.png)

This is an offline Blender pose study. The first fit hid nearly all the laces. Moving the pelvis back and reducing knee bend uncovered the boot uppers without shifting the eye or changing the walking collider.

I checked the [Floe3 scenario](../../evidence/phase3/snow02/scenario.json) at 1600 × 900. The [sole metadata](../../evidence/phase3/snow02/boots.json) measures 272 mm between both boots on the verge. In the [parked view](../../evidence/phase3/snow02/boots.png) both boots, cuffs, gloves and jacket are visible. In [mid-stride](../../evidence/phase3/snow02/stride.png) the forward leg clears the hem. [Eight boot contacts](../../evidence/phase3/snow02/checks.tsv) registered on the walk. [Turning back](../../evidence/phase3/snow02/prints.png) and [returning after terrain eviction](../../evidence/phase3/snow02/return.png) show alternating marks. At this stage their blue colour against bare pavement looked unconvincing and the final drying check failed. These are early implementation checks by the author. See the Phase 3 acceptance evidence for the final result and independent review.

## Implementation and alternatives

[Walker.cs](../../Test/Assets/Lab/Walker.cs) loads five authored mesh parts and reuses the driver's glove, forearm and shoulder assets. The glove holds a relaxed pose between grip and release. A shadow-only hood closes the silhouette above the collar. Both boots tilt to the contact normal. The planted leg retains a world-space support while the opposite foot swings. Each knee is solved from the ankle, hip and forward bend direction. Changing direction can adjust the swing destination. A short first step, settling steps and a turn toward lateral travel ease the transition from rest. Large position changes reset both soles without emitting a false print. Leaving walk mode disables the entire rig.

Each supported landing that moves more than 5 cm invokes BootContact with the world-space sole centre and rotation. [Trails.cs](../../Test/Assets/Lab/Trails.cs) owns imprint eligibility, lifetime and step sound. The rig has no colliders and does not change the interaction ray, driving solver or player position.

[Offline checks](../../tools/art/walker_check.py) compare a body-relative sinusoidal stride with a fixed support and a smooth swing, both over 0.78 m. At 121 uniformly spaced samples on a level plane the maximum shift of the supporting sole was 82.09 mm for the sinusoid and 0 mm for the fixed support. Each of the two swing profiles had at least 2 mm vertical clearance including the endpoint. These are ideal motion calculations. They exclude collisions, changing support, time quantisation and uneven surfaces.

The binary check passed for all five meshes, including finite positions and UVs, unit normals, valid triangle indices, positive volume, no zero-area triangles and a boot envelope of 130 × 232 × 302 mm. SHA-256 of Walker.bytes is `7ba4d285e9bd07590cd64ad3f562baf2b9e343844001f681a1249b057561d698`.

## Verification and limits

Rebuild from the repository root with Blender 5.3.1 in background mode. The preview option renders the relaxed glove, sleeve and two-link leg poses. The checker needs Python and NumPy.

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe' -b -t 4 --factory-startup --python-exit-code 2 -P tools/art/walker.py -- preview
python -B tools/art/walker_check.py
```

In Test, exit using Q on a clear shoulder. Use the F1 command `look 0 86` or hold the right mouse button. Walk forwards, reverse, sidestep and turn. Stop and wait for the recovery step, then check both soles. Look back over soft ground for alternating impressions. Aim at the horizon with the physical camera to check the normal field of view. Walk back to the vehicle and use Q to return. WalkerVisible, LeftBoot and RightBoot are also exposed through the inspector as walker, leftSole and rightSole. WalkerSteps counts contacts before filtering by terrain.

The existing 3.4 m/s walking speed implies a brisk cadence. There is no separate slow gait. Boot support uses one ray per active swing sample. A shoe can overhang an abrupt ledge or intersect the ground at the toe on a sharp crease. Cloth uses overlapping rigid parts with small length adjustments. Extreme turns, steep grades and close obstacles can show intersections. Head motion stays separate from body motion for photography. The original hand-held camera remains mounted to the view, and the walking hands do not grip it. The on-foot rig is intended for first person only.

## Source register

Stock specialist, 2026-12-27. The following external items are references only. Each link records the creator and licence on its source page. No external file is stored, modified or redistributed. Web search exposed descriptions and licence metadata. Direct image display and audio playback were unavailable in that search, so the stock references were not assessed pixel-by-pixel or by ear.

| Source | Creator | Licence | Use |
|---|---|---|---|
| [Hiking boots](https://commons.wikimedia.org/wiki/File:Hiking_boots.jpg) | Daniel Case | CC BY-SA 3.0 | Hiking footwear reference |
| [Tourist gaiters](https://commons.wikimedia.org/wiki/File:Tourist_Gaiters.jpg) | Carivaldi | CC BY-SA 3.0 | Layering around the ankle |
| [Gait cycle](https://commons.wikimedia.org/wiki/File:Gait_Cycle.png) | Rlawson9 | CC BY-SA 3.0 | Stance and swing timing |
| [Fresh snow impression](https://commons.wikimedia.org/wiki/File:Footprint_in_Snow.JPG) | Rosa-Maria Rinkl | CC BY-SA 4.0 | Contact context |
| [Mink track in mud](https://commons.wikimedia.org/wiki/File:Footprint_in_mud.jpg) | Virginia State Parks | CC BY 2.0 | Mud context only |
| [Footsteps on snow](https://freesound.org/people/xkeril/sounds/611277/) | xkeril | CC0 | Boot crunch recording description |
| [Walking through thick wet mud 2](https://freesound.org/people/walthamstow_walker/sounds/543930/) | walthamstow_walker | CC0 | Close field recording description |

Incorporated work is original to this project. [walker.py](../../tools/art/walker.py) generates [Walker.bytes](../../Test/Assets/Resources/Walker.bytes), including a turned welt, tread blocks, crossed laces, ribbed cuffs, pocket flaps and brass hardware. The existing [Glove.bytes](../../Test/Assets/Resources/Glove.bytes) came from [glove.py](../../tools/art/glove.py). Only runtime instances change pose. Both scripts retain their own material palettes. No stock meshes, textures or recordings were imported.
