# Rime · independent listening review

Reviewer `/root/listen3`, 27 December 2026. I did not author these sounds, the engine or the test scenes. These checks cover the player callback before the system mixer. The player sends one mono signal to each channel. This cannot establish directional listening, output-device comfort or owner acceptance.

## First listening pass

**High priority · walking cadence and level.** The snow walk produces a loud burst of rattling impacts at 1.43–1.83 s. A similar burst near 7.5 s in the wildlife trial masks an animal alarm. Both are implausibly rapid. The [snow scenario](../../Test/Assets/Lab/DepthTrial.cs) in Cirrus moved the walker 34 mm each render frame. The recorded eight contacts in that short period cannot establish the normal player cadence. Recheck at a measured walking speed against real audio time. Reduce the initial crunch and soften the second impact around 78 ms. I sent these findings before the next build.

**Medium priority · wildlife timbre.** I could distinguish the descending, slightly wavering whistles around 4.5–7 s, the short rounded bark at 1.5 s and the double thump at 3 s in the wildlife trial. The pitched bark rises like a synthesizer sweep. The gull has a convincing shape but the repeated phrase is very regular, especially during dense staging. Vary the interval, pitch and end of the phrase. Reserve a slightly rougher attack for the deer. A hare's tap could be mistaken for a switch. The denser grouping is deliberately induced.

**Medium priority · motor and weather.** The first accelerated circuit starts with an uneven low idle, a rising buzz, paired thumps and faint bird calls. Cruise still holds a conspicuous pitch, also audible in [Phase 2](../../evidence/phase2/sound-main/live-mix.wav) at 0–12 and 46–58 s. The older [Phase 2 switch exercise](../../evidence/phase2/field02/live-mix.wav) has much louder sweeps at 36–45 s than the isolated Rime glass run. I heard regular swishes and a lower hum in the latter, with no harsh peak. In the 3× circuit the sweeps almost merge into a rhythmic rasp. Road speed, environment and clock differ, so use a real-time paired drive before deciding the engine mix. The short views recording moves quickly among locations, revealing a broad watery rush and softer motor at distance. It cannot establish whether each biome is recognizable by sound alone.

## Measurements and listening windows

I decoded the local WAVs for listening at 16 kHz, retaining their original level. I measured the original mono 48 kHz signed 16-bit PCM after dividing each sample by 32768. RMS is 10 log10 of mean square, peak is 20 log10 of maximum absolute value. No samples reached ±32767 counts or higher in magnitude. This checks stored sample peaks only. The circuit tap stopped at 130 s, before the drive ended.

| Callback | Fingerprint | Seconds | RMS dBFS | Peak dBFS | Heard, seconds |
|---|---|---:|---:|---:|---|
| [Snow walk](../../evidence/phase3/snow03/live-mix.wav) | 80f4db15 | 9.387 | −30.69 | −9.59 | All |
| [Wildlife](../../evidence/phase3/roe03/live-mix.wav) | 80f4db15 | 8.448 | −32.57 | −13.45 | All |
| [Glass](../../evidence/phase3/pane02/live-mix.wav) | b01fcb0a | 5.269 | −32.25 | −19.37 | All |
| [First circuit](../../evidence/phase3/loop02/live-mix.wav) | b01fcb0a | 130.000 | −34.22 | −17.64 | 0–11, 42–50, 90–96, 100–110, 120–130 |
| [Views](../../evidence/phase3/look03/live-mix.wav) | 80f4db15 | 10.987 | −34.55 | −10.54 | All |
| [Phase 2 regional mix](../../evidence/phase2/sound-main/live-mix.wav) | 301ad22e | 67.371 | −33.03 | −16.59 | 0–12, 46–58 |
| [Cockpit and wet gravel](../../evidence/phase3/hand03/live-mix.wav) | 80f4db15 | 64.405 | −31.68 | −9.72 | 0–12, 20–26, 35–64.405 |

**Medium priority · rain balance.** The field recording has clear switch clicks, a more substantial door thud, and an easily distinguished horn at about 10 and 22 s. Shorter swishes no longer dominate the whole recording. At 52–64 s a dense, rattling low-mid patter masks much of the motor and continues through the last door action. Try 4 dB less patter and a less abrupt attack. The compressed lodge walk also produces a very brief sharp burst. Recheck the dry and wet surface cadence using a real-time walk.

## Independent re-review · Spindrift 6eda0921

I listened through [old04](../../evidence/phase3/old04/live-mix.wav) and [tune04](../../evidence/phase3/tune04/live-mix.wav) in alternating segments. I also listened through [snow04](../../evidence/phase3/snow04/live-mix.wav), [pane04](../../evidence/phase3/pane04/live-mix.wav) and the earlier [roe03](../../evidence/phase3/roe03/live-mix.wav) again. The paired players used the same build, 711, 1600 × 900 and the real-time [listen sequence](../../Test/Assets/Lab/Reel.cs). The [old cue sheet](../../evidence/phase3/old04/cue.csv) and [new cue sheet](../../evidence/phase3/tune04/cue.csv) differ by up to 43 ms. I used each tap's own clock for measurements. The old switch changes the regional mixer. Both players use the revised step effect and wildlife system.

