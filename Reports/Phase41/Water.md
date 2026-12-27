# Coastal water and plunge pool • 27 December 2026

## Test evidence and corrections

[Earlier 63817 coast](../../evidence/phase4/wildA/mark7.png) had tall dark tree columns reflected far behind the land. The old shader accepted the first sample deeper than the opaque surface during a screen-space search. A foreground tree could qualify as the surface hit even when it stood tens of metres closer to the camera than the reflecting water.

The Estuary pilot [63817 coast](../../evidence/phase41/cliff02/mark7.png) and [97531 coast](../../evidence/phase41/beacon02/mark7.png) show the sea between the trees without those columns. There is foreground foliage clipping on 63817. Both views show too much parallel structure in the waves. [Early overlook](../../evidence/phase4/wildA/overlook.png) had narrow towers of rocks and streaks on the upper walls. [Estuary overlook](../../evidence/phase41/cliff02/overlook.png) shows separate jets and foam around the landing. [Close view](../../evidence/phase41/cliff02/finder.png) reveals ruler-straight strands and a hard cutoff under the water. The terrain backdrop still looks stretched. The layer of individual rock pieces looks stacked with conspicuous gaps. **Fail** for photographic quality.

The lead's [Estuary build log](../../evidence/phase41/Estuary/build.log) records one retained vertex and one retained fragment program for Skylight/Runoff on D3D11. The [63817 run](../../evidence/phase41/cliff02/checks.tsv) and [97531 run](../../evidence/phase41/beacon02/checks.tsv) report overlook support, shore export and no player errors. These are functional checks. They establish neither sustained frame time nor photographic fidelity.

## Implementation

* [Runoff.shader](../../Test/Assets/Resources/Skylight/Runoff.shader) rejects depths in front of the reflecting segment and tests the refined crossing against finite depth tolerance. It fades near image edges, at grazing travel and beyond 103 m on open water or 165 m inland. Beyond the screen trace the current sky colours, lighting, wind and rain drive the surface. Nine search samples and four refinements replace ten and five. The shader cannot see hidden geometry or other transparent surfaces.
* [SkylightWater.cs](../../Test/Assets/Lab/SkylightWater.cs) generates one 128 × 128 mipmapped linear RGBA wave texture from eight periodic components. A second scale and bearing break up the long wave train. The Estuary follow-up warps phase and softens distant gradient strength. One connected 17,160-triangle rock mesh replaces the isolated wall blocks. It traces the first contour at successive heights on 157 bearings, cutting a channel under the waterfall and returning the outer edges into terrain. It uses 51,480 vertices. The relief is visual and has no independent collision.
* [Tide.cs](../../Test/Assets/Lab/Tide.cs) refines shoreline positions against terrain triangles. Small rock groups use the steeper edges away from roads. One patch updates per frame. Each patch caches up to 36 matrices and the active render batch caps at 480. Wind crests turn toward the bank. Waterfall branches start at the stream edge and follow different ballistic paths. The second pass adds wider spreading at impact, fades jets out of the pool and adds two translucent spray surfaces. Wading, splash triggers, engine stall and recovery logic remain unchanged. The surface is an approximation without displacement of the main water plane or a fluid solver.

## Checks

Both iterations of the shader passed local Windows D3DCompile SM5 with HDRP camera helpers stubbed for syntax checks. After the second pass the stubbed vertex and fragment programs measured 1,788 and 19,040 bytes. These sizes are specific to that harness. A source calculation sampled all 16,384 texels of the wave field before 8-bit quantization. The two gradient channels and crest field had zero mean before bias and standard deviations 0.1600, 0.1973 and 0.1673. Vertical gradient clipped at 97 texels. Other channels had zero clipping. Repeating the functions at either tile boundary matched. In a one-dimensional check, water at 71 m rejected opaque depth 24 m, water at 22 m accepted a bank at 44 m and 221 m ocean used the sky fallback. This test isolates forward travel. Off-axis rays and movement require player review.

The lead’s [Knoll2 build](../../evidence/phase41/Knoll2/build.log) successfully serialized the revised Runoff shader for D3D11. Final gameplay captures, frame times and independent visual assessment are with the integration lead.

## Source and rights

All new surface and mesh code is original. Existing [Virginia Falls study and rights](../Phase4/Light.md) by Tim Rains, NPS, public domain, guided the separation between opaque cores, ledges and fine spray. The [Tillamook Rock Light catalogue](https://commons.wikimedia.org/wiki/File:Tillamook_Rock_Light_-_Oregon_Coast.jpg) by Lu, CC BY 2.0, and [McGuire and Mara's screen-space tracing discussion](https://casual-effects.blogspot.com/2014/08/screen-space-ray-tracing.html) were reference listings only. No imagery, code or other files from those listings were imported. All consulted on 27 December 2026.

The lower wall reuses Rob Tuytel's [Rock Ground](https://polyhaven.com/a/rock_ground), Poly Haven [CC0 1.0](https://polyhaven.com/license), with the [existing source register](../../tools/phase4/silva/register.json), [packing and import settings](../Phase4/Silva.md) and [voluntary notice](../../tools/phase4/silva/NOTICE.txt). Its texture coordinates follow the arc and height of the basin, with displacement in depth to soften stretch. The original project Joint mesh supplies small stones. No additional content notices are required.

| Test/Assets/Resources/Silva | SHA-256 |
|---|---|
| Talus.jpg | BEC2573BC8AA9C714B690DF753730E41F2077A1F0BBCA83B13E055C86B4D5626 |
| TalusRelief.png | B53665E87B2D63BC9D52F518C39FE3A43120FC4423753F11A46EF05247915C61 |
| Joint.bytes | 4DF34E22ABD78199EBABF61C82F6E0828A0366B31C059ED999C08301C17C2BD0 |
