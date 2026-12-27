using System;
using UnityEngine;
using static UnityEngine.Mathf;
using Watch=System.Diagnostics.Stopwatch;

public partial class Lab
{
    public int WildlifeCount, WildlifeFleeing, WildlifeGrazing, WildlifeEscapes, WildlifeCalls;
    public Vector3 WildlifeFocus;
    public float WildlifeMs;
    readonly Animal[] fauna=new Animal[24];
    int wildlifeCell;
    bool naturalWildlife,fullWildlife;
    float scoutTimer,callTimer;
    Animal wildlifeSubject;

    void ResetWildlife(){
        for(int k=0;k<3;k++){
            var rig=new AnimalRig(k==0?"Roe":k==1?"Hare":"Gull");
            KeepMesh(rig.mesh);
            for(int i=k;i<fauna.Length;i+=3)fauna[i]=new Animal(rig,archipelago,k);
        }
        wildlifeCell=0;callTimer=scoutTimer=0;
        WildlifeCount=WildlifeFleeing=WildlifeGrazing=WildlifeEscapes=WildlifeCalls=0;
        wildlifeSubject=null;WildlifeFocus=default;
        naturalWildlife=true;fullWildlife=false;
    }
    void RegisterWildlife(Action<string,string,string,Action<string[]>> add){
        add("wildlife","action:auto|off|deer|hare|gull|dense|alert|watch","deer",args=>SetWildlife(args[1]));
        add("faunatick","method:fixed|full","fixed",args=>fullWildlife=args[1]=="full");
    }

