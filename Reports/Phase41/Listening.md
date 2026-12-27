# Fell · Independent listening and surface review

27 December 2026. One AI listener, aware of the variants. I reviewed exported Unity callback audio, rendered frames, source licences and contact logs. Listening used a 24 kHz stereo conversion. I matched whole-take loudness for the Talus and Moraine controls and used a common gain for each earlier pilot pair. Measurements use the original 48 kHz stereo PCM. Neither device latency nor a human playtest was measured.

## Talus · Windows Test e0584a4c

**The diesel, spatial pan and step timing pass this check. Surface identification still fails on two hard materials.** I listened to the actual player exports from seed 711. The earlier pilot reviews below explain the changes. The software timestamps describe the built-in audio tap. Across the seven filmed takes, the range of callback time minus wall time per take was 55–63 ms. The contact frames support comparisons at step scale, without proving sample-accurate frame alignment.

### Listen to the controls

- [Filtered diesel](../../evidence/phase41/audition/gain09/drive09.wav) and [older engine](../../evidence/phase41/audition/gain09/drivePrior9.wav) at matched loudness. Compare WAV seconds 1–8.5, 15–22.5 and 25–32.5. The [new](../../evidence/phase41/drive09/scenario.json) and [control](../../evidence/phase41/drivePrior9/scenario.json) launch records differ only in engine selection and UTC start. The tick at idle, clatter under load and a short pitch drop are easier to hear in the delivered track. The control sounds smoother, with a more persistent high whine. The diesel retains a low note at constant speed. Both mixes bring the rush of air forward abruptly on chase view. I heard no switch click.
- [Recorded lodge walk](../../evidence/phase41/audition/gain09/lodge09.wav) and [synthesis control](../../evidence/phase41/audition/stage09/synth09.wav). Compare WAV seconds 7–14.5, 15–22.5, 23–30.5 and 31–38.5. The synthetic version sounds like a series of blunt low taps under broad noise. The recorded one has a short crumble on gravel, a sticky wet pull in mud, then a dull, hollow double knock on boards. The door latch stands apart from the room tone. The bird call on the return is conspicuously similar twice.
- At [frames 226, 241 and 256](../../evidence/phase41/audition/ride09/lodge09.jpg) I see the toe reach the road edge on the last crunch and enter dark wet ground on the first squelch. This is step 15 at 10.731 s in the WAV. The visible boundary still has a hard outline. I see no obvious full-step audio lead. On return the feet are out of frame. [All 64 contacts](../../evidence/phase41/lodge09/contacts.csv) logged OK, with 29 gravel, 25 mud and 10 timber. The largest logged callback offset was 0.042 ms.
- [Contact sequence](../../evidence/phase41/contact09/live-mix.wav). I heard all eleven randomly ordered cards before reading the key, with one guess per category. [Saved guesses](../../evidence/phase41/audition/cues09/choices.json) and [key](../../evidence/phase41/audition/cues09/key.json) give **9/11**. I called [B, stone](../../evidence/phase41/audition/cues09/B.wav) asphalt and [G, asphalt](../../evidence/phase41/audition/cues09/G.wav) stone. G has a wet, pinched snap. B has a drier muted impact. [D, water](../../evidence/phase41/audition/cues09/D.wav) is unmistakable but light, almost poured. I had already heard some of the other materials in the game. This is a one-listener closed-set test. The [66 logged events](../../evidence/phase41/contact09/contacts.csv) cover six distinct clips for each ground type. Correct triggering alone did not establish perceptual separation.

### Stereo and weather

[Water turn](../../evidence/phase41/audition/stage09/turn09.wav) keeps a continuous low rush and nearer bubbling texture. I heard both sides come forward as the camera turned. The [actual heading log](../../evidence/phase41/turn09/sync.csv) now follows the turn. I measured channel RMS in four stationary intervals relative to the first rendered frame.

| Interval, s | Heading | L minus R, dB | Water relative to camera |
|---|---:|---:|---|
| 0.25–1.75 | 227.3° | −0.17 | Ahead |
| 4.25–5.75 | 317.3° | +6.06 | Left |
| 9.25–10.75 | 137.3° | −6.55 | Right |
| 15.25–16.75 | 47.3° | −0.08 | Behind |

The level changes track the view. In the final interval each channel is roughly 2.3 dB quieter than at the start. This test mixes stream and falls and cannot isolate either emitter or establish headphone localization.

I sampled [walking](../../evidence/phase41/audition/stage09/ramble09.wav) and [driving](../../evidence/phase41/audition/stage09/storm09.wav) at WAV seconds 3, 15, 27, 39, 51 and 63, for 4.5–5 s at each point. Rain adds a distinct wash and rattling patter. The steps remain audible through it. At 50.709 s the walking crunch gives way to a softer, shuffling snow sound, then gravel returns at 62.699 s. [All 138 plants](../../evidence/phase41/ramble09/contacts.csv) were OK with 115 gravel and 23 snow. I heard a rhythmic low pulse in the snow drive. Clear day, low sun and clear night are hard to tell apart by ear. The scripted sky changes are accelerated.

### Raw measurements

