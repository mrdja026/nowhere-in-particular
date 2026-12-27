# Soundings design decisions

**Proposed** for all records below. The owner has made no production selection or promotion decision. Date pending. The test choices can change without migrating saves. Keep the Phase 1 profile separate and preserve the version, region coordinates, journey and original camera state on exported prints. [Contributors and test decisions](../../Game_Decisions.json) record individual responsibilities. The Phase 1 [vehicle and presentation proposals](../Phase1/Decisions.md) remain open.

## ADR-201 · Fit roads by arc length

D045, D046, D080, D084 and NIP-0049–0050. Civil and lead. The graph needs repeatable intersections, good steering margin, terrain clearance and enough variation to make another visit interesting.

Compare the protected cubic and quadratic centreline implementations with the same anchors, station spacing, relief and seeds. The [offline stress set](../../evidence/phase2/civil-stress1/) spans 256 matched seeds. The worst sampled radius was 27.45 m on cubic versus 19.30 m on quadratic. Both peaked at 10.501% grade with zero joint gaps. The earlier tangent error and correction are in [Civil](Civil.md). The [integrated player survey](../../evidence/phase2/survey07/civil.csv) adds 16 pairs using the actual regional constructor. The final player measured median construction times of 50.60 ms cubic and 51.99 ms quadratic with zero joint, seam, replay or nonlocal-conflict failures for either. Timing includes field setup. Neither microbenchmark simulates the chassis.

Retain cubic for the test. The margin on tight bends outweighs the minor construction-time difference. Keep the road IDs and station API independent from interpolation. The same station and surface data feed the map, body orientation, recovery, collision decks and terrain cut. Changing the curve changes landmark poses, so increment the generator version when persisting another layout. Connectivity, landing points and island order are fixed in this prototype. More varied topology would require new physical traversal tests.

## ADR-202 · Keep the safety surface resident and stream nearby detail

D032, D062, D066, D087 and NIP-0053. Lead and metrics. The [earlier island](../Phase1/Verification.md) kept 14 strips resident. That made a good regression reference but gives no moving-window timings.

In the [paired tests](../../evidence/phase2/tile-comparison/table.md) Beacon 25475fa8 used seed 711, 1823 and 4819, 1440p native, cockpit, 3× clock, the same incoming bridge and approximately 758 m driven. The alternatives use the same sampler, detail, queue and publication path. One computes tiles synchronously and one permits four concurrent workers. Order alternated. Synchronous p99 frame times ranged from 22.21 to 22.63 ms and there were 205 frames above 8.33 ms. Worker p99 was 4.24–4.53 ms with zero misses. Workers increased p95 per-tile request-to-live latency from 25.99–26.45 ms to 32.64–34.34 ms. On the main thread the maximum streaming cost fell from 29.44 to 3.83 ms. Both policies maintained wheel contact. A few synchronous tiles were still pending at the finish. This short test compares scheduling. The longer [qualification](Performance.md) scores actual gameplay.

Retain immutable per-region samples, distant meshes and road collision, with detail computed in the background. Publish no more than one queued tile per frame. Initial placement forces the local safety patch. The costs are up-front mesh creation, worker memory and a finite map. Replacing the scheduler must preserve the safety boundary, mesh edge rule, key space and per-tile random seeds. A larger world would need an active road graph window and independently tested collision handover.

## ADR-203 · Use local metres and versioned identities

D011, D016, D040, D052–053 and NIP-0049. Lead and audit. Compare direct floats, subtracting a regional anchor before float conversion, and double-precision global differences. The [precision probe](../../evidence/phase2/survey07/precision.csv) evaluates 6,289 road points with small fractional offsets. Absolute floats lose about 5.48 mm by a synthetic 100 km translation, 43.38 mm at 1,000 km and 703 mm at 10,000 km. Regional coordinates retain approximately 0.072 mm maximum error. Double subtraction stays below a micrometre in this test. See also the [reverse queries and 24 numerical circuits](QA.md).

Use fixed local metres inside this region. Reserve a higher precision anchor for any future regions. There was no live origin shift or inter-region voyage. IDs combine generator, seed and region feature index. Repeat the same seed for geography. Choose a fresh journey ID and reset the observed mask, vehicle and lamp. Store an immutable PNG and JSON for each exposure. The mask and lamp live above terrain tiles. Authored landmark objects remain resident, which limits what this test establishes about unloading a whole region.

## ADR-204 · Use the receiver and timed reach

D019, D021, D048, D054 and NIP-0052. Instrument and lead, independently reviewed by sight. A passenger mount fit the screen and keys at 9 of 15 poses. Central mounts fit all 15. Moving from 325 to 240 mm forward reduced peak shoulder advance by 83 mm. The staged grip reduced calculated peak rim penetration from 16.943 to 3.429 mm. [Geometry method and limitations](Chart.md), [player contacts](../../evidence/phase2/walk07/checks.tsv) and [visual findings](VisualReview.md) distinguish geometric reach, actual timed contact and visual comfort.

Keep the physical receiver, three keys and temporary card. Scale the chart around the remaining visible area. Use a shared map transform for symbols and roads. Keep focus and the discovery gate separate. A passenger mount could be substituted without changing the map. A sleeve can hide the main beam lever and a narrow FOV can crop the receiver. Map focus reduces road visibility. Owner comfort at different aspect ratios is still open.

## ADR-205 · Stratify vegetation by tile

D051, D065, D074 and NIP-0051. Flora and lead. In the [spacing experiment](Botany.md), uniform placements produced 331, 304 and 302 pairs closer than 1.8 m over the three common seeds. Stratification produced zero at comparable density. Two held-out seeds showed the same direction. These are trunk candidate distances before rejection. The test says little about canopy overlap.

Keep jittered cells, terrain triangle sampling, exclusion zones and instanced batches. Select vegetation from moisture, elevation, coastal exposure and slope. Workers write placement data. Unity owns colliders and draw calls. A blue-noise or authored sampler could replace the candidate step. Far vegetation and some shadow cutoffs remain visible. The present collision proxies are concentrated near roads.

## ADR-206 · Use continuous regional audio

D055, D071, D090 and NIP-0055. Sound2 and lead, reviewed by listen. In [matched recordings](AudioReview.md) at about 21 m/s, the old mix dropped 2.33 dB between approach and tunnel centre. Regional audio gained 2.80 dB. The strongest 5 Hz spectral bin's share on the bridge fell from 40.35% to 9.13%. The new mix ran quieter overall. A second listening pass led to lower blade gain and a separate ambient check with radio off.

Keep the speed, load, wheel material and cabin parameters independent of the mixer implementation. Smooth environmental sends and preserve explicit bridge joints and a decaying tunnel tail. The current mono prototype is cheap to iterate. Its radio is tuning noise and the motor remains tonal. Desert and coast are hard to tell apart by sound alone. Later recording or spatialization choices require separate licensing, performance and listening checks.
