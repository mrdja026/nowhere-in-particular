using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab
{
    public bool IsAtlas=>scene==10;
    public Atlas atlas {get;private set;}
    public Atlas.Site localSite {get;private set;}
    float drying;
    bool manualTemp;
    int startupIsland;
    bool parkedAtStart,tiltPrint;
    void BuildRegion(){
        atlas=new Atlas(seed,roadB);
        startupIsland=(int)(((uint)seed+4)%5);
        archipelago.name="Soundings • "+seed;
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
        drying=0;
    }
    public Vector3 Shoulder(int islandId){
        if(islandId==4){
            var shoulder=atlas.roads[5];
            return shoulder.At(405)-shoulder.Right(405)*5.32f-Vector3.up*.17f;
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
        var n=atlas.Nearest(car.position.x,car.position.z);
        SetMode("drive");
        Teleport(atlas.roads[n.road].At(n.station));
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
        regionAir=MoveTowards(regionAir,p.desert-p.snow*.8f-p.forest*.33f,dt*.3f);
        if(p.distance<4.3f){
            var r=atlas.roads[p.road];
            surface=r.surface=="track"?"dirt":r.surface;
        }else surface=pos.y<.02f?"water":wet>.36f?"mud":"dirt";
        if(snow>.24f||p.snow>.55f)surface="snow";
        if(wet>.43f&&surface=="dirt")surface="mud";
        if(pos.y< -1.2f||Abs(pos.x)>1400||Abs(pos.z)>1400){
            Rescues++;RegionRecovery();
        }
        if((drying+=dt)>24){
            drying=0;
            if(prints!=null)foreach(var mark in prints)if(mark)mark.gameObject.SetActive(false);
        }
    }

    void InspectRegion(DevState s){
        Vector3 p=mode=="drive"?car.position:cam.transform.position;
        var n=atlas.Nearest(p.x,p.z);
        s.region=atlas.names[atlas.Sample(p.x,p.z).island];
        s.biome=atlas.Sample(p.x,p.z).biome;
        s.journey=journey;s.generator=Atlas.Version;s.gps=ChartInfo();
        s.road=n.road;s.roadY=n.gradeY;s.station=n.station;s.queue=Pending;
        s.terrainY=atlas.Height(p.x,p.z);s.branch=atlas.roads[n.road].branch;
    }
    void RegisterRegion(Action<string,string,string,Action<string[]>> add){
        add("island","id:0|1|2|3","1",a=>{SetMode("drive");Teleport(Shoulder(int.Parse(a[1])));});
        add("route","road:0|1|2|3|4|5|6|7 metres:float/0/5000","5 490",a=>{
            var r=atlas.roads[int.Parse(a[1])];float s=DevNum(a[2]);
            if(s>r.length)throw new ArgumentException("Beyond end of road");
            SetMode("drive");Teleport(r.At(s));
        });
        add("tile","x:int z:int action:load|unload","-5 -6 load",a=>{
            int x=int.Parse(a[1]),z=int.Parse(a[2]);
            if(x< -14||x>13||z< -14||z>13)throw new ArgumentException("Outside region");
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
            log.WriteLine(FormattableString.Invariant($"{seed},{r.id},{r.island},{s:F3},{p.x:F3},{p.y:F3},{p.z:F3},{n.height:F3},{r.surface},{n.biome},{n.moisture:F2},{r.Bridge(s)},{r.Tunnel(s)}"));
        }
    }

    void BuildCoast(){
        var sector=new Sector{root=archipelago};
        var sea=new Faces(1);
        sea.Quad(new Vector3(-3600,0,-3600),new Vector3(-3600,0,3600),new Vector3(3600,0,3600),new Vector3(3600,0,-3600),0);
        var waterSheet=sea.Mesh();
        waterSheet.uv=Array.ConvertAll(waterSheet.vertices,p=>new Vector2(.036f*p.x,.089f*p.z));
        waterSheet.RecalculateTangents();
        WorldMesh(sector,"Tide",waterSheet,new[]{fernWater},false).GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var curtain=new Faces(2);
        var spindrift=Paint("Silver spindrift",new Color(.82f,.91f,.93f),.4f);
        spindrift.SetColor("_EmissiveColor",new Color(180,235,255));
        FernMap(spindrift,"Spume",.76f);
        var side=Vector3.Cross(Vector3.up,atlas.drain);
        Vector3 At(float u,float drop,float offset){
            float v=52-19*drop-.83f*Sin(u*1.8f)-1.7f*Sin(drop*PI);
            float h=37.8f-39*drop*drop+.23f*Sin(u*7.1f+4*drop);
            return atlas.pool+atlas.drain*(v+offset+.35f*Sin(u*2))+side*u*(.8f+drop*.43f)+Vector3.up*h;
        }
        for(int i=-17;i<17;i++){
            float x=i*.5f;
            for(int j=0;j<26;j++){
                float v=j/25f,w=(j+1)/25f;
                curtain.Quad(At(x,w,0),At(x,v,0),At(x+.5f,v,0),At(x+.5f,w,0),0);
                if(Sin(i*4.1f+v*6)+.53f>0)curtain.Quad(At(x,w,-.082f),At(x,v,-.082f),At(x+.18f,v,-.082f),At(x+.18f,w,-.082f),1);
            }
        }
        for(int i=0;i<280;i++){
            var p=atlas.pool+atlas.drain*(30+2*Sin(i*7.31f)+4*Pow(Sin(i*3.77f),2))+side*(12*Sin(i*3.77f))+Vector3.up*(.08f+.08f*Sin(i*.75f));
            curtain.Quad(p,p+atlas.drain*.54f,p+atlas.drain*.54f+side*1.2f,p+side*1.2f,1);
        }
        for(int i=0;i<80;i++){
            float q=i*.25f-10;
            var v=atlas.pool+atlas.drain*(29+.21f*Sin(2*q)+.72f*Cos(q))+side*q;
            var a=v+Vector3.up*(.16f+.11f*Cos(i));
            var b=v+atlas.drain*(2+.5f*Cos(q))+Vector3.up*(.32f+.29f*Sin(3.8f*q));
            curtain.Quad(a,b,b+side*.33f,a+side*.4f,1);
        }
        var falls=curtain.Mesh();
        falls.uv=Array.ConvertAll(falls.vertices,p=>new Vector2(.28f*Vector3.Dot(p,side),.085f*p.y+.031f*Vector3.Dot(p,atlas.drain)));
        falls.RecalculateTangents();
        WorldMesh(sector,"Veil",falls,new[]{fernFalls,spindrift},false);
        regionMeshes.AddRange(sector.owned);
        // Rotate the existing furnished lodge about its footprint. The local door faces west.
        var p0=atlas.marks[0];
        var house=Knob(archipelago,Vector3.zero,"Silver Inlet");
        FernHut(new Sector{root=house});
        FinishLodge(house);
        house.rotation=Quaternion.FromToRotation(Vector3.left,p0.forward);
        house.position=p0.position-house.rotation*p0.position;
        var gas=Knob(archipelago,Vector3.zero,"Petrol");
        WorldLandmark("station",atlas.pump,gas);
        gas.rotation=Quaternion.FromToRotation(Vector3.left,atlas.roads[0].Right(290));
        gas.position=atlas.pump-gas.rotation*atlas.pump;
        for(int i=1;i<4;i++){
            var site=atlas.marks[i];
            var stand=Knob(archipelago,site.position,site.name);
            stand.rotation=Quaternion.LookRotation(site.forward);
            PlaceMonument(i,stand);
        }
    }
}
