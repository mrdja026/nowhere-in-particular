using UnityEngine;
using System;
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
  var listener=a.acoustics;
  if(listener!=null){
   var area=atlas.Sample(cam.transform.position.x,cam.transform.position.z);
   listener.surf=area.coast*Mathf.InverseLerp(178,12,area.inland);
   listener.trees=area.forest;
   listener.dry=area.desert;
   listener.highland=area.alpine+area.snow;
   listener.bore=InBore(cam.transform.position)?1:0;
   listener.damp=wet;
   listener.packed=surface=="snow"?1:0;
   listener.loose=surface=="gravel"?1:0;
   listener.ruts=surface=="dirt"||surface=="mud"?1:0;
   listener.rolling=contacts*.25f;
   listener.storm=weather=="rain"&&temp>=0?precip:0;
   var p=localSite;
   var road=p.road>=0?atlas.roads[p.road]:null;
   bool onDeck=road!=null&&p.distance<4.3f&&road.Bridge(p.station);
   listener.deck=onDeck?1:0;
   // Use signed station through the shared midpoint to avoid retriggering
   // as nearest-road identity changes between the two halves of a bridge.
   if(onDeck){
    bool inbound=p.station<=road.length*.5f;
    int id=(road.island+(inbound?0:1))%4;
    float u=inbound?p.station:p.station-road.length;
    listener.CrossJoint(id,u,contacts>1&&Mathf.Abs(speed)>1);
   }else listener.LeaveDeck();
  }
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
  float signal=motor;
  if(acoustics==null){
  float cruise=Mathf.Clamp01(air*.074f)*(1-Mathf.Clamp01(load));
  motor*=1-.41f*cruise+hum*3;
  smoothed+=.09f*(motor-smoothed);
  float breezeLevel=breeze*(.45f+Mathf.Min(.75f,Mathf.Abs(hum)*60));
  float outside=(airLow*.31f+airy*.014f)*breezeLevel+(airLow*.7f+airy*.107f)*river;
  signal=(motor+(smoothed*.73f-motor)*cabin)*distanceLevel+outside*(1-.71f*cabin);
  }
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
  if(acoustics!=null)burst*=acoustics.ListenerGain*(playing==5?.46f:1);
  return Mathf.Clamp(signal+burst,-.98f,.98f);
 }
}

