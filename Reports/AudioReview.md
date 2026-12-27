# Independent audio review · Phase 0

Reviewer **/root/audio_review**, 27 December 2026 local date. The lead authored [MotorSound.cs](../Test/Assets/Lab/MotorSound.cs). This review covers D055 and radio feasibility under D056. Owner listening approval remains open.

## Evidence and limits

I listened to the complete [trial sweep](../evidence/phase0/trial/motor.wav) and measured the PCM samples independently. This 12-second mono file exercises the actual Voice.Next mixer offline at 48 kHz. Its 576,000 signed 16-bit samples have SHA-256 file digest f87badb61a0dcc94e5914f43af62e14b83bd369d3b78561b23d3517dd7635b94. The recording establishes a repeatable synthesis baseline. It leaves in-player callback continuity, speaker level, cabin filtering, listener distance and interactive gear changes untested.

**Peak −9.53 dBFS, RMS −21.58 dBFS, zero full-scale samples.** The low engine note rises clearly under load. A sudden wash of noise at six seconds masks much of the difference between gravel, rain and radio.

| Seconds | Input | RMS dBFS | Dominant frequency | Energy above 2 kHz relative to total |
|---|---|---:|---:|---:|
| 0–2 | Idle at 830 rpm | −25.49 | 41.5 Hz | −27.20 dB |
| 2–4 | Initial acceleration | −20.51 | 73.0 Hz | −23.51 dB |
| 4–6 | Continued acceleration | −20.25 | 125.5 Hz | −19.21 dB |
| 6–8 | Gravel, steady 3,130 rpm | −22.54 | 156.5 Hz | −8.17 dB |
| 8–10 | Add rain | −21.26 | 156.5 Hz | −6.47 dB |
| 10–12 | Add radio | −21.24 | 156.5 Hz | −5.62 dB |

Measurement recipe uses Python wave and NumPy. Divide signed samples by 32,768, take 20 log10 of absolute peak or RMS, and divide each two-second block into 0.5 Hz bins with a Hann-windowed real FFT. Sum squared bin magnitudes for each energy ratio and report 10 log10 of the ratio. No loudness weighting or true-peak oversampling was applied.

## Findings and recommended iteration

| Severity | Observation | Action and test |
|---|---|---|
| High | Gravel, rain and radio share one noise stream. Rain sounds like a louder tyre bed. Radio adds faint hiss and changes RMS by only 0.014 dB before rounding. | Separate the sources. Try discrete roof taps and a short filtered tuning or relay cue. In the repeat sweep, identify both rain onset at 8 s and radio onset at 10 s by ear. |
| Medium | Idle is strikingly regular. 67.3% of its power lies in three bins centred on 41.5 Hz. Small speakers may lose the cue. | Add modest cylinder-to-cylinder variation and a filtered mechanical layer. Check pitch still follows three firing events per revolution and preserve peak headroom. |
| Medium | Gravel onset is abrupt. The 6 s boundary also reduces torque, so the RMS change conflates two variables. | Smooth controls over tens of milliseconds and repeat a surface toggle at constant load. Vary impact density with speed and use independent tyre material cues for snow or mud. |
| Medium | A mono render and scripted acceleration cannot establish positional sound or driveline realism. | Capture a player pass inside and outside the cabin with throttle lift, one shift and a rough bridge joint. Review suspension, transmission and distance separately. |

## Reference checks

The two catalogue pages below were inspected on 27 December 2026 and both list Creative Commons Zero. Their recording descriptions and formats informed the comparison. The source recordings were neither auditioned nor distributed. No third-party audio, adaptations or music entered the reviewer’s work.

* [qubodup, Truck Engine Idle Loops](https://freesound.org/people/qubodup/sounds/187564/) describes a mono construction vehicle at idle. It is useful for steady mechanical texture, with a different vehicle class and no acceleration reference.
* [dmacara, Car Sounds Passenger Seat](https://freesound.org/people/dmacara/sounds/318884/) describes an open-window stereo drive on gravel with passing vehicles. It suggests distinct wind and passenger perspective cues. The game needs an isolated vehicle and road bed to preserve solitude.

## Independent retest · revision 2

I listened to the entire [second sweep](../evidence/phase0/review2/motor.wav) and repeated the same measurement on the same scripted inputs. File SHA-256 is f34bca6e9ae2651c55b21c687014e9bf1e91d03245ff1c149b6a705a1ba6dc18. **Peak −8.73 dBFS, RMS −21.99 dBFS, zero full-scale samples.** The new mix is suitable for demonstrating these controls at Phase 0.

| Seconds | RMS dBFS | Dominant frequency | Energy above 2 kHz relative to total |
|---|---:|---:|---:|
| 0–2 | −25.16 | 41.5 Hz | −21.34 dB |
| 2–4 | −21.01 | 73.0 Hz | −19.46 dB |
| 4–6 | −20.66 | 129.5 Hz | −16.71 dB |
| 6–8 | −22.84 | 156.5 Hz | −9.32 dB |
| 8–10 | −22.13 | 156.5 Hz | −7.34 dB |
| 10–12 | −21.49 | 156.5 Hz | −5.66 dB |

The new rain taps stand out at 8 s. A short tuning transient and brighter hiss mark the radio transition at 10 s. Adjacent two-second RMS levels now differ by 0.636 dB at that boundary. This supports the listening impression, though neighbouring windows include natural noise variation. The engine remains quite tonal, with 65.6% of idle power in the three central bins. Gravel enters more smoothly under the new control ramps.

**Residual medium risks.** A shared random sample still triggers every gravel impact as a droplet during rain. Separate random streams would avoid the correlation. All non-asphalt surfaces use the same roughness setting. The sweep still couples the gravel onset to a torque drop. Cabin, suspension, transmission and actual output-device behaviour remain unverified in this offline test. Owner review stays pending.

## Rendered suite · live callback verification

I listened to all 12 seconds of [live-mix.wav](../evidence/phase0/final/live-mix.wav) and independently measured the samples. The final player recorded this mono tap in OnAudioFilterRead before output volume. [Player log](../evidence/phase0/final/player.log) records a sequence of scenarios and resets. File SHA-256 is ce4f2f635e87ec21683b717077d68410cd5451cf329c9a843e41e9eb0ee3ba5e.

**No high-priority defect detected at this tap.** At 48 kHz, 576,000 signed 16-bit samples measured −11.45 dBFS peak and −24.42 dBFS RMS. Zero samples reached full scale. All 600 nonoverlapping 20 ms windows exceeded −60 dBFS RMS. The longest internal run of exact zero was two samples.

The first seven seconds sound like a low idling engine. Several short rev bursts from approximately 7–10 s are followed by static and a return to idle. The strongest spectral bin shifts from 41 Hz in the first block to 179 Hz at 8–10 s and back to 41 Hz in the last block. The quick resets are credible in this scripted run. There are no sample-level scenario markers to attribute individual transitions.

The final source now maps snow, mud, water, dirt, asphalt and gravel to distinct roughness levels, addressing the earlier equal-value issue. Perceptual separation on a steady drive still needs checking. This run confirms that the player’s callback produced changing samples. It cannot establish callback deadlines, speaker output, spatial perspective or sustained single-route experience.
