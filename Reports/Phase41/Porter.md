# Vehicle roof load • 27 December 2026

The twin rectangular roof blocks in the [earlier chase view](../../evidence/phase4/pilot04/day-chase.png) lacked attachment points, fabric compression or readable hardware. The [new Blender view](../../evidence/phase41/porter/rack.png) and [rear detail](../../evidence/phase41/porter/rear.png) show an original welded tubular carrier, six padded mounting feet, slats, deflector, cast corner guards, twin cam catches, wear chips, grab loop, zipper pulls, gusset piping, curved webbing, rolled fabric and compression buckles. These uncluttered geometry studies use plain materials. Unity supplies scanned detail, lighting and deposits. The fabric folds remain deliberately sculpted. There is no cloth simulation or independent luggage mass.

[Porter.cs](../../Test/Assets/Lab/Porter.cs) uses the existing ReadCoach interface on MountPorter after the Atlas car's weather materials exist. TickPorter uses local acceleration and forward air load to swing just the loose webbing end. Wetness darkens canvas and increases gloss. A 4 mm raised shell takes the same snow cutoff as the car. No lights, colliders, rigid bodies or per-frame mesh edits were added. The load uses 23,526 triangles in nine slots. One moving tab adds 40 in one slot. The snow layer adds 5,032 in one more when visible. CPU and GPU timing and full gameplay appearance need the lead's Test review.

## Press Test verification

In the lead's [day chase](../../evidence/phase41/pilot01/day-chase.png), the roof brackets meet the panel and the retained load reads at normal chase range. The two buckles, zipper line, dark webbing, tan case and graphite rails are visible. The bedroll is mostly hidden behind the frontmost pair from that sightline. [Snow chase](../../evidence/phase41/pilot01/snow-chase.png) shows deposits on both pieces of luggage. The lower edge of snow on the duffel still looks angular. Still frames cannot establish the motion of the loose tab.

## Reproduction

Run from repository root with Blender 5.3.1 and Python 3.12.

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe' --background --factory-startup -t 4 --python-exit-code 1 -P tools/phase41/porter/porter.py -- preview
python tools/phase41/porter/check.py
```

[Blender source](../../tools/phase41/porter/porter.py) exports original project geometry in millimetres, Y up, Z forward. [Audit](../../tools/phase41/porter/check.py) detected opposing smooth normals on small-radius seams and at the centre of the roll. Enlarging the centre radius, simplifying the seam paths and projecting the snow shell vertically resolved these. [Retest](../../evidence/phase41/porter/audit.json) passed finite vertex and normal checks with zero degenerate and zero reversed triangles. The six 94 × 146 mm pads centred at x ±700, z −1720, −770 and 190 meet the nominal 2015 mm roof, with 10 mm compression. The lowest central crossbar starts at 2051 mm for an 8 mm gap above the 2043 mm crown. Dry height reaches 2464 mm.

## Asset register

Accessed 27 December 2026. [Manifest](../../evidence/phase41/porter/mesh.json) gives source and runtime paths, SHA-256, material slots and triangle counts. Test/Assets/Resources/Porter/Carrier.bytes is original to this project. Its TextScriptImporter exposes the binary for ReadCoach. SHA-256 `89b15cf9d94136d1ab72b75bb162f7d783c570f2b09dd5170464bb6dc291dcfc` matched across two exports.

Incorporated assets come from the [existing scanned stock](../Phase4/Coach.md) by Rob Tuytel via Poly Haven. Both have the provider's [CC0 licence](https://polyhaven.com/license), [CC0 1.0 terms](https://creativecommons.org/publicdomain/zero/1.0/) and [existing voluntary credit](../../tools/phase4/coach/NOTICE.txt). No additional notice is required.

| Source | Derived Test assets and use |
|---|---|
| [Denim Fabric](https://polyhaven.com/a/denim_fabric) | Coach/Twill and TwillBump. Seam-free sample, matched edges, neutral dye and tangent normals, applied to woven luggage and webbing. |
| [Brown Leather](https://polyhaven.com/a/brown_leather) | Coach/Hide and HideBump. Remapped reflectance and tangent normals, applied to the carry loop, lower bag, tie-downs and trim. |

Both use mipmaps, trilinear repeat and 8× anisotropy. Albedo is sRGB and OpenGL normals use linear normal-map import.

Study only. The [kernelCAD sleeping bag](https://kernelcad.com/catalog/outdoor-gear/sleeping-bag/) is CC0 1.0 but laid flat with only 108 triangles. The [BKRC Kustoms rack](https://pinshape.com/items/17131-3d-printed-proline-xj-roof-rack) is a scale model STL with a CC0 listing and login requirement. Neither fits this carrier. The [Thule roof basket](https://www.thule.com/en-us/cargo-carrier/roof-baskets/thule-canyon859-_-1690085), [Pelican field case](https://www.pelican.com/us/en/product/cases/protector/1610) and [Turkana Duffalo](https://www.youtube.com/watch?v=bRTPthn6WDg) product specifications and photo descriptions informed tube spacing, fairing, proportions and compression. Image search was rate limited and some manufacturer images could not be inspected directly. Manufacturer material is assumed protected. No reference files, branding or third-party models enter the build.
