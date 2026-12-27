# FieldSteps · source and listening record

**PASS for source preparation and Unity import.** The [asset register](../../tools/phase4/foley/contacts.json) identifies all 86 different recorded walking contacts, including source member, original and output SHA-256, acquisition time, author, edits, runtime path and level. [Notices](../../tools/phase4/foley/NOTICE.txt) give voluntary credit. The [Spruce build log](../../evidence/phase4/Spruce/build.log) reports 86 AudioImporter entries. The [Test mixer](../../Test/Assets/Lab/FieldSteps.cs) loads the bank by surface and shuffles without immediate reuse. The build operator and independent listener must separately establish player playback, recognition and synchronization. These listening reels are source checks only.

## Sources inspected on 27 December 2026

* [Nox_Sound_Design](https://nox-sound-design.itch.io/essentials-series-sfx-nox-sound) describes outdoor recordings. The [author listing captured locally](../../evidence/phase4/foley/nox04/license.txt) and the root Essentials_Series_README.pdf in the [free archive](../../evidence/phase4/foley/nox04/Essentials_Series_NOX_SOUND.zip) both state CC0. [Archive inventory and digest](../../evidence/phase4/foley/nox04/archive.json). Used only individual Walk files. No runs, jumps, voices, or pitch variants. The exact footwear was unspecified. Contacts sound shod with a separate heel and scuff on several surfaces.
* [Lisework](https://freesound.org/people/Lisework/sounds/402801/) recorded a moderate walk on asphalt with treetop wind. [FSD50K](https://doi.org/10.5281/zenodo.4060432) distributes that recording in mono. Fetched the indexed [WAV](../../evidence/phase4/foley/road01/402801.wav) only and verified its ZIP CRC and [CC0 1.0 metadata](../../evidence/phase4/foley/road01/source.json) against the creator page. This is a published dataset member, distinct from the original stereo upload. No Freesound account or preview. The SHA-256 in the register refers to the acquired WAV. Eight disjoint intervals are separate contacts from one continuous take. The shoe type and left/right identity were unspecified. Runtime pan represents the game foot.
* Rejected the [T-Studio option](https://tnosite.com/en/footsteps-sound-effects-3/) in favor of more explicit field provenance and unrestricted CC0 terms. [Frigus_XIII](https://freesound.org/people/Frigus_XIII/sounds/456428/) had boots on a concrete-tagged road but required login for originals. These are study links only.

## Listening decisions

| Edited solo reels | Count | Listening observations |
|---|---:|---|
| [Asphalt](../../evidence/phase4/foley/cut04/asphalt.wav) | 8 | Short rounded clicks and taps. Wind attenuated. Less body than the Nox recordings. |
| [Gravel](../../evidence/phase4/foley/cut04/gravel.wav) | 8 | Distinct displaced stones. Rejected take 01 for 177 ms delayed main attack and Iceland wet gravel for a broader splash. |
| [Dirt](../../evidence/phase4/foley/cut04/dirt.wav) | 8 | Compact thumps with a little grit. |
| [Grass](../../evidence/phase4/foley/cut04/grass.wav) | 8 | Soft brushing after the strike. Excluded a late pop in take 03. |
| [Leaves](../../evidence/phase4/foley/cut04/leaves.wav) | 6 | Crisp, papery trailing crackle. All six available walks used. |
| [Stone](../../evidence/phase4/foley/cut04/stone.wav) | 8 | Blunt dry impacts, some overlap with wood. |
| [Mud](../../evidence/phase4/foley/cut04/mud.wav) | 8 | Clinging suction after the initial thud. |
| [Snow](../../evidence/phase4/foley/cut04/snow.wav) | 8 | Powdery compression preferred to hard snow that sounded close to gravel. |
| [Timber](../../evidence/phase4/foley/cut04/timber.wav) | 8 | Hollow resonant knocks with varying heel-to-toe envelopes. |
| [Water](../../evidence/phase4/foley/cut04/water.wav) | 8 | V1 small splashes have little boot weight. V2 took up to 1.17 seconds with much deeper sloshes. |
| [Sand](../../evidence/phase4/foley/cut04/sand.wav) | 8 | Coarse dragging grains, occasionally close to soft snow. |

The [audition measurements](../../evidence/phase4/foley/study01/measurements.json) list duration, first active millisecond, stronger attack, peak time, last activity, peak dBFS and unweighted energy relative to 250 ms. Compared the [initial asphalt cut](../../evidence/phase4/foley/cut01/asphalt.wav) to [smoothed attenuation](../../evidence/phase4/foley/cut02/asphalt.wav) and the final softer low cut. The initial version had a slightly watery metallic sound. Gentler attenuation preserved more grit but some wind remains audible. These variants differ offline with equal runtime cost.

## Verification and reproduction

[Offline check](../../evidence/phase4/foley/cut04/check.txt) covers hashes, count, format, PCM import and clipping. The WAVs occupy 3,600,658 bytes before Unity import and last 239–714 ms. All use 48 kHz mono PCM16 with PCM decompression on load. A 40 Hz high pass, short fades and trim precede gain correction towards −26 dB using K-weighted energy referred to 250 ms. Results span −27.74 to −26.20 dB and peak at −3.25 dBFS. This is a contact comparison metric, not programme loudness. The 1 ms frame crossing one eighth of maximum RMS occurs 0–14 ms into each file. Mixer start telemetry excludes this attack interval and device latency.

[Acquisition](../../tools/phase4/foley/obtain.py) uses the public anonymous no-payment option. nox01 checked the form, nox02 returned an error with a surplus field and nox03 identified the official CDN before nox04 succeeded. [Asphalt acquisition](../../tools/phase4/foley/asphalt.py) reads one CC0 member from the public archive. The [audition script](../../tools/phase4/foley/audition.py) and [editor](../../tools/phase4/foley/prepare.py) read the verified local sources. Run from the nested root with a fresh run name, for example

    python -B tools/phase4/foley/prepare.py review01
    python -B tools/phase4/foley/check.py

The first command writes only a new evidence bank. The second checks installed files. Installation requires an absent destination and was completed once in cut04. No personal data or earlier evidence was used for output.
