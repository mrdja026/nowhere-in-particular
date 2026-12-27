# Silver Inlet design decisions

Production recommendations only. The owner approved a Phase 1 test and retained the Phase 0 driving feel. Neither the runtime structure nor a production solver, art style or distribution channel is approved. See the [decision register](../../Game_Decisions.json) for attribution.

## ADR-101 • Keep vehicle dynamics behind a separate control layer

**Proposed by the lead.** Leave wheel placement, suspension, torque, gear ratios, steering response, damage multiplier and grip calculations in the tested solver. The island binds the existing inputs to a second presentation layer. The alternative was to change the chassis and driver together. The latter would conflate vehicle feel with a changed horizon and field of view. Compare the [chassis](../../Test/Assets/Lab/Chassis.cs) with baseline df54212. The Play Mode suite drives the same wheel solver and the recorded route uses the gravel fork. A separate production component boundary should replace the test project's partial class.

## ADR-102 • Use one source of cockpit contact positions

**Proposed by cabin1, hands1 and the lead.** Parent a contact under each moving control, project it through the actual driver view and animate to the same location before applying the action. The original centre ray requires precise aim and small trigger colliders. Projection makes cursor targeting practical across aspect ratios and seat positions. It also permits a click through an intervening hand. C lowers the grip to uncover the bank. Shift and right mouse remain available for free inspection. For production, test an additional depth check with a small tolerance for fingers.

The [cockpit placement study](../Cabin1.md) measured 49 of 49 samples visible for each dial after relocation in the isolated model. The [glove study](../Hands1.md) compared a straight line to withdrawal around the rim. Maximum sampled penetration fell from 16.83 to 3.43 mm. The [player checks](../../evidence/phase1/journey/checks.tsv) test 12 targets at both limits. Contact follows switch and lever motion briefly. Grip, release and pointing are authored poses. Lever interaction still uses fingertip contact, without a complete wrapping grasp. The shoulder advances to reach the passenger side. This is a visual approximation.

## ADR-103 • Keep this island resident

**Proposed by forest1 and the lead.** Phase 0 evicted distant sectors. For this bounded road both endpoints, return branch and lodge can stay loaded. Retain 14 strips with collision, instanced near and distant tree families, grass range culling and scrolling water. This avoids route-time uploads while revisiting the lodge. It shifts work to launch and full regeneration. Testing found a stable 14 strips on the measured passes. The [geography report](../Land1.md) covers seed constraints and the geometry comparison. Do not extrapolate this memory policy to a larger world. At these sub-kilometre distances local metre coordinates suffice. No large-world rebasing or multi-island routing was implemented.

## ADR-104 • Separate exports from a disposable journey

**Proposed by the lead.** Instead of synchronously capturing, encoding and writing every file on the render thread, copy the end-of-frame pixels with the camera and HUD hidden, then encode PNG and write the image and JSON on a worker. Publish the PNG last. The initial GPU readback still runs on the main thread. A general asynchronous readback queue would need additional lifetime handling across scene changes. See [export code](../../Test/Assets/Lab/IslandJourney.cs). The extracted executable reopened the prior photo, checked its dimensions and journey identity, regenerated a second seed and returned to the first. The guide previews the latest print. The full catalogue remains outside this slice.

## ADR-105 • Use the measured cinematic view as the test default

**Proposed by the lead after independent review.** Keep native HDRP with temporal AA by default and a separately measured 2/3 linear render scale with bilinear display scaling. No frame synthesis. The alternative fast preset changes more than resolution. The paired comparison keeps cinematic quality fixed. Mirrors share one rear feed updated at about 22 Hz. The two wing mirrors use crops and do not simulate separate reflection origins. Use the [visual review](VisualReview.md), [audio review](AudioReview.md) and [benchmark](../../evidence/phase1/benchmark.json) for the next owner assessment.
