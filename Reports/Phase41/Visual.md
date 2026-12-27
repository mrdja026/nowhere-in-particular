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

## Moraine Test review

**Photorealism remains below the reference.** The visible fixes in the final body and storm response justify keeping them in Test. Exterior observations below use the parked camera. The body panel that looked like stained wood in the earlier trial now reads as painted metal. A truck at this distance still lacks the range of sharp and broad reflections in either hardtop photograph.

I checked build `853bc638` against the original reference photographs above and the preserved Windows captures. The [14 matched camera pairs](../../evidence/phase41/optics/MorainePoses.csv) differ by at most 5.53 mm and 0.006° in yaw with identical fields of view in each pair. All use the cinematic preset.

| Area | Finding |
|---|---|
| [Paint and lamps](../../evidence/phase41/optics/MoraineCoach.jpg) | **Improved.** Knoll2 left, Moraine right. Vertical door streaking and the ruler-straight dark scuff have receded. The unlit reflector looks silver. It still has a milky centre. The crown of the bonnet catches light more convincingly from inside than from the front. |
| [Glazing and interior](../../evidence/phase41/garage08/detail.png) | **Improved.** The broad blue-grey sky reflection makes it clear the window is closed. Steering wheel, instruments and seats are still visible through it. The large rectangular rear panes and straight seals look manufactured with very little variation. |
| [Tyres, cargo and hinges](../../evidence/phase41/optics/MoraineClose.jpg) | **Detail pass, physical presence partial.** Open panels expose the upholstery, hinges and underside reinforcement. Belts follow the bedroll. The front tyre has a strong ground shadow, very clean sidewall and nearly circular loaded profile. The mud layer goes from sparse to broad speckling with little evidence of directional spray. |
| [Day, rain, night and snow](../../evidence/phase41/optics/MoraineSeat.jpg) | **Readability pass.** Alder left, Moraine right. Softer panel spill leaves dials and navigation distinguishable at night. The rain highlight on the bonnet is very bright. The foot of the conspicuously patterned cliff on the left is more visible from the seat than it was in Alder. |
| [Low sun, rain, fog and snow](../../evidence/phase41/optics/MoraineWeather.jpg) | **Partial.** Haze separates near and far trees. The windscreen shows distinct wiped and packed areas. Rain streaks remain very uniform at eye height. Snow on the ground looks flat outside the exposed patches. |
| [Lodge and basin](../../evidence/phase41/optics/MoraineWorld.jpg) | **Specific defect pass on 63817.** Alder left, Moraine right. The white wedge, floating disc rocks and upright cacti at the wind pump have gone. The cut at the pump loses the sharp bright plate seen in Knoll2. Blurry banks and clusters of similar tree shapes remain. |
| [Lighthouse](../../evidence/phase41/lodgeVista/mark7.png) and [falls](../../evidence/phase41/lodgeVista/overlook.png) | **Coastal streak fix passes on 63817.** The sea is continuous behind the trees. The smaller ripples still repeat towards the horizon. Darker stone beside the falls cuts the glare from Knoll2. The bowl remains too symmetric and stretches vertically above the lip. |

### Snow and mud

The [winter comparison](../../evidence/phase41/optics/MoraineFrost.jpg) follows seed 711 on the left and 97531 on the right through dry basin, snowfall, mountain, return and a close look at the wet shoulder. **Cactus regression passes on both.** The sampled views contain shrubs, snags and tufts without the upright branched forms visible in Alder. The recorded population survives the weather change and eviction. Snow still meets the orange slope at a conspicuous serrated line.

| Run | Junipers before and after | Gravel | Mud | Support mismatches |
|---|---:|---:|---:|---:|
| [711](../../evidence/phase41/winter08/checks.tsv) | 1,569 | 109 | 224 | 0 |
| [97531](../../evidence/phase41/winterD/checks.tsv) | 1,684 | 116 | 217 | 0 |

**Support classification passes. Visual blending remains partial.** All 666 recorded grid samples agree with the upper surface. The meeting of the two materials is wavy yet abrupt. Loose gravel and dark moisture could break up the transition on both sides.


