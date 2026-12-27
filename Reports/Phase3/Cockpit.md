# Column stalk and glove fit

The [Phase 2 beam view](../../evidence/phase2/walk07/reach-beam.png) puts the reaching wrist behind the spoke. Its hand used the lateral door-release pose because both contacts lie left of the rim. In the first Phase 3 [wheel capture](../../evidence/phase3/look02/wheel.png), the right cuff masks the lamp switch and part of the wiper. [Console inspection](../../evidence/phase3/look02/controls.png) already shows all four rocker legends clearly.

## Changes in Test

- [IslandCab](../../Test/Assets/Lab/IslandCab.cs) keeps the original steering column pivot. Scaling the stalk along its shaft moves the ribbed grip and contact about 27 mm outboard together. A blue jewel on a metal bezel brightens when the high beam is powered.
- [IslandHands](../../Test/Assets/Lab/IslandHands.cs) gives the stalk its own forward, slightly upward index press from below the grip. Both hands now reference the turning rim in inspection. The existing finger shapes and two-link elbow remain in use.
- [IslandDrive](../../Test/Assets/Lab/IslandDrive.cs) slides the hands lower when parked. Looking down to the left clears the stalk. Looking at the centre panel clears the rockers. The hand follows the raised half of a rocker through its detent, 9 mm either side of the pivot. The screen pick stays centred. Existing ignition, gear, brake, radio, GPS, panel, seat and wheel physics APIs are unchanged.

## Numerical comparison

On 27 December 2026 the stock specialist ran an in-memory variant of the [original grip study](../../tools/art/glove_check.py) against [Glove.bytes](../../Test/Assets/Resources/Glove.bytes). For each stalk position, both alternatives used five steering angles from −70° to +70° in 35° increments and 61 equally spaced reach samples. The proxy tests all 5,156 posed vertices against a wheel with centreline radius 177 mm and leather radius 17 mm. A vertex contributes to the count at every pose where overlap exceeds 4 mm.

| Approach | Stalk roll | Peak overlap | Samples over 4 mm | Nearest vertex to contact at final press |
|---|---:|---:|---:|---:|
| Shared door aim | 0° | 16.86 mm | 3,055 | 2.07 mm |
| Shared door aim | −9° | 16.93 mm | 3,659 | 2.07 mm |
| Dedicated stalk aim | 0° | 3.43 mm | 0 | 2.07 mm |
| Dedicated stalk aim | −9° | 3.43 mm | 0 | 2.07 mm |

To reproduce the numerical comparison, keep the staged path in the original study. Set the contact to (−449, 1279, 182) mm plus the Z-rotated offset (−224 × extension, 0, −15) mm. Compare extension 1 with 1.12. Use aim (−1, −0.43, 0.56) with up (0.48, 1, 0) for the original and (0.01, 0.24, 1) with up (0.08, 1, 0) for the revised pose. Both start from the original −10° grip. Repeating the revised test from the parked +36° grip also returned 3.43 mm peak overlap and zero samples over 4 mm at both detents. A separate check of the four rocker approaches from the −52° right grip to each lower pad at 18° roll about the local X axis gave the same peak overlap.

A second in-memory calculation sampled the distance from each line of sight to the nearest grip or sleeve vertex, restricted to the span between eye and control. These are proximity estimates. Near-zero distances indicate a likely obstruction. At the near-low, default and far-high seats, the left-hand distance to the revised stalk ray increased from 1–3 mm to 73–86 mm when parked. The right-hand distance to the lamp switch ray increased from 1–2 mm to 109–143 mm. This uses the same glove and sleeve vertex data, the elbow equations in IslandHands and a straight wheel.

The calculations exclude exact spoke and trim geometry, changes of steering during a press, other moving panels and the camera frustum. Small compressed leather intersections remain. The integrated player tests and independent review are tracked separately by the lead. Check both stalk detents from each seat, release the brake to see the driving grip return and inspect the bank with C.

## Reference and asset register

Accessed 27 December 2026. [Comyu’s column lever reference](https://commons.wikimedia.org/wiki/File:Hino_Motors_Selega_RU1ESCB_Steering_column_%28Right%29.jpg), CC BY-SA 4.0, documents a column-mounted headlight control. The free stock listing and its description were used for functional context only. The example is a right-side bus control. The fictional left-side lever retains the original Kestrel construction and proportions apart from its reach extension. The [cabin](../Cabin1.md) and [glove](../Hands1.md) registers cover the original geometry and material references. All changes are original runtime transforms and procedural indicator geometry. No external images, meshes or audio were incorporated.
