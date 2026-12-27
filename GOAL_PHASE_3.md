# Nowhere in Particular · Phase 3 · Environmental Depth

The owner invoked this goal on 27 December 2026. Scope includes the accompanying request for visible feet and body outside the car. Looking down on foot should reveal the clothed torso, arms, legs and boots at rest and in motion. Check planting, footprint alignment, surface response, first-person framing, return to the cab and photography. Delegate free stock photo and audio reference searches to specialists before building unfamiliar material. Keep credits and licensing separate for reference and incorporated assets.

## Execution and acceptance

Apply D001–091 in docs/DECISIONS.md and the Phase 2 execution standard in GOAL_PHASE_2.md to this scope. The new instruction supersedes previous phase stop statements for this isolated test. Use versioned journey state and the existing command and trial infrastructure. Preserve the wheel solver. Compare physical laps both ways, cover the original three profile seeds and holdouts, and show the actual footage and measurements. Retain strict performance criteria, including zero frames above 8.33 ms, streaming below 4 ms and investigate sustained memory growth above 100 MiB. Record landmark spacing at 15 m/s versus 5–15 minutes and report finite limits. Independent reviewers assess recordings twice. Owner decisions remain with the owner.

## Owner brief
/goal Execute Phase 3 — Environmental Depth — in full for Nowhere in Particular.

The Git repository is located inside the current project at:
Nowhere_in_Particular_Unattended_With_Hooks/

This message explicitly authorizes autonomous Phase 3 development in the isolated Test environment.

Phase 2 has been reviewed and approved by me for promotion to Latest.
Phase 3 must be developed exclusively in Test.

FIRST PRIORITY — CONTEXT RECOVERY AND HOOK VERIFICATION

Before implementation:

- Recover the complete existing project context, architectural decisions, implementation history and development philosophy.
- Read AGENTS.md, START_HERE.md, all curated memory files, Game_Decisions.json, applicable project documentation, previous phase handoffs, technical reports, reviews and proposed ADRs.
- Read GOAL_PHASE_2.md as the reference for execution standards and verification depth.
- Review PHASE_2.md and the complete Phase 2 handoff.
- Verify the current Git history and working tree.
- Verify that the approved context hooks automatically execute in THIS new conversation.
- Confirm actual SessionStart and SubagentStop delivery.
- Run the hook regression tests.
- Respect existing trust permissions.
- Maintain continuity across automatic compactions.
- Verify natural PreCompact and PostCompact delivery when they occur.
- Never automatically restart sessions based on compaction count.
- Maintain project memory and decision records throughout development.

The previous local handoff commit was 9389796.
Phase 2's approved Latest build fingerprint is ff21779d.

Verify these against the actual repository and artifacts.

BUILD PROTECTION

- Stable must remain untouched.
- Latest must remain untouched.
- Preserve the approved Phase 2 executable, portable archive, source history and evidence.
- Develop Phase 3 exclusively under Test.
- Use Builds/Test/Phase3, Reports/Phase3 and evidence/phase3.
- Maintain a separate Phase 3 application profile.
- Ensure no development or testing operation overwrites previous builds, photographs or user data.
- Verify protected artifact hashes before development and again at handoff.

PHASE 3 — ENVIRONMENTAL DEPTH

Create GOAL_PHASE_3.md before implementation using the existing project documentation, approved design decisions, roadmap and the following requirements.

Commit the prepared goal locally and immediately proceed with its autonomous execution. No planning approval is required.

The objective is to transform the existing procedural archipelago into a significantly more alive, immersive, physically responsive and visually convincing world.

1. ADVANCED ENVIRONMENTAL SIMULATION

Implement and integrate:

- Dynamic snow accumulation and melting.
- Mud formation and drying.
- Wetness, puddles and flowing water.
- Terrain deformation.
- Persistent tyre tracks and footprints within a journey, with appropriate natural decay.
- Temperature-dependent surface changes.
- Weather-dependent traction and surface response.
- Geographically appropriate environmental conditions.
- Environmental state continuity across streaming, unloading and revisiting locations.