    static float WildBearing(Vector3 delta)=>Atan2(delta.x,delta.z)*Rad2Deg;
    Vector3 WildViewer=>mode=="free"?cam.transform.position:mode=="walk"?player:car.position;
    void SetWildlife(string action){
        if(action=="watch"){
            var a=wildlifeSubject;
            if(a==null||!a.live)throw new ArgumentException("No animal nearby");
            var side=Vector3.Cross(Vector3.up,a.Forward);
            var view=a.Centre+(side+.52f*a.Forward)*(a.kind==1?1.35f:a.kind==0?2.8f:4.8f);
            view.y=Max(view.y+.32f,FaunaHeight(view,view.y-.45f)+.45f);
            cam.transform.position=view;
            cam.transform.LookAt(a.Centre);cam.fieldOfView=a.kind==2?32:28;
            tool="none";SetMode("free");
            return;
        }
        if(action=="alert"){
            foreach(var a in fauna)if(a.live)Frighten(a,car.position);
            return;
        }
        naturalWildlife=action=="auto";
        foreach(var a in fauna)a.Hide();
        wildlifeSubject=null;wildlifeCell=0;scoutTimer=callTimer=0;
        WildlifeCount=WildlifeFleeing=WildlifeGrazing=0;
        if(naturalWildlife||action=="off")return;
        var pos=WildViewer;
        var road=atlas.Nearest(pos.x,pos.z);
        var r=atlas.roads[road.road];
        int count=action=="dense"?fauna.Length:1;
        for(int i=0;i<count;i++){
            int kind=count>1?i%3:action=="hare"?1:action=="gull"?2:0;
            for(int j=0;j<36;j++){
                float station=Clamp(road.station+12+(i/2)*5+j/4*5,0,r.length);
                var side=r.Right(station)*(((i+j)%2)*2-1);
                var p=r.At(station)+side*(8.7f+(j%4)/2*3+i%3*.61f);
                if(!WildGround(ref p,kind,true))continue;
                if(kind==2)p.y+=3.7f;
                var a=PlaceAnimal(kind,p,-i-1,(uint)(i+19),WildBearing(r.Forward(station)));
                if(a==null)break;
                a.wait=7;a.grazing=kind!=2;a.sound=.64f;
                if(wildlifeSubject==null){wildlifeSubject=a;WildlifeFocus=a.Centre;}
                WildlifeCount++;break;
            }
        }
        if(WildlifeCount==0)throw new ArgumentException("No habitat here. Try a clear road away from a bridge.");
    }
    bool WildGround(ref Vector3 p,int kind,bool staged){
        if(!nearTiles.TryGetValue(TileKey(p),out var t))return false;
        p.y=t.Ground(p.x,p.z,out float up);
        var s=atlas.Sample(p.x,p.z);
        if(kind==2){
            p.y=Max(0,p.y);
            return staged||s.coast>.48f&&s.inland<105;
        }
        if(up<.923f||p.y<.48f||s.distance<6.5f||s.pad<13||s.distance<18&&s.road>=0&&atlas.roads[s.road].Tunnel(s.station))return false;
        if(!staged&&(kind==0?s.forest<.39f||s.moisture<.32f:s.alpine+s.snow<.47f))return false;
        return !WildObstacle(t,p,kind)&&!Physics.CheckSphere(p+Vector3.up*.67f,.49f,trackMask,QueryTriggerInteraction.Ignore);
    }
    // The streamed stands extend far beyond the 23 m collider band. Query
    // their immutable placement transforms directly, including fallen logs.
    bool WildObstacle(Tile tile,Vector3 p,int kind){
        var delta=p-atlas.pool;
        float along=Vector3.Dot(delta,atlas.drain);
        if(along>-57&&along<0&&Abs(delta.x*atlas.drain.z-delta.z*atlas.drain.x)<8)return true;
        if(tile.growth==null)return false;
        float margin=kind==0?.36f:.19f;
        for(int i=0;i<=(int)Species.Ochre;i++){
            var stand=tile.growth[i];
            if(stand==null||i==(int)Species.Agave)continue;
            bool log=i==(int)Species.Deadfall,rock=i==(int)Species.Stone||i==(int)Species.Ochre;
            for(int k=0;k<stand.Length;k++){
                ref readonly var m=ref stand[k];
                float dx=p.x-m.m03,dz=p.z-m.m23;
                if(Abs(dx)>8||Abs(dz)>8)continue;
                float size2=m.m00*m.m00+m.m20*m.m20;
                if(log){
                    float u=Clamp((dx*m.m00+dz*m.m20)/Max(.01f,size2),-1.6f,1.6f);
                    dx-=u*m.m00;dz-=u*m.m20;
                }
                float radius=margin+(log?.14f:(rock?.65f:.24f)*Sqrt(size2));
                if(dx*dx+dz*dz<radius*radius)return true;
            }
        }
        return false;
    }
    Animal PlaceAnimal(int kind,Vector3 p,int key,uint state,float angle){
        foreach(var a in fauna)if(!a.live&&kind==a.kind){
            a.state=state;a.at=a.home=p;a.key=key;a.live=true;
            a.run=a.pace=a.eat=a.turn=a.elapsed=a.watch=a.flinch=a.detour=0;
            a.yaw=a.bearing=angle;a.stride=a.Roll()*6.28f;a.age=a.Roll()*8;
            a.sound=2+a.Roll()*10;a.wait=1+a.Roll()*5;a.grazing=kind!=2&&a.Roll()<.7f;
            a.scale=.93f+a.Roll()*.14f;
            a.root.localScale=Vector3.one*a.scale;
            a.Pose(this,0);a.root.gameObject.SetActive(true);
            return a;
        }
        return null;
    }
    // Probe one resident cell at a time. Habitat and location are independent
    // of worker completion order. Returning to an area rebuilds the same sites.
    void Scout(Vector3 pos){
        int cell=wildlifeCell++%25;
        int x=FloorToInt(pos.x/Span)+cell%5-2,z=FloorToInt(pos.z/Span)+cell/5-2;
        int key=Key2(x,z);
        if(!nearTiles.ContainsKey(key))return;
        foreach(var a in fauna)if(a.live&&a.key==key)return;
        uint hash=unchecked((uint)(key*374761393+seed*1013904223));
        hash=(hash^(hash>>13))*1274126177u;
        float active=Pow(Abs(Cos(hour*PI/12)),3);
        bool dark=hour<6||hour>19;
        if((hash&255)>(112-50*precip))return;
        for(int test=0;test<4;test++){
            hash=1664525u*hash+1013904223u;
            Vector3 p=new Vector3((x+.1f+.8f*((hash>>8)&255)/255)*Span,0,(z+.1f+.8f*((hash>>16)&255)/255)*Span);
            var s=atlas.Sample(p.x,p.z);
            int kind=s.coast>.48f?2:s.alpine+s.snow>.48f?1:0;
            float chance=kind==2?(dark?.08f:.85f):kind==1?(dark?1:.5f):.95f-.56f*active;
            if((hash>>24)>255*chance||!WildGround(ref p,kind,false))continue;
            if(kind==2)p.y+=12+(hash&7);
            if((pos-p).sqrMagnitude>250*250)continue;
            PlaceAnimal(kind,p,key,hash,hash%360);
            break;
        }
    }
    void WildCall(Animal a,int sound){
        if(!motorSound||callTimer>0)return;
        float d=Vector3.Distance(cam.transform.position,a.at);
        if(d>82)return;
        float gain=1/(1+.077f*d)*(mode=="drive"&&cockpit?.32f:1);
        if(sound!=3||motorSound.solo==3||!PlayGull(a.at,gain))motorSound.AnimalVoice(sound,gain);
        callTimer=sound==3?.29f:.89f;WildlifeCalls++;
    }
    void Frighten(Animal a,Vector3 from){
        if(a.run<=0){WildlifeEscapes++;WildCall(a,a.kind+1);}
        a.run=a.kind==0?3.5f:a.kind==1?4.4f:2;
        a.grazing=false;a.wait=.46f;a.bearing=WildBearing(a.at-from)+(a.Roll()-.5f)*33;
    }
    void WildStep(Animal a,float dt){
        a.age+=dt;a.sound-=dt;a.wait-=dt;
        bool gull=a.kind==2,roe=a.kind==0;
        bool walking=mode=="walk";
        float v=Abs(speed);
        var source=walking?player:car.position;
        float distance=(a.at-source).magnitude;
        float startle=walking?(roe?10:7):Min(44,5+v*1.72f);
        if(gull)startle*=.68f;
        if(a.run<=0&&distance<startle)Frighten(a,source);
        bool fleeing=a.run>0;
        a.flinch=MoveTowards(a.flinch,fleeing?1:0,dt*4);
        float heading=WildBearing(source-a.at);
        a.watch=MoveTowards(a.watch,distance<startle+9?Clamp(DeltaAngle(a.yaw,heading),-37,37):0,dt*96);
        if(fleeing){
            a.run=Max(0,a.run-dt);
            if(a.run<=0){
                a.wait=1.2f+a.Roll()*1.2f;a.bearing=heading;a.grazing=false;
            }else if(a.wait<=0){
                a.bearing+=(a.Roll()-.5f)*(roe?29:58);a.wait=.43f+a.Roll();
            }
        }else if(!gull&&distance<startle+4){
            a.grazing=false;a.wait=.74f;a.bearing=heading;
        }else if(a.wait<=0){
            var home=a.home-a.at;
            a.bearing=home.sqrMagnitude>14*14?WildBearing(home):a.yaw+(a.Roll()-.5f)*182;
            a.grazing=!gull&&!a.grazing&&a.Roll()<(hour<6||hour>20?.72f:.59f);
            a.wait=1+a.Roll()*(a.grazing?5:2.25f);
        }
        bool cautious=distance<startle+4&&!fleeing;
        float goal=gull?(fleeing?10:5.6f+wind*.08f):fleeing?(roe?8.4f:7.9f):
                   a.grazing||cautious?0:roe?.64f:.93f;
        a.detour=Max(0,a.detour-dt);
        a.turn=DeltaAngle(a.yaw,a.bearing);
        if(!gull&&a.detour>0&&Abs(a.turn)>32)goal=0;
        a.yaw=MoveTowardsAngle(a.yaw,a.bearing,dt*(gull?38:fleeing?410:79));
        a.pace=MoveTowards(a.pace,goal,dt*(fleeing?16:7));
        if(gull){
            float angle=WildBearing(a.home-a.at);
            if(!fleeing)a.bearing=angle+63;
            var q=a.at+a.Forward*(a.pace*dt);
            float h=FaunaHeight(q,0);
            q.y=Max(h+2,MoveTowards(a.at.y,Max(a.home.y,h+6)+(fleeing?4:0),3*dt));
            a.at=q;
            if(a.sound<=0){WildCall(a,3);a.sound=9+16*a.Roll();}
        }else if(a.pace>.001f){
            float dist=a.pace*dt;
            var q=a.at+a.Forward*dist;
            // Follow published triangles, including their seam rule. Stay clear of
            // decks, buildings, trunks and cliffs without colliders on the animals.
            bool blocked=!nearTiles.TryGetValue(TileKey(q),out var tile);
            if(!blocked){
                q.y=tile.Ground(q.x,q.z,out float up);
                blocked=up<.89f||q.y<.24f||Abs(q.y-a.at.y)>dist*.63f+.045f;
            }
            if(!blocked){
                var s=atlas.Nearest(q.x,q.z,false);
                blocked=s.distance<6||WildObstacle(tile,q,a.kind)||
                    Physics.CheckSphere(q+Vector3.up*.62f,.43f,trackMask,QueryTriggerInteraction.Ignore);
            }
            if(blocked){
                // Prefer the open side. Hold the heading while turning rather
                // than restarting the avoidance turn on every blocked tick.
                var right=Vector3.Cross(Vector3.up,a.Forward);
                var probe=a.at+right*1.12f+a.Forward*.28f;
                bool clear=nearTiles.TryGetValue(TileKey(probe),out var next)&&
                    !WildObstacle(next,probe,a.kind)&&atlas.Nearest(probe.x,probe.z,false).distance>6;
                a.bearing=a.yaw+(clear?87:-107);a.wait=a.detour=fleeing?.43f:1.54f;a.pace=0;
            }else a.at=q;
        }
        a.stride+=dt*(gull?16:roe?Min(17,a.pace*8.1f/a.scale):Min(23,a.pace*14/a.scale));
        a.Pose(this,dt);
    }

