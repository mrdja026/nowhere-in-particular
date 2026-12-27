# Fell • Independent visual review

27 December 2026. Reviewer optics. Test only. I reviewed recorded Windows player output and photographic references. I did no runtime authoring. These findings confer no approval.

## Pilot review

**Photographic realism fails.** The new body, seats, luggage, lamp construction and legible rear silhouette improve the vehicle. The daylight finish, glazing, cliff edges, roadside surface changes and repeated shore geometry keep it visibly synthetic. The lodge wedge, detached outcrops, coastal tree streaks and snowy cactus silhouettes are absent in the specific views below.

The [pose checks](../../evidence/phase41/optics/poses.csv) compare the saved camera transforms. Across four Alder and Knoll2 driving views on 711 the camera moved at most 4.1 mm between builds. The 63817 lodge, lighthouse and waterfall views have identical camera positions, fields of view and headings to the precision checked. These are scene comparisons with multiple changes. The sheets use resized frames. Adjacent PNG and JSON files are the full-size evidence.

### Vehicle

I inspected both photos in the browser on 27 December. They are reference only. No local copies, tracing, textures or game assets were made from them.

- [1980 FJ40 hardtop by Jeremy](https://commons.wikimedia.org/wiki/File:1980_Toyota_Land_Cruiser_%28FJ40%29_hardtop_%2825439621823%29.jpg) under [CC BY 2.0](https://creativecommons.org/licenses/by/2.0/). The rear quarter glass catches a broad pale reflection. The rounded gaskets, recessed metal returns, slight tyre contact flattening and dense shadow under the body give a sense of weight.
- [1971 Series III hardtop by Calreyn88](https://commons.wikimedia.org/wiki/File:1971_Land_Rover_Series_III_88_Hardtop_2.3D.jpg) under [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/). The curved red wing and bonnet carry distinct sky highlights. The unlit fluted headlamp has silver and dark facets. Reflections cross the front glass while the cabin remains visible. The reference light is softer than the sunny game view. Judge the way highlights follow the shapes, not absolute brightness.

[Estuary on the left and Knoll2 on the right](../../evidence/phase41/optics/vehicle.jpg) show nose, side, open door and rear. [Knoll2 details](../../evidence/phase41/optics/details.jpg) show wheel, latch, engine bay, tied load, rain, snow, night and low sun. [Alder and Knoll2 matched gameplay](../../evidence/phase41/optics/approach.jpg) shows the actual scale of the change from the seat and chase camera.

| View | Finding | Focus for correction |
|---|---|---|
| [Side and wheel](../../evidence/phase41/steel03/frontaxle.png) | Deeper arch returns, real tread silhouette, steel rim detail, weight under the truck. The rim and tyre are very clean against uniformly streaked orange paint. | Soften parallel vertical streaks and the black dirt line, vary the affected area by panel, add subtle local roughness at tyre contact. |
| [Front](../../evidence/phase41/steel03/nose.png) | The bezel and grille have depth. The lamps look like dull cream caps and the top of the body lacks the broad reflected highlight seen on the Series III. | Increase reflector contrast while lamps are off and keep bright reflections confined to curved panel edges. |
| [Interior](../../evidence/phase41/steel03/step.png) and [handle](../../evidence/phase41/steel03/detail.png) | The rolled, upholstered seats, door surface and rim read clearly. At this angle some glazing looks entirely absent. | Preserve dashboard contrast and add a restrained exterior sky reflection. Avoid obscuring the driver's view. |
| [Roof](../../evidence/phase41/steel03/rack.png) and [rear](../../evidence/phase41/steel03/tail.png) | The roll, webbing and case read independently in chase view, a strong improvement over the old rectangular bundles. The rear glass outlines are very square. | Retain the fitted gear. Soften seal corners where the silhouette permits. |
| [Rain](../../evidence/phase41/steel03/rain.png) and [snow](../../evidence/phase41/steel03/snow-rear.png) | Wet bonnet and warm lamps stand out well. High-contrast speckling coats unrelated paint areas at very similar densities. | Concentrate heavier spray rearward from each wheel and allow local streaks and thinner runs higher up. |

### World and ground

[63817 comparisons](../../evidence/phase41/optics/forest.jpg) show Alder on the left and Knoll2 on the right in rows one through three. The final road 6 row compares Estuary with Knoll2.

- The white wedge and floating brown discs behind [the lodge](../../evidence/phase41/cliff03/mark4.png) are gone. The new slope rolls into the clearing. The light rock is still close in value throughout.
- [The lighthouse](../../evidence/phase41/cliff03/mark7.png) loses the vertical tree smears and the Estuary foreground branch. The sea now reads as a continuous surface. Ripple spacing in the distance is still repetitive.
- [The falls](../../evidence/phase41/cliff03/overlook.png) have better impact mist and less vertical texture stretching. The symmetric wall and repeated bands resemble a stepped arena. The upper valley remains unnaturally smooth. [Road 6](../../evidence/phase41/cliff03/road6.png) and [the wind pump](../../evidence/phase41/cliff03/mark6.png) show hard, pointed seams between bright strata and blurred ground. Vary wall height, bedding and colour. Mix rubble into the base instead of leaving a long exposed sawtooth edge.

[Foot-contact comparison](../../evidence/phase41/optics/contact.jpg) alternates Alder lodge07 and Press stride01 within each pair. Each frame is nearest the contact's plantSec on the recorded tapSec clock. In the first two rows, Alder frame 210 is labelled mud with the boot still over gravel. In Press, frame 226 is gravel at the lip and frame 241 is mud past the lip. This supports the correction on the outward walk. The return camera points at the car, so the returning foot cannot be verified from rows three and four. The [road edge](../../evidence/phase41/freeze03/edge.png) still looks sharply cut even though [the grid test](../../evidence/phase41/freeze03/checks.tsv) finds 109 gravel and 224 muddy contacts with no support mismatch.

[Winter check on 711](../../evidence/phase41/optics/winter.jpg) shows dry basin, snowfall, mountain and the return to the basin in the first four frames. I see low tufts and dry trunks, no tall branched cacti. The recorded juniper count is 1,569 on both visits. Snow coverage ends in a hard contour against the exposed red slope.


[Cross-check on 97531](../../evidence/phase41/optics/headland.jpg) pairs Alder and Knoll2 at the lodge, lighthouse and falls, then Knoll2 dry and snowy basin. The same corrections hold in these views. The [second winter log](../../evidence/phase41/freezeB03/checks.tsv) retains 1,684 junipers and finds 116 gravel and 217 muddy contacts with no support mismatch. The waterfall wall's repeated grooves and sharp edge between exposed sandstone and snow recur. Similar-looking trees are still visible in groups despite more varied crown heights.
