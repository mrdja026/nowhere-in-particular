using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab
{
    public bool IsAtlas=>scene==10;
    public Atlas atlas {get;private set;}
    public Atlas.Site localSite {get;private set;}
    bool manualTemp;
    int startupIsland;
    bool parkedAtStart,tiltPrint;
    void BuildRegion(){
        atlas=new Atlas(seed,roadB);
        basins=new Catchments(atlas);
        startupIsland=(int)(((uint)seed+4)%5);
        archipelago.name="Alder • "+seed;
        graphInfo=Atlas.Version+" / 4 islands • 4 straits • 4 passes";
        PrepareBotany();
        BuildStraits();
        TunnelRock(atlas.roads[1]);
        CliffScatter();
        BuildCoast();
        StartTiles();
    }
    void ResetRegion(){
        ChartReset();
        handbrake=parkedAtStart=true;exitPanel="door";
        tiltPrint=false;
        AutoDriving=false;manualTemp=false;
        gloveOpen=highBeams=shiftDown=false;
        regionAir=0;
        localSite=atlas.Sample(car.position.x,car.position.z);
        temp=Temperature(localSite);
        ResetDepth();
    }
    public Vector3 Shoulder(int islandId){
        if(islandId==4){
            var shoulder=atlas.roads[5];
            for(float k=670;k<shoulder.length*.5f;k+=18){
                var spot=shoulder.At(k)-shoulder.Right(k)*5.32f-Vector3.up*.17f;
                var patch=atlas.Sample(spot.x,spot.z);
                if(patch.biome=="mountain"&&patch.distance>5.1f&&Abs(patch.height-spot.y)<.18f)return spot;
            }
            return shoulder.At(810)-shoulder.Right(810)*5.32f-Vector3.up*.17f;
        }
        if(islandId==0){
            var trunk=atlas.roads[0];
            return trunk.At(290)-trunk.Right(290)*5.1f;
        }
        var road=atlas.roads[4+islandId];float s=road.length*.5f-22;
        return road.At(s)+road.Right(s)*5.63f-Vector3.up*.17f;
    }
    Vector3 RegionSite(string name){
        var r=atlas.roads[1];
        return name switch{
            "hut"=>atlas.marks[0].position,
            "lip"=>atlas.lip,
            "lake" or "falls" or "cabin" or "building"=>atlas.roads[4].At(atlas.roads[4].length*.5f),
            "coast"=>atlas.roads[7].At(702),
            "bridge"=>r.At(0),
            "tunnel"=>r.At(r.tunnelStart-27),
            "station"=>atlas.roads[0].At(290),
            "fork"=>atlas.roads[0].At(318),
            "end"=>atlas.roads[3].At(atlas.roads[3].length-270),
            _=>Shoulder(startupIsland)
        };
    }
    Quaternion RegionRotation(Vector3 p){
        var n=atlas.Nearest(p.x,p.z);
        return Quaternion.LookRotation(atlas.roads[n.road].Forward(n.station));
    }
    float RegionGround(float x,float z){
        var n=atlas.Nearest(x,z,false);
        float y=n.distance<5?n.gradeY+1.8f:atlas.Height(x,z)+4;
        return Physics.Raycast(new Vector3(x,y,z),Vector3.down,out var hit,300,trackMask)?hit.point.y:-1000;
    }
    void RegionRecovery(){
        bool submerged=body.isKinematic&&car.position.y<-.76f;
        var n=atlas.Nearest(car.position.x,car.position.z);
        SetMode("drive");
        Teleport(atlas.roads[n.road].At(n.station));
        if(submerged)ignition=true;
        Note("Back on the road");
    }
    bool InBore(Vector3 p){
        var n=atlas.Nearest(p.x,p.z,false);
        return n.distance<5&&atlas.roads[n.road].Tunnel(n.station)&&p.y<n.gradeY+6;
    }
    float Temperature(Atlas.Site p)=>15+p.desert*17-p.snow*23-p.alpine*9-p.forest*2-6*cloud+3*Sin((hour-8)*PI/12);
    float regionAir;
    void RegionTick(Vector3 pos){
        var p=localSite=atlas.Sample(pos.x,pos.z);
        float dt=Time.deltaTime*rate;
        if(!manualTemp){
            float goal=weather=="snow"?Min(-3,Temperature(p)):Temperature(p);
            temp=MoveTowards(temp,goal,dt*3);
        }
        long started=System.Diagnostics.Stopwatch.GetTimestamp();
        StepWeather(dt);
        TickTrails();
        TickWildlife(mode=="walk"?player:pos,dt);
        envMs=1000f*(System.Diagnostics.Stopwatch.GetTimestamp()-started)/System.Diagnostics.Stopwatch.Frequency;
        regionAir=MoveTowards(regionAir,p.desert-p.snow*.8f-p.forest*.33f,dt*.3f);
        if(p.road>=0&&p.distance<=RoadHalfWidth(atlas.roads[p.road],p.station)+.05f){
            var r=atlas.roads[p.road];
            surface=r.surface=="track"?"dirt":r.SurfaceAt(p.station);
        }else surface=pos.y<.02f?"water":wet>.36f?"mud":"dirt";
        if(snow>.24f||p.snow>.55f)surface="snow";
        if((wet>.43f||mud>.34f)&&surface=="dirt")surface="mud";
        // A submerged vehicle stops at the bank until recovered. The wheel
        // controller remains untouched. Only deep submersion parks the body.
        if(pos.y<-.76f&&!body.isKinematic){
            body.linearVelocity=body.angularVelocity=Vector3.zero;
            body.isKinematic=true;ignition=false;handbrake=true;speed=0;
            Note("Deep water   /   R to recover");
        }
        if(Abs(pos.x)>2880||Abs(pos.z)>2880){
            Rescues++;RegionRecovery();
        }

    }

    void InspectRegion(DevState s){
        Vector3 p=mode=="drive"?car.position:cam.transform.position;
        var n=atlas.Nearest(p.x,p.z);
        InspectDepth(s);
        s.region=atlas.names[atlas.Sample(p.x,p.z).island];
        s.biome=atlas.Sample(p.x,p.z).biome;
        s.journey=journey;s.generator=Atlas.Version;s.gps=ChartInfo();
        s.road=n.road;s.roadY=n.gradeY;s.station=n.station;s.queue=Pending;
        s.terrainY=atlas.Height(p.x,p.z);s.branch=atlas.roads[n.road].branch;
    }
    void RegisterRegion(Action<string,string,string,Action<string[]>> add){
        RegisterDepth(add);
        RegisterAlder(add);
        add("island","id:0|1|2|3","1",a=>{SetMode("drive");Teleport(Shoulder(int.Parse(a[1])));});
        add("route","road:0|1|2|3|4|5|6|7 metres:float/0/9500","5 490",a=>{
            var r=atlas.roads[int.Parse(a[1])];float s=DevNum(a[2]);
            if(s>r.length)throw new ArgumentException("Beyond end of road");
            SetMode("drive");Teleport(r.At(s));
        });
        add("tile","x:int z:int action:load|unload","-5 -6 load",a=>{
            int x=int.Parse(a[1]),z=int.Parse(a[2]);
            if(x< -30||x>29||z< -30||z>29)throw new ArgumentException("Outside region");
            ForceRegionTile(Key2(x,z),a[3]=="load");
        });
        add("gps","display:map|drive","map",a=>{SetMode("drive");cockpit=true;ChartFocus=a[1]=="map";});
        add("discovery","id:0|1|2|3 state:show|hide","0 show",a=>discovered[int.Parse(a[1])]=a[2]=="show");
        add("survey","","",a=>ExportGraph());
        add("climate","temperature:auto|manual","auto",a=>manualTemp=a[1]=="manual");
    }
    void ExportGraph(){
        using var log=new StreamWriter(Path.Combine(output,"network-"+seed+".csv"));
        log.WriteLine("seed,road,island,s,x,y,z,ground,type,biome,moisture,bridge,tunnel");
        foreach(var r in atlas.roads)for(int i=0;i<r.points.Length;i++){
            var p=r.points[i];var n=atlas.Sample(p.x,p.z);float s=r.station[i];
            log.WriteLine(FormattableString.Invariant($"{seed},{r.id},{r.island},{s:F3},{p.x:F3},{p.y:F3},{p.z:F3},{n.height:F3},{r.SurfaceAt(s)},{n.biome},{n.moisture:F2},{r.Bridge(s)},{r.Tunnel(s)}"));
        }
    }
}
