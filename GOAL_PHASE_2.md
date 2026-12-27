# Nowhere in Particular — Phase 2 / Archipelago

This is a prepared goal. Its presence in the repository grants no authority. When I explicitly invoke this file as my goal, execute the following instructions in full.

## Mission and authority

I authorize Phase 2 only, in the isolated test environment. Deliver a playable, beautiful, connected procedural archipelago expanding Phase 1's Silver Inlet. I want to drive between islands, choose roads by sight or GPS, discover places for myself, stop to explore and take photographs, and find the same places again within a journey.

Operate autonomously through implementation, testing, iteration, local Git commits and final handoff. Do not stop after planning. Resolve routine decisions yourself. I want the completed result. Contact me only at handoff or if indispensable permission or an external dependency blocks all meaningful authorized progress.

This explicit invocation supersedes earlier phase stop statements only for Phase 2 test work. Preserve all protection, licensing, owner review and production approval boundaries. Do not begin Phase 3, promote builds, push changes or approve production architecture.

## 1. Recover context and verify this chat before development

1. The Desktop project is No Where In Particular. Locate the actual Git root, normally its child Nowhere_in_Particular_Unattended_With_Hooks. Run repository commands there. Read applicable AGENTS.md, START_HERE.md, docs/CONTEXT_HOOKS.md, Reports/HookRepair.md, all four .codex/memory files and relevant Game_Decisions.json entries. Check git status, history, current HEAD and existing work. Preserve user changes. Avoid dumping the full ledger or old transcripts into context.
2. Confirm the actual SessionStart recovery message and run these read-only checks from the repository in this new chat. Record their results, timestamps and current thread folder in new Phase 2 evidence.

       python -I -B tools/phase1/verify_hooks.py --startup-check
       python -I -B tools/nip_context_hook.py --status
       python -I -B tools/phase1/verify_hooks.py
       python -m unittest discover -s tests -v

3. Check for a fresh startup receipt matching this chat's CODEX_THREAD_ID. A new chat can have a new session folder and zero compactions. Compare the current report count before and after a real read-only specialist returns a unique marker. Verify the new SubagentStop record, parent session ID, agent ID, marker and timestamp. Distinguish fresh discovery, synthetic tests and actual delivery in this conversation. Never inject test events into the real checkpoint store. Previous tests passed all four hooks in isolated sessions and confirmed resume and agent delivery in the old chat after Desktop restarted.
4. Inspect the next natural PreCompact and PostCompact manifests for the five curated files, hashes, warnings and recovery pointer. If no compaction occurs, report NOT RUN here. Do not force compaction, exhaust context, reset, fork or restart based on a counter. If hooks fail, diagnose safely, preserve registrations and trust, rerun affected checks, log the limitation and continue with manual persistence. Never grant trust, change security settings or restart Desktop on my behalf.
5. Read PHASE_0.md, PHASE_1.md, Reports/Phase1 including Verification, Decisions, Protocol, reviews and provenance, plus relevant Phase 0 prototype evidence. Read docs/ROADMAP.md, DECISIONS.md, GAME_DESIGN.md, ART_DIRECTION.md, TECHNICAL_DESIGN.md, DEV_TOOLS.md, TEST_STRATEGY.md, ACCEPTANCE_CRITERIA.md, AGENT_TEAMS.md, AUTONOMOUS_EXECUTION.md, REFERENCE_AND_ASSET_POLICY.md and relevant ADRs. Apply later owner decisions over older conflicts. Treat historical phase-specific gates as history. Record my goal invocation and the recovered baseline before coding.

## 2. Protect the existing game and organize the work

- Inspect installed Unity, HDRP, Blender, MCP servers, skills, development tools, hardware and available licenses. Verify actual capabilities. Keep the existing Unity and C# workflow. Use supported programmatic fallbacks when integrations are unavailable.
- Inspect the current baseline before editing. Silver Inlet build 9cc2df2e, the original wheel solver, the Phase 0 environments, launcher and previous tests are references. Check actual hashes and record missing artifacts. Preserve the driving feel and the existing playable builds. Keep stable, latest, user data, saves, photos, prior packages and evidence untouched.
- Work in the isolated Test project. Use Builds/Test/Phase2, Reports/Phase2, evidence/phase2 with unique run names, and a separate Phase 2 test profile. Ensure old build scripts cannot overwrite earlier deliveries. Reuse good components and keep previous scenarios runnable.
- Create a concise Phase 2 plan, acceptance matrix and reproducible baseline. Derive numerical test thresholds from the design, measured baseline and hardware before comparing candidates. Label reversible scope assumptions. Continue directly into execution.
- Parallelize independent work with specialists. Assign explicit ownership of files and interfaces for generation and streaming, engineered roads, GPS and persistence, cockpit integration, biome art, audio, developer tools and QA. Reuse available slots in waves. The lead owns integration, shared contracts, review of changes, curated memory, builds and Git commits. Use independent visual and audio reviewers who did not author the material being judged.
- For each major technical uncertainty, compare at least two viable implementations under matched conditions. Reuse relevant evidence where still valid. Measure connectivity, geometry quality, stability, latency, memory and frame cost as appropriate. Record alternatives, evidence, trade-offs and recommendations as Proposed ADRs. Do not silently turn prototype choices into production commitments.

