# Local history and verification

Alder · Watershed · 27 December 2026 · Windows Test

## Identity

The executable wrapper alone does not identify a Unity game. Use these identifiers together. [Build commit](../../evidence/phase4/Watershed/head.txt) · [Fingerprint](../../evidence/phase4/Watershed/fingerprint.txt) · [Player startup](../../evidence/phase4/fresh07/startup.json) · [Full member inventory](../../evidence/phase4/Alder-Test-x64/archive.json) · [Delivery check](../../evidence/phase4/seal07/verified.json)

| Object | Git commit or SHA-256 |
|---|---|
| Clean build source | `7426964efc841b81001587d493dbfdb03c821971` |
| Test inputs | `c1f07ba80fdffea831cb76b4d4258c30ce30b3d9d3724027050231a8317c0881` |
| Nowhere.exe | `34c4e304e53e56499267dfd9c975c63dc279ed3011a69a8ca16eb207f1856a8f` |
| NIP.dll | `1a190aade75ca20cc43ddec57bf49a7c8ca19a12d7451a9a3ab6491bbb4a929f` |
| data.unity3d | `e5a061a98fe09a24b95af2c281c2c0b145ad7774b00a53f3ce3be4488c2055c0` |
| UnityPlayer.dll | `09984dec142d37c269640d46c79e74b37f120cb2ccb2ee85c347729c4e59851c` |
| NOTICES.txt | `3657a87b3184fdfac740b1bf9e2ae69320f84bc78855c358504f7481d9fc2b5b` |
| Alder-Test-x64.zip, 106,025,541 bytes | `28fcc8ae87419be2d26970cac2e53bf65ee1ad0f9c7d09c5b4c1093934d64bcb` |

[Build log](../../evidence/phase4/Watershed/build.log) · [Build tool](../../tools/phase4/build.ps1) · [Source fingerprint recipe](../../tools/phase4/revision.py). This hashes relative paths and input bytes including asset metadata and the package lock, excluding the fingerprint itself and temporary test scenes. It is independent of subsequent reporting commits. [Package recipe](../../tools/phase4/package.py) adds player directions and credits. Unity diagnostic symbols outside the runtime payload stay out of the ZIP. CRC and SHA-256 apply to 160 files in both payloads. ZIP creation and extraction used previously absent paths.

## Local master

The initial clean head was 4aff6fe following the Phase 3 handoff f841de9 and the Phase 4 roadmap. Use `git log --reverse --format="%h %s" 4aff6fe..HEAD` at this handoff, or `git log -1 -- PHASE_4.md` for the handoff commit itself. No push.

| Commit | Purpose |
|---|---|
| 38ed5c1 | Invocation, live hook checks, protected inventory, advance holdout selection and plan |
| 9a679f6 | Separate application and road pilot |
| 896fd4f | Recorded contact banks and stereo field integration |
| 7b7a478 | Screen and tap clocks, blind cards and provenance |
| c650ad4 | Forest, soil and support changes |
| 5ae91e6 | Climate review, HDRP, water and walking adjustments |
| 1cd814f | Regional integration, cab, wildlife, steering envelope and telemetry |
| bb68d24 | Independent tyre playback and contact controls |
| 0c97813 | Fix duplicate local variable in grade study |
| 7426964 | Forest grade, stronger bank test and final player source |
| 5d5b45b | Player fingerprint resource, package and supporting evidence |
| 3e4e37f | Scenario comparisons and local media controls |
| 22066e4 | Proposal register, audio audit and counter verification |
| 23efd01 | Timing, independent QA, listening review and isolated speed control |
| d52909a | Extracted holdout reviews and matched comparison playback |
| e19f407 | Editor profile correction, diagnostic preservation and normal window close |

### Failures kept

[Spruce wrong material and missing support](../../evidence/phase4/break01/) reproduced in [Cedar](../../evidence/phase4/repeat02/). [Cloud controls](Light.md) exposed reflection stepping. [Glen wheel clearance](../../evidence/phase4/Glen/PlayMode.xml) failed, then [Basin](../../evidence/phase4/qaBasin/cases.json) passed the unchanged checks. [No resistance during frozen weather](../../evidence/phase4/press05/wear.csv) led to a timebase correction. [Cairn](../../evidence/phase4/Cairn/build.log) failed to compile with CS0136. [Summit](../../evidence/phase4/grade06/checks.tsv) showed too little height change. Watershed repaired the grade and is the only handoff build. [Two-lap failure and diagnostic build](Endurance.md) remain separate. [Acquisition issues](FootageAudio.md), [stock and generated audio boundaries](Provenance.md) and [independent rejections](Verification.md) are part of the record.

## Hooks and continuity

