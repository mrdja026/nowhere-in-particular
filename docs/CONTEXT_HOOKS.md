# Context continuity and decision provenance

This kit replaces the AdventurersGuild-specific hook paths and transcript-heavy checkpoints with project-local, bounded context restoration. It is an observer, not an autonomous supervisor and not a source of approvals.

## Installation

From the extracted project root, run:

    python -I -B tools/install_context_hooks.py
    python -m unittest discover -s tests -v
    python -I -B tools/nip_context_hook.py --status

Use Python 3.10 or newer (on Windows, `py -3` works if `python` is unavailable). The installer uses the actual interpreter and project paths, quotes them for the platform, and adds the four events to local .codex/hooks.json. It preserves unrelated handlers and backs up a pre-existing configuration. A conflicting old hook or moved project requires manual inspection; don't overwrite other hooks. Review the actual commands in Codex /hooks and trust only after inspection. Start/resume the local project session if necessary. Do not circumvent trust. If the harness cannot run local hooks, report it and maintain the four memory files manually. Re-run installation after moving the project, resolving stale paths explicitly.

## When Desktop opens the folder above the Git repository

This workspace uses the immediate parent as the Codex project. From the nested repository run

    python -I -B tools/install_context_hooks.py --parent-project
    python -m unittest discover -s tests -v
    python -I -B tools/nip_context_hook.py --status

The first command merges four definitions into the parent's local `.codex/hooks.json`. It leaves the repository registration intact. Each parent command names the absolute Python executable, the repository script and the expected parent path. In Codex Desktop open **Settings → Hooks** or **Review hooks** in the composer and inspect the exact commands before trusting them. A moved checkout or a changed command requires renewed inspection. Do not grant trust programmatically.

Only events whose working directory resolves to the exact parent are accepted by that registration. It ignores sibling projects and events in the repository itself. The original registration still handles repository sessions. Both use the same curated files and checkpoint store under this Git checkout. There is no second ledger. Nothing is registered globally.

A session start returns a recovery pointer without writing a checkpoint. The parent tests use temporary data and never count as live evidence. On Windows, both normal paths and extended drive paths must identify the same directory on disk. The parent and repository registrations still have distinct scopes.

### Check this Desktop conversation

Run these from the nested repository in the intended conversation.

    python -I -B tools/phase1/verify_hooks.py
    python -I -B tools/nip_context_hook.py --status
    python -I -B tools/phase1/verify_hooks.py --startup-check

The first command checks fresh discovery and trust with the bundled runtime when available. It cannot inspect the live thread's loaded configuration. The second shows which session folder matches the current `CODEX_THREAD_ID`. The last reads only that folder and exits 1 if no startup receipt was recorded. Compare the UTC timestamp and source against the actual restart or resume. Old receipts, synthetic events and another session's successful tests cannot establish current delivery.

For optional diagnostics, create the empty local file `.codex/checkpoints/observe-starts` before resuming. Remove the flag to disable future receipts. Each accepted SessionStart then records only UTC time, source, registration and extended-path use under the hashed session folder in `starts/`. No conversation content is included. A receipt records that the handler ran. Check for the recovery pointer separately. A receipt write failure still returns the pointer.

If a thread predates installation and has no live events despite trusted discovery, fully quit Desktop and reopen the same project and conversation. Send a verification request. Check for a new receipt and a matching real agent completion. Keep manual persistence until confirmed. Do not alter trust or start the next phase as part of recovery.

## What runs

| Event | Effect |
| --- | --- |
| PreCompact (auto/manual) | Snapshot the most recently saved curated files, before compaction. |
| PostCompact (auto/manual) | Snapshot them again, count observed events and surface a continuity warning at three or more. |
| SessionStart (startup/resume/clear/compact/fork) | Return a bounded recovery pointer using hookSpecificOutput.additionalContext. Never inject the complete ledger or previous transcript. |
| SubagentStop | Save a small final report excerpt and actual agent/session identifiers as unverified data. |
| Stop | Intentionally not registered: no forced continuation or restart. |