| Audio take | Frames | LUFS integrated | dBTP | Fixed listening gain |
|---|---:|---:|---:|---:|
| [Diesel](../../evidence/phase41/drive09/live-mix.wav) | 911 | −32.6 | −20.7 | +8.6 |
| [Prior](../../evidence/phase41/drivePrior9/live-mix.wav) | 912 | −32.1 | −18.5 | +8.1 |
| [Lodge](../../evidence/phase41/lodge09/live-mix.wav) | 1,203 | −29.9 | −8.2 | +5.9 |
| [Synthetic](../../evidence/phase41/synth09/live-mix.wav) | 1,202 | −37.3 | −20.6 | +13.3 |
| [Turn](../../evidence/phase41/turn09/live-mix.wav) | 488 | −32.2 | −17.8 | +8.2 |
| [Ramble](../../evidence/phase41/ramble09/live-mix.wav) | 2,056 | −29.5 | −7.6 | +5.5 |
| [Storm](../../evidence/phase41/storm09/live-mix.wav) | 2,043 | −31.8 | −16.1 | +7.8 |

Gains refer to the 48 kHz listening copies targeting −24 LUFS. The engine and lodge A/B used these gains in the listening tool at 24 kHz. For turn, ramble and storm the initial listens used fixed gains of 3, 1.8 and 2.4 times the original samples respectively. All eight 48 kHz stereo originals, including the contact sequence, had zero full-scale samples. The three sets of recorded steps total 268 OK events with no clip-name mismatch, adjacent duplicate or flagged late start. Synthetic walking emits no recorded-contact events by design.

The cabin line at 117.4 Hz measures −42.2 dB on the same FFT scale as Knoll2, a 2.6 dB reduction. The launch band from 2.2 to 6 kHz measures −50.20 dBFS versus −56.64 for the prior mix. The chase switch changes half-second broadband RMS by only +0.26 dB in the diesel version. The continuing wind jump is mainly a timbre change.

[Coverage and channel measurements](../../evidence/phase41/audition/scope09/summary.json) · [Band and position measurements](../../evidence/phase41/audition/ride09/audit.json) · [Primary gain and hashes](../../evidence/phase41/audition/gain09/loudness.json) · [Additional gain and hashes](../../evidence/phase41/audition/stage09/loudness.json). I rehashed the primary raw and matched files against the saved manifest. All eight Talus takes share the same build fingerprint. All results below this section are from earlier iterations.

Reproduce from the project root using fresh output names and [coverage.py](../../tools/phase41/audition/coverage.py), [cards.py](../../tools/phase41/audition/cards.py), [inspect_mix.py](../../tools/phase41/audition/inspect_mix.py) and [compare.py](../../tools/phase41/audition/compare.py). The card utility requires SoundFile. It draws a fresh permutation each time.

```
python -B tools/phase41/audition/coverage.py newScope lodge09 drive09 drivePrior9 contact09 turn09 ramble09 storm09 synth09
python -B tools/phase41/audition/cards.py contact09 newCards
python -B tools/phase41/audition/inspect_mix.py newRide phase41/drive09 phase41/drivePrior9 phase41/lodge09
python -B tools/phase41/audition/compare.py newMatch drive09 drivePrior9 lodge09 turn09 ramble09 storm09 synth09
```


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

**Keep the filtered diesel.** Compare [the original blend](../../evidence/phase41/audition/gain02/drivePrior.wav) and [the Moraine blend](../../evidence/phase41/audition/gain02/drive08.wav) at equal programme loudness. I listened at WAV seconds 1–8.5, 15–22.5 and 25–32.5. I hear a more credible idle tick and a rough, breathing pull in the new version. The old one sustains a smoother pitched whine. Filtered acceleration retains its mechanical attack with a little less high-frequency rasp than [the first diesel pilot](../../evidence/phase41/audition/gain01/motor03.wav). Once the truck holds speed, a steady low engine note remains and the hiss of moving air can dominate. The view change opens up that hiss too quickly. The half-second broadband RMS rises only 0.12 dB across the change, so the conspicuous difference sounds mostly tonal. I heard no isolated click or dropout.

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


## RidgeCopy · Extracted Windows Test e0584a4c

I replayed excerpts from two additional seeds, with [fixed gains to −24 LUFS](../../evidence/phase41/audition/copyGain/loudness.json). Both raw mixes had zero full-scale samples. The [timing log](../../evidence/phase41/audition/scopeCopy/summary.json) shows a 61.8 ms range of callback time minus wall time over the walk and 56.6 ms on the drive. These runs confirm the earlier findings at step scale.

- [Walk, seed 63817](../../evidence/phase41/audition/copyGain/listenA.wav), raw −29.9 LUFS and −7.9 dBTP. At 8–13, 15–20 and 31–36 s I heard the crunch turn to wet suction, the hollow timber knocks, then the return from mud to gravel. [All 66 plants](../../evidence/phase41/listenA/contacts.csv) logged OK with no adjacent clip repeats. Maximum logged callback offset was 0.042 ms. [Frame 238](../../evidence/phase41/audition/copyRide/listenA.jpg) shows the right foot crossing the sharp wet edge at the first squelch, step 15 at 10.797 s. The return view hides the feet.
- [Drive, seed 97531](../../evidence/phase41/audition/copyGain/listenB.wav), raw −32.6 LUFS and −20.4 dBTP. At 2–8, 15–21 and 25–31 s I heard a convincing rise and drop under load, a steady low cabin note and a sudden rush of air in chase view. I heard no click. The [strongest cabin line](../../evidence/phase41/audition/copyRide/audit.json) remains 117.4 Hz. The view changed at 18.091 s and the half-second RMS rose just 0.21 dB. The change in tone remains conspicuous despite similar levels.