## 3. Deliver the archipelago

### Connected geography and streaming

- Expand Silver Inlet's mountainous pine forest into multiple distinct, substantial islands connected by drivable bridges and coastal roads. Include a meaningful onward journey, route choices and a return loop. A single authored route with scenery swaps is insufficient. Demonstrate materially different geography and road layouts across seeds.
- Use deterministic world seeds, generator versions, persistent regional coordinates and stable island, road and landmark identities. Keep geography independent of traversal direction, load order and frame timing. Test far travel and coordinate precision. Compare viable streaming, generation and origin strategies. Bound residency, queues and memory. Do not assume Phase 1's fully resident terrain scales.
- Load terrain, roads, collision and distant silhouettes coherently. Prioritize safe driving ahead, rapid reversals and revisits. Avoid missing surfaces, visible seams, sudden scenery changes, large stalls and falling through terrain. Occasional island loading is allowed by design. Measure and disclose every transition and any finite world limits.

### Roads, discovery and GPS

- Build a coherent, connected road graph with intersections, forks, loops, mountain switchbacks, asphalt, gravel, dirt and mountain tracks. Fit roads to terrain with engineered grades, curves, shoulders, cuttings, embankments, bridge approaches, supports and tunnel portals. Validate clearance, width, drainage appearance, collision, traction and safe recovery. Test actual travel in both directions with normal driving physics.
- Provide a legible, physically integrated GPS usable from the adjustable driving POV. Show regional roads, islands, bridges, vehicle position and heading. Support practical map controls and day/night readability. Keep the windshield, instruments and controls visible. Use the existing animated hand interaction system for physical controls. Avoid mandatory destinations, quest markers, undiscovered landmark spoilers and intrusive HUD.
- Place geographically appropriate handcrafted landmark templates procedurally. Discover them through observation. Reveal stable names and short geographical descriptions on discovery. Verify hidden, discovered, revisited and new-journey states. Preserve major interactions across unloading within one journey. Let transient effects decay consistently.
- Start a normal new journey parked safely roadside in a random biome with a full tank. Keep developer seed replay separate. Only photos and their metadata carry over between journeys, subject to existing application preferences. Preserve earlier photos. Verify location, biome, weather, time and journey metadata across crossings and restarts.

### Biomes, cockpit and experience

- Deliver gradual transitions among forest, mountain, snowy alpine, coastal and desert environments. Use geography, elevation, exposure and moisture to guide terrain, vegetation, material blends, lighting, weather, visibility, sound and road conditions. Preserve convincing travel distances and quiet stretches. Measure coverage and landmark cadence against the design. State any compressed scale honestly.
- Keep the solitary, objective-free photography road trip. Preserve first- and third-person driving, walking, interiors, doors, vehicle panels, weather, day/night, recovery, physical camera, zoom, focus, export and reopening photos. Preserve the Phase 1 vehicle dynamics unless a demonstrated defect requires a narrowly tested correction.
- Prioritize close-up visual quality. Maintain a detailed tactile cockpit, visible animated arms and hands, adjustable seat distance, eye height, tilt and FOV, free look and recentering. Keep all existing controls physically accessible at both seat limits and test intermediate positions and steering angles. Check hand contact, grasp, release, clipping, switch visibility, mirrors, legibility and GPS reach. Address relevant Phase 1 shortcomings and document remaining ones.
- Follow the full-scale handcrafted diorama direction with rich cinematic colours, detailed silhouettes, physically based materials, believable weathering, atmospheric depth and coherent near, middle and far views. Avoid obvious faceting, repeated scenery, flat materials, floating foliage and distracting LOD changes. Keep tilt-shift optional for photography.
- Research unfamiliar environments, engineering, equipment and sounds before recreation. Find free, appropriately licensed references and assets. Create original Blender assets where suitable alternatives are unavailable. Record sources, creators, licenses, attribution, modifications, project paths and reference-only usage. No paid, ripped or unverified assets. Review actual engine, surface, bridge, tunnel, weather, cabin and biome audio transitions. Inspect rendered captures and listen to recordings. Iterate, recapture and obtain independent re-review.
- Leave advanced environmental simulation, wildlife, rare events, the full album, radio and other later-phase systems for their roadmap phases. Preserve existing functionality.

