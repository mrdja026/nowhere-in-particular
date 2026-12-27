# Soundings audio

Authored by /root/sound2 on 2026-12-27. Test-only recommendation. Production sound design and owner listening approval remain open. See [regional mixer](../../Test/Assets/Lab/IslandAudio.cs) and [callback and recorder](../../Test/Assets/Lab/MotorSound.cs).

## Reference register

Consulted on 2026-12-27 before synthesis. All links are reference-only. I used source descriptions and technical notes. I did not download, sample, edit or redistribute the listed works. No stock audio, radio programming or music is present. CC0 sound listings offer single conditions, with no continuous synchronized combinations of engine load, road speed, tyre material and cabin position. The gravel candidate includes passengers, which would compromise the solitary setting.

| Subject | Source and rights | Design use |
|---|---|---|
| Idle | [Truck Engine Idle Loops, qubodup](https://freesound.org/people/qubodup/sounds/187564/), CC0 | Compare idle and moving sources. An idle loop alone lacks acceleration. |
| Gravel | [Marschal, interior SUV in Marsabit](https://freesound.org/people/Marschal/sounds/718299/), CC0 | Combine low-frequency body vibration and tyre impacts with the motor bed. |
| Wet tunnel | [Cinetony, interior through tunnel in rain](https://freesound.org/people/Cinetony/sounds/563289/), CC0 | Separate exterior weather, glazing and tunnel response. |
| Winter tyres | [pogre, car22](https://freesound.org/people/pogre/sounds/777515/), CC0 | Compare a passing perspective with a close cabin. The snow filter is an artistic approximation. |
| Dry wind | [Vrymaa, Dune atmosphere](https://freesound.org/people/Vrymaa/sounds/825860/), CC0 | Light upper-frequency gusts above a lower wind bed. |
| Forest and coast | [US National Park Service, Point Reyes soundscape transcripts](https://www.nps.gov/articles/000/soundscapes-of-the-seashore-transcripts.htm), text consultation only | Distinguish sheltered pine rustle, exposed gusts and slower swell. No wildlife added. |
| Joint response | [ASME, Taking the Noise Out of Expansion](https://www.asme.org/topics-resources/content/taking-the-noise-out-of-expansion), ASME editorial reference only | Tyre impact and structural vibration. Match the local structure spacing in [StraitDeck](../../Test/Assets/Lab/StraitDeck.cs). |
| Bore reflections | [Transportation Research Board, NCHRP 25-57 Technical Memo 1](https://onlinepubs.trb.org/onlinepubs/nchrp/docs/NCHRP25-57TechMemo.pdf#page=111), technical reference only | Reflect a portion of engine, wind rush and road noise with high-frequency damping. No acoustic calibration claimed. |

## Mixer and comparison

Use an isolated player trial twice at the same seed, speed and view. Add `-nipDry 1` to the player argument list for the previous mixer. Omit it for the regional mix. Both write up to 130 seconds of mono PCM to `live-mix.wav` through the same player callback tap. Keep separate evidence paths. Use actual frame logs to locate the crossing, tunnel mouth, road type and weather. Audio and render clocks are independent. The tap cannot demonstrate audio driver latency or output device quality.

The regional mixer uses uneven combustion pulses, throttle-dependent induction, softer glazing transients, a sprung gravel texture and a low-pass cabin response. Two axles trigger separate thumps as the truck crosses each bearing line at the 35 m spacing in the generated model. A signed road station avoids duplicate triggers when the nearest road changes in the middle of a bridge. Arch spans omit the central joints. The tunnel uses two damped delay lines at approximately 30 and 71 ms. Region weights and listener position shape interior and exterior weather, tree and wave levels. Phase 1 switch and panel Foley remains. Existing test scenes receive the original mixer automatically.

The signal remains dual mono. All timbres, including the motor, are approximations. At a steady RPM the firing rate remains audible. Geometry-dependent acoustic response is limited to the covered bore. Camera movement outside it uses distance attenuation without diffraction. Gaps larger than 7 m in the sampled vehicle path skip the corresponding joint pulses to guard against developer teleportation.

## Author checks

I compiled the isolated sample generator in memory in PowerShell. At 48 kHz I measured five separate six-second control profiles. I listened to acceleration, bridge and bore, road and rain changes, and landscape layers in the extracted mixer. I attenuated the bright glass ticks, brought forward gravel impulses and strengthened the bore reflections, then repeated the road and tunnel comparisons. In the tunnel profile the fourth and fifth one-second RMS values moved from −33.7 and −33.3 to −32.0 and −31.6 dBFS. The final rainy second moved from −30.1 to −32.7 dBFS. The actuation Foley and Unity player are outside this diagnostic.

| Input | Per-second RMS dBFS after tuning | Sample peak dBFS |
|---|---|---|
| Idle and acceleration | −31.6, −30.4, −30.8, −34.9, −34.8, −34.6 | −17.9 |
| Deck, bore and open road | −33.1, −32.4, −32.1, −32.0, −31.6, −34.4 | −18.0 |
| Gravel, dirt, snow and rain | −33.4, −33.1, −33.5, −34.4, −34.4, −32.7 | −19.1 |
| Forest, waves, dry wind, mountain and river | −50.6, −34.0, −33.0, −42.3, −48.3, −28.4 | −15.0 |
| High-load stress with bore response | −25.6, −24.8, −24.7, −26.0, −25.2, −24.7 | −11.1 |

<details>
<summary>Reproduce the isolated DSP checks from a fresh PowerShell 7 process in the repository root with Python and NumPy</summary>

```powershell
$source=Get-Content Test/Assets/Lab/IslandAudio.cs -Raw
$source=$source.Substring($source.LastIndexOf("public partial class MotorSound"))
$stub=@'
using System;
using System.IO;
public partial class MotorSound {
 public volatile float rev,air,load,rough,rain,tuner,cabin,river,breeze,distanceLevel=1;
 public static byte[] RenderProbe(int rate,int mode){
 int n=rate*6;var m=new MotorSound();var a=new Soundings(rate);
 using var stream=new MemoryStream();
 using var w=new BinaryWriter(stream);
 w.Write("RIFF".ToCharArray());w.Write(36+2*n);w.Write("WAVEfmt ".ToCharArray());w.Write(16);w.Write((short)1);w.Write((short)1);
 w.Write(rate);w.Write(rate*2);w.Write((short)2);w.Write((short)16);w.Write("data".ToCharArray());w.Write(n*2);
 for(int i=0;i<n;i++){
  float t=(float)i/rate;
  if(i%(rate/100)==0){
   m.cabin=1;m.air=mode==0?Math.Min(20,Math.Max(0,t-1)*10):mode==1?20:mode==3?0:14;
   m.rev=mode==0?t<1?830:t<2?820+2800*(t-1):t<3?1960+1510*(t-2):2480:mode==1?2900:mode==3?0:2110;
   m.load=mode==0&&t>1&&t<3?.9f:.2f;
   m.breeze=.36f;a.rolling=1;
   if(mode==1){a.deck=t<3?1:0;a.bore=t>=3&&t<=5?1:0;a.surf=t<3?1:0;if(t<3)a.CrossJoint(0,-192+20*t,true);}
   if(mode==2){a.loose=t<1.5f?1:0;a.ruts=t>=1.5f&&t<3?1:0;a.packed=t>=3&&t<4.5f?1:0;a.storm=t>=4.5f?1:0;}
   if(mode==3){m.cabin=0;a.trees=t<1?1:0;a.surf=t>=1&&t<3?1:0;a.dry=t>=3&&t<4?1:0;a.highland=t>=4&&t<5?1:0;m.river=t>=5?1:0;}
   if(mode==4){m.rev=5700;m.load=1;m.air=35;a.bore=1;m.breeze=1;a.loose=1;a.rolling=1;a.storm=1;}
  }
  w.Write((short)(a.Render(m)*32767));
 }
 w.Flush();return stream.ToArray();
 }
}
'@
Add-Type -TypeDefinition ($stub + [Environment]::NewLine + $source)
foreach($i in 0..4){
$b=[MotorSound]::RenderProbe(48000,$i)
[Convert]::ToBase64String($b) | python -c 'import sys,base64,numpy as np; a=np.frombuffer(base64.b64decode(sys.stdin.readline())[44:],dtype="<i2") / 32768.; f=np.abs(np.fft.rfft(a[-48000:]*np.hanning(48000)));print("mode",sys.argv[1],"rms",np.round(10*np.log10(np.mean(a.reshape(6,-1)**2,axis=1)),1),"peak",round(20*np.log10(abs(a).max()),1),"dc",round(a.mean(),5),"end dominant",np.argmax(f[20:])+20,"peak power fraction",round((f[20:]**2).max()/(f**2).sum(),3))' $i
}
```

</details>
