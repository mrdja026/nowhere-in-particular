# Kestrel cabin · Phase 1 test

The owner requested a more detailed cockpit with physical controls, animated hands and seating freedom. The cabin specialist proposed and implemented the instrument layout, coachwork meshes, UV printing, linkages and registration points. The integration lead owns input, switch effects, seat, vehicle shell and windows. The hand specialist owns the animated grip and contact motion. This is a reversible test implementation. Production art and architecture remain subject to owner review.

## Proposed decision · fixed mechanical pivots

Use one authored mesh per moving pivot with shared immutable geometry across spawns. The previous lab used individual primitive renderers for joints, gauges and a segmented steering rim. That approach was quick to iterate but constrained markings, spoke profiles and close-up surface treatment. The new Blender exporter combines stationary components by finish. A continuous rounded leather rim, sewn seam, horn pad, trim, raised switchgear and three separate needles retain their mechanical pivots. The printed faces use a mipmapped atlas with albedo-modulated backlighting. The wheel moves with steering input, with restricted rotation to preserve the grip through the full steering range.

The nine cab contacts are ignition key, lamps, wipers, differential lock, transmission mode, radio, gear lever, handbrake and horn. The driver door is a separate shell contact. The four rockers have individual illuminated strips. The blades share a crank phase and finish the cycle on switch-off. Lettering, odometer digits, tuning scale, decorative radio trim, vents and the passenger-side rail are fixed props. The needles report absolute speed, smoothed engine rpm and fuel fraction. The gear stick moves between H-pattern detents in manual mode.

## Geometry check

[Blender placement preview](../tools/art/cab_QA.png) shows the exported geometry in isolation, from the default seat with the wheel straight, controls at bind pose, no body shell or arms. Unity lighting, hand occlusion and contact behavior require the lead's integration runs.

The first preview put the lower parts of both large dials behind the horn. I separated and raised them, moved the fuel gauge between them, reduced the hub and moved the key and receiver clear of the rim. [The offline check](../tools/art/cab_verify.py) casts rays through the exported wheel and horn from the default eye to a 49-point disk in each gauge plane. Both candidate placements use the same final rim, straight ahead. A clear ray means the sample was unobstructed by these two meshes.

| Gauge | Earlier placement | Revised placement |
|---|---:|---:|
| Speed | 39/49 | 49/49 |
| Tachometer | 40/49 | 49/49 |
| Fuel | 47/49 | 49/49 |

The eight non-horn contacts also cleared the straight rim at default, near-low and far-high eye positions. This test does not check screen bounds, hands, the reach path, off-centre steering or extreme look angles. Lower console controls require looking down. The exporter produced 24 meshes, 80,756 triangles, 73 submeshes and ten finishes. Counts include switched-off lamps. File validation checked required part names, finite data, unit normals and printed UV bounds. Submesh count is a complexity indicator, not a measured draw count.

## Sources and reproduction

Sources checked 27 December 2026 by the cabin specialist. No external geometry, recordings, brand marks or reference photographs were copied into the player.

| Source | Rights and use |
|---|---|
| [1971 FJ40 museum dashboard](https://commons.wikimedia.org/wiki/File:MMWA_1971_Toyota_Landcruiser_FJ40_SWB-Dashboard.jpg) | ZidaneHartono, CC BY-SA 4.0. Stock reference listing only. Full image opening failed. |
| [BTB instrument panel](https://btbprod.com/product/dash-plate-gauge-cluster-aluminum-fj40-land-cruiser/?v=f533548681c4) | BTB Products. Manufacturer listing, no reuse rights assumed. Reference for two large instruments and an auxiliary dial. The fictional dial sizes are exaggerated for legibility. |
| [ICON gauges](https://shop.icon4x4.com/products/icon-old-school-gauges-vhx-ico-04-k-w) | ICON 4x4. Product description only, no reuse rights assumed. Reference for the fuel scale and analogue instrumentation. |
| [Steering wheel model search](https://www.meshy.ai/tags/steeringwheel) | Meshy catalogue. Mixed licensing and unsuitable styling or grip geometry. No individual asset selected or imported. |
| [Coachwork](../tools/art/cab.py) and [print generator](../tools/art/cab_ink.py) | Original project assets by the cabin specialist. Printed legends use local Windows Bahnschrift and Consolas Bold rendered to pixels. No font files are included. |

Run from the repository root in the isolated test workspace with Blender 5.3.1, Python, Pillow and NumPy. The default Windows font paths are in the print generator. The first two commands regenerate [geometry](../Test/Assets/Resources/CabCoach.bytes) and [print](../Test/Assets/Resources/CabInk.bytes) consumed by [IslandCab](../Test/Assets/Lab/IslandCab.cs). The last two produce the placement preview and ray checks.

    blender --background --factory-startup --python-exit-code 1 --python tools/art/cab.py
    python tools/art/cab_ink.py
    blender --background --factory-startup --python-exit-code 1 --python tools/art/cab_check.py
    python tools/art/cab_verify.py
