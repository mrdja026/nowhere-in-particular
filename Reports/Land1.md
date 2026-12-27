# Hearth, Phase 1 forest island

**Proposed ADR • finite terrain residency and two road alignments.** Specialist `/root/forest1` proposed and implemented this reversible test in the isolated Unity project. The lead owns integration, player verification and final decisions. No production decision or build promotion is implied.

## Experience and contracts

A mountain route begins on a west-facing headland. Drive across the tidal arm at station 116, pass through a rock bore around 276 and look for the gravel turn to the right beyond the filling station. The fork diverges from station 400 and returns at 560. Stop beside the timber lodge around 470. Walk east to the open porch. The lake and two cascading ledges lie to the northeast. A turning head closes each end of the road. Stationing uses metres along the Z axis, so curvilinear distance is longer.

The single island uses 14 contiguous 80 m strips from −240 to 880 m. A seeded coastline and ridgeline surround the route. The road and fork share continuous elevation samples, with graded shoulders, bridge excavation, tunnel portals and flat building pads. Vegetation placement uses relative altitude, slope, water, noise, exclusion masks and a sparse occupancy grid. Basalt, snow heights and pine silhouettes frame views. The lake and sea share elevation zero. Water uses animated surface texture offsets and a contour intersection for foam. The fall surface samples the same terrain triangles as the forest floor.

* [Terrain and sampling](../Test/Assets/Lab/IslandLand.cs) provides `IslandSite`. Use start, coast, bridge, tunnel, station, fork, cabin, lake, falls and end for road positions. Hut and lip identify the cabin floor and upper waterfall.
* [Water, lodge, bridge approach, portal and turning heads](../Test/Assets/Lab/IslandLandFalls.cs) add local detail. The hut uses the original Phase 0 Blender shell, a warm pendant, props and an open entrance.
* [Instanced foliage and material setup](../Test/Assets/Lab/IslandLandGrove.cs) uses instancing with a fixed detail band around the road. Thin vegetation beyond 274 m from a strip centre is culled. The outer forest trades shadow coverage for density. The original Phase 0 world remains behind scene-specific branches in WorldCivil, WorldPlan and WorldStream.

## Alternatives and evidence

* **Residency** compared the Phase 0 moving 11-strip window with loading 14 bounded strips once. Resident coverage adds three strips at the centre and removes the need for runtime uploads during ordinary driving. Each terrain strip holds 21 rows of 197 points. Fourteen strips require 57,918 terrain vertices before civil works. This exchanges higher initial cost for repeatable revisits and a continuous distant silhouette. Large-world rebasing, asynchronous generation and production memory thresholds remain open. Force-load and unload still work for diagnostic tests.
* **Road curvature** compared the selected seeded route with an alternative 1.45× lateral excursion on the same branch. In the additional cohort, the stronger candidate increased maximum lateral step per metre from 0.843 to 0.975 and maximum change in plan heading from 0.0282 to 0.0311 radians per metre. The narrower alignment leaves a larger road margin. Peak longitudinal slope in the initial retained run was 12.645%. Lowering the summit, reducing undulation and separating the descent from lake approach brought both cohorts below the proposed 12% limit.
* **Foliage** compared solid faceted Phase 0 boughs with alpha-tested, folded needle sprays. Original Blender pines use 718 triangles close and 182 beyond the detailed strip. The distant tree saves 74.7% of its triangle count. Cutout overdraw and silhouette quality still require player evidence. Foliage uses the project Lit shader with alpha clipping and two-sided rendering. Branch texture and placement vary independently. The meadow, stone, water and tar use seeded grain fields.

### Offline verification

Run `python tools/art/grove_check.py` from the repository. Python double-precision sampling mirrors the analytical road equations at one-metre intervals. This tests geometry and estimates route properties independently of player tests. The additional cohort includes seed 711 and 25 generated seeds independent of the original Phase 0 set. Neither cohort qualifies as an untouched holdout after tuning.

| Check | Original 20 seeds | Additional 26 seeds |
|---|---:|---:|
| Maximum longitudinal slope | 11.328% | 11.393% |
| Maximum main lateral step | 0.30100 m | 0.30105 m |
| Maximum route via gravel | 657.68 m | 669.62 m |
| Maximum lateral step via gravel | 0.54333 m | 0.84265 m |
| Maximum lateral step via stronger excursion | 0.54707 m | 0.97489 m |

Checks passed for finite vertices, unit normals, index bounds, material indices and nonzero triangle areas in all four exported meshes. The doorway has 1.39 m clearance between jambs from 9 cm to 1.98 m vertically through the central path. The needle alpha mask occupies 39.1% of the source texture at the selected cutoff and 44.9% at the fourth offline downsample. Actual Unity import compression and lighting can change these results. Blender exported all geometry and saved the blend file. It reported a thumbnail cache write failure outside the workspace. No thumbnail is required for export.

## Reference and original asset register

Sources consulted on 2026-12-27 for reference only through source descriptions and metadata. No stock file was copied, modified or incorporated.