## 4. Use developer tools and prove the result

- Extend the shared tooling early. Provide automated seed and journey creation, island and road selection, teleportation, vehicle spawn and recovery, weather, time, temperature, terrain, camera, GPS discovery, chunk residency, graph inspection, performance capture and deterministic scenario replay. Use these controls throughout implementation. Verify MCP where supported and document the fallback runner. Keep diagnostic state separate from player data.
- Run Unity Edit Mode, actual Play Mode and Windows x64 standalone tests. Recheck prior Phase 0 and Phase 1 behavior including the original driving, cockpit contact and seat-limit tests, walking, weather, photo exports and restart. Document baseline failures separately. Add focused test environments and a shared playable integration environment.
- Run matched seed comparisons including 711, 1823 and 4819 where applicable, additional unseen seeds and stress cases. Validate graph connectivity, intersections, gradients, bridge and tunnel approaches, terrain penetration, collision, GPS alignment, discovery privacy, landmark identity, load-order independence, regeneration, unloading, revisits and return trips.
- Drive real multi-island routes without teleporting through the acceptance runs. Include high speed, abrupt reversals, bad weather, darkness, dense forest, snow, coastal vistas, tunnel exits, long-distance precision and repeated streaming cycles. Test recovery, walking, photographing and restarting. Demonstrate a controlled isolated failure, capture it, replay it, remove it and verify the corrected run.
- Target stable 120 FPS at 2560 × 1440. No frame generation. Measure native and upscaled performance separately with matched settings and routes. Report internal and output resolutions, scaling method, hardware, graphics API, preset, build ID, duration, samples and warmup. Separate Editor and player results. Record FPS, 1% lows, median/p95/p99 frame times, frames over 8.33 ms, CPU, GPU where available, memory, VRAM where measurable, GC, physics, streaming latency, queues, stalls, loading and memory growth. Include cold start, steady travel, crossings and sustained traversal. Report unavailable metrics honestly.
- Save raw logs, structured assertions, scenario inputs, replays, screenshots with metadata, audio, profiles and build fingerprints. Validate capture content and freshness. Separate automated checks from visual judgment and owner playtesting. Investigate failures, correct causes and rerun affected regressions. After two focused attempts at a blocker, document evidence, try safe alternatives and continue independent work. Never fabricate evidence, relax criteria to claim success or silently reduce scope.

## 5. Maintain continuity and intermediate Git history

- Maintain Game_Decisions.json and .codex/memory/scratchpad.md, decisions.md, tasks.md and state.json throughout. Record actual contributors, who proposed, decided, implemented and reviewed significant changes, rationale, alternatives, dependencies and evidence. Preserve existing IDs and history. Update at meaningful milestones, before long operations when practical and before handoff. Never rely on compaction to write unsaved decisions.
- Make small, coherent, descriptive local Git commits throughout execution, including baseline and tooling, generation, roads, GPS, biome and cockpit integration, fixes, regression coverage and final handoff as appropriate. Check status and diffs, stage only intended files, run relevant tests, inspect staged changes and record commit hashes. Do not batch everything into a final commit. Preserve unrelated edits, ignore generated caches and large local artifacts, and never rewrite history, force push or bypass Git hooks. Do not push or publish.

## 6. Final handoff and stop

Deliver all achievable Phase 2 work and verify the final packaged result. Provide PHASE_2.md as the entry point with direct local links to the following.

1. A playable isolated Windows x64 executable, portable ZIP, verified fresh extraction, launch instructions, controls, recommended first drive and reproducible example seeds.
2. An archipelago overview with route and GPS examples, actual distances, biome coverage, generation limits and screenshots from the player.
3. Working developer controls, scenario catalogue, replay instructions and a complete reproducible cross-island journey.
4. Acceptance matrix with PASS, FAIL, BLOCKED or NOT RUN for each criterion, evidence paths, measured results, regressions, fixes and remaining limitations.
5. Native and upscaled benchmark report, raw evidence index, streaming and endurance results and comparison with the earlier baseline where comparable.
6. Independent visual and audio reviews, before/after evidence, asset provenance and Proposed ADRs.
7. Decision history, intermediate Git commit list, final revision and package hashes, hook and checkpoint status, protection checks and unresolved owner decisions.
8. A concise owner playtest checklist and evidence-based recommendations for the next phase.

Finish with a clear summary of what works, what remains incomplete and where to play. Stop after Phase 2. Wait for explicit owner approval before any further phase, production adoption or promotion.