**Keep the revised mix for Test.** The most important correction is audible in snow04. I hear distinct boot contacts with quiet gaps instead of the burst in snow03. The peak fell by 4.94 dB across these two recordings, which also have different durations. The paired walking clips both log 16 stamps around a 3.25 s movement interval. At 3.4 m/s it sounds like a brisk jog. The regular, hard-edged double impacts could use more variation. The high-priority timing failure is resolved for this real-time exercise. The separate accelerated wildlife exercise cannot prove walking cadence.

In the paired departure the engine still climbs and changes pitch, but the sustained buzz recedes and the paired deck knocks remain clear. A strong swell briefly obscures the engine, particularly around 22–24 s. **Medium priority** for a longer coastal drive. Consider bringing down the cabin surf send a little if it masks the engine there as well. In 0.2 s Hann windows the strongest 5 Hz bin between 80 and 500 Hz moved from 185 Hz to 190 Hz. Its share of total non-DC spectral energy dropped from −15.26 to −17.77 dB. That supports the reduced prominence of a single pitched component. This sequence measures departure and acceleration, with no sustained tunnel comparison.

After the bridge I hear irregular bubbles within the rush at the falls. The previous wash was smoother and less specific. A gusty, granular hiss now distinguishes the quiet sand section from the fuller rhythm of the surf. The rain still has a dense rattling quality. It sits more comfortably under the blade noise than before. In pane04 the two groups of sweeps sound clear without harsh peaks. I would use the ice chapter in tune04 for timing because the comparison trial controls its own simulation clock.

**Medium priority for wildlife character.** The roe alarm near 15.5 s is easy to hear but retains a short, rising electronic quality. The older hare and gull findings remain open. Neither was isolated again in these four captures.

| Chapter, excluding 0.25 s from each end | Old RMS dBFS | Revised RMS dBFS |
|---|---:|---:|
| Walk | −30.54 | −30.97 |
| Snow | −34.79 | −35.54 |
| Ice | −31.83 | −32.51 |
| Rain | −31.28 | −32.14 |
| Roe | −35.16 | −35.63 |
| Bridge | −30.06 | −29.58 |
| Falls | −34.03 | −36.55 |
| Sand | −48.75 | −45.84 |
| Surf | −35.72 | −31.95 |
| Lights | −36.23 | −36.76 |

I used the chapter durations in Reel.cs to exclude setup between scenes. Whole-file values below include those transitions. Neither listening nor measurement used individual level normalization. The matched full recordings differ by 0.10 dB RMS.

| Recording | Seconds | RMS dBFS | Peak dBFS | Full-scale samples |
|---|---:|---:|---:|---:|
| old04 | 45.013 | −32.47 | −12.66 | 0 |
| tune04 | 45.035 | −32.37 | −12.90 | 0 |
| snow04 | 10.773 | −31.99 | −14.53 | 0 |
| pane04 | 7.211 | −33.02 | −19.75 | 0 |

The listening conclusions apply to these exact builds and windows. Different devices, spatial playback, extended comfort and owner acceptance remain untested.

## Final listening check · Firth 28cb9451

**Keep Firth for Test.** I compared the walk, roe and bridge chapters in [tune07](../../evidence/phase3/tune07/live-mix.wav) and [tune04](../../evidence/phase3/tune04/live-mix.wav) using their respective [Firth](../../evidence/phase3/tune07/cue.csv) and [Spindrift](../../evidence/phase3/tune04/cue.csv) cue times. The swell still comes forward at 22–24 s, but I can follow the motor more easily through it. Both deck knocks remain distinct. Bridge RMS is almost unchanged at −29.60 versus −29.58 dBFS. The roe alarm near 15.55 s has lost the electronic upward sweep. Its shorter, rougher attack still sounds much like a knock in isolation. Both walks registered 16 stamps, with individual impacts clearly separated. The brisk, regular jogging cadence remains. Firth’s complete 45.12 s tap measured −32.41 dBFS RMS, −14.43 dBFS peak and zero full-scale samples. This check covers the three passages above for listening and the whole recording for levels.

## Headland e80893c5 · delivery check

**PASS for the film edit and callback spot check.** I heard all 26 seconds of [Rime field notes](../../evidence/phase3/screen08/Rime-field-notes.mp4) and checked [the source tap](../../evidence/phase3/tune08/live-mix.wav) at 1.25–5.55, 10.28–16.78 and 17.36–25.36 s against its [cue sheet](../../evidence/phase3/tune08/cue.csv). Footsteps remain fast and distinct. The sharp sound near 13.7 s in the film is the roe alarm in the original take. The engine gives way abruptly to rushing water at 19 s, then to softer wind at 22 s. Both changes fit the scene cuts. I heard no splice click or disruptive dropout across the seven joins. The [edit record](../../evidence/phase3/screen08/edit.json) matches both file hashes and lists 12.5 ms fades with 10.7 ms of padding at the end of the walk. The full tap measured −32.47 dBFS RMS and −13.42 dBFS peak. The decoded mono film soundtrack measured −33.03 and −13.44 dBFS respectively. Neither reached full scale. Audio and picture come from separate takes matched by chapter. This check does not certify frame-exact foot or blade synchronization.