| Reference | Source and author | Source licence | Design observation |
|---|---|---|---|
| F1 | [Pine Tree 01](https://polyhaven.com/a/pine_tree_01), Rico Cilliers and Rob Tuytel | CC0 | Layered clusters and a narrow trunk. The 17-million-triangle source was unsuitable for direct dense instancing |
| F2 | [Norway Spruce sprouts](https://commons.wikimedia.org/wiki/File:Norway_Spruce_sprouts_tree.jpg), Magnus Rosendahl | Public domain | Differentiated spring shoots guide tip colour |
| F3 | [Tveiterfossen near Semsvannet](https://commons.wikimedia.org/wiki/File:Asker_semsvann_gupuelva_tveiterfossen_IMG_4425.JPG), Bjoertvedt | CC BY-SA 3.0 | Stepped water feeding a lake |
| F4 | [Gravel Floor](https://polyhaven.com/a/gravel_floor), Jenelle van Heerden and Matterfield | CC0 | Warm mixed-size surface aggregate |

Original incorporated work by `/root/forest1` on the same date uses no external asset licence. [Blender source](../tools/art/grove.py) and [editable scene](../tools/art/grove.blend) export GroveFir, GroveFirFar, GroveBasalt and GroveTuft binary meshes. [Texture source](../tools/art/grove_tex.py) creates GroveBough, GroveHeath, GroveSchist, GroveShingle, GroveSpume and GroveCurrent PNGs. All exported assets live under [Test/Assets/Resources](../Test/Assets/Resources). GroveLeaf.mat derives from the project's Unity HDRP LabLit template. Runtime scenery detail, road, water and forest placement live in the three island source files above. [Checks](../tools/art/grove_check.py) exercise the binary assets and the existing cabin shell. Player visual review, rendering and physics evidence belong to the lead integration packet.

## Second visual pass

The [first chase capture](../evidence/phase1/first/chase.png) and [wheel view](../evidence/phase1/first/wheel.png) exposed opaque foliage cards. The material already had alpha testing enabled. The HDRP 17.3 source in `Runtime/Material/Unlit/BaseUnlitAPI.cs` sets the deferred pass to depth equality after alpha clipping in the prepass. GroveLeaf initially retained the inherited less-equal test. It now uses equality and the cutout render tag. The second Blender pass tapers the upper boughs and flattens the crowns of individual rocks. Rerunning the export validator found no zero-area triangles. The smallest doubled area in the revised foreground fir is 0.027797 square metres.

The [first aerial capture](../evidence/phase1/first/inlet.png) showed repetitive stone tiling, sharp snow triangles and isolated blobs on slopes. The revised terrain computes one continuous colour field on each 785 × 161 strip, sampling height, slope, shoreline, weathering, shoulder and altitude. Adjacent strips share edge normals. The raw RGBA textures including mipmaps total about 8.98 MiB before platform overhead. They release with the sector. This trades one-time CPU generation and memory for seamless variation and a single terrain material per strip. Steep banks no longer receive scattered round stones. [Initial waterfall sightlines](../evidence/phase1/first/finder.png) motivated extending the lake to the west and lowering and widening the near spillway. Existing camera and player poses allow direct comparisons.

## Third visual pass

The second executable showed [cutout pine branches with gaps](../evidence/phase1/second/chase.png) and [irregular snow, stone and heath transitions](../evidence/phase1/second/inlet.png). Two issues remained visible in [the viewfinder](../evidence/phase1/second/finder.png) and [the bore](../evidence/phase1/second/tunnel.png). A foreground tree overlapped the waterfall from the gravel turnout. External rock geometry protruded into the tunnel. The new placement rules reserve the pool, approach and stream corridor. All tunnel rock transforms use the same local rotation as their lining. `grove_check.py` checked the exported mesh at the worst permitted scale against its local frame. Side rock points stay at least 6.118 m from the centre, and the ceiling cap stays above 6.504 m. This bound is independent of the seed and is local to each tunnel section.

[IslandLandRest](../Test/Assets/Lab/IslandLandRest.cs) adds a three-slat oxide bench facing the falls, a bank of exposed basalt and one instanced batch of 248 droplets on short arcs within 156 m of the viewpoint. The water sheet now projects over the ledge on an arc and adjoining ribbons share edge positions. Lamp emission makes the tunnel edges clearer. These are original runtime additions by `/root/forest1`. Revised reference-only entries, consulted 2026-12-27 via descriptions and metadata with no copying or incorporation, are [Kirill Sannikov's Painted Wooden Bench](https://polyhaven.com/a/painted_wooden_bench) under CC0 and [thornthwch's Misty base of Gocta Waterfall](https://commons.wikimedia.org/wiki/File:Misty_base_of_Gocta_Waterfall.jpg) under CC BY-SA 3.0. Confirm final views and frame timing in the lead's next executable capture.

## Boundaries

This prototype uses one finite island, two authored parametric branches and shoreline masks. A general junction planner, spill routing, hydrodynamic spray, optical refraction and full off-road tree collisions are unimplemented. The far canopy and background rocks are visual. An explicit station fork and return replace the need for path search in this slice. Snow changes foliage tint. Coverage does not build up on individual needles. Cabin doors remain open. Free flight beyond the resident terrain exposes the limits of the test scene. Confirm the grade candidate, shoulder clearance, cab sightlines, forest density, performance and water appearance against the executable before considering production use.
