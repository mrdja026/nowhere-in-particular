# Alder road pilot

27 December 2026 · cutbank · Test. [Material register](../../tools/phase4/cutbank/maps.json) lists each map, exact download URL, author, SHA-256, original and runtime paths, channel measurements, import settings and edits. [Distribution notice](../../tools/phase4/cutbank/NOTICE.txt). The lead controls rollout via AlderRoad.

## Source study

[FHWA guide, Fig. 6 and §1.6](https://www.fhwa.dot.gov/construction/pubs/ots15002.pdf#page=25) shows straight gravel crossfall around 4% and shoulder drainage. [Forest Service cross sections](https://www.fs.usda.gov/biology/nsaec/assets/traveledwaysurfaceshape.pdf#page=3) show crown, side drainage and cut vs fill. Study only. The [FHWA geometric design chapter](https://highways.fhwa.dot.gov/federal-lands/pddm/Chapter_09.pdf#page=77) puts paved crossfall near 1.5–2%.

The five linked Poly Haven item pages in the register identify the downloadable assets as [CC0 1.0](https://polyhaven.com/license). No site previews included. All 15 original JPEGs decoded at 1024 square, their hashes matched their imported copies, and I inspected the two gravel and the rock albedos. The initial direct download omitted the filename prefix and returned 404. The corrected form in the register delivered all maps to evidence/phase4/cutbank/material2. Run [import_maps.py](../../tools/phase4/cutbank/import_maps.py) only for authoring the Unity material and reproducing the import settings. The runtime loads local resources.

## Matched comparison design

[Control](../../evidence/phase4/start/baseline.jpg) shows the straight, dark bands on both dry and wet Headland gravel. The control uses five fixed longitudinal panels plus flat central support. The pilot on road 4 uses one layered material for driveable gravel, with soil and broken aggregate driven by vertex weights, kilometre-stable world coordinates and cyclic microvariation. The reddish, fine [Gravel Road](https://polyhaven.com/a/gravel_road) alone lacks loose verge stones. [Gravel](https://polyhaven.com/a/gravel) alone is much darker with leaf inclusions. Blend both over [Gravelly Sand](https://polyhaven.com/a/gravelly_sand) or [Asphalt 02](https://polyhaven.com/a/asphalt_02). [Rocks Ground 01](https://polyhaven.com/a/rocks_ground_01) feeds instanced chips and mountain scree. Nominal widths 2, 2, 2.5, 3 and 2 metres respectively. A small coordinate warp disrupts regular alignment. No calibrated height claim. Normal maps use OpenGL convention. HDRP remaps grayscale roughness from the mask alpha, with wetness changing gain. Explicit material references retain the LayeredLit variant.

[Deck](../../Test/Assets/Lab/StraitDeck.cs) and [cross sections](../../Test/Assets/Lab/RoadFinish.cs) use 1.8% paved and 3.6% loose crossfall with ±0.9 percentage points of bend roll, ±25 cm branch half-width variation and a settling shoulder into the terrain. The above-grade support follows the crown and skirt through collision strips. The original wheel solver remains. [Small loose stones](../../Test/Assets/Lab/RoadScatter.cs) use non-colliding clusters with distance burial from 26 to 42 metres. The material is heavier than the control, using four layers each with three maps plus a shared mask, 19 shared vertices per row and extra draws for stones. Main-road wear, patched tar and paint activate only on rollout to trunk routes. Cosmetic chips stay fixed. Terrain drainage beyond the skirt and displaced contact deposits are separate systems. Thaw follows regional weather, with no per-stone runoff.

## Verification

PASS source decode and byte equality. Gameplay comparison, timing, paint and branch inspection NOT RUN at author submission. Check the standalone log for 15 loaded maps, road 4 around 240 m before and after travel, boots near both edges, fork alignment and steep branches. Verify road 1 bridge support remains at the original elevation. Player observations and independent review govern rollout and acceptance.

