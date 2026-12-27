# Independent visual and cockpit review

Reviewer `/root/look1` assessed the first standalone player, build `63e06be6`, seed 711, cinematic native at 1600 × 900. I did not author the art, gameplay, rendering or test captures. This is a review of still images and recorded interaction checks. Frame pacing, steering motion, LOD changes and the effort of physically finding controls with a mouse still need separate observation. The owner retains visual signoff.

**Recommendation for this build.** Keep the default driver view and glove styling. Correct the foliage, right-arm obstruction and waterfall framing before the owner playtest. The evidence below refers to the first run and identifies what to retest after changes.

## Driver experience

- [Phase 0 instruments](../../evidence/phase0/menu/instruments.png) showed a cropped wheel and two partially hidden dials. The [new view](../../evidence/phase1/first/wheel.png) gives the full stitched wheel, two recognisable driving gloves and three readable gauges. Thumb placement, cuff ribs, mismatched leather and chrome fasteners give the vehicle a distinct identity. There is enough clear road above the hub to follow the curve.
- The [adjustment panel](../../evidence/phase1/first/adjust.png) is readable, shows units and preserves sight of both hands and the road. At [33 cm](../../evidence/phase1/first/seat33.png) the lower rim crops off and some controls are hidden. At [69 cm](../../evidence/phase1/first/seat69.png) the ceiling takes up the upper quarter. The default 52 cm and 65° frame the gauges better than either limit.
- The [trial](../../evidence/phase1/first/checks.tsv) records successful projected targeting and contact for all ten driver interactions at both extremes. The [right sleeve](../../evidence/phase1/first/console.png) still hides the first switch and much of the radio and shifter. The [reach pose](../../evidence/phase1/first/reach.png) makes the lamp rocker legible only after the hand moves. A quick console pose that lowers the right wrist before a click would improve discovery. Keep the left hand on the wheel. The side mirrors appear uniformly grey in these views.
- The [panels capture](../../evidence/phase1/first/panels.png) shows the bonnet just starting to rise. For evidence of full travel, wait for hinge progress above 99% rather than a fixed frame count. A rear three-quarter view would show the boot.

## Landscape and weather

