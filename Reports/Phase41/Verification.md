# Fell acceptance matrix

The Windows results refer to Talus and its fresh extraction RidgeCopy. [All launch settings and player logs](../../evidence/phase41/launch-index/players.md) · [Visual comparison](Fell.html) · [Independent QA](QA.md) · [Visual review](Visual.md) · [Listening](Listening.md) · [Performance](Performance.md) · [Earlier failures](History.md). The names link to original evidence. A functional result covers the exercised behaviour. Artistic and timing decisions have their own rows.

## Interactive and automated behaviour

| Criterion | Result | Evidence and limits |
|---|---|---|
| Unity Edit and Play Mode | PASS | [36 Edit](../../evidence/phase41/Talus/EditMode.xml) and [14 Play](../../evidence/phase41/Talus/PlayMode.xml) in the clean build. [Cairn](../../evidence/phase41/Cairn/PlayMode.xml) remains as the failed timeout case. |
| Park, exit, enter and drive away | PASS | [711 forest](../../evidence/phase41/bay711/checks.tsv), [712 snow](../../evidence/phase41/bay712/checks.tsv), [715 mountain](../../evidence/phase41/bay715/checks.tsv), [1823 desert](../../evidence/phase41/bay1823/checks.tsv), [4819 coast](../../evidence/phase41/bay4819/checks.tsv) |
| Departure and reversal across a sector boundary | PASS | [24.88 m/s forward and −23.12 m/s in reverse](../../evidence/phase41/brake09/checks.tsv) |
| Controls, seats, timed hands, maps, doors, cabin, photography and fresh trip state | PASS | [Walk and controls](../../evidence/phase41/walk09/checks.tsv), [regional interaction](../../evidence/phase41/survey09/checks.tsv), [hinges, materials and probe](../../evidence/phase41/garage09/checks.tsv), [mesh inventory](../../evidence/phase41/garage09/vehicle.tsv). These are sampled poses and interactions. |
| Six lighting conditions in four viewpoints | PASS | [Alder Pass](../../evidence/phase41/pilot09/) and [other roads](../../evidence/phase41/lodgeVista9/). Weather changes and seeds are intentional. |
| Body, depth, deposits, drying and glass | PASS | [Body](../../evidence/phase41/body09/checks.tsv), [depth](../../evidence/phase41/snow09/checks.tsv), [blades and shedding](../../evidence/phase41/pane09/checks.tsv), [loaded contact](../../evidence/phase41/loaded09/checks.tsv) and [walking](../../evidence/phase41/wear09/checks.tsv) |
| Wildlife, events and prolonged environmental state | PASS | [Dense wildlife and approach](../../evidence/phase41/herd09/checks.tsv), [sky and forecast](../../evidence/phase41/sky09/checks.tsv), [catchments](../../evidence/phase41/soak09/checks.tsv). Accelerated clock advances are distinct from elapsed observation. |
| Shallow water, wading, active wakes, deep stall and recovery | PASS | [Talus](../../evidence/phase41/pool09/checks.tsv) and [tide timing](../../evidence/phase41/pool09/tide.csv). [Moraine](../../evidence/phase41/pool08/checks.tsv) failed the same crest assertion. |
| Visible and physical deck interruption | PASS | [Fault injection and recovery](../../evidence/phase41/deck09/checks.tsv) and [video run](../../evidence/phase41/video09/checks.tsv) |
| Slope, turning, reverse, threshold and return | PASS | [0.90 m grade change](../../evidence/phase41/grade09/checks.tsv), [lodge walk](../../evidence/phase41/lodge09/checks.tsv), [contacts](../../evidence/phase41/lodge09/contacts.csv). The outward walk shows the boot crossing. The return camera faces ahead. |
| Distinct captured contacts and field assets | PASS | [11 surface banks](../../evidence/phase41/contact09/checks.tsv), [mixer output](../../evidence/phase41/contact09/audio.txt) and [register](Provenance.md). Playback of six per material was tested. |
| Continuous six-weather walk and drive | PASS | [Walking](../../evidence/phase41/ramble09/checks.tsv), [driving](../../evidence/phase41/storm09/checks.tsv), [spatial turn](../../evidence/phase41/turn09/checks.tsv). See [film offsets](../../evidence/phase41/stereo09/screening.md). |

## Appearance and sound

| Criterion | Result | Evidence and limit |
|---|---|---|
| No cacti or agave in snow | PASS | [Basin](../../evidence/phase41/winter09/checks.tsv), [97531](../../evidence/phase41/winterD9/checks.tsv). The [placement code](../../Test/Assets/Lab/Botany.cs) retires these species throughout the year. Revisit tests include eviction and population stability. |
| Vehicle meets photographic reference | FAIL | [Contact sheet](../../evidence/phase41/TalusTour.jpg). Improved body seams, gear, cab, glass and light response. Uniform mud spatter, clean rubber, unloaded-looking tyres, lamp reflectors and moving reflections still betray the model. |
| Visible gravel to mud continuity | FAIL | [Colour study](../../evidence/phase41/optics/TalusShoulder.csv). Substantially less contrast in daylight. The wet glint cuts off sharply. |
| Correct outward boot transition | PASS | [Ground inspection](../../evidence/phase41/optics/TalusSole.png). Last gravel at frame 226 and first mud at frame 241. [Alignment](../../evidence/phase41/threshold9/alignment.csv). |
| Visual inspection of each returning boot at the lip | NOT RUN | The return framing obscures the feet. Only contact records and location checks are available there. |
| Native cliff and coast appearance | FAIL | [Lodge](../../evidence/phase41/lodgeVista9/mark4.png), [lighthouse](../../evidence/phase41/lodgeVista9/mark7.png), [ford](../../evidence/phase41/pool09/ford.png). Foreground reflection streaks improved. Upper rock stretches, repetitive ripples and a sharply stepped shoreline persist. |
| Convincing forest and snow at all distances | FAIL | [Winter](../../evidence/phase41/winterD9/mountain.png) and [approach](../../evidence/phase41/lodgeVista9/road4.png). Cloned crown shapes and a sharp snow adhesion boundary remain. |
| Walking, driver and animal movement indistinguishable from live action | FAIL | [Walk](../../evidence/phase41/threshold9/play.mp4), [approaches](../../evidence/phase41/herd09/). Fabric, pose transitions and animation retain prototype motion. |
| Correctly identify every recorded surface | FAIL | [Listening notes](Listening.md). Nine of eleven identified. Stone and asphalt were confused. The reviewer had previous exposure. |
| Engine and perspective fully convincing | FAIL | [Matched level](../../evidence/phase41/audition/gain09/loudness.json). The diesel is clearer, but the steady tone and abrupt wind change remain. [Legacy comparison](../../evidence/phase41/synthetic9/play.mp4) is a mono control in two channels. |
| Human playtest, speaker and display latency | NOT RUN | The tests use captured gameplay, callback timing and independent AI reviewers. Owner acceptance remains open. |
