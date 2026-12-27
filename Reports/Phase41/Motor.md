# Phase 4.1 · Diesel engine recordings

27 December 2026. Test only. Author's source and offline listening report. Independent listening in the player remains necessary.

## Rights, sources and tradeoffs

Joseph SARDIN recorded both the [Iveco Daily 3.0 truck engine](https://bigsoundbank.com/truck-engine-s1145.html) and its [small accelerations](https://bigsoundbank.com/truck-engine-small-accelerations-s1146.html). Both free lossless downloads use [CC0 1.0 Universal](https://bigsoundbank.com/licenses.html). Attribution is voluntary. The Phase 4 [notice](../../tools/phase4/field/NOTICE.txt) already credits Joseph SARDIN and BigSoundBank. [First item](../../evidence/phase41/motor/1145.html), [second item](../../evidence/phase41/motor/1146.html), [licence snapshot](../../evidence/phase41/motor/license.html), [full manifest with access dates, URLs, edits, source and runtime hashes](../../evidence/phase41/motor/register.json). The [idle source](../../evidence/phase41/motor/1145.flac) and [rev source](../../evidence/phase41/motor/1146.flac) are mono 48 kHz.

I auditioned the [existing Nox recordings](../../evidence/phase41/motor/study_nox.wav) alongside [the new takes](../../evidence/phase41/motor/study.wav). The existing 2,000 rpm rear recording has a strong sustained tone and the 1,000 rpm front has prominent clatter. The new truck gives a clearer continuous idle and transient detail across one vehicle. I also checked [Chippy569's CC0 full-load dyno recording](https://freesound.org/people/Chippy569/sounds/162510/). Its original requires an account, so I excluded it. No Freesound previews, generated SFX or music were used. A real accelerating recording was available, so there was no need to synthesize a supplemental effect.

## Reproduction

From the project root run [collect.py](../../tools/phase41/motor/collect.py) with requests and Beautiful Soup for the public lossless files, then [prepare.py](../../tools/phase41/motor/prepare.py) with NumPy, SciPy and SoundFile. The latter checks hashes, reads both FLACs and writes [Clatter.bytes](../../Test/Assets/Resources/Engine41/Clatter.bytes). The 1,991,486-byte Unity TextAsset carries an E411 header, three little-endian sample counts and signed mono PCM16 at 48 kHz. [EngineBed.cs](../../Test/Assets/Lab/EngineBed.cs) copies it into a looping bank and unloads the TextAsset. No audio importer, background decoding or scene queries in the sample path.

- Idle uses a waveform-matched overlap and lasts 14.494 s.
- Pull and lift use separate rising and falling portions of the second take. An estimated firing clock tracks the 34–83 Hz region. The low part is resampled by engine order to an 800-sample cycle. Crossfades span four cycles. The first [full-band experiment](../../evidence/phase41/motor/firstorder.wav) produced recurring pitch sweeps in the mechanical noise. The [selected version](../../evidence/phase41/motor/solo.wav) keeps the high mechanical texture at source speed during offline processing, suppresses a resonance near 684 Hz and excludes conspicuous transients. Pull lasts 2.267 s, lift 3.983 s at 1,800 rpm.
- At playback, filtered rpm drives fractional sample cursors and a smooth transition from idle. Filtered throttle and its lag emphasize pull or lift. The original combustion DSP contributes at 55% and prior Nox engine layers at 46%. The new stream enters the cabin and tunnel processing with the motor. The original mix remains available through `-motor original`. The legacy solo bypasses the new layer.

## Controlled check

Run `pwsh -NoProfile -File tools/phase41/motor/probe.ps1 freshRunName` with a new folder name. This [harness](../../tools/phase41/motor/probe.ps1) reuses the Phase 4 field probe for an eight-second idle, acceleration, gear change and lift. It compiles the C# mixer, supplies file-backed resource stubs and drives the new call site in the harness if absent at integration time.

| Warm run | Time to render 8 s | Managed allocations | RMS | Peak |
|---|---:|---:|---:|---:|
| [Prior](../../evidence/phase41/motor/dyno01/1-matched.wav) | 52.250 ms | 0 B | −31.42 dBFS | −17.76 dBFS |
| [Diesel](../../evidence/phase41/motor/dyno01/4-matched.wav) | 57.952 ms | 0 B | −32.20 dBFS | −18.66 dBFS |

[Timing](../../evidence/phase41/motor/dyno01/cost.txt) and [unmatched levels](../../evidence/phase41/motor/dyno01/metrics.txt). Matched listening examples are downsampled mono. Raw 48 kHz stereo [control](../../evidence/phase41/motor/dyno01/1.wav) and [new version](../../evidence/phase41/motor/dyno01/4.wav) retain original levels. **PASS** for this offline check with no clipping or visible seam spikes. I heard a distinct pulsing idle and less continuous low drone. Acceleration is brighter, and the pitch falls audibly at the shift. A sustained note remains on lift. The short bands can repeat on extended constant throttle, and the truck's short acceleration and release takes do not establish measured wheel load, actual fuel cut or a full dyno recording. This test excludes device and Unity overhead.
