using UnityEngine;
public partial class Lab {
 float priorTravel;
 int wipeState=-1;
 float protectCue;
 void Foley(string id){
  if(!motorSound)return;
  bool auto=id=="blade"||id=="bump";
  if(auto&&Time.time<protectCue)return;
  if(!auto)protectCue=Time.time+.32f;
  motorSound.kind=id switch{"horn"=>1,"door"=>2,"shutter"=>3,"brake" or "gear"=>4,"blade"=>5,"bump"=>6,"ignition"=>8,"radio"=>9,"wipers"=>10,"lock"=>11,_=>7};
  motorSound.trigger++;
 }
 void Soundscape(){
  var a=motorSound;
  if(a.tap==null&&Arg("-nipTrial")!=null)a.tap=new float[a.hz*64];
  var lip=IslandSite("lip");
  a.cabin=mode=="drive"&&cockpit&&!leaves["door"].open?1:0;
  a.distanceLevel=1/(1+.008f*(car.position-cam.transform.position).sqrMagnitude);
  a.river=Mathf.Clamp01(1-Vector3.Distance(cam.transform.position,lip)/140);
  a.breeze=.28f+wind*.04f;
  int half=bladeSweep>Mathf.PI?1:0;
  if(wipers&&half!=wipeState)Foley("blade");wipeState=half;
  if(Mathf.Abs(priorTravel-travel)>.08f&&Mathf.Abs(speed)>4)Foley("bump");
  priorTravel=travel;
 }
}

public partial class MotorSound {
 public volatile float cabin,river,breeze,distanceLevel=1;
 public volatile int kind,trigger;
 int seen,playing;
 float elapsed=10,smoothed,hum,airLow,airy,resonance;
 uint rng=923;
 float MixIsland(float motor){
  if(trigger!=seen){elapsed=0;playing=kind;seen=trigger;}
  float t=elapsed;elapsed+=1f/hz;
  rng=rng*1664525+1013904223;
  float n=(rng>>8)/8388608f-1;
  airLow+=.007f*(n-airLow);airy+=.26f*(n-airy);hum+=.00018f*(airLow-hum);
  float cruise=Mathf.Clamp01(air*.074f)*(1-Mathf.Clamp01(load));
  motor*=1-.41f*cruise+hum*3;
  smoothed+=.09f*(motor-smoothed);
  float breezeLevel=breeze*(.45f+Mathf.Min(.75f,Mathf.Abs(hum)*60));
  float outside=(airLow*.31f+airy*.014f)*breezeLevel+(airLow*.7f+airy*.107f)*river;
  float signal=(motor+(smoothed*.73f-motor)*cabin)*distanceLevel+outside*(1-.71f*cabin);
  if(t>.48f)return signal;
  float k=t*6.2831853f;
  float env=Mathf.Exp(-t*(playing==2?19:playing==6?33:85));
  float note=playing==2?86:playing==6?60:playing==4?197:472+(playing-7)*91;
  resonance+=.064f*(n-resonance);
  float burst=playing switch{
   1=>(Mathf.Sin(k*372)+.67f*Mathf.Sin(k*469)+.28f*Mathf.Sin(k*744))*.127f*Mathf.Clamp01(t*110)*Mathf.Clamp01((.275f-t)*26),
   5=>(.074f*airy+.005f*Mathf.Sin(k*(370-432*t)))*Mathf.Sin(t*7)*Mathf.Clamp01((.42f-t)*16),
   3=>(.45f*airy+.18f*Mathf.Sin(k*334))*(env+(t>.077f?Mathf.Exp(-80*(t-.077f)):0)),
   >=7=>(env+(t>.032f?.57f*Mathf.Exp(-129*(t-.032f)):0))*(.106f*Mathf.Sin(k*note)+.22f*resonance+.21f*airy),
   _=>env*(.19f*Mathf.Sin(k*note)+.34f*resonance+.14f*airy)
  };
  return Mathf.Clamp(signal+burst,-.98f,.98f);
 }
}