[Outward walk on 711](../../evidence/phase41/optics/MoraineMud.jpg) pairs the two last gravel contacts and first two mud contacts from Alder, left, and Moraine, right. I matched each logged plant to the closest camera frame on the audio clock. Moraine frame 209 still shows the right boot on gravel. At the first mud event the left boot straddles the material boundary with its toe over wet ground, unlike Alder frame 210. [Crops at original scale](../../evidence/phase41/optics/MoraineSole.png) show frames 223–225. The [motion log](../../evidence/phase41/lodge08/sync.csv) increases from 13 to 14 contacts between frames 223 and 224, bracketing the [10.410667 s plant](../../evidence/phase41/lodge08/contacts.csv) to about 21 ms either way. **The one-step lead appears resolved here.** The [return view](../../evidence/phase41/optics/MoraineMudBack.jpg) still faces the vehicle. It cannot establish where the boot lands.

### Driving view

[Ten frames from the 32-second drive](../../evidence/phase41/optics/MoraineDrive.jpg) show the driver's grip settle and the [switch to chase view](../../evidence/phase41/drive08/sync.csv) between frames 454 and 455. Mirrors, route and dials remain distinguishable in the cab. The roof load and spare stay legible at chase distance. Long, similar rows of narrow conifers and the smooth exposed banks are especially conspicuous along this straight. These sampled frames cannot establish motion smoothness.

### Same-build vehicle comparison

[The control sheet](../../evidence/phase41/optics/MoraineGlass.jpg) pairs [glassB](../../evidence/phase41/glassB/scenario.json) on the left with [garage08](../../evidence/phase41/garage08/scenario.json) on the right, both Moraine at seed 711. [Camera positions](../../evidence/phase41/optics/MoraineGlassPoses.csv) agree to 0.27 mm across the front, side, driver and wet rear views. The control enables both `stock` and `simple` at 1920 × 1080. The standard setup disables both at 2560 × 1440. Both [control](../../evidence/phase41/glassB/detail.json) and [standard](../../evidence/phase41/garage08/detail.json) detail records say `glassFine: true`. The comparison supports a judgement of the combined appearance only. Resolution and the two switches vary together.

**Retain the standard finish in Test.** The left window looks open and the paint is flat. On the right the glazing picks up the sky, the lower door shows wear and the bonnet catches a shaped reflection. The road remains easy to see from inside. The darker grille and wheel spokes lose a little contrast. Both wet views expose similarly even spatter across the door and quarter panel. The wetting pattern and contact detail still fall short of the photographic target.

## Talus Test review

**Talus supersedes Moraine. Photographic parity still fails.** The most visible new improvement is damp gravel along the muddy shoulder. The fixed window appearance, instruments, fitted load and winter planting survive. The main gaps are the light response of the vehicle, the abrupt end of surface reflections, repeated tree silhouettes and the cliff profile.

I checked [19 camera pairs](../../evidence/phase41/optics/TalusPoses.csv) using the Windows captures for `e0584a4c`. The largest position difference is 2.96 mm. Fields of view match. Two landscape pairs differ by 0.01 game hours at the precision shown. The contact sheets are resized. The centre crops of the boot contacts retain the original pixel scale.

### Wet shoulder and foot placement

In [the matched ground views](../../evidence/phase41/optics/TalusEdge.jpg), Moraine is on the left and Talus on the right, with 711 above 97531. Damp gravel and scattered stones break up the bright orange strip. **Colour transition improved, reflection transition incomplete.** The darkened band remains conspicuous on the right of 97531. Bright flecks stop close to the same contour. A gradual change in roughness and small wet patches on the gravel would soften this cue.

I sampled the 1920 × 1080 PNGs at eight evenly spaced horizontal positions per seed. I located the boundary on Moraine and reused the [same coordinates](../../evidence/phase41/optics/TalusShoulder.csv) in Talus. The values below are median absolute differences between paired 36 × 36 pixel patches centred 45 pixels above and below the boundary. Each patch uses median rounded luma (0.299 R + 0.587 G + 0.114 B) and median red minus blue on the 8-bit image. These describe the visible strip at this angle only.

| Seed | Luma difference, Moraine → Talus | Red minus blue difference, Moraine → Talus |
|---|---:|---:|
| 711 | 16 → 7 | 20.5 → 3 |
| 97531 | 10 → 8.5 | 12 → 3.5 |

