# Mandatory Phase 0 developer tooling
Dedicated Developer Tooling and Test Infrastructure specialist starts early, owns shared contracts and integrates with all seven prototypes. Implement typed command registry with structured success/failure, resulting state and diagnostics; expose via in-game dashboard, C# API, Editor tooling, automated scenarios and MCP where actually supported. Verify MCP invocation; document fallback programmatic runner if unavailable. No fragile GUI-only automation. Maintain machine-readable command catalogue and parameter/result examples here as implemented.
## Proposed hotkeys (resolve conflicts autonomously)
F1 dashboard; F2 world inspector; F3 vehicle inspector; F4 environment inspector; F5 rendering inspector; F6 free camera; F7 scenario runner; F8 evidence capture; F9 profiling; F10 reproduction/replay.
## Commands and controls
World: set/regenerate seed, teleport to coordinates/roads/landmarks, find nearest station/bridge/tunnel/building, spawn approved landmark templates, force chunk load/unload, inspect generation and road graph/terrain/streaming boundaries.
Vehicle: fuel, component damage/repair, reset pose and state, transmission/differential locks, wheel contacts, suspension, torque, traction, surface test.
Environment: time, temperature, wind, clouds, precipitation, snow accumulation/melt, wetness/mud, water flow, terrain deformation, rare events, accelerate/freeze simulation.
Rendering: presets, individual feature overrides, LOD/vegetation/culling/streaming overlays, lighting/shadows/material state. Player: walk/drive/free camera, teleport, diagnostic collision toggle, camera/wrench/fuel can, reset interactions.
## Automated scenarios
Data-driven setup, execution, assertions, capture, cleanup and structured result. Test driver follows generated road network with configurable seed, speed, route, duration and weather; detect disconnected roads, invalid intersections, terrain penetration, undriveable slopes, broken bridges/tunnels, collisions, falling through terrain, streaming stalls/missing geometry, abnormal drivetrain/suspension and performance degradation. Include extended traversal, high-speed streaming, dense forest, snow/melt, rain/dry, mud/snow traction, shallow water, damage/wrench, rollover/recovery, day/night, cockpit, photography/export, landmark/building exploration, revisits and native/upscaled 1440p. Add as prototype dependencies become available; mark missing dependencies NOT RUN/BLOCKED. Automated driving does not establish enjoyment.
## Evidence and profiling
F8 full-resolution screenshot and optional short video; hide overlays; validate actual rendered content, dimensions and freshness; reject black/empty/stale captures (allow genuinely dark scenes with independent render validation). JSON sidecar: seed, player/vehicle coordinates, camera pose/FOV, biome, weather/time/temperature, vehicle condition, chunks, preset, CPU/GPU timings, memory/VRAM if measurable, build/Git ID, scenario, warnings/errors. Capture via UI, tests and supported MCP. F9 average FPS, median/p95/p99 frame times, CPU/GPU timings, memory/VRAM, GC allocations/stalls, chunk latency, physics/rendering/environment costs. Distinguish Editor vs standalone, native vs upscaled; no frame generation. Explicitly label unavailable metrics.
## Reproduction
Export build/commit, seed, coordinates, initial state, executed commands, scenario configuration, expected/observed behaviour, logs and evidence; replay records. Document nondeterministic dependencies. Keep test state/evidence separate from normal saves and stable/latest. Exclude or disable dev-only capabilities in eventual release builds.
## Acceptance
Demonstrate autonomous launch, specified seed, weather configuration, vehicle placement, driving scenario, detection of a controlled injected failure, screenshot/diagnostics, reproduction export, replay and structured report. Restore injected fault afterward. Verify programmatic access and MCP where supported. Dashboard alone is not a pass. Document limitations and continue independent work if blocked.
## Delivered Phase 0 bindings

The [machine-readable catalogue](../evidence/phase0/delivery/catalogue.json) contains all 53 commands, constraints and parameter examples. The [dashboard command log](../evidence/phase0/menu/commands.ndjson) shows result objects including full state. [Scenario definitions](../Test/Assets/StreamingAssets/lab.json), [C# registry](../Test/Assets/Lab/DevConsole.cs), [run instructions](../Reports/Tools.md) and [acceptance evidence](../Reports/Verification.md) go together. The 43 cases generate 44 result records because the controlled fault automatically replays. A third run uses the separately extracted archive.

In an individual scene, open F1, pick a row or type the command and click Run. Try these in order. Each command produces a structured result. The seed resets the environment, and the candidate switches reset most scene state.

    seed 711
    road 83
    weather rain
    time 17
    cockpit on
    aim lights
    inspect
    capture

Use branch on for the scripted fork. The mud, snow and water test pad occupies z 20–51. Use surface mud and road 17 to approach it. The collision toggle controls the vehicle hull and walking collision checks. It retains suspension support. Rate zero freezes environmental progression and leaves the vehicle running. LOD changes the distance to the simplified pine tier. Overlays show sector boundaries and live counts. Diagnostic sky phenomena are approximate. The C# method DevCommand returns ok, command, diagnostic and result. A recording request acknowledges scheduling. Confirm completion in the sidecar. The Unity MCP surface was unavailable. No bridge, network port or trust change was added.
