param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Run)
$ErrorActionPreference = 'Stop'
$out = New-Item -ItemType Directory -Path "evidence/phase41/motor/$Run"
$engine = Get-Content Test/Assets/Lab/EngineBed.cs -Raw
$dsp = Get-Content Test/Assets/Lab/IslandAudio.cs -Raw
$bed = Get-Content Test/Assets/Lab/FieldBeds.cs -Raw
# Reuse the prior phase PCM loader and environmental mixer harness.
$probe = Get-Content tools/phase4/field/probe.ps1 -Raw
$src = $probe.Substring($probe.IndexOf('using System;'))
$src = $src.Substring(0,$src.IndexOf("'@"))
$src = $src.Replace('public static class Resources {', @'
public sealed class TextAsset {
    public byte[] bytes;
    public static implicit operator bool(TextAsset a) => a != null;
}
public static class Resources {
    public static TextAsset Load<T>(string key) => new TextAsset {bytes=File.ReadAllBytes("Test/Assets/Resources/"+key+".bytes")};
    public static void UnloadAsset(TextAsset a){}
'@)
$src = $src.Replace('var a=new Soundings(hz);','if(mode==4)PrepareEngineBed(); var a=new Soundings(hz);')
$src = $src.Replace('b.Set(FieldId.idle,.175f*','float power=HasEngineBed?.46f:1; b.Set(FieldId.idle,power*.175f*')
$src = $src.Replace('(.089f+.188f*load)','power*(.103f+.198f*load)').Replace('(.082f+.072f*(1-load))','power*(.082f+.072f*(1-load))')
$src += $bed.Substring($bed.IndexOf("public partial class MotorSound"))
$src += $engine.Substring($engine.IndexOf("public partial class MotorSound"))
if (!$dsp.Contains('BlendEngine(')){
    $dsp = $dsp.Replace('float direct=Tunnel(motor','motor=a.BlendEngine(motor,smoothRev,force); float direct=Tunnel(motor')
}
$src += $dsp.Substring($dsp.LastIndexOf("public partial class MotorSound"))
Add-Type -TypeDefinition $src -CompilerOptions '/optimize+'
foreach($i in 1,4,4,1){
 $m=[MotorSound]::new()
 $m.LoadBeds()
 $m.Probe($out.FullName,$i) | Tee-Object -FilePath "$($out.FullName)/cost.txt" -Append
}
@'
import sys,soundfile as sf,numpy as np
from pathlib import Path
from scipy.signal import resample_poly
out=Path(sys.argv[1])
for i in (1,4):
    x=np.fromfile(out/(str(i)+'.f32'),dtype='<f4').reshape(-1,2)
    assert np.max(abs(x))<1
    db=lambda y: np.round(20*np.log10(y),2)
    rms=lambda y,axis=None: np.sqrt(np.mean(y*y,axis=axis))
    print(i,'rms',db(rms(x)),'peak',db(abs(x).max()),'2s L/R dB',db(rms(x.reshape(4,-1,2),axis=1)))
    sf.write(out/(str(i)+'.wav'),x,48000)
    sf.write(out/(str(i)+'-matched.wav'),resample_poly(x.mean(axis=1),1,3)*.09/rms(x),16000)
'@ | python - $out.FullName | Tee-Object -FilePath "$($out.FullName)/metrics.txt"
