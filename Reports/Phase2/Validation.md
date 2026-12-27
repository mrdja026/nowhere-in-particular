# Soundings • player and package audit

The independent QA specialist /root/audit authored [validate.py](../../tools/phase2/validate.py). Use Python 3.11+ and Pillow. This machine has Python 3.12.6 and Pillow 10.4.0. Run from the nested repository in PowerShell.

```powershell
python tools/phase2/validate.py outputRunName buildFolderName extractedFolderName run1 run2
```

Replace the names with existing build and evidence folders, except for the first argument which must be unused. Append the remaining run names separated by spaces. Use the actual build ID folder for the second argument, and the fresh extraction folder for the third. Include a run launched from each, and include the source photography run together with its restart. The unpacked player must contain the original START.txt. Do not mix recordings from different builds. Exit code 0 denotes a clean report. Exit code 1 means at least one validation issue. Read `evidence/phase2/outputRunName/validation.json` for details. A rejected invocation such as a reused output folder exits before writing.

The lead extended the checker for parked departures and rejected unknown trial names. A separate [offline gallery test](../../tools/phase2/guide_check.py) uses Playwright and headless Chromium to check all 20 images and sidecars, keyboard navigation, the discovery toggle and three map tabs at [desktop and phone widths](../../evidence/phase2/guide04/).

The guide serves a silent VP9 WebM preview and links the H.264 MP4. The first MP4-only player did not load in the test browser. Running each viewport on its own page fixed an aborted request on navigation. The final check also played the clip at both widths and checked its dimensions and duration.

The validator compares the x64 executable, managed DLL and complete runtime payload, excluding debugger directories ending in _DoNotShip and ZIP files. It checks the six protected earlier package, executable and DLL hashes from [the inventory](../../evidence/phase2/recovery-063535/inventory.txt). The editable Chassis.cs source has its own before and current hashes. Inspect its code changes separately. The checked build fingerprint comes from the build evidence folder. Existing capture and player files are read only. ZIP testing and archive hashing are separate packaging steps.

Each player run must supply a matching scenario and startup record, prelaunch hashes, successful runner and process logs, shutdown record, expected assertions, timings, streaming trace and nonempty 16-bit PCM tap. The complete player log is checked for error signatures, including teardown exceptions after the gameplay assertions. A deliberate missing deck is valid only under the fault trial with a successful detection, restoration, corrected crossing and ordered capture flags. Frame traces must have contiguous sample indices and valid timings. [The profiling tool](../../tools/phase2/analyze.py) supplies the detailed timing analysis. A valid capture can still miss performance targets.

The checker decodes player PNGs at the run root and in prints, verifies PNG integrity, frame uniqueness, image dimensions, metadata and launch timestamps, and rejects duplicate decoded RGB buffers. Captures need luma range at least three, maximum at least four and standard deviation at least one on the 8-bit scale. These are rejection checks for blank screens. They cannot judge visual quality. The exception to uniqueness and freshness is a restart print, which must match an earlier supplied run byte for byte including its name and JSON, with a different journey from the restart. Diagnostic video and derived preview sheets are outside this still-image check. No software validation grants owner approval.

## Validator regression evidence

Passing the same folder twice selects a preliminary check. The report states `distinctExtraction: false`. This cannot demonstrate portability. The [staging check](../../evidence/phase2/validation-check05/validation.json) accepted 52 captures and 95 assertions in views02, field02, sound-main and sound-dry. The [first player check](../../evidence/phase2/validation-check02/validation.json) rejected firstview despite its successful checks.tsv. Its [player log](../../evidence/phase2/firstview/player.log) has 168 collision mesh errors and a teardown NullReferenceException. The [failed route check](../../evidence/phase2/validation-check04/validation.json) rejected passes02 at 1,429 of 5,127 path indices. These historical results are independent of final package verification.
