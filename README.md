# Nowhere in Particular

**Can a team of coding agents pick up a long task after context compaction and still explain who decided what, what changed, and how it was tested?**

This repository tests that question with four Codex hooks, five saved files and a driving game built across multiple sessions. The game supplied real failures, overlapping specialist work and independent reviews. You can run the hook tests and investigate the decisions with Python alone.

[Try the hooks](#try-the-hooks) · [Trace a contribution](#who-built-the-vehicle) · [Trace a regression](#which-change-fixed-the-bug) · [Phase 4.1 Test handoff](PHASE_4_1.md)

## How work survives compaction

The lead updates the project files at milestones and before long operations. The [hook handler](tools/nip_context_hook.py) can only preserve what has reached disk. A decision left in chat can disappear from the working context.

```mermaid
flowchart TD
    A["Specialist reports a result"] --> B["SubagentStop saves an unverified receipt"]
    B --> C["Lead checks the diff, report and test evidence"]
    C --> D["Lead updates memory and the decision ledger"]
    D -->|On compaction| E["PreCompact and PostCompact each snapshot saved files"]
    E --> F["Local manifest and SHA-256 objects"]
    F --> G["SessionStart points to the latest checkpoint if present"]
    D --> H["Read current files and check the pause state"]
    G --> H
    H --> I["Resume the authorized task or stay paused"]
```

| Tracked file | Question it answers |
| --- | --- |
| [state.json](.codex/memory/state.json) | Which phase is active, and where must work stop? |
| [scratchpad.md](.codex/memory/scratchpad.md) | What just happened, what is blocked and what comes next? |
| [tasks.md](.codex/memory/tasks.md) | Which tasks have been completed or superseded? |
| [decisions.md](.codex/memory/decisions.md) | Where are the design decisions and their supporting records? |
| [Game_Decisions.json](Game_Decisions.json) | Who proposed, decided, implemented and reviewed each decision? |

`SubagentStop` saves agent and session identifiers with an optional report excerpt, marked `reported_unverified`. The lead checks the claim before assigning credit. The [original questionnaire](docs/DECISIONS.md) provides the background for later decisions.

Each snapshot records file sizes, hashes and warnings. Unchanged files share stored objects. Publication is atomic per file, so check all five entries before relying on a snapshot. On startup, resume or compaction, `SessionStart` points to current project files and includes a short scratchpad excerpt when available. It never restores a transcript, rolls back files, restarts a task or grants approval.

**What a clone contains.** Git tracks the handler, installer, tests, curated memory, ledger and reports. Each machine generates its own `.codex/hooks.json` and keeps trust settings local. The [ignore rules](.gitignore) exclude checkpoints, agent receipts, raw run evidence and player builds. Some reports link to those local artifacts. Keep private data out of tracked memory and inspect receipts before sharing them.

## Try the hooks

Use Python 3.10 or newer from the repository root. These checks work before installing hooks.

```powershell
python -B -m unittest discover -s tests -v
python -I -B tools/nip_context_hook.py --status
```

The [13 synthetic tests](tests/test_context_hooks.py) use temporary data. They cover concurrent writes, path scope, installer conflicts, recovery and approval checks. The status command validates the ledger and lists observed sessions. A fresh clone can have zero sessions.

### Connect Codex

These are Codex lifecycle hooks. Cloning the repository does not activate them. Inspect the [installer](tools/install_context_hooks.py) and choose the command for the folder open in Codex. Run either command **from the Git root**.

| Folder open in Codex | Install command |
| --- | --- |
| This repository | `python -I -B tools/install_context_hooks.py` |
| Its immediate parent | `python -I -B tools/install_context_hooks.py --parent-project` |

The installer merges local definitions using the actual interpreter and checkout paths. The parent registration accepts only the exact parent directory and ignores sibling projects. Both registrations use the same repository memory. Review the generated commands in **Settings → Hooks** or `/hooks` before trusting them.

### Verify delivery in the intended conversation

1. **Check discovery.** For the parent-folder layout, run `python -I -B tools/phase1/verify_hooks.py`. It asks a fresh runtime which parent hooks are enabled and trusted. An existing conversation can still miss events.
2. **Check startup.** Follow the [opt-in receipt instructions](docs/CONTEXT_HOOKS.md#check-this-desktop-conversation) before resuming. Run `python -I -B tools/phase1/verify_hooks.py --startup-check` inside that Codex thread. Match the UTC time and source to the resume and check that the recovery instructions appeared.
3. **Check real events.** After a specialist finishes or context naturally compacts, use `--status` on the handler to locate the current session. Inspect its new receipt or both checkpoint manifests under `.codex/checkpoints/sessions/`. Check warnings and compare the recorded lengths and hashes with the files in `.codex/checkpoints/objects/`.

**What went wrong in practice.** [The Desktop investigation](Reports/HookRepair.md) found four trusted hooks while an older conversation produced no receipts. A Windows path comparison bug was reproducible, but fixing it alone did not explain the missing calls. Restarting Desktop and resuming the same conversation restored delivery. The internal cause remains unconfirmed.

At [Phase 4.1 handoff](Reports/Phase41/History.md), the shared session had **20 verified checkpoint manifests and 34 agent receipts**. Each manifest covered five files. Reviewer activity contributed to those counts. The warning after three observed `PostCompact` events asks for a continuity check. The count cannot establish how many times the lead lost context.

## Who built the vehicle?

A separate read-only Graphify MCP audit asked **“For each Phase 4.1 deliverable, who reported it, who received implementation credit, and what evidence supports it?”** The local graph contained 46 nodes and 77 edges. It covered the Press pilot at `75094cc` through decision `NIP-0141`. The graph and explorer stayed local. The links below let you inspect the result without Graphify.

```mermaid
flowchart LR
    A["coachwork"] --> B["Body and opening panels"]
    C["upholstery"] --> D["Cabin and instruments"]
    E["porter"] --> F["Roof carrier and luggage"]
    G["lead41"] --> H["Finishes and integration"]
    B --> I["NIP-0140 joint implementation"]
    D --> I
    F --> I
    H --> I
    G -->|decided| I
    I --> J["Press pilot at 75094cc"]
```

Read [the body report](Reports/Phase41/Body.md), [cabin report](Reports/Phase41/Cab.md), [roof-load report](Reports/Phase41/Porter.md) and [finish code](Test/Assets/Lab/CoachSurface.cs). Then compare the ledger with the landed change.

```powershell
$ledger = Get-Content -Raw Game_Decisions.json | ConvertFrom-Json
$ledger.decisions | Where-Object { $_.id -eq 'NIP-0140' } | Format-List
git show --stat 75094cc
```

The pilot snapshot contained three specialist progress reports and no Phase 4.1 completion receipts. The ledger credits all four contributors and names `lead41` as decision maker. It cannot assign individual lines to each contributor. For another example, `NIP-0132` credits `ears` and `lens` with [audio](Reports/Phase4/Listening.md) and [visual](Reports/Phase4/VisualReview.md) review, while `lead4` implemented the decision to keep two difficult cases in the regression set.

**Retrieval lesson.** Start with an exact decision ID, assertion, error message or build fingerprint. Follow its evidence links, then retrieve the relevant source and diff. The pilot graph was already behind by the next build. Record the indexed commit and ledger cutoff before relying on a graph answer.

## Which change fixed the bug?

Two cases show what the evidence can establish.

| Symptom | Change and verification | Limit |
| --- | --- | --- |
| [Blocked gauges](Reports/Phase41/Cab.md) | At one seat position, bezels blocked 13 of 72 rays. Flaring the lips cleared all 360 static sightlines across five positions. | The test excluded glare and the moving wheel. |
| [Missing secondary wave crests](Reports/Phase41/History.md) | Moraine passed the first safety group, then `pool08` found zero secondary crests across 240 enabled frames. After the [water repair](Test/Assets/Lab/Tide.cs) in `5f68252`, the same check found 27–33 secondary instances per enabled sample on Shingle with the original assertion intact. | The raw frame logs are local. The report records how Shingle's input fingerprint matched Talus. |

### Proposed workflow for other software projects

Let the issue tracker record the symptom, Git and pull requests identify the change, and QA or CI verify the result. Codex hooks can carry the task and run IDs between agents. The automated links below are a proposal.

```mermaid
flowchart TD
    A["Bug report, QA observation or failed test"] --> B["Record affected version, conditions and evidence"]
    B --> C["Link candidate fix and landed commit"]
    C --> D{"Can the original check be repeated?"}
    D -->|Yes| E["Replay the test, fixture or manual steps on both versions"]
    D -->|No| F["Monitor the same symptom under comparable conditions"]
    E --> G{"Does the evidence show the fix held?"}
    F --> G
    G -->|Yes| H["Link the verification and close"]
    G -->|No or uncertain| I["Keep open and record the next observation"]
```

- **At handoff**, bind a task ID to the agent, base commit, candidate patch and affected paths. At integration, record which parts landed, changed or were dropped. Keep contributor, integrator, reviewer and approver separate.
- **In CI**, capture the tested commit, artifact digest, environment, fixture or seed, assertion, outcome and log link for each attempt. Preserve timeouts and cancellations. A green retry on unchanged code can indicate flakiness.
- **Without a unit test**, start with the report. For a CSV export that corrupts accented names, save a sanitized input and the broken output. Have QA repeat the export on the fixed build and attach the result. If the symptom is intermittent, keep monitoring until the comparison is meaningful.

## The game used for the experiment

[Phase 4.1](PHASE_4_1.md) stopped at **Test**. The [verification report](Reports/Phase41/Verification.md) records 50 Unity tests and 77 standalone runs. The wet two-lap case passed twice. [Photorealism](Reports/Phase41/Visual.md) and [both frame-time targets](Reports/Phase41/Performance.md) remained below the required standard. Production and promotion require separate owner approval.

To build the Windows player, use the [Test project](Test/) with Unity 6000.3.20f1, the `unity` CLI, Git and Python. Run the [build script](tools/phase41/build.ps1) from the Git root with a fresh run name. It refreshes `Test/Assets/Resources/Revision.txt` before building.

```powershell
powershell.exe -NoProfile -File tools/phase41/build.ps1 -Run local01 -Tests
```

Launch `Builds/Test/Phase41/local01/Nowhere.exe`. See [controls](tools/phase41/START.txt) and [asset provenance](Reports/Phase41/Provenance.md).

Earlier handoffs · [Phase 0](PHASE_0.md) · [Phase 1](PHASE_1.md) · [Phase 2](PHASE_2.md) · [Phase 3](PHASE_3.md) · [Phase 4](PHASE_4.md)