Compare viable simulation approaches and measure both visual quality and performance.

Use physically accurate simulation where practical and convincing approximations where appropriate. Document all approximations.

2. VEHICLE ACCUMULATION AND WEATHER INTERACTION

Implement:

- Progressive dirt and mud accumulation.
- Snow accumulation on appropriate vehicle surfaces.
- Snow shedding while driving.
- Windshield frost, rain and snow.
- Convincing windshield wiper interaction and clearing.
- Weather-dependent visibility.
- Appropriate accumulation, melting and drying behaviour.
- Consistent exterior and interior presentation.

Preserve the existing detailed vehicle, driving foundation, cockpit, animated hands, physical controls and adjustable driving POV.

3. WILDLIFE

Introduce believable, geographically appropriate wildlife.

Include:

- Natural wandering and grazing.
- Reactions to approaching vehicles and walking players.
- Fleeing and avoidance behaviour.
- Appropriate habitat distribution.
- Environmental and time-of-day influences.
- Convincing movement, animation, sound and terrain interaction.
- Efficient spawning, simulation, streaming and distance-based detail.

Preserve the solitary atmosphere.

No human NPCs or traffic.

4. RARE NATURAL EVENTS

Implement naturally occurring, geographically and environmentally appropriate events including:

- Aurora.
- Meteor showers.
- Rainbows.
- Unusual cloud formations.
- Other suitable natural phenomena consistent with the approved design.

These should reward exploration and photography without introducing mandatory objectives, notifications or quest systems.

Provide developer controls for deterministic reproduction and testing.

5. WORLD QUALITY AND PHASE 2 REFINEMENT

Carry forward and address the documented Phase 2 shortcomings.

Prioritize:

- More convincing terrain and material detail.
- Improved vegetation density and diversity.
- Better distant vegetation and LOD transitions.
- More natural waterfalls, rivers, lakes, coastlines and water interaction.
- Better rock placement and terrain contact.
- Improved lighting, shadows, weather and atmospheric depth.
- Richer biome identities and gradual transitions.
- Greater geographical variation across seeds.
- Longer believable driving distances and quiet stretches.
- Progress toward the approved landmark discovery cadence and biome scale.
- Improved cockpit visibility, hand animation and physical interaction.
- Improved environmental and vehicle audio.
- Investigation and correction of remaining performance and streaming spikes.

Maintain the full-scale handcrafted diorama aesthetic, cinematic colours and optional photographic tilt-shift.

Do not sacrifice visual fidelity to hide performance problems.

6. DRIVING AND EXPLORATION

Preserve and regression-test all existing functionality.

This includes:

- Original driving physics and vehicle handling.
- First-person and third-person driving.
- Detailed cockpit and animated hands.
- Adjustable seat position, eye height, tilt and field of view.
- Physical switches and controls.
- GPS and observation-based landmark discovery.
- Connected islands, bridges, tunnels, forks and return journeys.
- Walking and building interiors.
- Physical camera, photography and exported photographs.
- Vehicle recovery and interactions.
- Dynamic weather and day/night cycle.

Only modify established driving behaviour when justified by a demonstrated defect or the approved environmental interactions.

7. RESEARCH, ART AND ASSETS

Research unfamiliar subjects before recreating them.

Use relevant references for wildlife, anatomy, animation, vegetation, weather, natural phenomena, terrain, water, vehicle accumulation and environmental sounds.

Use free, appropriately licensed assets where suitable.

Create original Blender assets, materials, animations and procedural systems where appropriate.

Document all sources, creators, licences, modifications and project paths.

No paid, ripped or unverified assets.

Use independent visual and audio reviewers. Inspect actual rendered captures and listen to actual recordings. Iterate, recapture and obtain independent re-review.

8. DEVELOPMENT TOOLS

Extend the existing shared developer tooling early.

