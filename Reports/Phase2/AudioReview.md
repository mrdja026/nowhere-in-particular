# Soundings · independent listening review

Reviewer /root/listen on 27 December 2026. I did not write the mixer, author the sounds or record these player runs. The reports cover local callback audio and the owner retains listening approval.

## Field and cockpit

I heard the low uneven idle, door thud, key and switch taps, intermittent dry sweeps and a particularly clear horn in [field02](../../evidence/phase2/field02/live-mix.wav) at 0–12 s. The horn stands out even against switch noise. A 370 Hz spectral maximum at 9–11 s agrees with the horn. The shutter is distinct near 46 s. The engine rises and drops on the wet gravel drive at 49–58 s, then the latch and change to exterior perspective are easy to hear. A wash of wet rolling sound sits below the engine.

**Revise the blades.** At 36–61 s the repetitive sweep stays conspicuously loud during the night rain, clear landmark visits, wet driving and walking. The visual state returns to clear without switching off the wipers. The original effect also bypasses the car's distance attenuation. This masks much of the difference between environments. Reduce the sweep by about 5–8 dB, apply listener distance to the exterior effect, and switch off the blades for the dry sightseeing portion of the test.

I listened to all of [views02](../../evidence/phase2/views02/live-mix.wav). The idle gives way to a softer motor as the camera moves away. Near the waterfall a sustained higher rush becomes prominent. The rapid changes of camera distance and location make individual biome differences hard to isolate. The field run includes a stronger viewpoint comparison, but weather, walking and the motor also change. The mixer author's [isolated checks](Sound.md) give additional context.

## Matched crossing

Both players used 301ad22e, seed 711, daylight, clear weather, cockpit, asphalt and the same 22 m/s driver limit. [Old mix](../../evidence/phase2/sound-dry/live-mix.wav) and [regional mix](../../evidence/phase2/sound-main/live-mix.wav) each reached route sample 683/689 without rescue. I listened to 0–6, 8–14, 27–33 and 46–58 seconds in both and 19–25 seconds in the new run. The joint pairs are easy to pick out at the ends of the bridge, with a quieter open span in the middle. The sea wash swells into the transition. On entering the bore, the motor gains an enclosed, hollow tail and body, then recedes quickly at the exit. In the original, throttle changes are audible but the surroundings are much less distinct.

**Prefer the regional mix for the test.** The idle has a more uneven pulse and the shift is easy to hear. Cruise is still a continuous pitched note. On the bridge, the most energetic 5 Hz bin remains at 195 Hz, but its share of non-DC spectral power drops from 40.35% to 9.13% across the interior span. The new mix is quieter overall. This is a comparison at the recorded levels, without independent gain matching.

| Three-second window | Matched mean speed, m/s | Previous RMS dBFS | Regional RMS dBFS |
| --- | ---: | ---: | ---: |
| Before deck | 21.26 / 21.27 | −29.27 | −34.52 |
| Mid-deck | 21.49 / 21.49 | −30.21 | −32.69 |
| After deck | 21.49 / 21.49 | −30.46 | −35.02 |
| Before tunnel | 20.85 / 20.85 | −27.38 | −33.49 |
| Mid-tunnel | 20.99 / 20.99 | −29.71 | −30.69 |
| After tunnel | 21.99 / 21.99 | −32.96 | −36.12 |

Regional mid-tunnel level rises 2.80 dB relative to the approach. The previous mix fell 2.33 dB. The same course also changes throttle and grade, so the difference between runs is more informative than the absolute levels.

## Measurement record

| Tap and SHA-256 audit | Seconds | RMS dBFS | Sample peak dBFS | Full-scale samples |
| --- | ---: | ---: | ---: | ---: |
| [Field](../../evidence/phase2/listen01/field02.json) | 61.376 | −31.19 | −8.44 | 0 |
| [Views](../../evidence/phase2/listen01/views02.json) | 10.997 | −33.39 | −8.43 | 0 |
| [Previous](../../evidence/phase2/listen01/sound-dry.json) | 67.413 | −29.15 | −15.17 | 0 |
| [Regional](../../evidence/phase2/listen02/sound-main.json) | 67.371 | −33.03 | −16.59 | 0 |

