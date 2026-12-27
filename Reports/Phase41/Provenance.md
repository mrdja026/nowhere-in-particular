# Fell asset register

**PASS for receipt integrity, credits and player inclusion.** [Machine register](../../evidence/phase41/licences08/audit.json) · [Audit code](../../tools/phase41/rights.py) · [Credits](../../Builds/Test/Phase41/Moraine/NOTICES.txt) · [ZIP record](../../evidence/phase41/Fell-Test-x64/archive.json)

The audit read 140 different stock source files or ZIP members and checked their SHA-256 digests. These supplied 145 Unity inputs. It checked a total of 177 asset paths in the Moraine packing log, including 32 project-authored assets. Six legacy Grove texture digests are checked separately. The count describes the audited subset of Unity inputs. The runtime loads a selection at any given time. A shipped dormant resource can still appear in the packing table.

We compared all 16 changed resource paths other than revision text and import sidecars to Git commit `c765d49`, including their metadata. Only the engine bank added outside source material. The other checked files matched [Watershed's previous register](../../evidence/phase4/licences03/audit.json). [Earlier attribution and receipts](../Phase4/Provenance.md) describe each texture channel, edit and inherited reference. The test carries its attribution into both executable folders and the archive. The stock sources below carry CC0 dedications. Unity, its packages and their dependencies retain their own terms. This review covers the local Test.

## Vehicle and landscape

| Component | What shipped | Records and alternatives |
|---|---|---|
| Exterior | Original formed shell, bonnet and front doors with separate pivots, revised hardware. Existing vehicle controls and collision remain. | [Coachwork](Body.md) · [Build scripts](../../tools/phase41/body/) · [Measured vehicle](../../evidence/phase41/garage08/vehicle.tsv) |
| Cabin | Original seat shells, fascia, gauges, controls and wheel. Original patina maps with existing Rob Tuytel brown leather. | [Cabin](Cab.md) · [Blender and texture scripts](../../tools/phase41/cab/) · [Earlier material credits](../../tools/phase4/coach/NOTICE.txt) |
| Paint and glass | Original coatings, masks, pane shader, lamp details and simulated wear. | [Finish generation](../../tools/phase41/enamel.py) · [Lamps](../../tools/phase41/lamps.py) · [Triplex](../../Test/Assets/Resources/Coach/Triplex.shader) |
| Carrier | Original rails, straps, case, bedroll and duffel. | [Load](Porter.md) · [Model tools](../../tools/phase41/porter/) |
| Cliffs, ground and woodland | Local geometry changes and juniper reuse the project’s CC0 scan inputs. Old succulent slots are dormant. | [Forest](Forest.md) · [Silva](../../tools/phase4/silva/register.json) · [Road](../../tools/phase4/cutbank/maps.json) |
| Shore and falls | Original water shader and basin changes. | [Study](Water.md) · [Shader](../../Test/Assets/Resources/Skylight/Runoff.shader) |

The parallel searches included complete off-road models, interiors and individual luggage pieces. The most promising hardtop needed new door pivots and resizing to fit the wheelbase, body, cabin and load. No stock vehicle or badge was imported. Reference-only listings include [Mr.choppers’ 1982 hardtop](https://commons.wikimedia.org/wiki/File%3A1982_Toyota_Land_Cruiser_FJ40_in_Freeborn_Red%2C_rear_left.jpg) and the examples cited in the component reports. The cited photographs and model listings are excluded from the portable package.

## Recordings

[Source notes and edits](Motor.md) · [Recording manifest](../../evidence/phase41/motor/register.json) · [Terms snapshot](../../evidence/phase41/motor/license.html) · [Final mixer probe](../../evidence/phase41/motor/dyno02/metrics.txt) · [Independent listening](Listening.md)

Joseph SARDIN's [truck idle](https://bigsoundbank.com/truck-engine-s1145.html) and [small accelerations](https://bigsoundbank.com/truck-engine-small-accelerations-s1146.html) supplied three mono 48 kHz PCM loops. Local receipts contain dates, trims, crossfades and hashes. The runtime [Clatter bank](../../Test/Assets/Resources/Engine41/Clatter.bytes) feeds the stereo game mixer. Earlier [86 walking contacts](../../tools/phase4/foley/contacts.json) and [30 environmental and mechanical clips](../../tools/phase4/field/register.json) remain available. These include six leaf takes and eight for each of ten other surfaces. Eight asphalt edits share one longer walk. The engine retains synthesized support and earlier recorded layers. [Earlier sound inventory](../Phase4/Field.md) details substitutions and synthesis elsewhere. No generated effect or new music was used.

To recheck from the project root, run `python -B tools/phase41/rights.py receiptsAgain` with a fresh final argument. The audit checks local bytes and previously collected permissions. It does not rely on continued availability of provider sites.