[Outward walk on 711](../../evidence/phase41/optics/TalusMud.jpg) pairs Moraine frames 194, 209, 224, 239 on the left with Talus frames 210, 226, 241, 256 on the right. These are matched by contact order around the change. The stride differs between runs.

- **Outward contact passes.** [Frames 225–227 and 240–242](../../evidence/phase41/optics/TalusSole.png) show the left boot reaching the lip at frame 226 (last gravel, 10.218667 s) and the right boot well into reflective ground at 241 (first mud, 10.730667 s). The [contact counter](../../evidence/phase41/lodge09/sync.csv) increases on those frames. The [plant and onset log](../../evidence/phase41/lodge09/contacts.csv) agrees. The camera samples about every 35 ms, so this supports step placement only.
- **Return contact unverified visually.** [Threshold and return frames](../../evidence/phase41/optics/TalusBack.jpg) show 406/421 at the lodge, 687/702 on exit and 880/895 at the gravel return. The camera faces forward. Prints are visible but the planted sole is hidden.

### Vehicle, weather and landscape

| Check | Observation |
|---|---|
| [Body, tyres and luggage](../../evidence/phase41/optics/TalusCoach.jpg) | **Improved over Alder, below reference.** The seams, hinges and bedroll straps now read convincingly. Against the FJ40 photograph, the tyre still carries little visible load and the window corners remain square. The unlit reflector is pale at its centre and the bonnet lacks the curved reflected bands in the Series III photograph. Wet spatter is still too even across neighbouring panels. |
| [Talus control and standard finish](../../evidence/phase41/optics/TalusGlass.jpg) | **Keep the standard appearance in Test.** The right column restores distinct sky reflections on the window and bonnet. The cabin remains visible. The left [control](../../evidence/phase41/glassB9/scenario.json) combines stock and simple at 1080p. The right [standard setup](../../evidence/phase41/garage09/scenario.json) disables both at 1440p. Both detail records indicate fine glass. This comparison cannot isolate one setting. |
| [Alder left, Talus right](../../evidence/phase41/optics/TalusSeat.jpg) | **Cockpit readability passes.** Instruments are easier to distinguish at night. The bright wet bonnet remains distracting. The exposed wall at left repeats its pale strata conspicuously. |
| [32-second drive](../../evidence/phase41/optics/TalusDrive.jpg) | The selected frames are 0, 114, 228, 343, 451, 452, 570, 687, 798 and 910. [Frames 451–452](../../evidence/phase41/drive09/sync.csv) straddle the switch to chase view. The mirrors and map remain legible from the seat. The spare and roof kit read clearly from behind. Rows of similar narrow trees on the bare slopes remain easy to pick out. This inspection does not rate frame pacing. |
| [Winter sequence](../../evidence/phase41/optics/TalusSnow.jpg) | **Cactus regression passes.** The dry basin, snow, mountain and return views contain low shrubs and occasional snags. No upright branched cacti appear. [711](../../evidence/phase41/winter09/checks.tsv) retains 1,569 junipers and [97531](../../evidence/phase41/winterD9/checks.tsv) retains 1,684, with zero cactus slots reported. The 109 + 224 and 116 + 217 gravel and mud probes show zero mismatches. The snow edge is still sharply serrated against red rock. |
| [63817, Alder left and Talus right](../../evidence/phase41/optics/TalusVista.jpg) | **Specific defect fixes pass.** The lodge wedge, suspended discs, wind-pump cacti and vertical streaks across the lighthouse sea are absent. The sea still has regular ripples. The falls meet a visibly broken water surface but the cliff bowl is too symmetric and the upper rock texture stretches vertically. |
| [Boots and marks](../../evidence/phase41/optics/TalusBoots.jpg) | Both boots, the moving leg and the trail back to the car are readable against snow. The [body check](../../evidence/phase41/body09/checks.tsv) records eight prints. The spacing and dark, solid shapes look stamped. Wet tyre marks have long parallel edges. |
| [Frozen screen and rinse](../../evidence/phase41/optics/TalusIce.jpg) | Moraine left, Talus right. Two swept arcs reopen a view of the road with ice retained in the centre. The [fine glass check](../../evidence/phase41/pane09/checks.tsv) drops from 0.688 to 0.340. The loaded roof and dirty rear remain visible through changes in road glare. |

