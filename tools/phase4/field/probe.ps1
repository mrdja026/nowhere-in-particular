# Run from project root in PowerShell 7. Render the actual mixer without Unity or audio hardware.
param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Run)
$ErrorActionPreference='Stop'
$out=New-Item -ItemType Directory -Path "evidence/phase4/field/$Run"
$bed=Get-Content Test/Assets/Lab/FieldBeds.cs -Raw
$dsp=Get-Content Test/Assets/Lab/IslandAudio.cs -Raw
$src=@'
using System;
using System.IO;
using System.Diagnostics;
using static System.Math;
public static class Lab { public static string Arg(string key)=>null; }
public class AudioClip {
    public int samples,frequency=48000;
    public string name;
    public int channels=1;
    byte[] data;
    public AudioClip(string p){data=File.ReadAllBytes(p);name=Path.GetFileNameWithoutExtension(p);samples=(data.Length-44)/2;}
    public bool GetData(float[] buf,int at){
        for(int i=0;i<buf.Length;i++)buf[i]=BitConverter.ToInt16(data,44+2*((i+at)%samples))/32768f;
        return true;
    }
}
public static class Resources {
    public static AudioClip[] LoadAll<T>(string folder)=>Array.ConvertAll(Directory.GetFiles("Test/Assets/Resources/"+folder,"*.wav"),p=>new AudioClip(p));
    public static void UnloadAsset(AudioClip c){}
}
public static class Debug {
    public static void Log(string s)=>Console.WriteLine(s);
    public static void LogWarning(string s)=>throw new Exception(s);
}
public partial class MotorSound {
    static float Sqrt(float x)=>MathF.Sqrt(x);
    public float rev,air,load,distanceLevel=1,cabin,river,breeze,tuner;
    public int hz=48000,solo;
    public string Probe(string dir,int mode){
        var a=new Soundings(hz);
        var b=fieldBank;
        solo=mode==0?3:0;
        float[] dst=new float[hz*2*8];
        var watch=new Stopwatch();
        long before=GC.GetAllocatedBytesForCurrentThread();
        watch.Start();
        for(int i=0;i<dst.Length/2;i++){
            float t=(float)i/hz;
            if(i%480==0){
                rev=t<1?820:t<3?820+1430*(t-1):t<5?1910+620*(t-3):3150-640*(t-5);
                load=t>=1&&t<5?.92f:.05f;
                air=Clamp((t-1)*5,0,20);
                a.rolling=cabin=1;
                float running=Clamp((rev-905)/825,0,1);
                float pitch=Clamp(rev/2000,.65f,1.95f);
                b.Set(FieldId.idle,.175f*(1-running),0,Clamp(rev/815,.89f,1.65f),.095f);
                b.Set(FieldId.load,(.089f+.188f*load)*running,0,pitch,.095f);
                b.Set(FieldId.coast,(.082f+.072f*(1-load))*running,0,pitch,.0646f);
                b.Set(FieldId.tyres,.211f*air/22,0,.66f+.58f*air/22,.095f);
                b.early=.11f;b.late=.019f;
                if(mode==2){
                    float pan=t<2?-.87f:t<4?.87f:0;
                    b.Set(FieldId.falls,t<6?.17f:.0357f,pan,1,t<4?.88f:t<6?.22f:.085f);
                    b.early=t<6?.037f:.22f;b.late=t<6?.075f:.13f;
                }
            }
            float l=mode==2?0:a.Render(this),r=l;
            if(mode==2){
                b.Set(FieldId.idle,0,0,1,.1f);b.Set(FieldId.load,0,0,1,.1f);
                b.Set(FieldId.coast,0,0,1,.1f);b.Set(FieldId.tyres,0,0,1,.1f);
            }
            if(mode!=0)MixBeds(ref l,ref r);
            dst[i*2]=l;dst[i*2+1]=r;
        }
        watch.Stop();
        long bytes=GC.GetAllocatedBytesForCurrentThread()-before;
        using var w=new BinaryWriter(File.Create(Path.Combine(dir,mode+".f32")));
        foreach(float v in dst)w.Write(v);
        return $"mode={mode} elapsedMs={watch.Elapsed.TotalMilliseconds:F3} managedBytes={bytes}";
    }
}
'@
$src += $bed.Substring($bed.IndexOf("public partial class MotorSound"))
$src += $dsp.Substring($dsp.LastIndexOf("public partial class MotorSound"))
Add-Type -TypeDefinition $src -CompilerOptions '/optimize+'
foreach($i in 0,1,2){
 $m=[MotorSound]::new()
 $m.LoadBeds()
 $m.Probe($out.FullName,$i) | Tee-Object -FilePath "$($out.FullName)/cost.txt" -Append
}
@'
import sys,soundfile as sf,numpy as np
from pathlib import Path
out=Path(sys.argv[1])
for i in range(3):
    x=np.fromfile(out/(str(i)+'.f32'),dtype='<f4').reshape(-1,2)
    assert np.max(abs(x))<1
    db=lambda y: np.round(20*np.log10(y),2)
    rms=lambda y,axis=None: np.sqrt(np.mean(y*y,axis=axis))
    print(i,'rms',db(rms(x)),'peak',db(abs(x).max()),'2s L/R dB',db(rms(x.reshape(4,-1,2),axis=1)))
    sf.write(out/(str(i)+'.wav'),x,48000)
    sf.write(out/(str(i)+'-matched.wav'),x*.044/rms(x),48000)
'@ | python - $out.FullName | Tee-Object -FilePath "$($out.FullName)/metrics.txt"
