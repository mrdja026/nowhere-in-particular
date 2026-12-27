using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

public partial class Lab
{
    [Serializable] public class DevStep { public int at; public string command; }
    [Serializable] public class DevScenario
    {
        public string name,group,expected,variants;
        public string[] setup,checks,cleanup;
        public DevStep[] steps;
        public int seed,warmup,frames,hz,inject;
        public float speed,minDistance;
        public bool video;
    }
    [Serializable] public class DevPlan { public DevScenario[] cases; }
    [Serializable] public class DevRecord
    {
        public string build,unity,cpu,gpu,api,os,platform,utc,observed,verdict,replayOf,expectedReplay;
        public int memoryMiB,gpuCapacityMiB,vsync,targetFPS;
        public bool restored, matchedReplay;
        public DevScenario config;
        public DevState initial,measuredFrom,final,restoredState;
        public DevMetrics metrics;
        public List<DevResult> commands=new List<DevResult>();
        public List<string> assertions=new List<string>(),captures=new List<string>(),warnings=new List<string>();
    }
    DevRecord devRecord;
    string devLast;
    bool devFailed;
    public void DevInit()
    {
        if(scene==0)return;
        Directory.CreateDirectory(output);
        DevRegister();
        Application.logMessageReceived+=DevLog;
        RenderPipelineManager.endCameraRendering+=DevRender;
        devAlloc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
        string[] args=Environment.GetCommandLineArgs();
        for(int i=1;i+1<args.Length;i++) {
            if(args[i]=="-nipRun"){ DevStart(args[i+1],null,true);return; }
            if(args[i]=="-nipReplay"){DevStart("",args[i+1],true);return;}
        }
    }
    void DevStart(string group,string replay,bool quit)
    {
        if(DevBusy) throw new InvalidOperationException("Runner busy");
        DevPanel=false;DevBusy=SuppressUI=true;devFailed=false;
        StartCoroutine(DevGuard(DevExecute(group,replay),quit));
    }
    // Keep cleanup and exit reliable even when nested experiment enumerators fail.
    IEnumerator DevGuard(IEnumerator run,bool quit)
    {
        var stack=new Stack<IEnumerator>();stack.Push(run);
        float initialTime=Time.captureDeltaTime;
        while(stack.Count>0) {
            object next;
            try {
                if(!stack.Peek().MoveNext()){stack.Pop();continue;}
                next=stack.Peek().Current;
            } catch(Exception ex) {
                devFailed=true;
                File.AppendAllText(Path.Combine(output,"runner-errors.txt"),ex+"\n");
                Debug.LogException(ex);
                break;
            }
            if(next is IEnumerator iterator && !(next is CustomYieldInstruction)) stack.Push(iterator);
            else yield return next;
        }
        Time.captureDeltaTime=initialTime;
        if(IsAtlas){
            pedalOverride=0;Time.timeScale=1;handbrake=true;
            if(albumPreview)Destroy(albumPreview);
            albumPreview=null;platePath=null;
        }
        fault=false;AutoDriving=false;AutoTarget=0;DevBusy=SuppressUI=false;
        devRecord=null;devCase="manual";
        devMessage=devFailed?"Review failed checks in "+output:"Complete   "+output;
        File.AppendAllText(Path.Combine(output,"runner.log"),DateTime.UtcNow.ToString("o")+" "+devMessage+"\n");
        if(motorSound)motorSound.SaveTap(output);
        if(quit&&!Application.isEditor)Application.Quit(devFailed?2:0);
    }
    IEnumerator DevExecute(string group,string replay)
    {
        for(int i=0;i<20;i++)yield return null;
        if(replay!=null) {
            var original=JsonUtility.FromJson<DevRecord>(File.ReadAllText(replay));
            yield return DevCase(original.config,replay,original.observed);yield break;
        }
        int ran=0;
        bool custom=Path.IsPathRooted(group);
        if(group=="suite"||group=="experiments"){
            devCase="experiments";
            yield return RunExperiments(output);ran++;
        }
        if(group=="experiments")yield break;
        var plan=JsonUtility.FromJson<DevPlan>(File.ReadAllText(custom?group:Path.Combine(Application.streamingAssetsPath,"lab.json")));
        foreach(var c in plan.cases) {
            if(!custom&&group!="suite"&&c.group!=group&&c.name!=group)continue;
            yield return DevCase(c,null,null); ran++;
            if(c.inject>0) {
                string path=devLast;
                var original=JsonUtility.FromJson<DevRecord>(File.ReadAllText(path));
                yield return DevCase(original.config,path,original.observed);
            }
        }
        if(ran==0)throw new InvalidDataException("Unknown scenario: "+group);
    }

