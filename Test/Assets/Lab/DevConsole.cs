using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

public partial class Lab
{
    public bool AutoDriving, SuppressUI, DevBusy, DevPanel;
    public float AutoTarget;
    [Serializable] public class DevState
    {
        public string generator,region,gps;
        public int trailCount,boots,tyres,animals,fleeing,grazing,escapes;
        public bool walker,glassFine,scans,doorClosed;
        public int pebbles,mixMode,bedClips;
        public string sole,stepClip;
        public float lodBias,walkSpeed,callbackMs;
        public Vector3 leftSole,rightSole,animal;
        public float environmentMs,coatMs,wildlifeMs,vehicleMud,vehicleDirt,vehicleSnow,frost,glass,puddle,elapsedWeather;
        public int road,queue; public float station;
        public int frame, seed, scene, gear, contacts, chunks, width, height;
        public string journey,build, scenario, weather, surface, preset, scaling, mode, tool, biome, graph, rare, candidates;
        public Vector3 car, player, camera, angles;
        public bool tiltShift,branch,manual, diff, ignition, lights, radio, wipers, handbrake, collision, fault, cockpit, crashed, shadows, vegetation;
        public float grooveMetres,focusMetres,exposureEV,fov, speed, travel, traction, torque, rpm, fuel, damage, hour, temp, wind, cloud, precip, snow, wet, mud, flow, rut, rate, terrainY, roadY;
        public double cpuMs, gpuMs, frameMs, chunkMs, memoryMiB, vramMiB=-1;
    }

    [Serializable] public class DevResult
    {
        public bool ok;
        public string command, diagnostic;
        public DevState result;
    }
    [Serializable] public class DevSpec
    {
        public string name, parameters, example;
        [NonSerialized] public Action<string[]> execute;
    }
    [Serializable] public class DevCatalogue { public List<DevSpec> commands = new List<DevSpec>(); }
    public DevCatalogue catalogue = new DevCatalogue();
    readonly Dictionary<string,DevSpec> devCommands = new Dictionary<string,DevSpec>();
    static readonly CultureInfo invDev = CultureInfo.InvariantCulture;

    public DevState InspectDev()
    {
        Vector3 p=car ? car.position : Vector3.zero;
        var state=new DevState {
            journey=Path.GetFileName(output),grooveMetres=maxGroove,focusMetres=focus,exposureEV=artExposure,frame=Time.frameCount, scene=scene, seed=seed, gear=gear, chunks=chunks, contacts=contacts,
            width=Screen.width,height=Screen.height,build=buildId,scenario=devCase,weather=weather,
            surface=surface,preset=cinematic ? "cinematic":"performance",scaling=upscale ? "upscaled":"native",
            biome="coastal forest", graph=graphInfo, rare=rare, mode=mode,tool=tool, car=p,player=player,
            camera=cam.transform.position,angles=cam.transform.eulerAngles,fov=cam.fieldOfView,
            candidates=string.Concat(Array.ConvertAll(new[]{geoB,roadB,vehicleB,streamB,envB,interactB,artB},v=>v?"B":"A")),
            tiltShift=IsAtlas&&tiltPrint,branch=branchRoute,manual=manual,diff=diff,ignition=ignition,lights=lights,wipers=wipers,radio=radio,handbrake=handbrake,
            collision=collision, fault=fault,cockpit=cockpit,crashed=crashed,shadows=shadows,vegetation=vegetation,
            speed=speed,travel=travel,traction=traction,torque=torque,rpm=rpm,fuel=fuel,damage=damage,hour=hour,temp=temp,
            wind=wind,cloud=cloud,precip=precip,snow=snow,wet=wet,mud=mud,flow=flow,rut=rut,rate=rate,
            terrainY=TerrainY(p.x,p.z),roadY=RoadY(p.z), cpuMs=devCPU,gpuMs=devGPU,frameMs=Time.unscaledDeltaTime*1000,
            chunkMs=chunkMs,memoryMiB=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576.0
        };
        if(IsAtlas){
            InspectRegion(state);
            state.lodBias=QualitySettings.lodBias;state.walkSpeed=walkMps;
            state.scans=RoadMapsReady;state.pebbles=RoadScatterCount;state.doorClosed=lodgeClosed;
            if(WalkerVisible)state.sole=SoleMaterial(LeftBoot);
            if(motorSound){
                state.mixMode=motorSound.solo;state.stepClip=motorSound.LastClip;
                state.bedClips=motorSound.BedCount;state.callbackMs=motorSound.audioMs;
            }
        }
        return state;
    }

