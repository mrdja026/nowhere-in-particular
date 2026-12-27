# Fell · Independent listening and surface review

27 December 2026. One AI listener, aware of the variants. I reviewed exported Unity callback audio, rendered frames, source licences and contact logs. Listening used a 24 kHz stereo conversion with identical gain within each pair. Measurements use the original 48 kHz stereo PCM. Neither device latency nor a human playtest was measured.

## Knoll2 engine comparison

**Keep the recorded diesel and soften the sustained tone.** In [motor03](../../evidence/phase41/motor03/live-mix.wav) the irregular ticking at idle turns into a short rasp as the truck pulls away. In [older03](../../evidence/phase41/older03/live-mix.wav) I hear a lower, smoother swell that suggests an electric motor. At cruising speed the diesel picks up a persistent low hum. There is also a thin rushing sound on acceleration that competes with the tyres. Listen at 1–8.8 s and 15–22.8 s in each file. The change to chase view brings the grit and wind forward abruptly. I heard no click there. I also heard a recurring hiss over the engine in the later chase view at 25–31 s.

Both players used seed 711, the 32 s passage, 1080p, dry weather and a cockpit-to-chase change halfway through. Compare [diesel settings](../../evidence/phase41/motor03/scenario.json) and [control settings](../../evidence/phase41/older03/scenario.json). Both runs completed. The route follows live physics and the callback clocks differ slightly.

| Measurement | Earlier engine | Diesel |
|---|---:|---:|
| Peak sample, dBFS | −18.47 | −19.61 |
| Full-scale samples | 0 | 0 |
| Launch RMS, first 3.5 s, dBFS | −30.98 | −31.83 |
| Launch 2.2–6 kHz, dBFS | −56.58 | −48.55 |
| Cab RMS, seconds 10–15, dBFS | −35.48 | −34.10 |
| Cab 35–180 Hz, dBFS | −40.06 | −35.32 |
| Strongest cabin line, WAV seconds 11–16 | 92.0 Hz | 117.4 Hz |
| Stereo RMS change across view switch, half-second windows | +0.09 dB | +0.24 dB |

The control and diesel spectral peaks in the five-second cabin slice were −49.9 and −39.6 dB on the same Hann-window scale. Both pull and lift source loops have a clear 60 Hz peak before variable-speed playback. The prominent low component can therefore persist while the speed holds. These are mixed signals and tyre, air and transmission sounds overlap. The log establishes amplitude headroom in the capture. It cannot rule out distortion earlier in the signal chain.

I recommended leaving idle alone, attenuating the upper frequencies of the recorded pull and lift by a few decibels, and reducing the bass of those layers under light throttle. Avoid smoothing the ignition, shift and engine-stop cues. The launch sounded distinctly better with the recordings even before filtering.

## Mud and boot placement

**Improved onset with a visible hard boundary.** Compare the [Alder contact strip](../../evidence/phase41/audition/listen01/lodge07.jpg) and [Press contact strip](../../evidence/phase41/audition/listen01/stride01.jpg). The first wet pull in [Alder](../../evidence/phase4/lodge07/live-mix.wav) at 9.472 s coincides with the thirteenth plant. The toe remains visibly on the light gravel. The last gravel step in [Press](../../evidence/phase41/stride01/live-mix.wav) at 10.176 s straddles the texture boundary. The next step, the fifteenth, makes its wet sound at 10.731 s with the boot on dark ground. Listen at 7–13 s, then at 31–36 s for the return. The sharp change from suction to gravel is audible on the return, but the camera faces the truck and hides the feet. There are 65 and 66 logged plants respectively, all marked OK. Clip logs and synchronized pictures are consistent with the improvement. The transition between the two materials still looks like a cut edge. The editor and walking runs cannot establish universal contact accuracy.

## Provenance and reproduction