- [Phase 0's road](../../evidence/phase0/menu/playground.png) had few roadside details. The [new bridge approach](../../evidence/phase1/first/bridge.png) has strong depth from the converging rails, spruce, low mist and successive ridge lines. [Cabin lighting](../../evidence/phase1/first/porch.png) distinguishes the interior from the terrain. The painted body and instrument needles repeat a warm orange against cool green and slate.
- [Chase view](../../evidence/phase1/first/chase.png) and [snow](../../evidence/phase1/first/snow.png) show opaque rectangular spruce branches and grass patches. Inspect alpha clipping in the built player. These hard rectangles dominate the view and undermine the finer needle textures. Reduce the repeated diagonal texture on the [cliffs](../../evidence/phase1/first/inlet.png) and grass. The [tunnel](../../evidence/phase1/first/tunnel.png) has rock protrusions through the upper right lining.
- The [finder](../../evidence/phase1/first/finder.png) and [actual export](../../evidence/phase1/first/prints/20261227-055859-9473117-b25fe428.png) show the camera and overlay correctly excluded from the print. The foreground ridge hides much of the waterfall. Move the sample viewpoint closer to the open lake edge and centre the cascade so its drop and pool can be judged as one continuous subject.

### Readability measurements

FFmpeg `crop=w:h:x:y,format=yuv444p,signalstats,metadata=print` on the unscaled PNGs produced these mean Y values. The nominal video scale is 16 for black to 235 for white. Each crop includes some surrounding material. The comparison is descriptive as the hour and light switches vary.

| Crop in source pixels | [Clear](../../evidence/phase1/first/wheel.png) | [Rain](../../evidence/phase1/first/rain.png) | [Rain at night](../../evidence/phase1/first/night.png) |
| --- | ---: | ---: | ---: |
| Left glove, 108 × 78 at 543,553 | 83.8 | 78.8 | 31.0 |
| Speedometer, 110 × 94 at 650,523 | 60.4 | 59.4 | 46.1 |
| Road through windshield, 130 × 86 at 720,287 | 92.5 | 92.6 | 47.7 |

The illuminated scale and pointer remain legible at night. The gloves merge with the rim in shadow. Consider subtle reflected light from the dials. Day rain looks much like clear weather apart from wiper position and sparse streaks. Allow the weather transition to settle in elapsed simulation time, then compare the same viewpoint with visible wet glass and a cleared blade path.

## Second standalone review

Build `e5ddb180`, seed 711, cinematic native at 1920 × 1080. The revised cockpit is ready for a driver playtest. I found no new critical issues in the driving view.

- The [lower right grip](../../evidence/phase1/second/console.png) exposes all four labelled rockers, key, radio, gear lever and most of the parking brake. The [reach](../../evidence/phase1/second/reach.png) now has a clear visual target before contact. The [forward view](../../evidence/phase1/second/wheel.png) retains the original symmetrical grip. Both mirrors in view show scenery. All 20 near/far control combinations passed the [standalone checks](../../evidence/phase1/second/checks.tsv) again.
- Individual branch tips and blades of grass have replaced opaque rectangles in the [road view](../../evidence/phase1/second/chase.png). The [inlet](../../evidence/phase1/second/inlet.png) now has a legible shoreline, clear peaks and softer ground texture. The [open bonnet and front door](../../evidence/phase1/second/panels.png) show their travel. For the [adjustment screen](../../evidence/phase1/second/adjust.png) wait until the bonnet has finished closing so the driver can see the road while evaluating the seat.
- [Rain](../../evidence/phase1/second/rain.png) now visibly softens distant trees and adds glass droplets. The [night view](../../evidence/phase1/second/night.png) separates glove leather, rim, needles and the dashboard while retaining a dark exterior. FFmpeg measurements below repeat the earlier crops at approximately 1.2×, rounded to even pixels. The night glove reading rose from 31.0 to 72.4, consistent with the visibly warmer and brighter hands. The scene and resolution changed, so this comparison cannot isolate the effect of one material or light.

| Crop in source pixels | Clear | Rain | Rain at night |
| --- | ---: | ---: | ---: |
| Left glove, 130 × 94 at 652,664 | 85.3 | 81.6 | 72.4 |
| Speedometer, 132 × 112 at 780,628 | 60.1 | 56.6 | 56.9 |
| Road through windshield, 156 × 104 at 864,344 | 96.4 | 117.1 | 62.1 |

Two scenery corrections remain for the next capture. In the [second print](../../evidence/phase1/second/prints/20261227-060426-4648070-08935fdf.png) the ridge no longer conceals the fall, but a spruce overlays its centre. Clear this sightline without removing distant forest. A few rocks still penetrate the [tunnel lining](../../evidence/phase1/second/tunnel.png) on the right.

## Final standalone review

Build `9cc2df2e`, seed 711, cinematic native at 2560 × 1440. I inspected the full-resolution tunnel, exported photograph, console overlay and night cockpit plus previews of the seat, glovebox, exterior and driving views.

- The [tunnel](../../evidence/phase1/journey/tunnel.png) has continuous lining and paired warm lights. The [exported waterfall](../../evidence/phase1/journey/prints/20261227-060956-2678615-38002bd2.png) is clear from the crest to the lake. The tree obstruction and HUD are absent. At full size, parallel dark seams in the falling water and stretched cliff textures remain visible.
- [Recorded checks](../../evidence/phase1/journey/checks.tsv) passed 24 of 24 projections and contacts across 12 targets at 33 and 69 cm. They cover the door, lamps, wipers, differential, transmission mode, ignition, radio, gearshift, parking brake, glovebox, high beam and horn. [Console view](../../evidence/phase1/journey/controls.png) exposes the centre switches. The beam marker overlaps the left cuff from this angle, so that stalk is less obvious. The [glovebox](../../evidence/phase1/journey/locker.png) and [tailgate](../../evidence/phase1/journey/tail.png) visibly open.
- The [seat preview](../../evidence/phase1/journey/adjust.png) now shows the road over a closed bonnet. In [night rain](../../evidence/phase1/journey/night.png), hands and dials stay legible and the headlights reveal the bend. Some droplets resemble dark dots against the sky. I recommend owner playtesting of the driving view and physical reach.
