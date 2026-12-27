# Silver Inlet verification

Test build 9cc2df2e, standalone Windows x64, Unity 6000.3.20f1, HDRP, Direct3D 11, RTX 4080 SUPER. Full build identifier in [Revision.txt](../../Test/Assets/Resources/Revision.txt). This source fingerprint covers the inputs listed in tools/revision.py. The separate [archive inventory](../../evidence/phase1/archive.json) covers the actual files. All results below come from local runs. Uncommitted raw logs, captures, binaries and ZIP remain local.

## Frame measurements

The final player drove seed 711, 1823 and 4819 from the headland to z 614 m via the gravel spur. Each run used the same camera, clear weather, full cinematic quality, VSync off and no frame generation. After 55 startup frames and 160 profile warmup frames, measure every frame until arrival. The two modes both output 2560 × 1440. Native uses that internal resolution. The other mode bilinearly scales 1706 × 960 to the display. Test order alternated between seeds.

| Seed and raw frames | FPS | Slowest 1% FPS | p95 / p99 ms | Mean CPU / GPU ms | Valid GPU samples / frames | Peak engine / working set MiB |
|---|---:|---:|---:|---:|---:|---:|
| [711 native](../../evidence/phase1/final-film/frames.csv) | 394.9 | 274.9 | 3.05 / 3.39 | 2.53 / 2.50 | 19369 / 19901 | 282 / 893 |
| [711 scaled](../../evidence/phase1/final-film67/frames.csv) | 585.1 | 372.3 | 2.16 / 2.45 | 1.71 / 1.67 | 21145 / 29564 | 288 / 866 |
| [1823 native](../../evidence/phase1/seed1823-film/frames.csv) | 393.1 | 282.8 | 2.98 / 3.33 | 2.54 / 2.52 | 19661 / 19937 | 282 / 721 |
| [1823 scaled](../../evidence/phase1/seed1823-film67/frames.csv) | 582.0 | 372.3 | 2.12 / 2.43 | 1.72 / 1.68 | 21205 / 29589 | 288 / 849 |
| [4819 native](../../evidence/phase1/seed4819-film/frames.csv) | 396.1 | 287.1 | 2.96 / 3.30 | 2.53 / 2.50 | 19278 / 19521 | 283 / 718 |
| [4819 scaled](../../evidence/phase1/seed4819-film67/frames.csv) | 582.3 | 387.2 | 2.13 / 2.37 | 1.72 / 1.68 | 20791 / 28769 | 287 / 718 |

All six drives finished with four wheel contacts per recorded frame, no crash or damage and both surfaces observed. All 14 terrain strips stayed resident. There were no on-route strip loads or unloads. Grass culling and view changes still occur. Neither mode recorded a frame exceeding 8.33 ms in this sample. Aggregate frame throughput was **394.7 FPS native over 150.41 s** and **583.1 FPS scaled over 150.78 s**. See [full metrics](../../evidence/phase1/benchmark.json).

FPS uses frame count divided by the sum of Unity unscaled frame times. Slowest 1% FPS is the inverse of the mean duration of the slowest 1% of frames. CPU frame time includes waiting and overlaps the GPU. Unity FrameTimingManager sometimes returned unavailable GPU timings. Only positive values contribute. Reported times are player timings, without monitor presentation measurements. Working set is sampled every 120 frames. The per-frame physics field repeats the most recent fixed-step cost between ticks.

These are three roughly 50-second passes per mode on one machine. This measures the route's steady state. Startup, regeneration, photography, extreme weather, multi-minute endurance per pass and lower-spec devices remain uncharacterised. A fixed high-end GPU result is insufficient to approve a hardware floor.

## Regression and corrections

- [Initial player](../../evidence/phase1/first/checks.tsv) passed 32 scripted checks but missed visual problems. Independent reviewers caught foliage rectangles, wrist occlusion, artificial wipers and rock clipping. [Second player](../../evidence/phase1/second/checks.tsv) corrected most. The final pass cleared the waterfall sightline, portal geometry and seat capture timing, added a main-beam stalk and working compartment, and rechecked the scene.
- [Initial profile](../../evidence/phase1/profile1/arrival.json) reached the 13,000-frame safety cap at z 353.65 m. The uncrashed vehicle was still moving. The corrected test uses arrival with a 90-second timeout and a 76,000-frame guard. [Second profile](../../evidence/phase1/profile2/arrival.json) and all six final passes reached the end.
- [First Play Mode run](../../evidence/phase1/refine1/PlayMode.xml) failed one eye-height comparison by 6.7 mm. The test read a previous camera pose against a newer vehicle pose before follow ran. The independent test now samples both at the end of LateUpdate with the original 5 mm tolerance. [12 Edit Mode](../../evidence/phase1/candidate/EditMode.xml) and [7 Play Mode](../../evidence/phase1/candidate/PlayMode.xml) passed, including the Phase 0 launcher and original lab scene tests.
- The final [41 standalone checks](../../evidence/phase1/journey/checks.tsv) covered timed actions, seat extremes, panel swing, contact at seven sites, print output and image reopening. These use automated actions projected through the in-game camera, without desktop mouse automation. All four panel animations were exercised via state control. Hands use the normal action path. The extracted archive then passed [six checks](../../evidence/phase1/restart/checks.tsv), including reopening the prior print and repeated regeneration. [Handoff verification](../../evidence/phase1/handoff.txt) also compares 158 extracted files, confirms the Phase 0 player and DLL hashes, and checks all 26 screen captures and the PNG dimensions.

## Hooks and manual continuity

The owner approved parent project hooks. The installed client reported four enabled, trusted entries through [hooks/list](../../evidence/phase1/hooks-check.txt). [Eleven contract tests](../../evidence/phase1/hook-tests.txt) passed. A [read-only SessionStart simulation](../../evidence/phase1/hooks-pointer.json) returned the nested root, current phase and ledger pointer.

The read-only startup probe returned no hook completion notification. No session manifests appeared after specialist completions. No automatic pre/post-compaction delivery was observed after approval. This confirms configuration and local command behavior only. The cause of missing live events remains unresolved. The lead maintained the ledger and all four memory files manually, without changing trust, injecting checkpoint events, restarting the active session or triggering compaction. See [continuity guidance](../../docs/CONTEXT_HOOKS.md).

## Reproduction

From the nested repository in PowerShell, choose new run names. Keep the game closed during builds. The following operations use only the isolated test paths.

```powershell
powershell.exe -NoProfile -File tools/Build-Island.ps1 -Run build02 -Tests
powershell.exe -NoProfile -File tools/Run-Island.ps1 -Run ride02 -Trial full -Seed 711
powershell.exe -NoProfile -File tools/Run-Island.ps1 -Run photos02 -Trial reopen -PrintSource ride02
powershell.exe -NoProfile -File tools/Run-Island.ps1 -Run native02 -Trial film -Seed 711
powershell.exe -NoProfile -File tools/Run-Island.ps1 -Run scaled02 -Trial film67 -Seed 711
python -I -B tools/nip_context_hook.py --status
```

The scripts require Windows, the project editor, the local Unity CLI and licence, Python, and a real graphics surface. A fresh checkout needs the generated local hook registration and personal review. The local archive script refuses to overwrite a previous package or extraction. The existing handoff can be verified with `python -I -B tools/phase1/validate.py`.
