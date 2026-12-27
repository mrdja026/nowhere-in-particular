# Phase 0 acceptance gates
These are proposed operational gates implementing approved decisions; numerical thresholds beyond 120 FPS require approval.
- AC01: Seven independently launchable prototype scenes and shared integration playground, with launcher.
- AC02: Every major uncertainty has two implemented viable candidates and comparable measured evidence, or explicit unresolved blocker; blocked gate is not a pass.
- AC03: Deterministic geography and road connectivity demonstrated on held-out seeds; failures reported.
- AC04: Representative roads traversable; bridge/tunnel transitions and recovery demonstrated.
- AC05: Vehicle handling on representative surfaces, drivetrain and suspension evidence plus owner feel review pending.
- AC06: Streaming evidence includes continuous traversal, frame-time traces, memory and visual transitions.
- AC07: Environment experiments demonstrate accumulation, melt, water flow and deformation with documented approximations and performance.
- AC08: Cockpit controls, camera movement and physical photography feasibility demonstrated.
- AC09: Reference scene and independent visual reviews delivered; owner approval remains pending.
- AC10: Native and upscaled 1440p measurements separate; no frame generation; cinematic/performance presets recorded. 120 FPS target assessed honestly, not inferred from screenshots.
- AC11: Repeatable developer controls and evidence capture; exact reproduction instructions.
- AC12: Asset provenance manifest, free/licensed assets only; no paid dependencies without changed owner decision.
- AC13: Regression results, known failures, ADRs, benchmark report and forest-island implementation plan delivered.
- AC14: Stable/latest untouched by experimental builds; test build isolated. Owner alone promotes and approves production.
Use PASS/FAIL/BLOCKED/NOT RUN with evidence links; owner review is separate from automated pass. Never claim a gate passed without execution. A prototype programme can conclude with documented blockers, but cannot automatically authorise production.


AC15: Developer tooling end-to-end autonomous demonstration per docs/DEV_TOOLS.md, including controlled failure detection and replay. AC16: Reference-first research and licence/provenance evidence for unfamiliar incorporated assets and audio. AC17: Unattended execution with documented assumptions, blockers and final handoff; no intermediate owner approval required. Existing owner review gates are final-handoff items, not pauses during Phase 0.