    public DevResult DevCommand(string line)
    {
        var r=new DevResult {command=line, diagnostic="OK"};
        try {
            var words=(line??"").Trim().ToLowerInvariant().Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            if(words.Length==0 || !devCommands.TryGetValue(words[0],out DevSpec spec)) throw new ArgumentException("Unknown command");
            var types=spec.parameters.Split(new[]{' '}, StringSplitOptions.RemoveEmptyEntries);
            if(words.Length!=types.Length+1) throw new ArgumentException("Usage: "+spec.name+" "+spec.parameters);
            for(int i=0;i<types.Length;i++) {
                string type=types[i].Split(':')[1], val=words[i+1];
                if(type=="int") { int.Parse(val,invDev); continue; }
                if(type.StartsWith("float")) {
                    float f=DevNum(val);
                    string[] b=type.Split('/');
                    if(float.IsNaN(f)||float.IsInfinity(f)||(b.Length==3 && (f<DevNum(b[1])||f>DevNum(b[2])))) throw new ArgumentException(types[i]);
                } else if(Array.IndexOf(type.Split('|'),val)<0) throw new ArgumentException(types[i]);
            }
            spec.execute(words);
            r.ok=true;
        } catch(Exception ex) { r.diagnostic=ex.Message; }
        r.result=InspectDev();
        devMessage=(r.ok?"OK  ":"FAIL  ")+line+"  "+(r.ok?"":r.diagnostic);
        if(!DevBusy) File.AppendAllText(Path.Combine(output,"commands.ndjson"),JsonUtility.ToJson(r)+"\n");
        return r;
    }
    static float DevNum(string s)=>float.Parse(s,NumberStyles.Float,invDev);
    static Vector3 DevXYZ(string[] a)=>new Vector3(DevNum(a[1]),DevNum(a[2]),DevNum(a[3]));
    Vector3 DevOnRoad(float z)=>IsAtlas?atlas.roads[0].At(z):new Vector3(RoadX(z),RoadY(z),z);
    void DevRegister()
    {
        void Add(string name,string type,string eg,Action<string[]> f) {
            var d=new DevSpec{name=name,parameters=type,example=(name+" "+eg).Trim(),execute=f};
            catalogue.commands.Add(d); devCommands.Add(name,d);
        }
        void Toggle(string name,Action<bool> action) => Add(name,"enabled:on|off","on",a=>action(a[1]=="on"));
        void Scalar(string name,string bounds,string example,Action<float> action)=>Add(name,"value:float/"+bounds,example,a=>action(DevNum(a[1])));
        const string xyz="x:float/-10000/10000 y:float/-1000/10000 z:float/-10000/10000";
        if(IsAtlas)RegisterRegion(Add);
        Add("inspect","","",a=>{});
        if(IsIsland){
            Add("site","name:start|coast|bridge|tunnel|station|fork|cabin|falls|lake|end","lake",a=>Teleport(IslandSite(a[1])));
            Add("seat","distance:float/33/69 height:float/154/171 pitch:float/0/27 fov:float/48/88","52 164 11 65",a=>AdjustSeat(DevNum(a[1])*.01f,DevNum(a[2])*.01f,DevNum(a[3]),DevNum(a[4])));
            Add("press",(IsAtlas?"name:scale|north|places|":"name:")+"ignition|lights|wipers|radio|brake|gear|manual|lock|horn|beam|locker|door|passenger|bonnet|boot","lights",a=>RequestCab(a[1]));
        }
        Add("seed","value:int","711",a=>ResetLab(int.Parse(a[1],invDev)));
        Add("regenerate","","",a=>ResetLab(seed));
        Add("teleport",xyz,"0 10 0",a=>Teleport(DevXYZ(a)));
        Add("spawn",xyz,"0 10 0",a=>SpawnCar(DevXYZ(a)));
        Scalar("road","-100/3000","90",z=>Teleport(DevOnRoad(z)));
        Add("find","kind:cabin|station|building|bridge|tunnel","bridge",a=>Teleport(FindSite(a[1])));
        Add("landmark","kind:cabin|station|building","station",a=>Landmark(a[1],car.position+Vector3.right*10));
        Add("chunk","index:int action:load|unload","2 load",a=>ForceChunk(int.Parse(a[1],invDev),a[2]=="load"));
        Add("recover","","",a=>Recover());
        Add("roll","","",a=>{car.rotation=Quaternion.AngleAxis(180,car.forward)*car.rotation; Physics.SyncTransforms();});
        Scalar("damage","0/100","45",v=>damage=v);
        Scalar("fuel","0/100","20",v=>fuel=v);
        Toggle("branch",v=>branchRoute=v);
        Toggle("manual",v=>manual=v); Toggle("diff",v=>diff=v); Toggle("collision",v=>collision=v); Toggle("cockpit",v=>cockpit=v);
        Add("surface","kind:asphalt|gravel|dirt|snow|mud|water","mud",a=>surface=a[1]);
        Add("weather","kind:clear|rain|snow|fog","rain",a=>Weather(a[1]));
        Scalar("time","0/24","17",v=>{hour=v;ApplyLook();});
        Scalar("temp","-60/60","-6",v=>{temp=v;manualTemp=true;});
        Scalar("wind","0/100","5",v=>wind=v);
        Scalar("cloud","0/1","0.6",v=>cloud=v);
        Scalar("precip","0/1","0.8",v=>precip=v);
        Scalar("snow","0/1","0.6",v=>snow=v);
        Scalar("wet","0/1","0.8",v=>wet=v);
        Scalar("mud","0/1","0.7",v=>mud=v);
        Scalar("flow","0/1","0.3",v=>{flow=v;cells[123].y=v;if(envB)front?.SetData(cells);});
        Scalar("rut","0/1","0.15",v=>{rut=v;for(int i=0;i<1024;i++)if(Mathf.Abs(i%32-16)==3)cells[i].z=v;if(envB)front?.SetData(cells);});
        Scalar("rate","0/1000","0",v=>rate=v);
        Add("rare",IsAtlas?"kind:auto|none|aurora|rainbow|meteor|lenticular|halo":"kind:none|aurora|rainbow|meteor","aurora",a=>{rare=a[1];skyAuto=rare=="auto";});
        Add("preset","quality:cinematic|performance scale:native|upscaled","performance native",a=>{cinematic=a[1]=="cinematic";upscale=a[2]=="upscaled";ApplyLook();});
        Toggle("shadows",v=>{shadows=v;ApplyLook();});
        Scalar("focus",IsAtlas?"0.5/300":"0.5/100","18",v=>focus=v);
        Scalar("exposure","-3/3","1",v=>artExposure=v);
        Scalar("zoom","14/85","41",v=>zoom=v);
        Scalar("clip","50/2500","900",v=>cam.farClipPlane=v);
        Scalar("lod","0.2/4","1",v=>QualitySettings.lodBias=v);
        Toggle("overlays",v=>overlays=v);
        Toggle("vegetation",v=>{vegetation=v;if(!IsAtlas)BuildWorld();});
        Add("candidate","system:geo|road|vehicle|stream|env|interact|art value:a|b","stream b",a=>{
            bool v=a[2]=="b";
            switch(a[1]) {
                case "geo":geoB=v;break; case "road":roadB=v;break; case "vehicle":vehicleB=v;break;
                case "stream":streamB=v;break;case "env":envB=v;break;case "interact":interactB=v;break;
                case "art":artB=v;ApplyLook();return;
            }
            ResetLab(seed);
        });
        Add("mode","value:walk|drive|free","walk",a=>SetMode(a[1]));
        Add("tool","value:none|camera|wrench|can","camera",a=>tool=a[1]);
        Add("aim","target:ignition|lights|wipers|radio|handbrake","radio",a=>AimSwitch(a[1]));
        Add("interact","target:ignition|lights|wipers|radio|handbrake|door|wrench|can|photo","lights",a=>{if(IsAtlas&&a[1]=="photo")DevCapture("photo");else Interact(a[1]);});
        Add("reset","","",a=>{tool="none";cockpit=lights=wipers=radio=handbrake=false;ignition=true;SetMode("drive");});
        Add("camera",xyz+" pitch:float yaw:float fov:float/10/120","-4 6 -7 13 22 60",a=>{
            SetMode("free");cam.transform.SetPositionAndRotation(DevXYZ(a),Quaternion.Euler(DevNum(a[4]),DevNum(a[5]),0));cam.fieldOfView=DevNum(a[6]);
        });
        Add("view",xyz+" pitch:float yaw:float fov:float/10/120","-4 2.3 -6 6 20 52",a=>{
            SetMode("free");cam.transform.SetPositionAndRotation(DevOnRoad(0)+DevXYZ(a),Quaternion.Euler(DevNum(a[4]),DevNum(a[5]),0));cam.fieldOfView=DevNum(a[6]);
        });
        Add("inside","","",a=>{ SetMode("walk");player=IsAtlas?atlas.marks[0].position+Vector3.up*1.65f:FindSite("cabin")+new Vector3(14,1.65f,0); });
        Add("photo","","",a=>{if(IsAtlas)DevCapture("photo");else Photo();});
        Add("capture","","",a=>DevCapture());
        if(IsAtlas)Add("run","suite:winter|garage|alder|nostalgia|footing|wear|listenbank|squall|ramble|stride|contact|passage|survey4|repair|film|listen|body|depth|wild|sky|glass|ab|soak|cross|loop|repeat|reverse|passes|backroads|views|field|brake|fault|park|survey|upload","cross",a=>StartRegionTest(a[1]));
        else Add("run","suite:smoke|road|bench|looks|video|suite|experiments","smoke",a=>DevStart(a[1],null,false));
        File.WriteAllText(Path.Combine(output,"catalogue.json"),JsonUtility.ToJson(catalogue,true));
    }

