# Phase 0 prototype programme
Each prototype has a separate scene, reproducible inputs, at least two viable implementations for each major uncertainty, measured comparison, raw evidence, recommendation and ADR. Shared integration playground is not a production slice. Candidates below are proposals, not mandated solutions.
| ID | Experiment | Candidate comparisons | Evidence |
|---|---|---|---|
| P01 | Geography | Heightfield/noise with drainage vs graph/erosion-driven geography | unseen seeds, coast continuity, lake/drainage coherence, generation time, memory |
| P02 | Roads | terrain-cost graph routing vs constrained spline/corridor routing | grades, curvature, intersections, bridges/tunnels, automated traversals, failures |
| P03 | Vehicle | WheelCollider baseline vs custom raycast/suspension solver | traction, braking, slope, articulation, drivetrain, recovery, manual feel review |
| P04 | Rendering/streaming | terrain/LOD groups vs chunk meshes and GPU-instanced vegetation | native/upscaled frame times, memory, traversal hitches, pop-in video |
| P05 | Environment | CPU local grid vs GPU surface-state simulation; compare water/deformation approaches separately | accumulation/melt conservation where applicable, flow, ruts, traction consistency, cost |
| P06 | Cockpit/interactions | raycast interaction vs explicit interaction targets; camera capture alternatives if uncertain | controls, head movement, tool access, photo capture/metadata, repeatability |
| P07 | Art direction | compare two coherent diorama material/lighting treatments | fixed reference views, day/night/weather, independent art reviews, owner selection |
For each: document hypothesis, variables, baseline, hardware/settings, seed, build commit, sample count, limitations, failures and recommendation. Use same workload for comparisons. Do not label an unimplemented alternative as benchmarked. If infeasible, record blocker and escalate after bounded investigation.
Proposed unseen-seed test: ten held-out seeds, no manual correction; record failures rather than cherry-picking. Exact test distances, road geometry limits and acceptable hitch thresholds require owner agreement. No need to implement all final mechanics in prototypes; test risks with representative assets and workloads.
