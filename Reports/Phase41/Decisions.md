# Fell decisions for owner review

All production decisions remain **proposed**. The engineering choices below apply to this local Test only. The owner asked for a vehicle pass, the unresolved Alder failures and a correction to cacti in snow. No change to handling, world objectives, inventory or promotion policy.

## 41.1 · Build around the physical truck

Keep the axle spacing, four hinge pivots, repair targets, mass and suspension. Adapt a complete CC0 vehicle only if it can accept those constraints. The [body survey](Body.md), [cabin survey](Cab.md) and [porter survey](Porter.md) found useful shapes, but no compatible rig. The delivered body, gauges and load are original Blender work. [Blender comparison](../../evidence/phase41/draft.jpg) and [first player](../../evidence/phase41/steel01Sheet.jpg) show why judging the assembled truck in its own lighting matters. Check the [fitted shell](../../evidence/phase41/garage09/nose.png), [raised bonnet](../../evidence/phase41/garage09/open.png), [cabin](../../evidence/phase41/garage09/step.png) and [load](../../evidence/phase41/garage09/rack.png).

Preserve submesh boundaries. Smooth only shallow changes inside a finish by angle-weighted normals. Hold paint, roughness and tangent-space imperfections in a common vehicle projection. Keep dynamic wetness on the two journey-specific enamel copies. A 128-pixel HDRP cube samples the immediate surroundings when stopped with the parking brake on. Capture excludes vehicle layer 8. The moving truck falls back to sky lighting. A separate pane shader keeps the driver's sight line clear. The reflection is approximate, especially around open doors. The dashboard, seat and load geometry remains expensive. Production alternatives include a dedicated interior and exterior level of detail, shared vertices across compatible normals and UVs, and filtered dynamic probes.

## 41.2 · Preserve the ground beneath the foot

The earlier [lodge take](../../evidence/phase4/lodge07/contacts.csv) classified the edge by lane width. The visible shoulder is a variable-width road mesh over terrain. When the boot strikes that apron, use the upper support at the actual landing point. The underlying soil still controls mud off the road. [Pilot comparison](../../evidence/phase41/optics/contact.jpg) and [contact grid](../../evidence/phase41/winter09/boundary.csv). Small roadside chips use the same topmost support. A residual line between terrain and pavement needs more texture blending.

## 41.3 · Persistent winter planting

The old selection allocated dry species before the high snow belt and ignored later changes in weather. Removing a tree on the first snowflake can leave a hidden collision or a visible pop. Allocate cold terrain first, retire the cactus and agave placements in every season and use persistent juniper, snags and straw. The old resources are dormant. See the [field notes](Forest.md), [dry](../../evidence/phase41/winter09/dry.png), [snow](../../evidence/phase41/winter09/basin.png) and [after eviction](../../evidence/phase41/winter09/return.png). The Test generator identifier changes to `fell.41`. The regional road graph remains finite.

## 41.4 · Connected cuts and bounded reflections

[Original wedge](../../evidence/phase4/wildA/mark4.png), [reshaped apron](../../evidence/phase41/cliff02/mark4.png), [high contrast](../../evidence/phase41/lodgeView/mark4.png) and [current view](../../evidence/phase41/lodgeVista9/mark4.png). The upper slope is reshaped in the height function. Steep faces use adjoining displaced triangles and the bank pigment with metric stone detail. These small offsets are visual. The collision mesh remains the height field. Restrict snow adhesion by surface inclination. A one-channel map rendered black in [Glint](../../evidence/phase41/freeze04/basin.png), so retain RGBA. [Water](Water.md) compares screen-depth rejection, fallback, spray and basin walls. Screen-space reflections still lack off-screen geometry.

## 41.5 · Detect the wet approach earlier

The fixed-speed [diagnostic](../Phase4/Endurance.md) prevented the 4819 failure at the cost of running both laps slowly. Preserve the 24 m/s test target and cap approaches when rain, snow or retained moisture increase braking distance. Keep grip-dependent preview, four suspension contacts, the 5 m failure threshold and actual trajectory checks. Latch any failure before taking a screenshot. The change affects the test driver only. This does not guarantee a player will stay on a slick bend at 24 m/s.

## 41.6 · Recordings and engine control

The [source register](Motor.md) covers two CC0 truck recordings, load selection and loop processing. Retain original synthesis underneath and attenuate the previous field layers while the new bank is loaded. Real cabin, distance and tunnel processing receives the combined signal. The [listening review](Listening.md) found bright acceleration and a steady tone. The final mixer attenuates upper mechanical noise and low-frequency energy on lift without filtering idle. [Previous mix](../../evidence/phase41/drivePrior9/live-mix.wav) and [new mix](../../evidence/phase41/drive09/live-mix.wav). These represent one family of engines and finite loops. No generated effect or third-party music was added.

## 41.7 · Keep full primary rendering

The [mirror comparison](../../evidence/phase41/speed02/table.md) retained the small camera feeds and omitted secondary volumetrics, shadows, decals, motion vectors and related passes inside them. The two wings and rear camera still cycle. The [one-frame queue](../../evidence/phase41/lead04/table.md) hurt both modes and stays opt-in for diagnostics. Neither short experiment scores the 1440p target. Move surface UV preparation to workers, separate mesh preparation, collision cooking and publication, cull distant vegetation behind the viewing frustum beyond the extra camera ranges and avoid boxing the 48 captured fields on every frame. Keep native and bilinear modes separate. No generated frames.
