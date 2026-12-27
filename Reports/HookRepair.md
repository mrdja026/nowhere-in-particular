# Desktop hook investigation, 2026-12-27 UTC

Phase 1 remains at handoff. The Desktop parent is the intended project. There is no need to move the checkout or create a second project.

## Diagnosis

- This conversation was created at 04:59:41. The parent hooks file was created at 05:49:41. Fresh discovery via Desktop runtime 0.180.0-alpha.5.1 found all four parent commands enabled and trusted. The registrations and trust settings were left intact.
- The stored Windows working directory uses an extended drive prefix. A controlled reproduction with the old handler returned an empty result for that spelling. The Windows regression produced zero of the two expected manifests before the fix. Comparing filesystem identity fixes that defect and still excludes unrelated folders. The baseline specialist independently checked the original behavior.
- Actual fresh runtime payloads used ordinary drive paths, even when the client requested an extended path. The path defect alone does not explain the missing live records. A temporary entry trace showed no invocation for the original conversation's agent test. It did observe fresh startup. The trace code was removed.
- The strongest explanation is that this conversation retained the pre-installation set of hooks. The available Desktop interface does not expose a reload or the in-memory hook list for this active thread. The exact internal cause remains unconfirmed. A newly started app server checks its own configuration.

## Evidence

| Check | Result |
| --- | --- |
| Local Windows tests | 13 passed with `python -m unittest discover -s tests -v`. Includes path scope, opt-in receipts, cross-thread rejection, failed receipt writes and recovery. |
| Fresh temporary runtime, session folder 33228179… | SessionStart returned a 1,115-character recovery pointer. SubagentStop completed and saved one report. First compaction trial was interrupted and excluded. |
| Fresh temporary runtime, session folder b7737170… | Repeated with completion filtered to the intended thread. Startup and manual compaction succeeded. The runtime dispatched PreCompact and PostCompact automatically at 06:28:08 and 06:28:14. Both manifests had zero warnings. All five files in each matched their recorded hashes, sizes and then-current bytes before the handoff update. |
| Before restart, original conversation, folder 2be5ad5d… | No checkpoint for the observed 06:24:27 remote compaction. No report from live agent completions before or after compaction. No fresh startup since enabling receipts. The scoped startup check correctly exited 1. |

Local evidence is git-ignored in `evidence/hooks-repair/{fresh,lifecycle,compact}.txt` and `.codex/checkpoints/sessions/`. The runtime trials used real temporary read-only sessions with the approved parent commands. No fabricated events were placed in the active store. See the [hook contract](https://learn.chatgpt.com/docs/hooks) and [app server API](https://learn.chatgpt.com/docs/app-server).

## Resume verification

**Passed in the original conversation after the owner restarted Desktop.** The thread still maps to folder `2be5ad5d…`. No new project, trust change or synthetic event was needed.

- At 06:31:12 UTC the parent registration delivered SessionStart with source `resume`. The recovery instructions appeared before the first tool call. The [thread check](../docs/CONTEXT_HOOKS.md#check-this-desktop-conversation) returned the fresh receipt.
- The current thread had zero agent reports before the live test. At 06:31:26 UTC SubagentStop saved the exact marker `NIP-RESUME-063112-OK` from `/root/hook_resume`. The recorded session ID matched the original conversation. Local evidence is in its `starts/` and `agents/` folders.
- No compaction occurred here after restart. PreCompact and PostCompact passed in the separate runtime trial above. Verify them here on the next natural compaction.

The restart restored delivery. The original internal failure mechanism remains unconfirmed. Phase 2 remains on hold.
