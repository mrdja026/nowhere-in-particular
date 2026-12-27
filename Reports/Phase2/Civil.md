# Soundings · civil alignment and construction

Civil specialist /root/civil. Test candidate only. The lead owns Atlas, terrain cutting, vehicle integration and in-engine evidence. The recommendations below are **Proposed**.

## How to read the network

The four asphalt roads run clockwise from the middle of the previous strait to the middle of the next. Road 0 crosses Silver Inlet. Road 1 reaches the Rime Sound tunnel. Roads 2 and 3 cross Red Basin and Cape Dory. From a bridge midpoint, stay on the road to station 290 m for a turnout on the left. At 352 m, turn left for the slower pass, or continue straight. Each pass rejoins 352 m before the next bridge midpoint. All eight intersections are open to both directions. Slow down before turning. A clockwise fork angle ranges from 32.69° to 53.62° in the cubic sample. A driver cannot take the left branch at motorway speed.

| Seed | Clockwise main loop | Four alternate sections combined | All eight road lengths | RMS position change vs 711, mains / passes |
| --- | ---: | ---: | ---: | ---: |
| 711 | 5,190 m | 7,374 m | 12,564 m | 0 / 0 m |
| 1823 | 5,049 m | 7,454 m | 12,503 m | 20.81 / 18.31 m |
| 4819 | 5,477 m | 7,405 m | 12,882 m | 28.45 / 26.75 m |

The all-pass trip includes eight 352 m approach segments in addition to the alternate sections. On 711 this totals 10.19 km, about 11 minutes 19 seconds at a constant 15 m/s. A main-only lap takes about 5 minutes 46 seconds at that speed. With one landmark near each pass midpoint, visits on the all-pass loop are substantially closer together than the intended 5–15 minutes. Each island has a different corridor shape. The number and adjacency of the forks, their landing points, the surface categories and the order around the circuit stay fixed. Seeded changes affect road shapes, lengths, grades, the coastal shelf and switchback extents. The centreline displacement comparison samples 128 equal arc fractions per road in 3D, including the fixed approaches.

## Proposed alignment choice

[Strait.cs](../../Test/Assets/Lab/Strait.cs) compares cubic B-splines with quadratic midpoint rounding. Both use the same seeded plan poles, plan-distance resampling at about 2 m, symmetric grade ramps with parabolic easements, level approach seats and flat landmark pads. Phase 0 [ADR-002](../ADRs.md) measured excavation cost in a single longitudinal corridor. This phase prioritises curvature, connectivity and repeatability in more varied terrain with a separate cut-and-fill sampler in [Atlas](../../Test/Assets/Lab/Atlas.cs). This does not solve a general shortest path over an arbitrary elevation field.

| Observation | Cubic | Quadratic |
| --- | ---: | ---: |
| Median Atlas constructor time over 16 interleaved seed pairs | 6.24 ms | 6.06 ms |
| Median full network length on these 16 | 12.60 km | 12.88 km |
| Maximum horizontal grade over 256 matched seeds | 10.501% | 10.501% |
| Tightest sampled plan radius over 256 | 27.45 m | 19.30 m |
| Median of each seed's tightest radius over 256 | 41.50 m | 38.68 m |
| Worst joint and bridge centreline gaps over 256 | 0 m | 0 m |
| Regeneration point differences over 16 pairs | 0 | 0 |

Prefer cubic for the isolated player. Its greater worst-case radius gives more steering margin. The small setup time difference includes index construction, allocation and runtime noise. Treat timings as descriptive. The offline process used the installed Mono runtime and Unity engine math types from 6000.3.20f1. It did not run native terrain sampling, create meshes or simulate a car. The preliminary [mock-Atlas run](../../evidence/phase2/civil-precursor/before.csv) exposed cubic shifts at fork joins, including 0.804 m on 711. Straight tangent extensions and explicit endpoints sampled on the main road removed that error. The later runs used the real graph and tightened the main and desert bends after short radii were measured. No thresholds changed.

