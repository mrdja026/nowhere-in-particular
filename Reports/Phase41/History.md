# Fell build and investigation history

This is an owner-requested Test follow-up to [Alder](../../PHASE_4.md), nested repository baseline `16d7b28`. Phase 4 remains the current project phase. The owner authorised Phase 4.1 only. The [scope](Plan.md) and [live ledger](../../Game_Decisions.json) record the decisions. Stable, Latest, the original Phase 4 players and experiments from earlier phases remain separate.

## Local checkpoints

| Git revision | Scope |
|---|---|
| 544482e | Isolate the Test profile, take the earlier file inventory and declare route and seed controls |
| 75094cc | Fit new body, dashboard, load and paint. Add the truck inspection |
| 5b43fea | Retire succulents, revise the coast and cuts, install diesel transfers and local reflections |
| ee24d47 | Revise glass, planting and winter coverage |
| a26a379 | Record contributors, studies and qualification tools |
| c765d49 | Moraine, first packaged candidate. Wait for the actual streaming cycle and soften pale rock |
| 921b705 | Preserve the first package's failed water evidence, matched sound and independent reviews |
| **5f68252** | **Talus, delivered player**. Restore the secondary crest, improve the shoulder and correct the console path |

[Source revision](../../evidence/phase41/Talus/head.txt) · [Input digest](../../evidence/phase41/Talus/fingerprint.txt) · [Build log](../../evidence/phase41/Talus/build.log) · [Recipe](../../tools/phase41/build.ps1) · [Package inventory](../../evidence/phase41/Fell-Rev2-x64/archive.json)

The digest uses sorted relative paths plus bytes of Test assets and package lock, excluding the generated revision text and ephemeral test scene. The packaging step adds controls and notices. [Verification](../../tools/phase41/delivery.py) recomputes the digest, checks clean Test sources, ZIP integrity, full member bytes, ordinary startup and build fingerprints in the run metadata. For the local handoff commits after the player, use `git log --oneline 16d7b28..HEAD` in the nested repository. Player input and documentation revisions are distinct.

## Preserved failures and decisions

