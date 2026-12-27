# Evidence index

All paths are local to this workspace. Large player files, samples and raw recordings are intentionally outside Git. Copying just the repository will require a rebuild. The evidence root is [evidence/phase2](../../evidence/phase2/). No measurement here is an owner playtest or a production sign-off.

## Recovery, source and builds

- [Live startup and tests](../../evidence/phase2/recovery-063535/checks.txt), [first real return](../../evidence/phase2/recovery-063535/delivery.txt), [hook discovery](../../evidence/phase2/recovery-063535/discovery.txt), [hardware and earlier hashes](../../evidence/phase2/recovery-063535/inventory.txt), [manifest verification](../../evidence/phase2/thread-mid/manifest.json) and [context protocol](Protocol.md).
- [Before integration](../../evidence/phase2/baseline-0640/), [first integrated regression](../../evidence/phase2/verify01/), [Beacon qualification](../../evidence/phase2/beacon-check/validation.json), [predecessor build](../../evidence/phase2/Soundings/) and [Breakwater](../../evidence/phase2/Breakwater/). Build folders contain the source HEAD, pre-build working changes, asset fingerprint, redacted editor log, and both Unity test logs and XML when requested.
- [Final build log](../../evidence/phase2/Breakwater/build.log), [Edit Mode](../../evidence/phase2/Breakwater/EditMode.xml), [Play Mode](../../evidence/phase2/Breakwater/PlayMode.xml), [solver comparison](../../evidence/phase2/solver-proof/), [earlier player rechecks and fixes](Regression.md).
- [Executable](../../Builds/Test/Phase2/Breakwater/Nowhere.exe), [ZIP](../../Builds/Test/Phase2/Soundings-Windows-x64.zip), [full SHA-256 manifest](../../evidence/phase2/Soundings-Windows-x64/archive.json), [fresh copy](../../Builds/Test/Phase2/Portable/).

## Navigation, art and sound

- [Road diagrams and lengths](../../evidence/phase2/geography/), [seed 711 graph](../../evidence/phase2/survey07/network-711.csv), [integrated pairs](../../evidence/phase2/survey07/civil.csv), [per-road survey](../../evidence/phase2/survey07/roads.csv), [offline stress](../../evidence/phase2/civil-stress1/) and [precision](../../evidence/phase2/survey07/precision.csv).
- [Receiver placement and reach](../../evidence/phase2/chart-placement/), [vegetation spacing and models](../../evidence/phase2/botany03/), [rock texture receipts](../../evidence/phase2/stone01/), [source register](Provenance.md), [review sequence](VisualReview.md) and [offline gallery verification](../../evidence/phase2/guide04/checks.json).
- [Survey captures](../../evidence/phase2/survey07/), [interactions and tilted print](../../evidence/phase2/walk07/), [coast print after lap](../../evidence/phase2/trip07/prints/). Each original PNG has a sibling JSON with camera, frame, seed, journey and world state. Contact sheets are derived previews. They do not count as extra player captures.
- [Previous mix](../../evidence/phase2/sound-dry/live-mix.wav), [regional mix](../../evidence/phase2/sound-main/live-mix.wav), [control revision](../../evidence/phase2/field03/live-mix.wav), [radio off](../../evidence/phase2/field05/live-mix.wav), [final player recording](../../evidence/phase2/walk07/live-mix.wav), [independent listening](AudioReview.md). The callback has a bounded recorder. Long runs do not imply full-length or synchronized audio.

[Crossing film](../../evidence/phase2/crossing-movie/Crossing.mp4) contains 535 distinct 960 × 540 JPEG frames from the restored deck, encoded in order at 30 Hz without stretching the audio callback. The film is silent. [Frame digests and decode count](../../evidence/phase2/crossing-movie/audit.json) and [originals](../../evidence/phase2/film07/motion/) verify the exact sequence.

## What to inspect in a ride

Open [a real-time example](../../evidence/phase2/native711/). `scenario.json` records requested settings, source build, UTC and seed. `hashes.json` hashes the EXE and managed gameplay assembly. `startup.json` precedes positioning. `initial.json` identifies the settled starting pose. `arrival.json` and the final PNG are recorded at the finish. `checks.tsv` records assertions. `process.log`, `player.log` and `runner.log` record exit status, runtime diagnostics and UTC completion. `catalogue.json` contains the registered commands.

`frames.csv` covers every measured frame. `tiles.csv` covers the entire process including warmup, load, eviction, timing and queue state. `process-memory.csv` holds external PID samples when enabled. `live-mix.wav` comes from the audio callback. The [method](Metrics.md) explains timing semantics, missing samples and aggregation. Use the [runner](Runner.md) with new output names.

- [Short matched scheduler runs](../../evidence/phase2/tile-comparison/table.md) and [full records](../../evidence/phase2/tile-comparison/metrics.json) use Beacon. All six passed the [preliminary validator](../../evidence/phase2/beacon-check/validation.json). These have a different build fingerprint from the final player.
- [Accelerated drives](../../evidence/phase2/endurance/table.md), [individual counters](../../evidence/phase2/endurance-detail/details.md), [all measured crossings](../../evidence/phase2/endurance-detail/crossings.csv), [hitches](../../evidence/phase2/endurance-detail/hitches.csv) and [ordered gate positions](../../evidence/phase2/itineraries/gates.json) use Breakwater. Raw frames are linked by run in both tables.
- [Windows qualification](Verification.md), [performance](Performance.md) and [history](History.md) link the remaining original and extracted tests, hash audits and frame statistics. Read failures alongside their replacements. A successful process exit alone cannot establish visual or performance acceptance.

## Final audit

[Fingerprint and package audit for all 27 runs](../../evidence/phase2/final-validation/validation.json) includes the actual scenario times, per-capture pixel and file hashes, matched restart sources, logs checked and protected artifacts. [Three additional diagnostic rides](../../evidence/phase2/repeats/table.md) are scored separately from [the primary runs](../../evidence/phase2/profiles/table.md). Their [raw summaries](../../evidence/phase2/repeats/metrics.json), [crossings](../../evidence/phase2/repeat-detail/crossings.csv) and [gates](../../evidence/phase2/repeat-gates/gates.json) cover the fresh extraction.

Reproduce the package audit from this repository using a new result folder name. See [the validation procedure](Validation.md).

```powershell
python -B tools/phase2/validate.py ownerAudit Breakwater Portable walk07 survey07 trip07 return07 inland07 ridge07 native711 scaled711 scaled1823 native1823 native4819 scaled4819 reversal07 deck07 film07 verge711 verge712 verge1823 verge4819 verge715 replay07 reopen07 returnprint07 portable07 repass07 quiet711 quietscaled711
```
