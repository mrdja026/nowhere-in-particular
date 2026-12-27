# Silver Inlet • independent audio review

**Reviewer** /root/audio1, 27 December 2026. The lead authored the player mixer. This review covers the initial standalone build. The owner retains the listening decision.

## Listening result

The engine reads as a motor at idle and accelerates convincingly for the first few seconds. A drop in pitch marks the automatic shift. After that the same narrow buzz dominates almost the entire drive. The low road wash is audible, but there is little sense of moving past a tree line or entering a tunnel. The *profile1* run ended at z = 353.621 m before the gravel loop. The driver sound needs a longer test on mixed surfaces.

In *first*, the horn separates clearly from a pronounced bed of static. The two quick horn calls have a recognisable paired tone. The latch thump is distinguishable from the light clicks. The repeating wiper sounds like a falling electronic whistle. Every small dashboard switch has a strikingly similar pitched tap. At the end of *first*, the weather and shutter make a succession of short broadband bursts which are hard to identify without the picture.

| Standalone mix | Duration | RMS dBFS | Peak dBFS | Full-scale samples | Dominant Hz |
|---|---:|---:|---:|---:|---:|
| [First interaction pass](../../evidence/phase1/first/live-mix.wav) | 19.627 s | −27.59 | −7.49 | 0 | 40.96 |
| [First driving profile](../../evidence/phase1/profile1/live-mix.wav) | 30.229 s | −27.67 | −16.73 | 0 | 175.79 |

There is comfortable sample headroom in both tests. The first second of each run peaks spectrally at 41 Hz, consistent with 820 rpm and three firing pulses per revolution. Consecutive one-second peaks during seconds 4–27 of the drive stay in the 172–177 Hz band. About 72–75% of energy in those windows sits below 300 Hz. The repeated switch clicks dominate at 732–736 Hz during seconds 10–12 of *first*. The horn dominates at 372 Hz in seconds 9 and 16.

## Recommendations to the lead

1. Reduce the sinusoidal wiper component by about 15–20 dB. Keep more of the irregular, filtered friction at the same cadence. Give the control mechanism a second quieter detent and vary its resonant pitch with the mechanism.
2. Lower the sustained engine by 3–5 dB at light load, preserve the rise under acceleration and expose more rolling sound. Add subtle uneven combustion and cabin resonance tied to load. Retain the calibrated driving physics.
3. Separate recurring blade and suspension triggers from manual control events so a new effect cannot cut off a horn. Lower radio static. Smooth cabin and listener-distance transitions to avoid a sudden step in the waveform.
4. The initial trial guarded surface updates with the developer-busy flag. Let the automatic drive obtain surface changes. Record at least the full 615 m route to verify the asphalt, branch and return by ear. A repeat should pass with no clipped samples and clearly distinguishable control feedback.

## Method and limitations

I listened to the complete original player captures as contiguous excerpts up to six seconds long, converted to 22.05 kHz mono with FFmpeg for review. I measured the unmodified 48 kHz mono signed 16-bit WAV files with the [PCM script](../../evidence/phase1/audio1/audit.py). It computes full-run and one-second sample peak, RMS, DC, full-scale count, largest first difference, and Hann-windowed FFT energy ratios. Run `python evidence/phase1/audio1/audit.py first profile1` from the repository root. [First results](../../evidence/phase1/audio1/first.json) and [drive results](../../evidence/phase1/audio1/profile1.json) include the file digests.

The recordings are taps inside the Unity audio callback. They do not establish hardware dropouts, final speaker level, spatial image or playback latency. Every channel receives the same sample. No external recordings or music were imported during this review. The observations do not constitute owner approval.

## Second interaction pass

I listened to all 22.848 seconds of [the second player capture](../../evidence/phase1/second/live-mix.wav) in four consecutive excerpts. **Prefer the second mix.** The previous descending whistle has given way to a short friction wash from the blades. The static is quieter during the first horn and radio sequence. The horn remains clearly audible both times. The revised switches have a more mechanical double tap, with varied pitches. The brightest wiper sweeps at 18–22 seconds still read a little like compressed air.

The [second full-rate PCM audit](../../evidence/phase1/audio1/second.json) measured −28.22 dBFS RMS, −8.25 dBFS sample peak and zero full-scale samples. The overall energy above 2 kHz relative to the total fell from −11.88 to −14.66 dB. These runs differ in duration, so their mix-wide figures are descriptive. In the three corresponding one-second windows starting at 10, 11 and 12 seconds, dominant frequencies changed from 735, 732 and 736 Hz to 470, 743 and 475 Hz. The horn windows still peak spectrally at 372 Hz. Source inspection also shows a 320 ms priority window for manual control events. There is no separate timing trace for every trigger, so this review cannot verify all possible overlaps.

## Full drive follow-up

The [second profile](../../evidence/phase1/profile2/live-mix.wav) reaches the end of the gravel loop and captures 51.648 s. I listened to the whole recording in contiguous excerpts. The opening acceleration is intact. Cruise sits farther back. At 4–5 s the RMS level drops from −28.63 dBFS in the first profile to −32.84 dBFS in the second. The 176 Hz engine peak remains, and the sustained character is still synthetic. A broader wash rises in the last third as the vehicle takes the gravel spur past the waterfall. The return onto the main road is less distinct. The [full recording](../../evidence/phase1/audio1/profile2.json) measures −30.97 dBFS RMS, −16.87 dBFS peak, with zero clipped samples.

| Approximate road segment | Seconds | RMS dBFS | Above 2 kHz dBFS |
|---|---:|---:|---:|
| Main road, z 332–383 | 28.70–32.47 | −33.37 | −61.36 |
| Gravel and waterfall, z 435–517 | 36.74–43.75 | −31.78 | −52.52 |
| Main road return, z 569–605 | 48.08–50.93 | −31.94 | −53.59 |

[Route analysis](../../evidence/phase1/audio1/route.py) estimates times from cumulative frame durations aligned at the end of the WAV. See [raw segment measurements](../../evidence/phase1/audio1/route.txt). Playback and render clocks may differ. Waterfall proximity and rolling sound change together, so the audible difference cannot be attributed to tyres alone. A future single-variable route comparison should mute the water layer for one pass. The softer revised mix is preferable for this test slice.