    string devCase="manual", devText="road 90", devMessage="Choose a command, edit the parameters and run.";
    Vector2 devScroll;
    int devPage=1;
    string[] devPages={"","Console","World","Vehicle","Weather","Rendering","Camera","Scenarios","Capture","Profile","Replay"};
    void DevToggle(int p) {
        DevPanel=!DevPanel||devPage!=p;devPage=p;
        if(DevPanel){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
    }
    public void DevTick()
    {
        if(scene==0)return;
        DevTiming();
        if(DevBusy)return;
        for(int i=1;i<=5;i++) if(Input.GetKeyDown((KeyCode)((int)KeyCode.F1+i-1))) DevToggle(i);
        if(Input.GetKeyDown(KeyCode.F6)) SetMode(mode=="free"?"drive":"free");
        if(Input.GetKeyDown(KeyCode.F7)) DevToggle(7);
        if(Input.GetKeyDown(KeyCode.F8)) DevCapture();
        if(Input.GetKeyDown(KeyCode.F9)) DevToggle(9);
        if(Input.GetKeyDown(KeyCode.F10)) DevToggle(10);
    }
    public void DevGUI()
    {
        if(!DevPanel||SuppressUI||scene==0)return;
        var s=InspectDev();
        int savedDepth=GUI.depth; GUI.depth=-20;
        var savedMatrix=GUI.matrix;
        float scale=Mathf.Clamp(Screen.height/820f,.85f,1.85f);
        GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
        float w=Mathf.Min(Screen.width/scale-20,680),h=Mathf.Min(780,Screen.height/scale-20);
        Fill(10,10,w,h,ink);Fill(10,10,w,3,amber);
        GUILayout.BeginArea(new Rect(24,23,w-28,h-26));
        GUI.contentColor=amber;
        GUILayout.Label("NOWHERE   /   FIELD LAB      •      F"+devPage+"   "+devPages[devPage].ToUpperInvariant()+"      •      "+devCase);
        GUILayout.BeginHorizontal();
        GUI.contentColor=cream;
        foreach(int i in new[]{1,2,3,4,5,7,9,10}) if(GUILayout.Button(devPages[i]))devPage=i;
        if(GUILayout.Button("×"))DevPanel=false;
        GUILayout.EndHorizontal();
        GUILayout.Label($"Seed {seed}   •   {s.candidates}   •   {s.car:F1}   •   {speed:F1} m/s   •   {chunks} chunks");
        if(devPage==2&&IsAtlas)GUILayout.Label($"{s.region} / {s.biome}   R{s.road} @ {s.station:F0} m   Pending {s.queue}   {s.gps}");
        if(IsAtlas&&devPage==2)GUILayout.Label($"Maps {s.scans}   •   scatter {s.pebbles}   •   LOD {s.lodBias:F2}   •   left {s.sole}   •   last {s.stepClip}   •   DSP {s.callbackMs:F2} ms");
        if(devPage==2) GUILayout.Label($"{graphInfo}\nRoad {s.roadY:F2} m   Terrain {s.terrainY:F2} m   Chunk {(IsAtlas?TileKey(s.car):Mathf.FloorToInt(s.car.z/80))}   {chunkMs:F2} ms");
        if(devPage==3) GUILayout.Label($"{contacts} contacts   {travel:F3} m travel   {torque:F0} Nm   {traction:F2} grip   {surface}\nGear {gear}   {rpm:F0} RPM   Fuel {fuel:F1}   Damage {damage:F1}   Manual {manual}   Lock {diff}");
        if(devPage==4) GUILayout.Label($"{hour:F2} h   {weather}   {temp:F1} °C   Wind {wind:F1}   Cloud {cloud:F1}   Precip {precip:F1}   x{rate}\nSnow {snow:F3}   Wet {wet:F3}   Mud {mud:F3}   Flow {flow:F3}   Rut {rut:F3}");
        if(devPage==5) GUILayout.Label($"{s.width} × {s.height}   {s.preset}   {s.scaling}   Shadows {shadows}   Vegetation {vegetation}\nCamera {s.camera:F1}   FOV {s.fov:F0}   Culling {cam.farClipPlane:F0} m   LOD ×{QualitySettings.lodBias:F1}");
        if(IsAtlas&&devPage==5)GUILayout.Label($"Scans {s.scans}   Chips {s.pebbles}   Sole {s.sole}   Clip {s.stepClip}   Beds {s.bedClips}   DSP {s.callbackMs:F3} ms");
        if(IsAtlas&&devPage==7){
            GUILayout.BeginHorizontal();
            foreach(string name in new[]{"start","bend","lodge","lookout","dirt"})
                if(GUILayout.Button("Alder "+name))DevCommand("alder "+name);
            GUILayout.EndHorizontal();
        }
        if(devPage==7&&IsIsland){
            GUILayout.Label(IsAtlas?"Alder / Select a crossing or enter route ID and distance":"Silver Inlet / Choose a reproducible road position");
            if(IsAtlas){GUILayout.BeginHorizontal();for(int i=0;i<4;i++)if(GUILayout.Button(atlas.names[i]))DevCommand("island "+i);GUILayout.EndHorizontal();}
            GUILayout.BeginHorizontal();
            foreach(string name in new[]{"start","bridge","tunnel","station","fork","cabin","lake","end"})
                if(GUILayout.Button(name))DevCommand("site "+name);
            GUILayout.EndHorizontal();
        }
        if(devPage==7&&!IsIsland) {
            GUILayout.BeginHorizontal();
            foreach(string name in new[]{"smoke","road","looks","bench","video","experiments"}) if(GUILayout.Button(name))DevStart(name,null,false);
            GUILayout.EndHorizontal();
        }
        if(devPage==9) GUILayout.Label(DevProfileText());
        if(devPage==10) {
            GUILayout.Label(devLast??"Run smoke to create a reproduction.");
            if(IsAtlas)GUILayout.Label("Replay a run with tools/phase41/ride.ps1 -Replay <run> in a new output folder.");
            if(devLast!=null&&GUILayout.Button("Replay export"))DevStart("",devLast,false);
        }
        GUILayout.BeginHorizontal();
        devText=GUILayout.TextField(devText,150);
        if(GUILayout.Button("Run",GUILayout.Width(64))) DevCommand(devText);
        GUILayout.EndHorizontal();
        GUILayout.Label(devMessage);
        devScroll=GUILayout.BeginScrollView(devScroll);
        foreach(var c in catalogue.commands) {
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(c.example,GUILayout.Width(200)))devText=c.example;
            GUILayout.Label(c.parameters);
            GUILayout.EndHorizontal();
        }
        GUILayout.EndScrollView();
        GUILayout.EndArea();GUI.depth=savedDepth;GUI.contentColor=Color.white;GUI.matrix=savedMatrix;
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Field Lab/Dashboard in Play Mode")]
    static void EditorDev()
    {
        Lab lab=UnityEngine.Object.FindFirstObjectByType<Lab>();
        if(Application.isPlaying&&lab&&lab.scene>0) lab.DevToggle(1);
    }
#endif
}
