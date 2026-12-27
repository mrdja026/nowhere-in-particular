# P07 independent visual review

Reviewer `/root/visual`, 27 December 2026 local. I did not create the assets, renderer, scenes or captures. Owner art approval is pending. The initial player build starts with `73778a81`. This review is scoped to the images and motion sequence cited here.

**Initial recommendation.** Use A as the basis for daylight. The warm wagon and cooler hills frame each other well, especially on the [open road](../evidence/phase0/review/render/corridor.jpg). Lift shadows and relight the night. B's diffuse shadows make the rear wheel, tyre and rack easier to see, but the haze flattens the timber, rock and inlet. This is a choice between two bundled looks. It cannot isolate which change to atmosphere, colour transform or surface finish mattered most.

## Method and paired results

The [sidecar table](../evidence/phase0/review/render/views.csv) records seed 711, frame numbers, pose, FOV and weather. Each pair used the same view, time, weather and geometry with only the P07 candidate switched. P04 benchmarking suffixes identify streaming methods, separate from the P07 suffixes below. The links point to 640-pixel inspection previews. [Original 2560 × 1440 PNGs](../evidence/phase0/render/) and [luma measurements](../evidence/phase0/review/render/luma.csv) are retained. FFmpeg using `format=yuv444p,signalstats,metadata=print` on the original PNGs reports limited-range code values, black 16 and reference white 235. Each cell gives mean / 90th percentile. This is a screen readability check, independent of monitor calibration or scene irradiance.

| View | A, warm | B, cool | Reading |
| --- | --- | --- | --- |
| Day | [53.2 / 92](../evidence/phase0/review/render/day-A.jpg) | [91.5 / 134](../evidence/phase0/review/render/day-B.jpg) | A separates the warm paint and cool road. Shadowed tyres merge with asphalt. B preserves both tyres but reduces atmospheric depth. |
| Night | [17.3 / 19](../evidence/phase0/review/render/night-A.jpg) | [26.1 / 34](../evidence/phase0/review/render/night-B.jpg) | Most of A lies within three codes of black. B retains a crest line and some pillars. Headlight pools are localised and the truck lacks visible rear lighting. |
| Snow | [57.8 / 85](../evidence/phase0/review/render/weather-A.jpg) | [101.8 / 130](../evidence/phase0/review/render/weather-B.jpg) | B reads as winter immediately. Both use nearly uniform cover across steep and level surfaces and leave a crisp dark shoulder. |
| Cabin | [47.7 / 62](../evidence/phase0/review/render/cabin-A.jpg) | [85.3 / 105](../evidence/phase0/review/render/cabin-B.jpg) | A retains warm wood and shutters. Strongly outlined roof sits well against the hillside. Both yards are bare. |
| Inlet | [71.8 / 93](../evidence/phase0/review/render/inlet-A.jpg) | [114.6 / 135](../evidence/phase0/review/render/inlet-B.jpg) | A makes the piers and water legible. B almost loses the bridge against the shore. The far cliff has tall bands of alternating grass and rock. |

## Reference comparison