Support automated inspection and control of:

- World generation and seeds.
- Environment and biome selection.
- Vehicle spawning and recovery.
- Teleportation.
- Temperature, precipitation and weather.
- Snow, mud, wetness and deformation.
- Vehicle accumulation.
- Wildlife spawning and behaviour.
- Rare natural events.
- Time and environmental progression.
- Streaming and persistent regional state.
- Photography and camera controls.
- Performance profiling.
- Deterministic scenario replay.

Use these tools throughout implementation and verification.

9. PERFORMANCE AND VERIFICATION

Continue targeting stable 120 FPS at 2560 × 1440.

No frame generation.

Measure native and upscaled rendering separately.

Record meaningful performance evidence including:

- Average FPS and 1% lows.
- Median, p95, p99 and worst frame times.
- Frames above 8.33 ms.
- CPU and GPU timings.
- RAM and VRAM usage.
- Garbage collection.
- Physics and environmental simulation costs.
- Streaming latency, queues and memory growth.
- Cold startup and sustained traversal.

Compare against the verified Phase 2 baseline.

Run Unity Edit Mode, actual Play Mode and Windows x64 standalone tests.

Exercise multiple seeds, additional unseen seeds, extreme weather, dense wildlife, night driving, repeated streaming, long-distance exploration, rapid reversals and prolonged environmental simulation.

Test actual driving across multiple islands without teleporting during acceptance runs.

Validate environmental persistence, decay, wildlife behaviour, weather transitions, vehicle interactions and photographic results.

Demonstrate controlled failure detection, replay, correction and successful regression testing.

Retain real logs, structured assertions, screenshots, videos, audio recordings, benchmark data and build fingerprints.

Never fabricate evidence, silently reduce scope or relax acceptance criteria to claim success.

10. AUTONOMOUS EXECUTION

Operate with the same autonomous execution standards as previous phases.

- Use parallel specialist agents with explicit ownership.
- Reuse available agent slots in successive waves.
- Use independent quality reviewers.
- Compare at least two viable implementations for major technical uncertainties.
- Make evidence-based technical decisions.
- Iterate until satisfactory or until genuine limitations are demonstrated.
- Maintain regular, meaningful intermediate local Git commits.
- Maintain Game_Decisions.json and all curated memory files.
- Record contributors, decisions, alternatives, dependencies, evidence and review findings.
- Keep production architecture recommendations Proposed.
- Commit locally without pushing.

Do not ask me to participate in routine decisions, technical selections, planning approvals or intermediate reviews.

Resolve routine issues autonomously.

Continue until all achievable Phase 3 deliverables are implemented, tested, verified and documented.

11. FINAL HANDOFF

Deliver PHASE_3.md as the entry point containing direct local links to:

- The final playable Windows x64 executable.
- The portable ZIP archive.
- A verified fresh extraction.
- Launch instructions and complete controls.
- Recommended exploration routes and example seeds.
- Environmental simulation demonstrations.
- Wildlife and rare event demonstrations.
- Developer tools and reproducible scenarios.
- Actual screenshots, videos and audio.
- Before-and-after comparisons with Phase 2.
- Native and upscaled performance reports.
- Complete acceptance matrix.
- Regression and endurance results.
- Independent visual and audio reviews.
- Asset provenance and licensing.
- Proposed architectural decisions.
- Git history and final build hashes.
- Context hook and checkpoint verification.
- Known limitations and unresolved issues.
- Owner playtest checklist.
- Evidence-based recommendations for Phase 4.

Clearly distinguish PASS, FAIL, BLOCKED and NOT RUN.

Notify me at the final handoff, or earlier only if an indispensable permission or external dependency prevents meaningful progress.

STOP AFTER PHASE 3.

Do not begin Phase 4.
Do not promote Phase 3 to Latest or Stable.
Do not approve production architecture.
Do not push changes.

All further phase progression and build promotions remain under my explicit control.

Begin immediately.
