using System;
using UnityEngine;
using static UnityEngine.Mathf;

// One water budget per 96 m catchment. Flux is gathered only after all cells
// have advanced. A dormant tile therefore receives exactly the same history.
public sealed class Catchments {
    public const int Width=60;
    public struct Store {
        public float powder,water,soil,runoff,drift;
        public float Pool=>Clamp01((water-.42f)*1.73f);
    }
    public readonly Store[] state=new Store[Width*Width];
    readonly float[] incoming=new float[Width*Width],temperature=new float[Width*Width],retention=new float[Width*Width];
    readonly int[] drain=new int[Width*Width];
    public static int Index(Vector3 p)=>Clamp(FloorToInt(p.x/96)+30,0,59)+60*Clamp(FloorToInt(p.z/96)+30,0,59);
    public Catchments(Atlas map){
        float[] floor=new float[state.Length];
        for(int i=0;i<state.Length;i++){
            var site=map.Sample((i%Width-29.5f)*96,(i/Width-29.5f)*96);
            floor[i]=site.height;
            temperature[i]=15+17*site.desert-23*site.snow-9*site.alpine-2*site.forest;
            retention[i]=.27f+.48f*site.moisture;
            state[i].powder=site.snow*.47f;
        }
        for(int i=0;i<state.Length;i++){
            int low=i;
            for(int k=-1;k<=1;k++)for(int j=-1;j<=1;j++){
                int next=i+j+k*Width;
                if((uint)next<floor.Length&&Abs(next%Width-i%Width)<=1&&floor[next]<floor[low])low=next;
            }
            drain[i]=low;
        }
    }
    public void Advance(float dt,float rain,float bias,bool absolute,bool routeWater){
        Array.Clear(incoming,0,incoming.Length);
        for(int i=0;i<state.Length;i++){
            ref var s=ref state[i];
            float c=bias+(absolute?0:temperature[i]);
            float flakes=rain*Clamp01(.5f-c*.5f);
            float melt=Min(s.powder,Max(0,c)*.00155f*dt);
            s.powder=Clamp01(s.powder+flakes*.016f*dt-melt);
            float evaporation=(.0012f+Max(c,0)*.00072f)*(1-rain);
            float wet=Max(0,s.water+melt+dt*((rain-flakes)*.038f-evaporation));
            float flux=Min(wet,Max(0,wet-retention[i])*Min(1,.34f*dt));
            s.runoff=flux/dt;
            if(routeWater&&drain[i]!=i)incoming[drain[i]]+=flux;
            s.water=Clamp01(wet-flux);
            s.soil=MoveTowards(s.soil,s.water*retention[i],dt*(s.water>s.soil?.021f:.004f));
            s.drift=Max(0,s.drift-dt*(.0012f+.006f*rain+.000078f*Max(0,c)));
        }
        for(int i=0;i<state.Length;i++)state[i].water=Min(1,state[i].water+incoming[i]);
    }
}
public partial class Lab {
    Catchments basins;
    bool routed=true;
    float hydroClock,age,erosion;
    Catchments.Store previous;
    public float PoolDepth=>basins.state[Catchments.Index(car.position)].Pool;
    void ResetDepth(){
        age=hydroClock=erosion=0;routed=true;
        previous=default;skyAuto=true;clearing=-100;
        ResetMantle();ResetTrails();ResetWalker();ResetWildlife();ResetCoat();
    }
    void StepWeather(float dt){
        hour=Repeat(hour+dt/75,24);
        age+=dt;hydroClock+=dt;
        erosion+=dt*(1+4*precip+Max(0,temp)*.065f);
        ref var s=ref basins.state[Catchments.Index(car.position)];
        // Manual scalar overrides edit the local store only. Never carry one
        // tile's snow to the next just because the vehicle crossed a boundary.
        if(snow!=previous.powder)s.powder=snow;
        if(mud!=previous.soil)s.soil=mud;
        if(wet!=previous.water)s.water=wet;
        if(rut!=previous.drift)s.drift=rut;
        while(hydroClock>=.5f){
            bool absolute=manualTemp||weather=="snow";
            basins.Advance(.5f,weather=="fog"?0:precip,absolute?temp:-6*cloud+3*Sin((hour-8)*PI/12),absolute,routed);
            hydroClock-=.5f;
        }
        previous=s;snow=s.powder;wet=s.water;mud=s.soil;flow=s.runoff;rut=s.drift;
    }
    void RegisterDepth(Action<string,string,string,Action<string[]>> add){
        RegisterWildlife(add);
        add("canopy","extra:on|off","on",a=>canopyEnabled=a[1]=="on");
        add("biome","type:forest|snow|desert|coast|mountain","snow",a=>{
            SetMode("drive");Teleport(Shoulder(Array.IndexOf(new[]{"forest","snow","desert","coast","mountain"},a[1])));
        });
        add("hydrology","model:local|routed","routed",a=>routed=a[1]=="routed");
        add("coat","mud:float/0/1 snow:float/0/1 frost:float/0/1","0.4 0.8 0.5",a=>SetCoat(DevNum(a[1]),DevNum(a[2]),DevNum(a[3])));
        add("glass","detail:coarse|fine","fine",a=>GlassFine=a[1]=="fine");
        add("advance","seconds:float/0/900","45",a=>StepWeather(DevNum(a[1])));
        add("look","yaw:float/-360/360 pitch:float/-80/86","0 86",a=>{yaw=DevNum(a[1]);pitch=DevNum(a[2]);});
        add("soil","snow:float/0/1 wet:float/0/1 mud:float/0/1","0.7 0.3 0.2",a=>{
            snow=DevNum(a[1]);wet=DevNum(a[2]);mud=DevNum(a[3]);StepWeather(0);
        });
    }
    void InspectDepth(DevState s){
        s.leftSole=LeftBoot;s.rightSole=RightBoot;s.walker=WalkerVisible;
        s.elapsedWeather=age;s.puddle=PoolDepth;s.trailCount=TrailCount;s.boots=bootStamps;s.tyres=wheelStamps;
        s.glassFine=GlassFine;s.vehicleMud=CoatMud;s.vehicleSnow=CoatSnow;s.vehicleDirt=CoatDirt;s.glass=GlassCover;s.frost=CoatFrost;
        s.animals=WildlifeCount;s.fleeing=WildlifeFleeing;s.grazing=WildlifeGrazing;s.escapes=WildlifeEscapes;s.animal=WildlifeFocus;
        s.environmentMs=envMs;s.wildlifeMs=WildlifeMs;s.coatMs=CoatMs;
    }
}