- **Earlier baseline.** [Alder's wet repeat](../../evidence/phase4/double07/checks.tsv) failed on lap two. [Press](../../evidence/phase41/rain01/checks.tsv) passed with a load-aware approach to slippery turns. The driver changes apply to automated traversals. Handling and the lateral threshold remain fixed.
- **Compile and visual iterations.** [Knoll](../../evidence/phase41/Knoll/build.log) stopped at an unqualified FormattableString reference. [Knoll2](../../evidence/phase41/Knoll2/build.log) ran. Glint's one-channel [snow](../../evidence/phase41/freeze04/basin.png) rendered black. Reverting to RGBA restored visible snow. [Experiments](Decisions.md) cover mirror fidelity and queue depth.
- **Cairn Play Mode.** [Failure](../../evidence/phase41/Cairn/PlayMode.xml) showed 16 outstanding jobs after a limit of 180 frames. The fixture performs three regional loads. Its deadline now matches the 600-frame standalone allowance. Zero outstanding work is still required. [Moraine](../../evidence/phase41/Moraine/PlayMode.xml) and [Talus](../../evidence/phase41/Talus/PlayMode.xml) passed.
- **Moraine water.** [First safety group](../../evidence/phase41/safetyReport/validation.json) passed. Then [pool08](../../evidence/phase41/pool08/checks.tsv) failed. Across [240 enabled frames](../../evidence/phase41/pool08/tide.csv) the revised path produced 76–81 foam instances and zero secondary crests. The new code had skipped old flat glints and made every plunge ribbon foam. The earlier queue ended after the first 32 trials and before any scored crossing. Its [archive](../../evidence/phase41/Fell-Test-x64/archive.json) is superseded. No timestamps or logs were overwritten.
- **Shingle repair.** [Tide](../../Test/Assets/Lab/Tide.cs) keeps the aerated plunge and emits a widening, fading water front behind it. [Shingle](../../evidence/phase41/surf/tide.csv) produced 27–33 secondary instances across every enabled sample. The original assertion remains intact. [Wet gravel](../../evidence/phase41/repairEdge.jpg) is darker and carries shallow clusters across the edge. [First](../../evidence/phase41/bank/checks.tsv) and [second](../../evidence/phase41/bankB/checks.tsv) support checks and the [walk](../../evidence/phase41/shore/checks.tsv) passed. These visual changes leave collision in place. [Shingle's input digest](../../evidence/phase41/Shingle/fingerprint.txt) matches Talus. All 77 tests were scheduled afresh from the clean build.
- **Corrected test tooling.** The interim stop condition retired the obsolete queue at a player boundary. Three idle PowerShell waiters were closed after checking their commands and child processes. The stop condition was removed before the clean build. The [current serial runner](../../tools/phase41/qualify.ps1) consumes named groups directly. The [negative test](../../tools/phase41/faults.ps1) checks two specific expected failure lines, the process code and successful restoration.


## Continuity and protected files

**PASS at startup.** [Baseline inventory](../../evidence/phase41/start/protected.json) covers 5,236 build files, 42,643 previous evidence files and 518 earlier profile files. [Summary](../../evidence/phase41/start/protection.txt). The comparison includes Latest, original Test, prior ZIPs and extractions. The [protection script](../../tools/phase41/protect.py) excludes only this iteration's build, evidence and player profile. Production and promotion flags remain false. The Phase 2 promotion record does not extend to this Test.

**PASS for live discovery and recovery.** [Initial discovery](../../evidence/phase41/startHooks/discovery.txt), [final discovery](../../evidence/phase41/endHooks/discovery.txt), [live startup](../../evidence/phase41/endHooks/startup.txt) and [status](../../evidence/phase41/endHooks/status.txt). PreCompact, PostCompact, SessionStart and SubagentStop were trusted and enabled. No trust settings changed. [13 hook tests](../../evidence/phase41/endHooks/tests.txt), [3 prior QA tests](../../evidence/phase41/endHooks/qa.txt) and [4 current trace reader tests](../../evidence/phase41/endHooks/trace.txt) passed. Natural recovery prompted a fresh read of state, scratchpad, tasks, owner decisions, active processes and delivery paths. [First recovery](../../evidence/phase41/recovery1/manifest.json) · [Second recovery](../../evidence/phase41/recovery2/manifest.json). The verifier checked the five archived objects, byte lengths, warning list and session hash for each live manifest. A lead event need not have a matching agent receipt. Receipts alone do not certify any result.


**FAIL for strict profile identity.** [Full final inventory](../../evidence/phase41/finish/protected.json) · [Original assertion](../../evidence/phase41/finish/protection.txt) · [Exact difference](../../evidence/phase41/finish/discrepancy.json) · [Read-only investigation](../../tools/phase41/discrepancy.py). No path was added or removed. 48,396 of 48,397 earlier hashes matched, including all 5,236 build files, all 42,643 evidence files and 517 profile files. The only difference was `NIPLab/NowherePhaseFourTest/Player.log`, a 2,023-byte diagnostic log last modified at 13:23:49 UTC. It identifies the earlier Phase 4 Watershed executable and an orderly input shutdown. The launcher is unknown. The new player uses a separate profile and redirected run logs. The observed log was verified a second time and left in place. No older save, print or build changed.

**PASS for final reconciliation.** [Project process check](../../evidence/phase41/finish/processes.json) lists no Unity, player or FFmpeg instance for this project. All queues and specialist reviews finished. [Delivery manifest](../../evidence/phase41/delivery/manifest.json) verified 20 checkpoints with five objects each and recorded 34 agent receipts. The three pairs since the earlier check correspond to reviewer activity. The last parent recovery was at 13:49:29 UTC.

Local commits after the player include `1421eb8` for the first independent Talus reviews and `57674da` for the extracted-copy results and handoff. The final reconciliation commit changes only support records and tools.
