# A drive around Soundings

[Open the interactive field guide](FieldGuide.html) to compare three road layouts or browse full-size Windows captures and camera records. The discovery photographs are behind a toggle. The game has no designated destination.

![The first bridge](../../evidence/phase2/survey07/road0.png)

## Read the road

Seed **711** starts on the forest verge in Silver Inlet. Follow the main road straight at the first fork. Look across the water for the mountains of Rime Sound. After its tunnel the same route runs through Red Basin, curls round Cape Dory and crosses back to Silver Inlet. In a second circuit take a gold road at each fork. Slow down before the turn, especially on the alpine pass. The first side road leaves the trunk about **62 m** after the starting bay.

![North-up receiver](../../evidence/phase2/survey07/chart.png)

**P** brings the receiver into view. **O** cycles region, island and local scales. **Y** switches between north-up and heading-up. The red arrow gives the vehicle heading, cyan segments cross water, and gold lines take the longer way round. The tunnel follows the main-road colour. The route diagrams below pick it out in red. See the [map implementation](Chart.md) and [night view](../../evidence/phase2/walk07/nightgps.png). Close the map with P or F. A clear sustained look at an interesting structure adds a gold point and a geographical note. **Z** browses the notes and dismisses the final card. You can retrace the road on this journey. Another journey clears the records, even with the same seed.

| Island | Main road on 711 | Longer alternative | What changes |
|---|---|---|---|
| Silver Inlet | R0 · 1,288 m | R4 · 1,420 m gravel | Moist slopes, deep pine shade, exposed stone and moving water |
| Rime Sound | R1 · 1,288 m | R5 · 2,203 m mountain track | A roughly 106 m bore on the main, switchbacks, thinning tree cover, low temperatures and snow higher up |
| Red Basin | R2 · 1,306 m | R6 · 1,485 m dirt | Banded rock, dry ground, sparse cacti, a slippery road after rain |
| Cape Dory | R3 · 1,307 m | R7 · 2,266 m gravel | Wind exposure, coastal pines, water views and a winding return |

Each pass replaces the middle of its main road. Keep 352 m of the main at either end when calculating the long route. Main roads start and finish in the middle of a strait. There are four bridges, eight fork or merge points and two bridge designs. An asphalt lap is **5.19 km** on 711. Taking every pass gives **10.19 km**. The complete network has **12.56 km** of distinct centrelines. The automated laps drive about 50 m of additional overlap to prove return. GPS and road design use 3D arc metres.

## Variation and scale

| Seed | Start tested | Main / pass circuit km | Forest km | Mountain km | Alpine snow km | Coast km | Desert km |
|---|---|---:|---:|---:|---:|---:|---:|
| [711](../../evidence/phase2/geography/route-711.svg) | Forest | 5.19 / 10.19 | 3.194 | 1.084 | 0.891 | 5.143 | 2.251 |
| [1823](../../evidence/phase2/geography/route-1823.svg) | Desert | 5.05 / 10.27 | 3.319 | 1.070 | 0.909 | 4.919 | 2.285 |
| [4819](../../evidence/phase2/geography/route-4819.svg) | Coast | 5.48 / 10.22 | 3.268 | 1.020 | 0.873 | 5.242 | 2.479 |

Try 712 for snow or 715 for a mountain start. Fresh journeys draw a random seed, then select one of five verge locations. The exact biome boundary depends on the seed. Parking, wheel support and driving off were tested on these examples. No guarantee covers every integer seed.

[Survey figures](../../evidence/phase2/geography/network.json) count each network segment once, assigned to the dominant biome at its first sample. These measure road exposure including water crossings. Weather can change grip within any of them. The [generation comparison](Civil.md) measures different ridge profiles and horizontal alignments. Alternate roads shift by 18–27 m RMS relative to 711 for these two seeds. The four island quadrants, landing points, order, road connectivity and number of templates stay constant. Each template follows the procedural midpoint and tangent of its pass. This is a deliberately compressed test of travel and return. A 15 m/s driver reaches successive pass midpoints on 711 about **2.8 minutes apart**. The 5–15 minute design cadence and hour-long biome stretches are beyond this region. The main circuit can be driven without seeing a single landmark card.

## What stays loaded

The playable region uses a local frame centred on the sea with island centres at ±700 m on each horizontal axis. West is negative x and north is positive z. The low-detail land grid can span 28 × 28 tiles of 96 m. Deep offshore tiles are omitted. The ocean extends beyond the land. Going below −1.2 m or beyond ±1,400 m in either horizontal coordinate recovers the car. The local camera sees up to 1,900 m. Islands do not require loading screens.

All road decks, collision, bridges, landmarks and distant terrain stay resident. The near window is at most 9 × 9 tiles. When walking, up to another nine protect the parked car. A detailed tile has 64 cells across and a 193 × 193 ground image. The coarse terrain uses 32 cells across. Odd edge samples of fine meshes are placed on coarse edge segments. Matching boundary normals use common world-space samples. Terrain is cut below the road and grades back into the natural surface outside the shoulder. Tile priorities project the car up to 80 m ahead. Fine detail, plant instances, trunk proxies and ground collision turn over behind the driver. The far terrain has no detailed vegetation. It can be visible coming in at the edge of the near window. See [streaming](../../Test/Assets/Lab/AtlasStream.cs) and [botany](Botany.md).

The GPS, procedural marks, vehicle and lodge lamp belong to the current journey. The lamp retains its setting across terrain eviction. The structure remains in memory. Tyre marks have a periodic 24-second cleanup, and snow and wetness use the prototype's active surface patch. The weather evolves in play and the clock completes a day in 30 minutes. This slice does not model persistent deformation or a separate weather history for every tile. The other three monuments have exterior detail and closed access. The lodge is furnished and accessible.

## Photograph a place

Stop, apply B and use Q. If the driver's side is blocked, the vehicle checks the other side. Approach a building on foot. Use 1 for the camera, scroll to frame, X for focus or comma and period for fine adjustment. Minus and plus change exposure. Y toggles an optional tilt-shift treatment on the print. The live finder retains the adjustable depth-of-field lens. The print filter softens the image outside a sloping band and leaves the centre sharp. It approximates a miniature effect in image space. Click to expose. Esc opens the last-print viewer. PNG and JSON share a timestamp and journey suffix.

<details>
<summary>Open photographic examples with location spoilers</summary>

- [Standard view of the falls](../../evidence/phase2/survey07/prints/20261227-072605-3160909-1f761af7.png) and [settings](../../evidence/phase2/survey07/prints/20261227-072605-3160909-1f761af7.json)
- [Tilt-shift print in Red Basin](../../evidence/phase2/walk07/prints/20261227-072700-4140149-950591c6.png) and [settings](../../evidence/phase2/walk07/prints/20261227-072700-4140149-950591c6.json)
- [A photograph after a full circuit](../../evidence/phase2/trip07/prints/20261227-072935-6582799-b17b114a.png) and [settings](../../evidence/phase2/trip07/prints/20261227-072935-6582799-b17b114a.json)

</details>
