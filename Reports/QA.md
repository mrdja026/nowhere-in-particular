# Independent regression checks

Author and reviewer **/root/qa**. The lead owns the Editor, executable runs and evidence directory. QA wrote the tests, reviewed source and inspected generated results without changing any runtime assets. These checks apply to Phase 0 only.

## Automated scope

[EditMode tests](../Test/Assets/Tests/EditMode/FieldContracts.cs) cover the build list, all four generator/route pairings on a supplementary seed, grip on six materials and scenario integrity. The generator check binds the runtime Island type directly to avoid running a second implementation. It samples five-metre stations from −80 to 720 m in reverse order after constructing a different island. It checks road burial, grade, lateral jumps and a deck above the inlet. The 0.15 and 0.5 m per metre bounds are provisional diagnostics. The scenario check pairs streaming candidates within each preset and scaling condition.

[PlayMode tests](../Test/Assets/Tests/PlayMode/FieldRuns.cs) open the launcher, seven labs and playground in the Editor. Four tests cover live registration and scene defaults, malformed command rejection, regenerated samples, weather and cockpit controls, camera metadata serialization and an actual road collider eviction and reload. The last test rolls the vehicle, recovers it, then drives for 100 physics steps while checking wheel contact, progress and vertical position. Removing the road chunk before driving checks a different failure mechanism from the player's diagnostic sensor injection.

## Results inspected

- Initial Unity EditMode on 2026-12-27 at 05:12:31 UTC reported 12 passed and zero failures. PlayMode at 05:12:41–46 UTC reported four passed and zero failures. The initial invocations both targeted the same XML path. PlayMode replaced the first XML. Use the lead's separately named reruns for retained evidence.
- The [rendered player audit](../evidence/phase0/render/results.ndjson) for source digest prefix 73778a815887 contains 37 passing results including automatic fault replay. Both fault observations were missing-road and both records indicated restored state. The replay reported a match. All 38 listed capture sidecars indicated valid and referenced existing PNG files. This confirms file linkage and runtime validation. Separate visual review assesses the images.
- The initial [world trace](../evidence/phase0/render/world.csv) returned zero thread allocation deltas even while constructing a grid. Treat these values as unavailable. The sampled process also returned −1 for frame allocation bytes on the first performance trace. These counters cannot support a claim of allocation-free execution.

## Reproduction and limits

Run the installed Unity Editor in batch mode on the Test project with -runTests, -testPlatform EditMode or PlayMode, and distinct absolute -testResults and -logFile paths. Omit -quit, -nipRun and -nipReplay for Editor tests. Rebuild generated scenes first if the project has been regenerated. Use [player instructions](Tools.md) for standalone traces. The test assemblies require UNITY_INCLUDE_TESTS.

PlayMode observes programme behaviour through the C# API and scene loading. It does not exercise every mouse hit, establish enjoyable handling, validate every geography seed or certify a performance preset. Metadata roundtrip is checked in memory and the standalone audit separately exercises exported files. Rendering and capture timings belong to the player's benchmark report.