    string DevObserve()
    {
        Vector3 p=car.position;
        float z=p.z;
        if(!float.IsFinite(z)||!float.IsFinite(p.x)||!float.IsFinite(p.y)||!float.IsFinite(speed))return "non-finite";
        // Probe just inside the deck. On a mesh edge the physics query can hit neither adjacent triangle.
        float probe=Mathf.Abs(z-Mathf.Round(z))<.002f?z+.006f:z;
        if(!RoadPresent(probe)||Ground(RoadX(probe),probe)<RoadY(probe)-1)return "missing-road";
        if(branchRoute&&Ground(RouteX(probe),probe)<RoadY(probe)-.09f)return "spur-gap";
        if(p.y<RoadY(z)-.8f)return "penetration";
        if(Mathf.Abs(RoadY(z+1)-RoadY(z))>.15f)return "grade";
        if(Mathf.Abs(RoadX(z+1)-RoadX(z))>.5f)return "disconnected";
        if(Mathf.Abs(p.x-RouteX(z))>4.5f)return "off-road";
        if(chunks<1)return "stream-empty";
        if(crashed)return "collision";
        if(contacts<0||contacts>4||!float.IsFinite(travel)||Mathf.Abs(travel)>1.5f)return "suspension";
        if(!float.IsFinite(rpm)||!float.IsFinite(torque)||rpm<0||rpm>11000||Mathf.Abs(speed)>80)return "drivetrain";
        return "ok";
    }
    void DevCheck(bool pass,string text)
    {
        devRecord.assertions.Add((pass?"PASS  ":"FAIL  ")+text);
        if(!pass)devRecord.verdict="FAIL";
    }
    void DevApply(string line)
    {
        var r=DevCommand(line);devRecord.commands.Add(r);
        if(!r.ok)DevCheck(false,line+"  "+r.diagnostic);
    }
    void DevAssert(string check,int countBefore)
    {
        bool pass;
        switch(check) {
            case "deformed":pass=maxGroove>.008f&&rut>0;break;
            case "rejoined":pass=car.position.z>=562&&Mathf.Abs(car.position.x-RoadX(car.position.z))<3;break;
            case "upright":pass=car.up.y>.8f;break;
            case "repaired":pass=damage<45;break;
            case "refuelled":pass=fuel>20;break;
            case "wet":pass=wet>0;break;
            case "melted":pass=snow<.6f;break;
            case "drier":pass=wet<.8f;break;
            case "snow":pass=snow>0;break;
            case "photo":pass=devCaptured>countBefore&&handheld!=null;break;
            case "inside":pass=Vector2.Distance(new Vector2(player.x,player.z),new Vector2(FindSite("cabin").x+14,FindSite("cabin").z))<2;break;
            case "walk":pass=mode=="walk";break;
            case "instrument":pass=lights&&wipers&&radio&&handbrake&&!ignition;break;
            case "cockpit":pass=cockpit&&lights&&radio&&wipers;break;
            case "manual":pass=manual&&diff;break;
            case "road":pass=RoadPresent(car.position.z+.01f);break;
            case "revisit":pass=Mathf.Abs(car.position.z-FindSite("cabin").z)<4;break;
            case "1440p":pass=Screen.width==2560&&Screen.height==1440;break;
            case "camera":pass=mode=="free"&&cam.enabled;break;
            default:pass=false;break;
        }
        DevCheck(pass,check);
    }
    IEnumerator DevCase(DevScenario c,string replay,string expectedReplay)
    {
        if(c.frames<1||c.frames>180000||c.warmup<0||c.warmup>12000||c.speed<0||c.speed>60||c.hz<10||c.hz>240)
            throw new ArgumentException("Invalid workload "+c.name);
        devCase=DevSafe(c.name)+(replay==null?"":"-replay");
        string name=devCase;
        int suffix=1;
        while(File.Exists(Path.Combine(output,name+".repro.json")))name=devCase+"-"+suffix++;
        Debug.Log("Field Lab starts "+name);
        var r=devRecord=new DevRecord{
            build=buildId,unity=Application.unityVersion,cpu=SystemInfo.processorType,gpu=SystemInfo.graphicsDeviceName,
            api=SystemInfo.graphicsDeviceVersion,os=SystemInfo.operatingSystem,platform=Application.platform.ToString(),
            utc=DateTime.UtcNow.ToString("o"),memoryMiB=SystemInfo.systemMemorySize,gpuCapacityMiB=SystemInfo.graphicsMemorySize,
            vsync=QualitySettings.vSyncCount,targetFPS=Application.targetFrameRate,config=c,verdict="PASS",observed="ok",
            replayOf=replay,expectedReplay=expectedReplay
        };
        Time.captureDeltaTime=1f/c.hz;
        fault=AutoDriving=crashed=false;
        string flags=(c.variants??"").PadRight(7,'A');
        geoB=flags[0]=='B';roadB=flags[1]=='B';vehicleB=flags[2]=='B';streamB=flags[3]=='B';envB=flags[4]=='B';interactB=flags[5]=='B';artB=flags[6]=='B';
        cinematic=upscale=manual=diff=lights=wipers=radio=handbrake=cockpit=overlays=false;
        collision=ignition=vegetation=shadows=true;fuel=100;damage=0;gear=1;tool="none";mode="drive";
        weather="clear";surface="asphalt";rare="none";hour=16;temp=12;rate=1;
        snow=wet=mud=rut=precip=cloud=flow=wind=0;
        cam.fieldOfView=60;zoom=46;focus=23;artExposure=0;cam.farClipPlane=1200;QualitySettings.lodBias=1;
        DevApply("seed "+c.seed.ToString(invDev));ApplyLook();
        yield return null;
        r.initial=InspectDev();
        int countBefore=devCaptured,rejectedBefore=devRejected;
        if(c.setup!=null)foreach(string cmd in c.setup)DevApply(cmd);
        AutoTarget=c.speed;AutoDriving=c.speed>0;
        string folder=Path.Combine(output,name+"-frames");
        if(c.video) Directory.CreateDirectory(folder);
        var frames=new List<DevFrame>(c.frames);
        for(int j=0;j<c.warmup;j++)yield return null;
        r.measuredFrom=InspectDev();
        double previous=Time.realtimeSinceStartupAsDouble;
        for(int j=0;j<c.frames;j++) {
            if(c.steps!=null)foreach(var step in c.steps)if(step.at==j)DevApply(step.command);
            if(c.inject>0&&c.inject==j)fault=true;
            yield return null;
            double now=Time.realtimeSinceStartupAsDouble;
            var sample=DevSample();sample.ms=(now-previous)*1000;previous=now;frames.Add(sample);
            if(AutoDriving) {
                string seen=DevObserve();
                if(seen!="ok"){r.observed=seen;break;}
            }
            if(c.video) {
                yield return new WaitForEndOfFrame();
                DevVideoFrame(folder,j);
            }
        }
        while(devCapturing>0)yield return null;
        r.final=InspectDev();
        DevCheck(r.observed==(string.IsNullOrEmpty(c.expected)?"ok":c.expected),"observed "+r.observed);
        if(c.inject>0)DevCheck(fault&&frames.Count==c.inject+1,"fault detected at requested frame");
        if(replay!=null) {
            r.matchedReplay=r.observed==expectedReplay;
            DevCheck(r.matchedReplay,"replay "+expectedReplay);
        }
        if(c.minDistance>0)DevCheck(r.final.car.z-r.measuredFrom.car.z>=c.minDistance,"route progression >= "+c.minDistance+" m");
        if(c.checks!=null)foreach(string check in c.checks)DevAssert(check,countBefore);
        AutoDriving=false;
        yield return DevShoot(name);
        DevCheck(devRejected==rejectedBefore&&devCaptured>countBefore,"fresh captures");
        fault=false;
        if(c.cleanup!=null)foreach(string cmd in c.cleanup)DevApply(cmd);
        if(c.inject>0){DevApply("recover");yield return null;}
        r.restoredState=InspectDev();
        r.restored=!fault&&(c.inject<=0||DevObserve()=="ok");
        DevCheck(r.restored,"fault cleared / healthy road after recovery");
        r.metrics=DevTrace(name,frames);
        if(c.group=="bench"&&r.metrics.p95>1000.0/120)r.warnings.Add("P95 exceeds 120 FPS budget.");
        if(r.metrics.streamStalls>0)r.warnings.Add("Chunk time above 16.67 ms observed.");
        r.warnings.AddRange(devLogs);
        DevCheck(!devLogs.Exists(s=>s.StartsWith("Exception ")||s.StartsWith("Error ")||s.StartsWith("Assert ")),"no runtime errors");
        devLogs.Clear();
        devLast=Path.Combine(output,name+".repro.json");
        File.WriteAllText(devLast,JsonUtility.ToJson(r,true));
        File.AppendAllText(Path.Combine(output,"results.ndjson"),JsonUtility.ToJson(r)+"\n");
        Debug.Log("Field Lab "+name+" "+r.verdict+" "+r.observed);
        if(r.verdict=="FAIL")devFailed=true;
        devRecord=null;
    }
}
