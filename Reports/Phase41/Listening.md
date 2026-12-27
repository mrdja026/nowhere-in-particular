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