Reproduce the offline comparison with a fresh name from the nested repository.

    powershell.exe -NoProfile -File tools/phase2/civil.ps1 -Run survey02

[Source fingerprints](../../evidence/phase2/civil-stress1/inputs.json) · [Paired constructor results](../../evidence/phase2/civil-stress1/civil.csv) · [Road station details](../../evidence/phase2/civil-stress1/roads.csv) · [256 seed stress pairs](../../evidence/phase2/civil-stress1/stress.csv) · [Audit launcher](../../tools/phase2/civil.ps1) · [Stress test](../../tools/phase2/civil.cs) · [Player-callable survey](../../Test/Assets/Lab/StraitSurvey.cs)

Plan radius uses the circumcircle of consecutive samples. The 16-seed conflict counter checks the same road for points less than 12 m apart separated by more than 12 samples, plus each branch against its main outside the first and last 27 samples. Both candidates returned zero. It is a sampled check. The 256 pairs separately test junction alignment, centreline radius, grade, landmark separation and flat elevation 45 m either side of each branch midpoint. Both methods kept the nearest mark 17 m off the road and had zero elevation change at all measured branch pads. The graph remains connected by construction if all four seams and eight branch endpoints coincide. Confirm actual collision, clearances, traction and traversal from the independent player checks.

## Structures and references

[StraitDeck.cs](../../Test/Assets/Lab/StraitDeck.cs) generates original road and structure meshes in ~160 m batches with separate simplified collision. Nominal ascent clearance inside the horseshoe bore exceeds four metres over the lane markings. Portal piers, a 12-segment liner, dark ribs, luminous sodium fixtures and raised kerbs distinguish the roughly 106 m tunnel on road 1. The asphalt section is 8.5 m wide including verges. Passes are 6.8 m including two descending 0.45 m shoulders. The ditch is a visual drainage treatment. The first and last 235 m per main approximate each half crossing to the nearest segment. Two coloured tied arches have hangers and cross-bracing above the lanes. Two low girder crossings have transverse caps and regularly spaced supports. The simplified collision omits thin details and optical fixtures. The bridge spans, roof, walls and rail barriers are game geometry with no structural simulation.

Reference review on 2026-12-27 UTC used the following source records and descriptions before authoring. Image search returned rate limits and the direct previews did not resolve. No external picture, model, texture, artwork or audio was incorporated or modified. This is a reference-limited interpretation. The existing project pigment, aggregate and rock materials use the Phase 1 [Grove sources](../Phase1/Provenance.md) where documented and the original runtime palette. No third-party attribution is required for these generated structures.

- [Atlantic Road aerial view](https://commons.wikimedia.org/wiki/File:Route_de_l%27Atlantique_en_norv%C3%A8ge.jpg), Clementp.fr, CC BY-SA 4.0. Reference only for island approaches, embankments and short bridge rhythm.
- [Southwest Lærdal tunnel portal](https://commons.wikimedia.org/wiki/File:00_5848_L%C3%A6rdalstunnel_-_Norwegen.jpg), W. Bulach, CC BY-SA 4.0. Reference only for a road portal at the mountain edge.
- [Asphalt 02](https://polyhaven.com/a/asphalt_02), Rob Tuytel, CC0. Surface grain reference only. The project already owns matching tiling grit. Reuse this instead of introducing another external texture family.
- [Damplei bridge catalogue entry](https://commons.wikimedia.org/wiki/File:Ed%C3%B8yveien_fylkesvei_669_DAMPLEIBRUA_spennbetongbro_fra_Rossvoll%C3%B8ya_til_Lam%C3%B8ya_Sm%C3%B8la_Norway_2024-09-11_Salmar_N%C3%B8rdholmen_IMG_9521.jpg). The listing described a measured span near 35 m. Author and reuse rights were unverified in the search result. No use of the media.
The [first player log](../../evidence/phase2/firstview/player.log) reported non-readable Causeway meshes during collision creation. Removed immediate CPU disposal and assigned the dedicated collision mesh before attaching any render mesh. Check later player logs for confirmation.
