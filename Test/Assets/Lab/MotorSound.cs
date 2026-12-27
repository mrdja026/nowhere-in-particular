using System;
using System.IO;
using UnityEngine;

// The player and the audit sweep use the same combustion and surface mixer. The Test callback records interleaved stereo.
public partial class MotorSound:MonoBehaviour {
 public volatile float rev,air,load,rough,rain,tuner;
 public int hz;
 public volatile Soundings acoustics;
 public float[] tap;
 int cursor;
 public float TapeTime=>hz>0?(float)System.Threading.Volatile.Read(ref cursor)/(hz*2):0;
 public void SaveTap(string folder){
  int n=System.Threading.Volatile.Read(ref cursor);
  SaveContacts(folder);
  if(n<1)return;
  using var w=new BinaryWriter(File.Create(Path.Combine(folder,"live-mix.wav")));
  w.Write("RIFF".ToCharArray());w.Write(36+2*n);w.Write("WAVEfmt ".ToCharArray());w.Write(16);w.Write((short)1);w.Write((short)2);
  w.Write(hz);w.Write(hz*4);w.Write((short)4);w.Write((short)16);w.Write("data".ToCharArray());w.Write(n*2);
  for(int i=0;i<n;i++)w.Write((short)(tap[i]*32767));
 }
 public sealed class Voice {
  double phase,crank;
  uint state=73489;
  float low,mid,grit,previous,engine,force,bed,water,tuned,drop,click,band,wind,flutter;
  double droplet;
  public float Next(float rate,float rpm,float speed,float torque,float gravel,float wet,float radio){
   state=state*1664525+1013904223;
   float noise=(state>>8)/8388608f-1;
   low+=.016f*(noise-low);mid+=.18f*(noise-mid);grit=.99f*grit+(noise>.9995f?noise*.08f:0);
   engine+=.001f*(rpm-engine);
   float ease=45/rate;
   force+=ease*(torque-force);bed+=ease*(gravel-bed);water+=ease*(wet-water);
   if(Math.Abs(radio-tuned)>.995f&&click<.001f)click=1;
   tuned+=ease*(radio-tuned);
   flutter+=.002f*(noise-flutter);
   double inc=engine*(1+flutter*.17)/(rate*60);
   crank+=inc;phase+=inc*3;
   double p=phase*6.2831853+.094*Math.Sin(3.14159*crank)+low*.09;
   float combustion=(float)(Math.Sin(p)*.48+Math.Sin(p*2+.5)*.26+Math.Sin(p*3+.2)*.18+Math.Sin(p*5)*.09);
   float pulse=1+.165f*(float)Math.Sin(crank*Math.PI)+.08f*(float)Math.Sin(4*crank*Math.PI);
   float tappet=(float)Math.Pow(.5+.5*Math.Sin(p*2),8);
   float motor=(combustion*pulse+.6f*low+.14f*mid+tappet*(mid*.43f+.14f*(float)Math.Sin(p*7)))*(.124f+.094f*force)*Math.Min(1,engine/760);
   float road=Math.Min(1,speed/24)*(.34f*low+mid*(.05f+.10f*bed)+bed*grit*noise);
   if(noise>.9984f){drop=1;droplet=0;}
   droplet+=.33+.26*drop;
   drop*=.989f;
   float patter=water*((float)Math.Sin(droplet)*drop*.092f+mid*.049f+noise*.008f);
   band+=.42f*(noise-band);wind+=.084f*(noise-wind);
   float hiss=(band-wind)*tuned*(.058f+grit*.22f)+click*(noise-previous)*.11f;
   click*=.996f;
   previous=noise;
   return Math.Clamp(motor+road+patter+hiss,-.95f,.95f);
  }
 }
 Voice voice=new Voice();
 void OnAudioFilterRead(float[] data,int channels){
  if(hz==0)return;
  long began=System.Diagnostics.Stopwatch.GetTimestamp();
  for(int i=0;i<data.Length;i+=channels){
   var region=acoustics;
   var x=region!=null?region.Render(this):voice.Next(hz,rev,air,load,rough,rain,tuner);
   if(breeze>0)x=MixIsland(x);
   if(region!=null)x=MixWildlife(x)+(solo==3?Footstep():0);
   float l=solo==1||solo==2?0:x,r=l;
   if(region!=null&&solo!=3){
    if(solo!=1)MixBeds(ref l,ref r);
    MixSteps(ref l,ref r);
   }
   l=Math.Clamp(l,-1,1);r=Math.Clamp(r,-1,1);
   data[i]=channels==1?(l+r)*.5f:l;
   if(channels>1)data[i+1]=r;
   for(int k=2;k<channels;k++)data[i+k]=0;
   if(tap!=null&&cursor+1<tap.Length){tap[cursor]=l;tap[cursor+1]=r;System.Threading.Volatile.Write(ref cursor,cursor+2);}
   samples++;
  }
  audioMs=1000f*(System.Diagnostics.Stopwatch.GetTimestamp()-began)/System.Diagnostics.Stopwatch.Frequency;
  if(audioMs>peakAudioMs)peakAudioMs=audioMs;
  callbackChannels=channels;
 }
 public static void Audit(string folder){
  const int rate=48000,n=rate*12;
  using var w=new BinaryWriter(File.Create(Path.Combine(folder,"motor.wav")));
  w.Write("RIFF".ToCharArray());w.Write(36+2*n);w.Write("WAVEfmt ".ToCharArray());w.Write(16);w.Write((short)1);w.Write((short)2);
  w.Write(rate);w.Write(rate*2);w.Write((short)2);w.Write((short)16);w.Write("data".ToCharArray());w.Write(n*2);
  var v=new Voice();
  for(int i=0;i<n;i++){
   float t=(float)i/rate,run=Mathf.Clamp01((t-2)/4);
   float val=v.Next(rate,830+run*2300,run*22,t>2&&t<6?.95f:.1f,t>=6?1:0,t>=8?.8f:0,t>=10?1:0);
   w.Write((short)(val*32767));
  }
 }
}
public partial class Lab{
 MotorSound motorSound;
 void MixEngine(){
  if(scene==0)return;
  if(!motorSound){
   var source=gameObject.AddComponent<AudioSource>();source.loop=true;
   motorSound=gameObject.AddComponent<MotorSound>();motorSound.hz=AudioSettings.outputSampleRate;
   if(IsAtlas&&Arg("-nipDry")!="1")motorSound.acoustics=new MotorSound.Soundings(motorSound.hz);
   if(IsAtlas&&Arg("-nipTrial")!=null)motorSound.tap=new float[motorSound.hz*2*(Arg("-nipTrial")=="alder"?300:130)];
   else if(Arg("-nipRun")!=null)motorSound.tap=new float[motorSound.hz*12];
   if(IsAtlas){motorSound.PrepareSteps(seed);PrepareBeds(motorSound);
    if(motorSound.fieldBank!=null && Arg("-motor")!="original")motorSound.PrepareEngineBed();}
   source.Play();
  }
  motorSound.rev=rpm;motorSound.air=Mathf.Abs(speed);motorSound.load=throttle;motorSound.rough=surface switch{"asphalt"=>.05f,"snow"=>.12f,"mud"=>.59f,"water"=>.35f,"dirt"=>.74f,_=>1};
  motorSound.rain=weather=="rain"?precip:0;motorSound.tuner=radio?(IsIsland?.46f:1):0;
 }
}