I checked [Joseph SARDIN's truck](https://bigsoundbank.com/truck-engine-s1145.html), [small accelerations](https://bigsoundbank.com/truck-engine-small-accelerations-s1146.html) and [provider terms](https://bigsoundbank.com/licenses.html). Both individual pages mark the Iveco Daily diesel sounds CC0. The two full FLACs and packed runtime bank match the three SHA-256 entries in the [source manifest](../../evidence/phase41/motor/register.json). [Source preparation and controls](Motor.md) describe the edits.

[Independent measurements](../../evidence/phase41/audition/listen01/audit.json) include source peaks, WAV hashes, contact positions, closest image frame by callback clock, sample counts and spectral bands. Run [inspect_mix.py](../../tools/phase41/audition/inspect_mix.py) from the project root with a fresh result name. It requires NumPy and Pillow. Band RMS uses a channel average, half-second Hann windows and window-power correction. File peaks and overall RMS use both channels. Windows are relative to the first recorded frame unless labelled WAV time.

```
python -B tools/phase41/audition/inspect_mix.py fresh01 phase4/lodge07 phase41/stride01 phase41/motor03 phase41/older03
```


## Moraine · Real-time player recheck

**Keep the filtered diesel.** Compare [the original blend](../../evidence/phase41/audition/gain02/drivePrior.wav) and [the delivered blend](../../evidence/phase41/audition/gain02/drive08.wav) at equal programme loudness. I listened at WAV seconds 1–8.5, 15–22.5 and 25–32.5. I hear a more credible idle tick and a rough, breathing pull in the new version. The old one sustains a smoother pitched whine. Filtered acceleration retains its mechanical attack with a little less high-frequency rasp than [the first diesel pilot](../../evidence/phase41/audition/gain01/motor03.wav). Once the truck holds speed, a steady low engine note remains and the hiss of moving air can dominate. The view change opens up that hiss too quickly. The half-second broadband RMS rises only 0.12 dB across the change, so the conspicuous difference sounds mostly tonal. I heard no isolated click or dropout.

The [new](../../evidence/phase41/drive08/scenario.json) and [control](../../evidence/phase41/drivePrior/scenario.json) scenario files differ only in launch time and the oldMotor switch. Both cover the same 32-second drive from rest through the surface change. [907 frames](../../evidence/phase41/drive08/checks.tsv) and [904 frames](../../evidence/phase41/drivePrior/checks.tsv) passed the live playback tests. Rendered frames and audio callback times vary slightly.

| Original file | LUFS integrated | dBTP | Launch 2.2–6 kHz, dBFS | Strongest cruising line | Relative line level |
|---|---:|---:|---:|---:|---:|
| [Moraine prior](../../evidence/phase41/drivePrior/live-mix.wav) | −32.1 | −18.1 | −56.43 | 92.0 Hz | −50.1 dB |
| [Knoll2 first diesel](../../evidence/phase41/motor03/live-mix.wav) | −31.5 | −19.6 | −48.55 | 117.4 Hz | −39.6 dB |
| [Moraine filtered diesel](../../evidence/phase41/drive08/live-mix.wav) | −32.6 | −20.4 | −50.21 | 117.4 Hz | −42.0 dB |
| [Moraine lodge](../../evidence/phase41/lodge08/live-mix.wav) | −29.9 | −7.6 | — | — | — |

The 117.4 Hz cabin line fell 2.4 dB and launch-band energy fell 1.66 dB between diesel versions. The line is still the strongest in the cabin. These values come from the raw files, before the separate listening gains. No full-scale sample occurred in any of these four WAVs.

**Moraine walking.** In the [matched lodge walk](../../evidence/phase41/audition/gain02/lodge08.wav), listen at 7–14.5 s, 15–22.5 s and 30–37.5 s. Light crunch gives way to wet suction, then a much duller double knock and an audible room change at the porch. On the way back, the lighter gravel sound returns. All 66 [plants](../../evidence/phase41/lodge08/contacts.csv) have OK status. The largest logged callback offset is 0.042 ms. This measures software timing only. The first wet sound is at 10.411 s on plant 14, with the [left toe entering the wet patch](../../evidence/phase41/lodge08/motion/00224.jpg). The [adjacent frames](../../evidence/phase41/audition/verified/lodge08.jpg) show no obvious whole-step lead. The visually sharp material boundary persists, and the return camera still hides the feet.

[Inspection results](../../evidence/phase41/audition/verified/audit.json) · [Moraine loudness](../../evidence/phase41/audition/gain02/loudness.json) · [Earlier takes](../../evidence/phase41/audition/gain01/loudness.json). [compare.py](../../tools/phase41/audition/compare.py) uses FFmpeg ebur128 on the full raw WAV, then adds a constant gain targeting −24 LUFS with a −1 dBTP ceiling. The gain remains fixed through the entire take. No compression or limiting. Reproduce with fresh result names.

```
python -B tools/phase41/audition/inspect_mix.py fresh02 phase41/drive08 phase41/drivePrior phase41/lodge08
python -B tools/phase41/audition/compare.py gain03 drive08 drivePrior lodge08
```