I inspected the [artist's truck](../tools/art/Rear.png), [alternative angle](../tools/art/Front.png) and [scenery](../tools/art/Scenery.png) directly. I checked the reference pages linked below. Several external thumbnail requests returned unavailable images or only metadata. External comparison uses documented subject, proportions and construction. The local Blender previews supply the detailed visual comparison.

* **Vehicle.** The [period hardtop reference](https://commons.wikimedia.org/wiki/File:1980_Toyota_Land_Cruiser_(FJ40)_hardtop_(26042130985).jpg) and [Art register R02](Art.md) establish the category and scale. In the [player detail](../evidence/phase0/review/render/detail.jpg) the tall cabin, externally mounted spare, slender pillars, bright trim and luggage retain the modeller's silhouette. The daylight sky leaves the interior starved of fill. Window openings are empty, so it reads as a fair-weather truck in the snow. The layered paint and trim are more convincing than the mirror face and doors.
* **Forest and cabin.** The [spruce](https://commons.wikimedia.org/wiki/File:Picea_abies_(454263076).jpg) and [alpine hillside huts](https://commons.wikimedia.org/wiki/File:Cabanes_sur_la_pente,_Lauchernalp,_Valais.jpg) suggest varied crowns, timber and shelter on a slope. Tapered tiers, irregular boughs, sheltered door and timber courses retain identity in the player. The same tree silhouette recurs often. The [interior](../evidence/phase0/review/render/revisit.jpg) shows readable wall grain but the bench tops and ceiling are almost black.
* **Coast.** The [Senja bridge and tunnel](https://commons.wikimedia.org/wiki/File:Fv86_road_crossing_Gryllefjorden_into_tunnel,_Senja,_Troms,_Norway,_2014_August_-_2.jpg) suggests a crossing carried into rock. The [approach](../evidence/phase0/review/render/changes.jpg) has convincing perspective and rail spacing. Its portal looks like a boulder balanced over the road. The [twin falls](https://commons.wikimedia.org/wiki/File:00_N223_L%C3%A5tefossen_-_Norwegen.jpg) motif appears in the inlet as vertical white ribbons ending above a steep bank. No convincing downstream pool or impact spray is visible.

## Initial defect register

| ID | Severity | Observation and recommended test |
| --- | --- | --- |
| V01 | High | The [video contact sheet](../evidence/phase0/review/render/timeline.jpg) is vertically inverted. Correct the D3D capture or apply a single vertical flip on export. Verify the upright first and final frames. |
| V02 | High | Night A loses most context despite passing the freshness check. Lift night exposure and add practical light sources. Recheck vehicle edges, verge, markings and cabin under both treatments. |
| V03 | High | The [cockpit](../evidence/phase0/review/render/cockpit.jpg) headliner fills roughly one third of the frame. The analogue instruments and switches are cut off. Lower the eye and tilt down a little. Verify road and dash simultaneously. |
| V04 | Medium | The vehicle rack cuts across the cabin and a large tree crowds the left of the day frame. Test a front three-quarter angle with the cabin separated or outside frame, retaining a complementary elevation. |
| V05 | Medium | Ground the tunnel cap and high boulders into the slope. Break up vertical colour bands, add shoreline or cascade contact detail. Verify from inlet and approach. |
| V06 | Medium | Snow reads as a tint. Show depth at the verge and tyre travel, or document the approximation. Rain switches are abrupt. Ease atmospheric change while retaining immediate state changes for diagnostics. |
| V07 | Low | [Photo](../evidence/phase0/review/render/photo.jpg) shows selective focus but most of the interesting scenery sits beyond it. Use a more distant focus or a named focal subject for the default walking test. |

## Motion and rendering

Inspected every fifteenth frame and the [largest changes](../evidence/phase0/review/render/changes.jpg) with upright previews, then checked FFmpeg signalstats for [all 240 JPEGs](../evidence/phase0/review/render/crossing.txt). The two largest adjacent-frame average luma differences occur at frames 183 and 85, matching the clear/rain changes in the [scenario](../evidence/phase0/render/crossing.repro.json). No obvious missing deck, abrupt grove swap or shader flash appeared in the sampled crossing. Camera speed, dense fog, JPEG compression and this particular short path limit sensitivity to distant pop-in. This is a recorded sequence at 24 simulated frames per second. Benchmark timing is a separate experiment.

Both [native cinematic](../evidence/phase0/review/render/cinematic-native-A.jpg) and [upscaled cinematic](../evidence/phase0/review/render/cinematic-upscaled-B.jpg) frames retain the central vehicle and tunnel silhouette. Narrow trim and rail edges are softer on the [upscaled performance](../evidence/phase0/review/render/performance-upscaled-A.jpg) shot than on [native performance](../evidence/phase0/review/render/performance-native-B.jpg). These views end in a tunnel, so they provide little evidence about distant foliage detail.

## Revised player review · f4d6ec8b

**A is the stronger candidate for the next owner review.** The revised near, middle and distant views now hold together in daylight and snow. At night both treatments retain the road and vehicle silhouette. A separates warm lamps from cool sky more clearly. B preserves a little more shadow detail but still reduces separation across the inlet and the cabin.

[Revised source captures](../evidence/phase0/review2/) and [paired camera records](../evidence/phase0/review/review2/views.csv) confirm seed 711 and matching poses within each revised pair. The day, night and snow camera has moved from the first run. Changes in whole-frame luma combine lighting, composition and geometry. Values below follow the same mean / 90th percentile protocol in the [revised measurements](../evidence/phase0/review/review2/luma.csv). Scores are the reviewer's visual judgement, separate from measured luma and owner acceptance. On this five-point scale 1 means unreadable, 3 means legible with conspicuous visual defects, and 5 means a convincing reference frame throughout.

| View | A luma | B luma | A / B score | Retest |
| --- | --- | --- | --- | --- |
| Day | [85 / 144](../evidence/phase0/review/review2/day-A.jpg) | [110 / 162](../evidence/phase0/review/review2/day-B.jpg) | 4 / 3 | Much cleaner layering, daylight fill, road and cabin contrast. The left rear corner and rightmost eave are clipped. |
| Night | [38 / 59](../evidence/phase0/review/review2/night-A.jpg) | [50 / 70](../evidence/phase0/review/review2/night-B.jpg) | 4 / 4 | Both retain usable visibility beyond the headlight pool. Tail lamps and reflective posts separate from the verge. |
| Snow | [105 / 146](../evidence/phase0/review/review2/weather-A.jpg) | [130 / 164](../evidence/phase0/review/review2/weather-B.jpg) | 4 / 3 | Snow particles and road grain read well. The shoulder remains dark with an abrupt boundary. |
| Cabin | [68 / 91](../evidence/phase0/review/review2/cabin-A.jpg) | [95 / 120](../evidence/phase0/review/review2/cabin-B.jpg) | 4 / 3 | Timber, shutters and foreground grain now separate. A's warmer timber fits the wagon palette. |
| Inlet | [101 / 132](../evidence/phase0/review/review2/inlet-A.jpg) | [127 / 152](../evidence/phase0/review/review2/inlet-B.jpg) | 3 / 3 | Shore rocks, glacial colour, vegetated terrain and the connected fall improve depth. The fall has a conspicuous tiled pattern. A narrow dark triangle cuts into the sky at upper right. |

* **V01 resolved in the revised sample.** [Crossing frames](../evidence/phase0/review/review2/timeline.jpg) are upright without a flip. The [first, last and transition checks](../evidence/phase0/review/review2/changes.jpg) show a continuous carriageway onto the bridge and into the tunnel. No gross geometry disappearance was observed in this sample. [All 240 frame differences](../evidence/phase0/review/review2/crossing.txt) put the largest change at frame 39 with a close tree passing the camera. At frames 85 and 183 the differences are 2.89 and 5.89, initially 7.24 and 10.00. Neither weather switch remains the largest single-frame change.
* **V02 and V03 resolved for the inspected task.** The road remains readable at night. The [revised cockpit](../evidence/phase0/review/review2/cockpit.jpg) now includes the road, gauge arcs and switches simultaneously. The far right control still reaches the frame edge. Physical lever differentiation would help operation.
* **V04 improved, edge crop remains.** The overlap is gone. Widen the field of view slightly to restore breathing room at both edges.
* **V05 improved.** The [buttressed portal](../evidence/phase0/review/review2/bridge.jpg) anchors the rock into the slope. The cascade now meets the waterline. Its alternating pale panels and static geometry remain conspicuous.
* **V06 improved.** The snow and rain are now visually distinct. Surface and verge transitions still look simplified.
* **V07 improved.** The [photo](../evidence/phase0/review/review2/photo.jpg) focuses on a group of firs. The [interior](../evidence/phase0/review/review2/revisit.jpg) gains definition, although furniture remains dark.

The revised sample resolves the three high-severity findings. These scores support an art-direction decision by the owner and apply only to the cited test builds.

## Final framing check · c6615586

**Recommend treatment A for owner review. V04 resolved.** The [daylight frame](../evidence/phase0/final/day-A.jpg) now contains the complete wagon and cabin on opposite sides of a clear road perspective. The 59° lens and increased camera distance preserve the spare wheel, rack and eaves across daylight, [night](../evidence/phase0/final/night-A.jpg) and [snow](../evidence/phase0/final/weather-A.jpg). The illuminated road and tail lamps remain legible after dark. The gravel now takes snow colour, eliminating the dark strip along the shoulder in this view. The [inlet](../evidence/phase0/final/inlet-A.jpg) no longer shows the upper-right sky sliver in its new framing. The patterned, static cascade remains the most conspicuous approximation. A camera crop cannot establish whether the underlying geometry outside this frame is fixed.

[Final paired pose records](../evidence/phase0/review/final/views.csv) and [luma measurements](../evidence/phase0/review/final/luma.csv) confirm matching A/B camera placement and continued night readability. A's night 90th percentile is 57, compared with 59 in the previous test and 19 initially. The final visual spot check covers the four linked A frames. The preceding paired review informs the recommendation. Approval remains with the owner.