public partial class MotorSound {
 // Single writer for all delay lines, envelopes and sample history. Only targets
 // and event counters cross threads. No scene queries or allocations in Render.
 public sealed class Soundings {
  public volatile float bore,deck,damp,loose,packed,ruts,storm,rolling;
  public volatile float surf,trees,dry,highland;
  volatile int hits;
  int lastDeck=-1;
  float previousJoint;
  public void LeaveDeck()=>lastDeck=-1;
  public void CrossJoint(int id,float station,bool touching){
   if(lastDeck==id&&touching&&Math.Abs(previousJoint-station)<7){
    for(int axle=-1;axle<=1;axle+=2){
     float offset=axle*1.34f;
     int p=(int)Math.Floor((previousJoint+offset)/35);
     int q=(int)Math.Floor((station+offset)/35);
     // Arch sections have a continuous centre span between the two uprights.
     if(p!=q&&((id!=1&&id!=2)||Math.Abs(Math.Max(p,q))>=3))hits++;
    }
   }
   previousJoint=station;lastDeck=id;
  }
  readonly float dt;
  readonly float[] early,late;
  int writeA,writeB,heard;
  uint rand=283799;
  public float ListenerGain=>level;
  float smoothRev,velocity,force,power,inside,level=1,speedNoise;
  float bridge,tunnel,snow,grit,dirt,wet,contact,rain,spray,mist,sand,pine,air,wind,sea,waterfall;
  float crank,charge,fire,block,whir,intake,throb,rumble,grain,stone,slap,jointLow;
  float tide,low,mid,hiss,gust,slow,roadLow,roadHigh,roadBody,raindrop,glass,roof;
  float wallA,wallB,cabinTone,receiver,radioBand,click;
  public Soundings(int sampleRate){
   dt=1f/sampleRate;
   early=new float[Math.Max(1,(int)(sampleRate*.0297f))];
   late=new float[Math.Max(1,(int)(sampleRate*.0713f))];
  }
  float Noise(){
   rand=unchecked(rand*1664525u+1013904223u);
   return (rand>>8)/8388608f-1;
  }
  static float Filter(ref float state,float target,float k){
   state+=Math.Min(1,k)*(target-state);
   return state;
  }
  // Non-uniform pulse energy over two crank revolutions, with broadband
  // induction and crankcase resonances rather than an oscillator chord.
  float Engine(float rpm,float throttle){
   float n=Noise();
   Filter(ref smoothRev,rpm,36*dt);
   Filter(ref force,throttle,19*dt);
   Filter(ref power,Math.Min(1,smoothRev/720),18*dt);
   Filter(ref speedNoise,n,59*dt);
   crank+=smoothRev*dt/20*(1+speedNoise*.28f);
   if(crank>=1){
    crank-=1;
    charge=1+n*.20f;
   }
   float impulse=charge*(float)Math.Exp(-crank*(8+force*3));
   Filter(ref fire,impulse,2850*dt);
   float pulse=fire-Filter(ref block,fire,160*dt);
   Filter(ref whir,n,2820*dt);
   Filter(ref intake,n,510*dt);
   float rasp=whir*(.18f+.55f*fire)+intake*(1.7f+force);
   // Slow block resonance gives torque changes weight below the firing rate.
   float thump=Filter(ref throb,pulse+intake*2,590*dt);
   return power*(pulse*(.082f+.064f*force)+thump*.115f+rasp*(.089f+.092f*force));
  }
  float Road(float speed){
   float n=Noise();
   float body=Filter(ref roadLow,n,769*dt);
   float contactPatch=Filter(ref roadHigh,n,5130*dt)-body;
   Filter(ref roadBody,body,342*dt);
   if(n>.995f)stone+=.40f*grit+.21f*dirt+.086f*snow;
   stone*=1-450*dt;
   Filter(ref grain,Noise(),2170*dt);
   Filter(ref rumble,grain,208*dt);
   float coarse=rumble*(.20f+.28f*dirt+.46f*grit+.09f*bridge)+grain*stone*.86f;
   float wash=contactPatch*(.049f+.074f*wet+.066f*grit)*(1-.72f*snow);
   float asphalt=roadBody*(.13f+.24f*bridge)+body*(.086f+.068f*dirt);
   if(heard!=hits){heard=hits;slap=1;}
   slap*=1-27*dt;
   float impact=(Filter(ref jointLow,Noise(),880*dt)*.77f+grain*.15f)*slap;
   return contact*speed*((wash+asphalt+coarse)*(1-.29f*snow)+impact);
  }
  float Outside(){
   float n=Noise();
   Filter(ref low,n,458*dt);
   Filter(ref mid,n,2310*dt);
   Filter(ref hiss,n,8610*dt);
   Filter(ref gust,low,8*dt);
   Filter(ref slow,gust,2.5f*dt);
   float swell=.5f+.5f*(float)Math.Sin(tide);
   tide+=dt*(.87f+slow*7);
   if(tide>6.2831853f)tide-=6.2831853f;
   float surge=Math.Clamp(.54f+Math.Abs(slow)*65+gust*15,.1f,1.45f);
   float breeze=wind*surge*(low*(.21f+.23f*air)+(mid-low)*(.03f+.078f*pine)+
                 (hiss-mid)*(.004f+sand*.039f));
   float waves=sea*(.27f+.73f*swell*swell)*(low*.28f+mid*.14f+(hiss-mid)*.037f);
   float river=waterfall*(low*.45f+mid*.224f+hiss*.052f);
   return (breeze+waves+river)*(1-.68f*inside)*(1-.94f*tunnel);
  }
  float Weather(){
   float n=Noise();
   if(n>1-113*dt)raindrop=1;
   raindrop*=1-109*dt;
   Filter(ref glass,n,10100*dt);
   Filter(ref roof,glass,1510*dt);
   float patter=(glass-roof)*(.014f+.04f*raindrop)+roof*(.095f+.27f*raindrop);
   return rain*patter*(1-.97f*tunnel)*(1-.15f*inside);
  }
  float Tunnel(float direct){
   float a=Filter(ref wallA,early[writeA],7400*dt);
   float b=Filter(ref wallB,late[writeB],5610*dt);
   float feed=direct*tunnel;
   early[writeA]=feed+.41f*(a+b);
   late[writeB]=feed+.39f*(b-a);
   if(++writeA==early.Length)writeA=0;
   if(++writeB==late.Length)writeB=0;
   return direct*(1+.48f*tunnel)+a*.55f+b*.47f;
  }
  public float Render(MotorSound a){
   float k=15*dt;
   Filter(ref velocity,a.air,k);
   Filter(ref inside,a.cabin,k);
   Filter(ref level,a.distanceLevel,k);
   Filter(ref bridge,deck,k);
   Filter(ref tunnel,bore,19*dt);
   Filter(ref snow,packed,k);
   Filter(ref grit,loose,k);
   Filter(ref dirt,ruts,k);
   Filter(ref wet,damp,k);
   Filter(ref contact,rolling,k);
   Filter(ref rain,storm,2.4f*dt);
   Filter(ref pine,trees,3*dt);
   Filter(ref sand,dry,3*dt);
   Filter(ref sea,surf,3*dt);
   Filter(ref air,highland,3*dt);
   Filter(ref wind,a.breeze,3*dt);
   Filter(ref waterfall,a.river,5*dt);
   float speed=Math.Min(1,velocity/22);
   float motor=Engine(a.rev,a.load)*(1-speed*(1-force)*.35f);
   float tyres=Road(speed);
   float rush=Filter(ref spray,Noise(),2037*dt);
   Filter(ref mist,rush,558*dt);
   float slipstream=speed*speed*(.089f*rush+.16f*mist)*(1+.72f*bridge);
   float direct=Tunnel(motor+tyres+slipstream);
   float tone=Filter(ref cabinTone,direct,4440*dt);
   float car=(direct*(1-.73f*inside)+tone*.52f*inside)*level;
   if(Math.Abs(receiver-a.tuner)>.45f&&click<.001f)click=1;
   Filter(ref receiver,a.tuner,48*dt);
   click*=1-232*dt;
   float staticBed=Filter(ref radioBand,Noise(),12700*dt)*(.066f*receiver+click*.106f);
   return Math.Clamp(car+Outside()+Weather()+staticBed*level,-.87f,.87f);
  }
 }
}
