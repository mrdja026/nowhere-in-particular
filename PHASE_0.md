# Nowhere in Particular · Phase 0 handoff

[Open the local evidence gallery](Phase-0.html) · [Launch the test player](Builds/Test/Nowhere.exe) · [Windows x64 archive](Builds/Test/Nowhere-Phase0-Windows-x64.zip) · [Controls](Builds/Test/START.txt)

**Start with 08 Playground** for a free drive. For a portable copy, extract the whole ZIP and launch Nowhere.exe. The standalone player needs no editor. Use Tab for the menu, WASD to drive, V for cockpit view, Q to walk, right mouse to look and R to recover. F1 opens the developer dashboard. F8 saves a clean image with metadata. Interactive field notes are under `%USERPROFILE%\AppData\LocalLow\NIPLab\NowherePhaseZeroTest\FieldNotes`. The gallery references adjacent evidence files and should stay in this folder.

![Test launcher](evidence/phase0/menu/launcher.png)

| Scene | Try this |
|---|---|
| 01 Geography | Fly above the island. B compares terrain shaping, F2 inspects the same seed. F6 returns to driving |
| 02 Roads | Drive through the inlet crossing and the covered bore. F1 command `road 383` places the wagon at the approach to the fork |
| 03 Dynamics | B switches wheel solvers. Use M and brackets for manual shifts. L changes the torque split |
| 04 Streaming | B compares merged and instanced groves. Use `overlays on` and inspect F9 |
| 05 Weather | Drive onto the snow bed, change G for rain or clear conditions. Set temperature and rate under F4 |
| 06 Cockpit | Hold right mouse to aim at a switch and press E. Use Q to walk and 1 to raise the camera. Scroll to zoom, comma/period to focus, minus/equals to expose, click to save |
| 07 Lookout | Compare materials and lighting with B, change clock with T and weather with G |
| 08 Playground | Use F7 for reproducible tests and F10 for replay. Tests reset scene state. The 1440p group requires a full-size display surface |

## Findings

**12 Edit Mode, 4 Play Mode and 44 standalone result records passed.** The 44 records include a deliberate missing-road sensor fault and its replay. A fresh process launched from the extracted ZIP reproduced the same detection and recovery. The final lab includes 53 typed commands, 80 factorial geography/road cases, 6,400 controlled physics steps, four weather schemes, 45 validated full-size PNGs and a [10-second crossing replay](evidence/phase0/delivery/crossing.mp4).

On the i9-14900KS and RTX 4080 SUPER, the instanced performance preset delivered **568 FPS native** at 2560 × 1440 and **726 FPS upscaled** from 1706 × 960. Cinematic delivered 447 and 650 FPS respectively. No frame generation. The instanced cases had no sampled frames above 8.33 ms. The merged alternative missed 21 frames across four conditions. Each row covers 1,800 measured frames, under five seconds of wall time. These numbers establish headroom in a small lab on one PC. They do not guarantee a sustained 120 FPS game.

**Proposed direction** is graph-assisted drainage, terrain-cost alignment, WheelCollider as a tuning baseline, instanced vegetation, local CPU contact state, explicit controls with visibility checks and warm treatment A. The most important remaining risks are abrupt LOD transitions, synchronous terrain generation, repeated road geometry, a static waterfall, limited weather and drivetrain physics, and the mono procedural audio mix. Radio tests use tuning noise. No music is bundled.

## Evidence index

| Deliverable | Inspect |
|---|---|
| Acceptance, known gaps and regression history | [AC01–AC17](Reports/Verification.md) · [Independent QA](Reports/QA.md) · [Edit Mode](evidence/phase0/release-check/EditMode.xml) · [Play Mode](evidence/phase0/release-check/PlayMode.xml) |
| Benchmarks and raw evidence | [Results and trace links](Reports/Measurements.md) · [Full records](evidence/phase0/delivery/results.ndjson) · [Process counters](evidence/phase0/delivery/process-memory.csv) · [Video](evidence/phase0/delivery/crossing.mp4) |
| Developer tooling | [Build and replay instructions](Reports/Tools.md) · [Catalogue](evidence/phase0/delivery/catalogue.json) · [Playground](evidence/phase0/menu/playground.png) · [Dashboard](evidence/phase0/menu/dashboard.png) |
| Decisions | [Proposed ADRs](Reports/ADRs.md) · [Owner history](docs/DECISIONS.md) · [Runtime ledger](Game_Decisions.json) · [Protocol](Reports/Protocol.md) |
| Art and sound | [Asset register](Reports/Provenance.md) · [Visual review](Reports/VisualReview.md) · [Audio review](Reports/AudioReview.md) · [Player sound](evidence/phase0/delivery/live-mix.wav) |
| Context and isolation | [Hook audit](Reports/Continuity.md) · [State](.codex/memory/state.json) · [Manual file hashes](evidence/phase0/curated-files.json) · [ZIP verification](evidence/phase0/delivery/archive.txt) · [Packaged replay](evidence/phase0/packaged/fault-replay.repro.json) |
| Next phase proposal | [Forest-island implementation plan](Reports/ForestPlan.md) |

The four local hooks were installed additively. A Windows concurrent-resolution issue was corrected and regression tested. Live hook trust, compaction recovery and Unity MCP invocation remain unverified. The lead kept manual checkpoints throughout. All work stopped at Phase 0. **Owner review remains pending** for vehicle feel, art direction, production architecture and any subsequent phase or build promotion. No stable or latest artifacts were touched.