    void TickWildlife(Vector3 pos,float dt){
        long start=Watch.GetTimestamp();
        pos=WildViewer;
        dt=Min(dt,.14f);
        callTimer-=dt;
        if(naturalWildlife&&(scoutTimer-=dt)<=0){Scout(pos);scoutTimer=.043f;}
        WildlifeCount=WildlifeFleeing=WildlifeGrazing=0;
        float best=float.PositiveInfinity;
        wildlifeSubject=null;
        foreach(var a in fauna){
            if(!a.live)continue;
            float d=(a.at-pos).sqrMagnitude;
            if(d>315*315){a.Hide();continue;}
            float interval=fullWildlife?0:d<23*23?1/90f:d<73*73?1/36f:d<156*156?1/16f:1/8f;
            a.elapsed+=dt;
            if(a.elapsed>=interval&&a.elapsed>0){WildStep(a,a.elapsed);a.elapsed=0;}
            WildlifeCount++;
            if(a.run>0)WildlifeFleeing++;
            if(a.grazing)WildlifeGrazing++;
            if(d<best){best=d;wildlifeSubject=a;WildlifeFocus=a.Centre;}
        }
        WildlifeMs=(float)((Watch.GetTimestamp()-start)*1000.0/Watch.Frequency);
    }
}

public partial class MotorSound
{
    volatile int animalTrigger,animalKind;
    volatile float animalGain;
    int animalSeen,animalVoice;
    double cryTime,cryPhase;
    float cryGain,cryHiss;
    uint crySeed=451;
    public void AnimalVoice(int type,float gain){animalKind=type;animalGain=gain;animalTrigger++;}
    float MixWildlife(float x){
        if(animalTrigger!=animalSeen){
            animalSeen=animalTrigger;animalVoice=animalKind;cryGain=animalGain;
            cryTime=cryPhase=0;
        }
        if(animalVoice==0)return x;
        cryTime+=1.0/hz;
        int kind=animalVoice;
        double t=cryTime;
        if(t>(kind==3?.79:kind==1?.28:.19)){animalVoice=0;return x;}
        crySeed=crySeed*1664525+1013904223;
        cryHiss+=.19f*((crySeed>>8)/8388608f-1-cryHiss);
        double sample;
        if(kind==3){
            if(t>.46)t-=.46;
            double f=1020+365*Math.Sin(9*t)-750*t+61*Math.Sin(84*t)+128*cryHiss;
            cryPhase+=6.2831853*f/hz;
            sample=.068*Math.Sin(Math.PI*Math.Min(1,t/.33))*
                (Math.Sin(cryPhase)+.42*Math.Sin(2*cryPhase)+.85*cryHiss);
        }else if(kind==1){
            cryPhase+=6.2831853*(154+89*Math.Exp(-21*t)+33*Math.Sin(t*65)+362*cryHiss)/hz;
            sample=.098*(1-Math.Exp(-t*162))*Math.Exp(-t*12)*
                (.68*Math.Sin(cryPhase)+.23*Math.Sin(2*cryPhase)+cryHiss*(3.9+1.34*Math.Sin(cryPhase*2)));
        }else sample=.21*cryHiss*Math.Exp(-41*(t%.095));
        return Math.Clamp(x+(float)sample*cryGain,-.95f,.95f);
    }
}
