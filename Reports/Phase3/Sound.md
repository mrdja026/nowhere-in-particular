# Wind, water and the Kestrel

Weatherref, 2026-12-27. Test only. The [regional mixer](../../Test/Assets/Lab/IslandAudio.cs) retains the existing procedural C# workflow. All new layers are original nonmusical effects. This author check is separate from independent listening and owner acceptance.

## Evidence and attribution

I checked the individual Freesound listings and listened to the opening five seconds of each public preview in memory, downmixed to mono at 16 kHz. All four list [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). These were listening references only. No audio from the sources was kept or included in the build. Loudness and microphone distance vary across recordings.

| Reference and recordist | Audible cue and adaptation |
|---|---|
| [Contact microphone gear shift, TheLittleCrow](https://freesound.org/people/TheLittleCrow/sounds/669623/) | A subdued initial rumble opens into a harder band as revs climb. The sound loses weight briefly on the shift. The new engine uses a six-pulse energy pattern, intake noise shaped by load changes and broad resonances at 86 and 341 Hz. These frequencies are design choices for the fictional vehicle. |
| [Ocean waves between rocks, Yoyodaman234](https://freesound.org/people/Yoyodaman234/sounds/331224/) | A low swell precedes a conspicuous, irregular breaking wash. Separate the long roll from the crest and delayed backwash. Only carry the lower wash further uphill. |
| [Small waterfall, brentsimpson](https://freesound.org/people/brentsimpson/sounds/727804/) | Bubbling notes interrupt a continuous hiss. Randomise short decaying resonances over a separate cascade, strengthen it with runoff and bring the quieter lapping layer near the lake edge. |
| [Desert sand, Vrymaa](https://freesound.org/people/Vrymaa/sounds/825860/) | A fine sustained rasp rises and subsides in uneven bursts. Introduce intermittent moving grains above a reduced wind bed. |

[W08 and W09](WeatherReferences.md) informed the short soft thump at wiper reversal and the increase in blade friction over frosted glass. Shallow water and local puddles add tyre splatter with wheel contact and speed. Bore reflections and bridge joints remain. Camera distance still governs the motor. All listener targets are passed from the main thread. Filter and delay states belong to the audio callback.

## Comparison

Use identical seed, route, camera, weather and speed in two fresh Phase 3 Test player runs. Add `-nipMix old` to one invocation and omit it on the other. The switch selects the previous regional DSP, including its original engine and surf response. Walking and wildlife layers outside that mixer remain in both. Leave `-nipDry 1` off because it bypasses the regional mixer altogether. Listen to each run's `live-mix.wav` against its own trajectory timestamps. With the radio off, step away from the truck and hold at least six seconds near exposed water, in desert scrub and by the waterfall. Listen from a stopped cabin, accelerating and cruising, and repeat with frost and wipers.

### Author measurements

I compiled the actual nested Soundings class in memory and compared 48 kHz mono output. The table covers six-second isolated DSP probes. It excludes interaction Foley, footsteps, wildlife, Unity scheduling and the playback device. Sample peaks and one-second RMS figures are dBFS. The spectral percentage is the largest single bin above or at 20 Hz divided by total spectral power for the last second, using a Hann window. It measures concentration at one pitch and cannot establish realism.

| Probe | Previous final second RMS / concentration | Revised final second RMS / concentration | Revised sample peak |
|---|---:|---:|---:|
| Idle, acceleration, cruise | −34.6 / 21.0% | −35.2 / 12.4% | −16.7 |
| Deck, bore, open road | −34.4 / 21.6% | −35.0 / 8.6% | −18.9 |
| Gravel, dirt, snow, rain | −32.7 / 14.3% | −33.8 / 9.4% | −20.8 |
| Forest, surf, sand, highland, falls | −28.4 / 1.6% | −31.4 / 0.9% | −17.3 |
| High load with full splash input | −24.7 / 4.8% | −23.2 / 1.9% | −9.3 |

The first pass sounded too faint at the end of the acceleration sweep. The granular wind crackled sharply, and bubble attacks masked some water texture. I raised motor amplitude by a factor of 1.24, spread the sand texture over a longer decay and softened the bubble and crest layers. On listening again the motor had more weight and the sand was smoother. Its six-second isolated peak fell from −25.5 to −28.2 dBFS. The revised sea rises and falls slowly while the lake has shorter, distinct burbles. The engine retains a 124 Hz peak at 2,480 rpm. This is an approximation with a pitched component. The lake uses a radial shoreline, the coast uses an inland-distance estimate, and a single signal still feeds both channels.

### Reproducing the isolated probes

Use the [Phase 2 PowerShell and NumPy harness](../Phase2/Sound.md) from the repository root in a fresh PowerShell 7 process. Read the current IslandAudio.cs. Insert the following stub after the two using statements in the harness's C# text.

```csharp
public class Lab {
    public static string Mode;
    public static string Arg(string key) => Mode;
}
```

In the mode 3 control block insert `a.breakers=a.surf;` immediately after assigning surf. In mode 4 add `a.splash=1;`. Run the five probes with `[Lab]::Mode='old'` and then `[Lab]::Mode='new'`. The legacy path ignores the two new inputs. For the isolated landscape recheck insert these controls just before writing each sample and use modes 0 through 3.

```csharp
m.cabin=0; m.rev=0; m.air=0; m.load=0; m.breeze=.42f;
a.rolling=0;
a.surf=a.breakers=mode==0?1:0;
a.dry=mode==1?1:0;
a.highland=a.trees=a.deck=a.storm=a.bore=0;
m.river=mode==2?1:0;
a.lake=mode==3?1:0;
```

The revised isolated sea, sand, falls and lake peaks were −17.0, −28.2, −16.4 and −23.5 dBFS respectively. For listening only I reduced the in-memory signal to 16 kHz by averaging each three-sample group. No gain normalisation was applied. An in-memory Roslyn check reported zero errors across 53 Lab files with the cached editor references.
