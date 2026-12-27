# Nowhere in Particular

**Phase 1 • Silver Inlet** — [Playtest handoff](PHASE_1.md) · [Compare builds](Phase-1.html) · [Controls](tools/phase1/START.txt) · [Verification](Reports/Phase1/Verification.md)

Run `Builds/Test/Phase1/Nowhere.exe` on Windows. Source is in `Test`. Executables, full-size captures, raw benchmark logs and host hook configuration stay local and are excluded from commits. Build from the Git root using `powershell.exe -NoProfile -File tools/Build-Island.ps1 -Run rebuild01 -Tests` with Unity 6000.3.20f1. Use an unused run name. Keep production, latest and stable channels separate.

## Original planning package

Extract into a new project root or merge carefully into an existing repository. Do not overwrite existing AGENTS.md or memory/hooks without reviewing conflicts. Open START_HERE.md and paste the prompt into Codex. GOAL_PHASE_0.md defines the first goal. This package is planning material, not a Unity project or implemented game. No engine/tool availability or performance has been verified. Project-local hook scripts, additive installer, runtime ledger and synthetic tests included; configuration is generated for the actual installation path. Decisions register contains 91 questionnaire entries including superseded and initially undecided entries. Technical defaults and acceptance thresholds are proposals unless explicitly approved. See docs/ for details.


Updated unattended edition: paste START_HERE.md into Codex once. No intermediate owner approval required. Includes mandatory developer tooling and reference-first asset/audio policy. No implementation or tool connectivity verified.


Optional before launching: run `python -I -B tools/install_context_hooks.py`, review/trust the commands in Codex /hooks, and run `python -m unittest discover -s tests -v`. See docs/CONTEXT_HOOKS.md. If local hooks are unavailable, continue with manual curated memory; never bypass permissions.

## Completed Phase 0 test lab

[Phase 0 handoff](PHASE_0.md) · [Offline evidence viewer](Phase-0.html) · [Windows test archive](Builds/Test/Nowhere-Phase0-Windows-x64.zip). The original package description above records the starting state. The isolated Unity project is now under Test. Owner review remains pending.