Automatic compaction cannot be relied on to run an assistant task before it happens. Keep memory current during normal execution. A checkpoint does not recover a decision that was never written. PostCompact does not expose the lost context. The three-compaction count is an observed-event count, not a token budget or proof of loss; repeated delivery can inflate it. Do not reset or fork a running goal on that basis.

## Data layout and responsibilities

    Game_Decisions.json                new runtime decision register
    docs/DECISIONS.md                  baseline owner questionnaire
    .codex/memory/scratchpad.md        short running summary, evidence, blockers, next action
    .codex/memory/tasks.md             task status
    .codex/memory/decisions.md         ADR index and relevant decision IDs
    .codex/memory/state.json           machine-readable phase/prototype state
    .codex/checkpoints/objects/        exact curated file bytes, SHA-256 addressed
    .codex/checkpoints/sessions/       per-session immutable manifests and agent observations

Snapshots of unchanged files are deduplicated. Snapshot publication is atomic per file, not a transaction across all five files; update curated memory at safe milestones. Manifests preserve warning fields if a file is invalid/missing. Reports are bounded observations, not validated claims, and can repeat. Logs are local and git-ignored; inspect before sharing. No raw session transcript, model reasoning or tool output is copied. The hook filters common credential patterns in excerpts, not all secrets. Do not put credentials, private conversation or sensitive data in curated files; exact snapshots retain whatever is written there. No automated pruning: review disk use and archive/delete old local checkpoints intentionally.

Only the lead writes the shared register/memory. Specialists report proposed change, rationale, alternatives, evidence path, uncertainty, and their role/actual agent ID. Lead validates and attributes. Write changes after meaningful decisions, milestone completions, before lengthy operations when practical, and before manual compaction. Make scratchpad a concise current-state view, not a transcript. Keep ADR evidence and artifacts in project paths.

## Runtime ledger example

Add contributors keyed by stable aliases, including actual agent ID when reported. IDs NIP-0001 etc never reused. Link paths to evidence; use actual owner instruction references for owner approvals. Example (illustrative; not an actual approval):

```json
{
  "id": "NIP-0001",
  "topic": "Terrain prototype benchmark",
  "decision": "Compare two candidates with the same held-out seeds",
  "scope": "reversible_prototype",
  "status": "accepted",
  "proposed_by": ["lead"],
  "decided_by": ["lead"],
  "implemented_by": [],
  "resolve_with": "lead",
  "evidence": ["docs/PROTOTYPES.md"]
}
```

Scopes: reversible_prototype, owner, production, promotion. Statuses: open, proposed, accepted, implemented, superseded. Production, promotion and owner-scoped decisions require real owner acceptance and evidence; the schema checks attribution, not authenticity. Do not use lead approval for production or use implemented to imply owner endorsement. Keep production ADRs Proposed during Phase 0. Do not relabel unverified subagent text as fact. Supersede earlier decisions explicitly rather than rewriting history. The existing D001–D091 questionnaire remains separate, including historical corrections.

## Live validation and recovery

The included tests simulate JSON events, check snapshots, concurrent publishing, source isolation, bounded recovery, installer merge and decision gates. They are not a live Codex or Windows test. During actual Phase 0, record whether hooks are trusted, whether actual events create manifests, and whether SessionStart context appears after real compaction if it naturally occurs. Do not intentionally exhaust context or stall the goal solely to exercise this. If no compaction happens, mark live compaction NOT RUN. Use --status for a count and inspect manifests if needed. Recover historical exact bytes from the recorded SHA-256 object **by manual comparison**, never automatically roll back live files. Any restoration must preserve newer evidence and decisions.

Official contract: https://learn.chatgpt.com/docs/hooks (verify against installed Codex version).
