# Build identity and decision trail

**Breakwater** is a test-only Windows x64 player of Soundings, the Phase 2 region in Nowhere in Particular. The source base for the binary is **12678f77564a3b7eaaaf22bfc00a95fb59ffc7e6**. The [pre-build status](../../evidence/phase2/Breakwater/changes.txt) shows the previous generated Revision.txt and two untracked report drafts. The builder rewrote the revision before invoking Unity. Commit **4573a52** stores the resulting resource. The fingerprint includes test assets, scripts and the package lock. It excludes its own text file and generated test scenes. It is different from a Git commit or Windows image digest.

| Object | SHA-256 |
|---|---|
| [Source fingerprint](../../evidence/phase2/Breakwater/fingerprint.txt) | `ff21779d00e5ef326ac148c2a90f55b8f55b8467bbb5927a8b99d42985a684e3` |
| [Windows image](../../Builds/Test/Phase2/Breakwater/Nowhere.exe) | `34c4e304e53e56499267dfd9c975c63dc279ed3011a69a8ca16eb207f1856a8f` |
| [NIP.dll](../../Builds/Test/Phase2/Breakwater/Nowhere_Data/Managed/NIP.dll) | `a0efe324efbf94b60f6760ca0ebe946dac683822526aef58ffd6869f5a5cbe72` |
| Player data | `7b1698e203352ba6f78f742dbaa05e61b99bb8be6c65fce31c24a6660cb9be38` |
| [Portable ZIP](../../Builds/Test/Phase2/Soundings-Windows-x64.zip) | `416fbe51f750e04235d6470ab9dece06a488a8f826c5d15a4dbfe299b378b977` |

The [archive inventory](../../evidence/phase2/Soundings-Windows-x64/archive.json) lists every payload file. The ZIP is 58,070,141 bytes. The packager includes START.txt, excludes debugger output, checks every CRC and compares 158 files with both the source folder and the [extraction](../../Builds/Test/Phase2/Portable/). The player image is a Unity bootstrap. Compare the gameplay DLL and data as well as the EXE.

## Contributors and authority

[Game_Decisions.json](../../Game_Decisions.json) preserves the earlier ledger and attributes the Phase 2 entries beginning with NIP-0046. The lead owns the regional world, streaming, journey state, tools, integration, releases and commits. Civil owns road design, flora authored the new landscape and building templates, instrument authored the receiver and grip changes, and sound2 authored the regional mixer. Audit and metrics provided independent QA, test coverage and measurement tools. Receipt verified real hook delivery. Sight and listen independently reviewed the rendered and recorded results. These reviews carry no owner authority.

The [six production recommendations](Decisions.md) are Proposed, NIP-0065 through NIP-0070. Owner decisions remain open on the desired distances and frequency of discoveries, the cost and quality of far vegetation, receiver size and placement, steering comfort, visual finish, sound, performance and all production or release choices. No production architecture, promotion or further phase has been authorized.

## Intermediate local history

| Commits in order | Work |
|---|---|
| 57f49fd · 155c331 | Context delivery and protocol, then isolated builder and older target guards |
| 729ccd1 · 31a78e2 | Regional terrain and road alternatives, then physical roads and engineering |
| 1ab90c8 · 01a802b | Original biome and landmark assets, receiver and gloved controls |
| 49ec573 · 04079eb | Streaming, course control and recovery, then Unity regression coverage |
| 151fd85 · 606fca6 | Regional audio and subsequent exterior level and diagnostic fixes |
| 4d81750 · a44f468 | Weathered ground, cap and lamp, then physical player checks |
| 549b543 · ae9cfe7 | Driver and visual refinements, legacy replays and WDDM counters |
| b799c79 · c2e326d | Wing mirrors, parking, tilt-shift and worker buffers, then payload checking |
| e30512b · be4cc86 | Lodge walk and post-circuit print, safer exits and replay validation |
| 12678f7 · 4573a52 | Approach braking and print framing, then fingerprint and offline guide |
| aa44b4f · fc61c8e | Checkpoint verification, evidence hygiene, gate positions and scale |
| 72d9ec8 · 5ee482d | Process counter comparison, regressions, evidence index and first acceptance record |
| 6363ab9 · e418ccf | Verify video playback and package checks, report timing misses and diagnostic replays |

The [closing revision and full list](../../evidence/phase2/thread-final/history.txt) include the handoff commit. The only difference under Test from 12678f7 is the generated build revision.

Use `git log --reverse --oneline 25a597c..HEAD` for the complete local series including its closing documentation commits. The final handoff revision is recorded separately from the build in the local Git history. No push.
