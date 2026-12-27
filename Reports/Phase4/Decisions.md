# Alder design decisions

**Proposed** for owner review. These proposals describe tradeoffs seen in the isolated Test. No architecture has been adopted for production. [Execution log](../../Game_Decisions.json) · [Measurements and controls](Experiments.md) · [Open issues](Verification.md)

## ADR-401 · Keep the deck and the contact query together — Proposed

Use one varying section with short tapers into fixed structures. Query its support before classifying soft surfaces. The old narrow ribbon needed fewer vertices and was easy to line up at junctions. The [new cross section](Road.md) permits continuous grade and wear changes. Its first implementation exceeded the wheel envelope. Retain the prior support tests and add boot-level comparisons on bends. The remaining shoulder discontinuities prevent adopting the visual result as a general solution.

Keep pressure marks, soft snow and moisture in the journey. Use visual soil displacement with the fixed load-bearing deck for now. [Loaded versus normal](Experiments.md) showed a small distance change under extra resistance, with no evidence of better control. Keep the resistance switch in experiments only. Neither option can model a wheel trapped in a deep rut.

## ADR-402 · Vary the stand and limit detail by distance — Proposed

Use [species profiles and patches](Silva.md) with an inexpensive ridge silhouette. The near-only alternative saves roughly 0.08–0.15 ms in the sampled blocks but thins the horizon. Keep weather transport between cells for the small observed CPU difference. Use distance-scheduled [wildlife](Fauna.md) with full updates near the player. The all-frame version roughly triples the sampled update time. Repeated blocks, static far trees and slope stretching remain conspicuous. A region still needs motion review beyond the hero pass.

## ADR-403 · Keep rendering controls reversible — Proposed

Compare HDRP volumetric and layered clouds on each hardware class. At the sampled poses neither has a reliable time advantage. Keep the volumetric setting for depth, preserve the layer option and keep time-of-day compensation bounded. The [opaque water comparison](Light.md) is cheaper and more stable. Depth-aware water wins for wading and wet edges but screen-space reflection misses remain a reason to withhold general adoption. The shadow, sky, indirect and fog adjustments were evaluated together. There is no separate cost measurement for every lighting component.

## ADR-404 · Preserve the driver's reach and time the step at the sole — Proposed

Reuse the wheel solver, switches and seat transforms under new [body and vehicle geometry](Coach.md). A fitted grip reduces measured intersection and costs extra mesh detail. Signed arm drive and a lower swing reduce boot occlusion. Terrain pitch costs two extra rays per landing. Keep the same pose as the origin for audio and marks. The old higher swing, simpler wheel and synthetic step are useful controls. Prove slip and stair clearance before locking a production rig.

## ADR-405 · Separate the recorded contact and environment buses — Proposed

Keep [short shuffled recordings](FootageAudio.md), positional [beds and events](Field.md) and a procedural comparison. Recorded grit, wet ground and boards are a larger audible change than tuning the previous impulse. The bank costs about 3.6 MB of WAVs plus decoded sample storage. Field PCM adds 17.85 MB. The controlled field blend took 142 ms for eight offline seconds versus 81 ms for the procedural control. Load, overrun, suspension and the short forest loops need more varied source material. A Sound plugin clothing effect could not be saved locally after two attempts. It is absent and counts toward no recording requirement.

## ADR-406 · Keep a separate scored cohort and diagnostic traces — Proposed

Use raw standalone intervals and a fresh extraction. Keep the original crossing order. Repeat one seed with and without process sampling. Log delay windows and distinguish engine timestamps from actual scanout. A simple average conceals rare misses. External counters add memory attribution but also add work to the host. A slow measurement remains a failure even when the repeat passes. See [metrics](Metrics.md) and [independent QA](QA.md).

## People and handoffs

Aliases map to the local contributor register. All paths beginning with /root refer to session roles. Reviews are independent advisory findings. Only the owner can decide aesthetic acceptance or progression.

| Role | Responsibility and integration dependency |
|---|---|
| /root, lead4 | Baseline, hook receipts, protected inventory, shared runtime, integration, route and grade, weather and gait corrections, player serialization, media alignment, packaging, performance and handoff. Sole ledger, memory and commit writer. |
| /root/cutbank | Civil references, free scans and road sections. Integrated into the deck and shared contact envelope. |
| /root/foley | Acquire, audition and edit walking takes. Audit source and import registers. Lead binds the deck shuffle to the walker. |
| /root/field | Research, acquire, prepare and position field and mechanical recordings. Lead supplies stereo callback, pose, events and independent playheads. |
| /root/silva | Vegetation, soil and stone sources and meshes. Worker candidates feed instancing. |
| /root/skylight | HDRP, water and lighting controls. Integrated with existing weather and tide update. |
| /root/coach | Cab, chassis and first-person body. Keeps existing control timings and plant callback. |
| /root/hart | Animal geometry, grounding and movement. Depends on terrain and habitat. |
| /root/qa, qa4 | Independent case comparison, added tests, frame and memory diagnostics. No authorship of the systems tested. |
| /root/lens | [Visual review](VisualReview.md) of player captures and motion, separate from art authors. |
| /root/ears | [Listening review](Listening.md) of rendered output and blind cards, separate from the edit and mix authors. |