Run `python tools/phase2/listen.py listenFresh field02 views02 sound-dry sound-main` in the repository with NumPy installed, choosing an unused destination. The [script](../../tools/phase2/listen.py) measures unmodified mono 48 kHz signed 16-bit callback PCM. Spectra average power over consecutive 200 ms Hann windows. Three-second windows end 400 ms before entry, centre within each feature, or begin 400 ms after exit. Full-span spectral checks omit the 400 ms edges. Cumulative unscaled durations from [old](../../evidence/phase2/sound-dry/frames.csv) and [new](../../evidence/phase2/sound-main/frames.csv) traces are aligned to the recording ends. This estimates the crossing at 9.8–31.7 s and bore at 48.4–53.5 s, with some uncertainty from the final capture and separate render and audio clocks.

Listening excerpts were resampled via FFmpeg to mono 22.05 kHz without gain adjustment. These tests cannot establish final device latency, hardware dropouts, true peaks between samples or stereo localisation. The player duplicates one signal across output channels.

## Second listening pass · ea2349b5

**Keep the quieter blades.** I heard [field03](../../evidence/phase2/field03/live-mix.wav) from 0–12 s and 35 s to the end, plus all of [check03](../../evidence/phase2/check03/live-mix.wav). The horn still cuts through cleanly, with less competing scrape. Night rain has a continuous patter beneath a softer sweep. The wet gravel run now has a recognisable coarse rolling sound, the braking pitch falls, and the door thud leads into a closer exterior rumble. The scenic tap still changes from muted engine to a fuller rushing sound near the water.

The original and revised [comparison windows](../../evidence/phase2/listen03/recheck.json) use the same spectrum and sample methods above. From 37–39 s, with rain and blades active in both runs, power above 2 kHz relative to total fell from −9.87 to −11.98 dB. Full-band RMS fell only 0.50 dB. During wet gravel at 52–56 s that spectral ratio moved from −8.07 to −10.54 dB. The revised trial turns the wipers off for clear observations and leaves them off for wet gravel. This second comparison therefore combines a level change with a different control setting. The [night](../../evidence/phase2/field03/night.json) and [walking](../../evidence/phase2/field03/observation2.json) sidecars show the radio remained on. Static and changes in listener distance still make it difficult to identify individual biomes by sound alone. Turn the receiver off after testing it for any further ambience-only comparison.

[Field measurements](../../evidence/phase2/listen03/field03.json) cover 61.61 s at −31.56 dBFS RMS and −9.71 dBFS peak. [Scenic measurements](../../evidence/phase2/listen03/check03.json) cover 11.48 s at −33.60 dBFS RMS and −9.53 dBFS peak. Both had zero full-scale samples. The [field run](../../evidence/phase2/field03/checks.tsv) failed two lodge switch assertions. Its completed recording supports the listening findings only. The [scenic run](../../evidence/phase2/check03/checks.tsv) passed.

## Final ambience check · 25475fa8

I listened to 36.8–52.2 s of [field05](../../evidence/phase2/field05/live-mix.wav). The four walking captures show clear weather, wipers and radio off, and 14.1–14.3 m to the truck horizontally. The forest rush sounds broadest, the snow stop quieter and the desert air thinner. The coast has a soft swell. The difference between cabin and open air is easier to hear than the distinction between desert and coast. I could not confidently identify all four by ear alone.

Across the [forest](../../evidence/phase2/field05/observation0.json), [snow](../../evidence/phase2/field05/observation1.json), [desert](../../evidence/phase2/field05/observation2.json) and [coast](../../evidence/phase2/field05/observation3.json) visits, the share of energy above 2 kHz was −12.6, −21.5, −18.8 and −16.2 dB relative to total. These short estimates use 0.55–0.10 s before each sidecar write, aligned to the WAV end. The forest also has nearby falling water. The complete 61.888 s recording peaked at −9.55 dBFS with zero full-scale samples. Both earlier lodge assertions passed in the [new run](../../evidence/phase2/field05/checks.tsv).