- [Startup](../../evidence/phase4/start/startup.txt) registered the parent at 11:03:20.477304 UTC. The local recovery text described stopped Phase 3. [Initial status](../../evidence/phase4/start/status.txt) records zero current-thread agent reports, then [cutbank](../../evidence/phase4/first/manifest.json) delivered marker P4-CUTBANK-0938-1104 at 11:04:35.259801 UTC under the current thread. [Plan](Plan.md) records machine, tools and the failed sandbox discovery followed by [successful host discovery](../../evidence/phase4/start/discovery-host.txt). The [initial 13 tests](../../evidence/phase4/start/tests.txt) are synthetic.
- Live parent turn 01a2b72b-557c-7e20-ace3-39cd237a0eaf. [First pair](../../evidence/phase4/recovery1/manifest.json) 11:26:10 → 11:28:17 UTC. [Second pair](../../evidence/phase4/recovery2/manifest.json) 11:56:26 → 11:58:08 UTC. Recovery delivery, actual state, tasks, scratchpad, decisions and active jobs were reconciled after each. Five archived objects matched size and SHA-256 on each side, warnings empty. No agent-turn match for the parent. [Delivery manifests](../../evidence/phase4/delivery/manifest.json).
- Final [startup match](../../evidence/phase4/endHooks/startup.txt), [status](../../evidence/phase4/endHooks/status.txt), [trust discovery](../../evidence/phase4/endHooks/discovery.txt), [synthetic tests](../../evidence/phase4/endHooks/tests.txt) and [QA tests](../../evidence/phase4/endHooks/qa.txt) are separate checks. No synthetic event was submitted to the live session.
- [Before](../../evidence/phase4/start/protection.txt) and [after recovery](../../evidence/phase4/restored/protection.txt) cover 3,801 files under earlier build folders, 11,278 under earlier evidence folders and 484 under prior NIPLab profiles. [Comparison](../../tools/phase4/protect.py) excludes only Phase 4 locations in those inventories and checks the previous manifest and both earlier package pairs as well. Soundings ff21779d remains Latest. Headland e80893c5 remains Test.

## Ordinary startup

[First launch](../../evidence/phase4/plainSource/startup.json) initialized correctly but .NET could not identify a hidden main window. The original result records the failed close. After matching that instance's PID, executable and diagnostic path, a normal close to its Unity window yielded [orderly shutdown](../../evidence/phase4/plainSource/player.log). The [runner](../../tools/phase4/plain.ps1) now uses that [bounded close](../../tools/phase4/window.ps1). Both new runs were responsive, loaded all banks, closed normally and exited zero. [Source](../../evidence/phase4/plainSource2/startup.json) · [Copy](../../evidence/phase4/plainCopy/startup.json). The launches set window size and redirected album and output. Neither provided a seed or scripted trial. Walking and driving checks use separate launches.

The final guide test loaded both sides of 12 comparisons, decoded 77 plates and started playback of 9 films and 12 audio files. It verified the cue and slider controls and a 390-pixel viewport. [Offline result](../../evidence/phase4/guide01/result.json). [Local Markdown targets](../../evidence/phase4/handoffLinks/) include files and folders in the ignored evidence tree. This check deliberately skips external URLs.

## Editor profile discrepancy and recovery

**FAIL on first comparison.** The shipped player always used NowherePhaseFourTest. Unity Test Framework used the editor project's inherited NowherePhaseZeroTest product name. [First full comparison](../../evidence/phase4/finish/protection.txt) and [inventory](../../evidence/phase4/finish/protected.json) identify one changed prior file, TestResults.xml, and 153 additional diagnostics. Every earlier build and evidence hash agreed. No original photograph, journey or control file differed.

The old XML digest b2492ec2fd6f6fb95c4f97130a89c061d6dd2f3c2145378bda48e986e448d13a was also the digest of [Headland Play Mode](../../evidence/phase3/Headland/PlayMode.xml). The generated replacement matched [Brake12 Play Mode](../../evidence/phase4/Brake12/PlayMode.xml). [Identification](../../tools/phase4/identify_editor.py) tied the new 98 catalogues and 55 command logs to the five NUnit test intervals. An initial three-second check was too short for catalogues written after scene loading. The final test checks the parent creation instant against the directory name and checks the file's creation within the specific run. The [preservation plan](../../evidence/phase4/editorProof/plan.json) records all 153 file hashes and run names.

[Preservation](../../tools/phase4/preserve_editor.ps1) moved only the 98 new test folders and the generated XML into [Phase 4 evidence](../../evidence/phase4/editorProof/), rechecked all hashes and copied the exact earlier bytes into the vacant XML path. The original file's filesystem dates can differ. No file was discarded. The old path was preserved in the original manifest.

The [editor defaults](../../Test/ProjectSettings/ProjectSettings.asset) now match the two values the standalone builder already set temporarily. This change after packaging affects editor profile selection. No runtime assembly, asset or player rebuild was required. [Fresh Edit](../../evidence/phase4/EditorIsolation/EditMode.xml) and [Play](../../evidence/phase4/EditorIsolation/PlayMode.xml) verify that configuration. The final [full inventory](../../evidence/phase4/restored/protected.json) and [delivery recheck](../../evidence/phase4/confirmed07/verified.json) are distinct from the first checks.

**PASS after correction.** Both 15,563-file inventory files have SHA-256 `2256798c6a9760f8704909be72ef4c5daf9dff1d5eba1c3b07b2a41d6012deca`. The rerun passed 28 Edit Mode and 13 Play Mode tests. The editor XML in NowherePhaseFourTest matched the rerun Play Mode report. The final parent startup receipt is the automatic recovery at 11:58:08.695518 UTC. It follows the original startup and two natural pairs. Final discovery found all four enabled and trusted. All 13 hook and three QA unit tests passed. The delivery manifest contains 20 agent receipts and four verified checkpoints. All launch queues returned. The final host check found no remaining project Unity, Nowhere or FFmpeg processes.