### Plunge pool and shoreline

**Active crests pass again. Near-shore realism fails.** [Moraine](../../evidence/phase41/pool08/tide.csv) registered no glints in any of 240 detailed frames. [Talus](../../evidence/phase41/pool09/tide.csv) registers 27–33 glints and 73–81 foam elements in every detailed frame. The [Talus checks](../../evidence/phase41/pool09/checks.tsv) also record three water impulses from walking and eight wakes from fording.

The [five pairs](../../evidence/phase41/optics/TalusPool.jpg) put Moraine left, Talus right. [Camera poses](../../evidence/phase41/optics/TalusPoolPoses.csv) match for the first four pairs. The moving ford view differs by 8.86 cm and 0.045° yaw. The first two rows show a subtle visual change despite the counter recovery. At [the source](../../evidence/phase41/pool09/source.png), narrow strips in the falling water and isolated angular rock faces cutting through the grass remain obvious. [Wading](../../evidence/phase41/pool09/wade.png) shows a sharp diagonal water edge. In the [ford](../../evidence/phase41/pool09/ford.png) the water ends in a large stair step behind the vehicle on the right. Straight turquoise facets stand out around the wheel wake. These defects occur on both builds. A closer fit between bank and water, gradual shallows and softer wake edges would matter more here than increasing the number of highlights.

## Fresh extraction • RidgeCopy

**The snow vegetation and vehicle fixes survive both new seeds. Photographic parity still fails.** I checked [104 capture records](../../evidence/phase41/optics/RidgeChecks.csv) across the six extracted-player runs. All have the expected seed, 1920 × 1080 output and the same full build fingerprint as Talus, starting `e0584a4c`. I visually reviewed 60 of those frames. The sheets place 35479 on the left and 84203 on the right. These are different landscapes in the same build.

| Seed | Basin junipers before and after eviction | Gravel | Mud | Mismatches |
|---|---:|---:|---:|---:|
| [35479](../../evidence/phase41/winterA/checks.tsv) | 1,671 | 98 | 235 | 0 |
| [84203](../../evidence/phase41/winterC/checks.tsv) | 1,400 | 90 | 243 | 0 |

**Cactus check passes on both.** The [dry basin, snowfall, mountain and return](../../evidence/phase41/optics/RidgeSnow.jpg) show low shrubs and snowy conifers without upright branched cacti. The logs report zero cactus slots on all three cold stops per seed. The edge of the snow against red rock still has large sawteeth.

**Ground support passes, visual transition remains partial.** I counted the expected and observed material pairs in the [35479](../../evidence/phase41/winterA/boundary.csv) and [84203](../../evidence/phase41/winterC/boundary.csv) grids. All 666 agree. The [35479 shoulder](../../evidence/phase41/winterA/edge.png) has flat white patches with sharp edges, while [84203](../../evidence/phase41/winterC/edge.png) has a dark damp band. Both frame records indicate clear conditions at 12 °C, snow 0 and wetness 0.83. The stills cannot distinguish residual local snow from a shading defect.

**Vehicle appearance holds.** The [window reflection](../../evidence/phase41/optics/RidgeCab.jpg) varies with the surrounding trees and preserves the view of the seat and instruments. The [opening panels](../../evidence/phase41/optics/RidgePanels.jpg) expose a coherent cabin, engine bay and luggage space. The tyre still looks lightly loaded beside the FJ40 reference. [Rain, snow, low sun and night](../../evidence/phase41/optics/RidgeWeather.jpg) retain the white frost and warm lamp beams. Mud still appears as a broad band of speckles. The pale unlit lamps and weak highlights on the wings remain short of the Series III photograph.

**Landscape fixes hold in the sampled views.** [Lodge, pump, lighthouse and falls](../../evidence/phase41/optics/RidgeWorld.jpg) show no floating disc rocks, white wedge or vertical tree streaks in the sea. The open pump basin on 35479 and confined cut on 84203 are distinct. Both falls retain a similar bowl and vertical texture stretch. [Road and aerial views](../../evidence/phase41/optics/RidgeRoad.jpg) still show repeated crowns and evenly spaced offshore ripples. Neither set tests the close ford edge identified above.
