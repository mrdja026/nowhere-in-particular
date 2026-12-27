using System;
using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab {
    // After two pilot reviews, retain the limited mapping as a comparison.
    bool pilotOnly;
    bool AlderRoad(int road)=>!pilotOnly||road==4;
    bool lodgeClosed;
    Transform lodgeHinge;
    float hingeAngle;
    void FitLodge(Transform house){
        lodgeClosed=false;hingeAngle=-98;
        var wood=Paint("Oiled cedar",new Color(.46f,.312f,.209f),.29f);
        wood.SetTexture("_BaseColorMap",Grain('w'));
        var face=house.Find("Fern lodge");
        var boards=Paint("Lodge boards",new Color(1.21f,1.09f,.94f),.23f);
        boards.SetTexture("_BaseColorMap",Resources.Load<Texture2D>("AlderPlanks"));
        boards.SetTextureScale("_BaseColorMap",Vector2.one/3);
        var walls=face.GetComponent<MeshRenderer>();
        var paintsHere=walls.sharedMaterials;
        for(int i=0;i<paintsHere.Length;i++)
            if(paintsHere[i].name.EndsWith("w"))paintsHere[i]=boards;
        walls.sharedMaterials=paintsHere;
        var porch=face.Find("Porch");
        porch.GetComponent<Renderer>().sharedMaterial=wood;
        var treadBoard=Paint("Weathered sill",new Color(1.23f,1.12f,.98f),.19f);
        treadBoard.SetTexture("_BaseColorMap",boards.GetTexture("_BaseColorMap"));
        treadBoard.SetTextureScale("_BaseColorMap",new Vector2(1.32f,.037f));
        for(int i=0;i<9;i++)
            Box("Cedar threshold",face,new Vector3(0,-.033f,2.615f+.114f*i),new Vector3(3.99f,.07f,.111f),treadBoard,true);
        Box("Door head",face,new Vector3(0,2.325f,2.445f),new Vector3(1.57f,.157f,.19f),wood);
        Box("Sill",face,new Vector3(0,.022f,2.47f),new Vector3(1.45f,.042f,.18f),wood,true);
        for(int k=-1;k<=1;k+=2)
            Box("Jamb",face,new Vector3(k*.69f,1.14f,2.455f),new Vector3(.114f,2.29f,.109f),wood);
        lodgeHinge=Knob(face,new Vector3(-.66f,.018f,2.54f),"Lodge hinge");
        lodgeHinge.localRotation=Quaternion.Euler(0,hingeAngle,0);
        for(int i=0;i<8;i++)
            Box("Tongue and groove",lodgeHinge,new Vector3(.083f+.165f*i,1.136f,0),new Vector3(.164f,2.27f,.05f),wood,true);
        foreach(float y in new[]{.27f,1.95f}){
            Box("Rail",lodgeHinge,new Vector3(.66f,y,-.04f),new Vector3(1.29f,.15f,.034f),wood);
            Box("Pintle",lodgeHinge,new Vector3(.22f,y,.032f),new Vector3(.52f,.068f,.022f),iron);
        }
        for(int k=-1;k<=1;k+=2)
            Box("Lever",lodgeHinge,new Vector3(1.15f,1.045f,k*.071f),new Vector3(.17f,.045f,.096f),iron);
    }
    Vector3 Latch=>atlas.marks[0].position+atlas.marks[0].forward*2.54f+Vector3.up*1.06f;
    bool ByDoor=>mode=="walk"&&tool=="none"&&(player-Latch).sqrMagnitude<8.5f;
    void ToggleLodge(){
        float side=Vector3.Dot(player-Latch,atlas.marks[0].forward);
        if(side>-.35f&&side<1.62f){Note("Step clear of the door");return;}
        lodgeClosed=!lodgeClosed;
        Foley(lodgeClosed?"cabinshut":"cabinopen");
    }
    void TickLodge(){
        if(!lodgeHinge)return;
        float v=MoveTowards(hingeAngle,lodgeClosed?0:-98,Time.deltaTime*137);
        if(v==hingeAngle)return;
        hingeAngle=v;lodgeHinge.localRotation=Quaternion.Euler(0,v,0);
    }
    void RegisterAlder(Action<string,string,string,Action<string[]>> add){
        add("pace","metresPerSecond:float/0.25/2.4","1.42",a=>walkMps=DevNum(a[1]));
        add("mix","bus:all|boots|field|legacy","all",a=>motorSound.solo=Array.IndexOf(new[]{"all","boots","field","legacy"},a[1]));
        add("lodge","leaf:open|closed","closed",a=>{
            if(!ByDoor)throw new InvalidOperationException("Stand near the threshold");
            if(lodgeClosed!=(a[1]=="closed"))ToggleLodge();
        });
        add("alder","point:start|bend|lodge|dirt|lookout","lodge",a=>{
            var r=atlas.roads[4];
            float s=a[1] switch{"start"=>60,"bend"=>700,"dirt"=>r.length*.5f+240,"lookout"=>r.length*.5f-8,_=>r.length*.5f-4};
            SetMode("drive");
            var pos=r.At(s);
            if(a[1]=="lookout")pos+=atlas.drain*4.97f-Vector3.up*.19f;
            Teleport(pos);handbrake=true;cockpit=true;AutoDriving=false;
        });
        add("pilot","mps:float/0/22","12",a=>{
            AutoTarget=DevNum(a[1]);AutoDriving=AutoTarget>0;handbrake=!AutoDriving;
            if(AutoDriving){SetMode("drive");Course("alder");}
        });
    }
    void FitWeather(string name){
        Weather(name is "day" or "low" or "night"?"clear":name);
        manualTemp=true;temp=name=="snow"?-7:12;
        lights=name is "night" or "rain" or "fog";wipers=name is "rain" or "snow";
        StepWeather(43);
        hour=name=="night"?23:name=="low"?17.6f:13;
        skyAuto=false;rare="none";wind=2;rate=0;
    }
    bool testSettlement;
    float wearTurn;
    IEnumerator AlderTrial(string trial){
        var r=atlas.roads[4];float mid=.5f*r.length;
        if(trial=="footing"){
            // Sample the steepest sustained dry, non-junction grade on the pass.
            float best=0,baseS=200;
            for(float d=210;d<mid-100;d+=8){
                float slope=Abs(r.At(d+12).y-r.At(d).y);
                if(slope>best){best=slope;baseS=d;}
            }
            FitWeather("day");Teleport(r.At(baseS));yield return RestRegion();
            Verify(TryStepOut(),"grade exit");ignition=false;
            Vector3 dir=r.Forward(baseS);dir.y=0;dir.Normalize();
            float heading=Quaternion.LookRotation(dir).eulerAngles.y;
            int slopeStart=motorSound.StepCount;
            float lo=player.y,hi=lo;
            pitch=77;
            yield return RecordLive(22,t=>{
                yaw=heading+92*SmoothStep(0,1,InverseLerp(16,18,t))-92*SmoothStep(0,1,InverseLerp(18,20,t));
                float mps=t<9?walkMps*SmoothStep(0,1,t*.45f):t<11?0:t<16?-1.22f:0;
                if(mps!=0)WalkStep(dir*mps*Time.deltaTime);
                hi=Max(hi,player.y);lo=Min(lo,player.y);
            });
            Verify(hi-lo>.45f&&motorSound.StepCount>slopeStart+14&&motorSound.StepsHealthy(slopeStart),"grade, reverse and pivot "+(hi-lo)+" m elevation change");
            // Separate cross-slope test on local terrain, after the single
            // uncut take. Reject the bench and any faces near vertical.
            bool traversed=false;
            for(int flank=-1;flank<=1&&!traversed;flank+=2)
            for(int z=-42;z<=42&&!traversed;z+=3){
                var from=r.At(baseS+z);
                for(int off=14;off<=32;off+=2){
                    var point=from+r.Right(baseS+z)*(off*flank);
                    point.y=TreadFloor(point);
                    if(!Physics.Raycast(point+Vector3.up,Vector3.down,out var surfaceHit,1.1f,1))continue;
                    var normal=surfaceHit.normal;
                    if(normal.y>.91f||normal.y<.77f||point.y<2)continue;
                    var uphill=Vector3.ProjectOnPlane(-normal,Vector3.up).normalized;
                    player=surfaceHit.point+Vector3.up*1.65f;
                    yaw=Quaternion.LookRotation(uphill).eulerAngles.y;
                    float startHeight=player.y;
                    for(int q=0;q<45;q++){
                        if(!WalkStep(uphill*.025f))break;
                        yield return null;
                    }
                    if(player.y-startHeight<.39f)continue;
                    yield return Settle(24);yield return Plate("incline");
                    traversed=true;break;
                }
            }
            Verify(traversed,"walked a steep bank");
            yield break;
        }
        if(trial=="wear"){
            // Test-only alternative to a fixed bearing course. Limit drag on
            // previously compacted soil. Keep the wheel solver unchanged.
            float s=mid+260;
            Teleport(r.At(s));body.rotation=Quaternion.LookRotation(r.Forward(s));
            yield return RestRegion();
            FitWeather("rain");Weather("clear");SetCoat(0,0,0);
            DevCommand("soil 0 .92 .81");hour=13;wipers=false;cockpit=false;
            var site=r.At(s+3);var eye=site+r.Right(s)*2.72f+Vector3.up*1.83f-r.Forward(s)*3;
            IEnumerator Look(string id){
                SetMode("free");cam.transform.position=eye;cam.transform.LookAt(site);yield return Plate(id);SetMode("drive");
            }
            yield return Look("untouched");
            testSettlement=Arg("-settle")=="1";
            using var writer=new StreamWriter(Path.Combine(output,"wear.csv"));
            writer.WriteLine("pass,t,x,y,z,speed,traction,wheels,pressed,marks");
            Time.captureDeltaTime=Time.fixedDeltaTime;
            int loaded=0;
            try{
                for(int i=0;i<4;i++){
                    pedalOverride=i%2==0?1:-1;wearTurn=i<2?.11f:-.24f;handbrake=false;
                    for(int j=0;j<145;j++){
                        if(j==73){handbrake=true;pedalOverride=0;}
                        yield return null;
                        var p=car.position;loaded+=contactsOnSoil;
                        writer.WriteLine(FormattableString.Invariant($"{i},{j*.02f:F3},{p.x:F4},{p.y:F4},{p.z:F4},{speed:F3},{traction:F3},{contacts},{contactsOnSoil},{TrailCount}"));
                    }
                    if(i==0)yield return Look("first");
                }
                yield return Look("repeat");
            }finally{
                handbrake=true;pedalOverride=0;wearTurn=0;testSettlement=false;
                Time.captureDeltaTime=0;
            }
            if(Arg("-settle")=="1")Verify(loaded>0,"loaded contact intervals "+loaded);
            Verify(wheelStamps>20&&contacts>=3&&!crashed&&Rescues==0,"turning over soil "+wheelStamps);
            rate=1;Weather("rain");StepWeather(35);yield return Look("wet");
            Weather("snow");temp=-9;StepWeather(74);yield return Look("snow");
            Weather("clear");temp=21;StepWeather(25);yield return Look("thaw");
            StepWeather(650);yield return Look("dried");
            yield break;
        }
        if(trial=="listenbank"){
            Teleport(r.At(mid));yield return RestRegion();
            FitWeather("day");motorSound.solo=2;
            SetMode("free");cam.transform.position=atlas.pool-atlas.drain*28+Vector3.up*4;
            var view=Quaternion.LookRotation(atlas.lip-Vector3.up*22-cam.transform.position);
            cam.transform.rotation=view;
            yield return Settle(120);
            yield return RecordLive(17,t=>{
                float spin=90*SmoothStep(0,1,InverseLerp(2,4,t))-180*SmoothStep(0,1,InverseLerp(6,9,t))+270*SmoothStep(0,1,InverseLerp(11,15,t));
                cam.transform.rotation=Quaternion.Euler(0,spin,0)*view;
            });
            yield break;
        }
        if(trial=="contact"){
            motorSound.solo=1;
            foreach(string id in MotorSound.GroundTypes){
                int start=motorSound.StepCount;
                Verify(motorSound.CountTakes(id)>=6,"walking takes "+id+" "+motorSound.CountTakes(id));
                for(int i=0;i<6;i++){
                    motorSound.Plant(id,(i&1)==0,player,Time.frameCount,Time.time,.93f);
                    yield return new WaitForSecondsRealtime(.58f);
                }
                Verify(motorSound.StepsHealthy(start),"playback "+id);
            }
            Verify(motorSound.callbackChannels==2,"stereo callback");
            Verify(motorSound.BedCount==30,"field recordings "+motorSound.BedCount);
            yield break;
        }
        if(trial=="sabotage"||trial=="repair"){
            Teleport(r.At(mid-49));yield return RestRegion();
            var p=r.At(mid-25);
            if(!Physics.Raycast(p+Vector3.up,Vector3.down,out var hit,1.15f,trackMask)){
                Verify(false,"no supporting road");yield break;
            }
            var draw=hit.collider.GetComponent<Renderer>();
            bool inject=trial=="sabotage";
            try{
                motorSound.RecordingFault=inject;draw.enabled=!inject;
                int start=motorSound.StepCount;
                string kind=SoleMaterial(hit.point);
                motorSound.Plant(kind,true,hit.point,Time.frameCount,Time.time,1);
                yield return new WaitForSecondsRealtime(.65f);
                yield return Plate("probe");
                Verify(kind=="gravel"&&motorSound.StepsHealthy(start),"gravel maps to a recorded gravel clip "+motorSound.LastClip);
                Verify(draw.enabled&&draw.isVisible,"supporting road visible");
            }finally{motorSound.RecordingFault=false;draw.enabled=true;}
            yield break;
        }
        if(trial=="survey4"){
            foreach(var weatherId in new[]{"day","low","rain","fog","night","snow"}){
                SetMode("drive");Teleport(r.At(mid-58));cockpit=true;
                FitWeather(weatherId);yield return RestRegion();
                if(wipers)yield return new WaitForSeconds(1.45f);
                yield return Plate(weatherId+"-cab");
                cockpit=false;yield return Plate(weatherId+"-chase");
                Verify(TryStepOut(),"step out "+weatherId);pitch=14;
                yield return Plate(weatherId+"-eye");
                SetMode("free");cam.transform.position=r.At(mid-52)+r.Right(mid-52)*2.96f+Vector3.up*.31f;
                cam.transform.LookAt(r.At(mid-50)+r.Right(mid-50)*3.6f);
                yield return Plate(weatherId+"-ground");
                leaves[exitPanel].open=false;
            }
            Verify(RoadMapsReady,"scanned material set");
            File.WriteAllText(Path.Combine(output,"surface.txt"),"scatter "+RoadScatterCount);
            rate=1;yield break;
        }
        if(trial=="ramble"){
            Teleport(r.At(mid-138));handbrake=true;ignition=false;FitWeather("day");
            yield return RestRegion();
            Verify(TryStepOut(),"walk out on road");
            float station=mid-138;
            string[] stages={"day","low","rain","fog","snow","night"};
            int prior=0,plants=motorSound.StepCount;
            yield return RecordLive(72,t=>{
                int index=Min(5,(int)t/12);
                if(prior!=index){prior=index;FitWeather(stages[index]);}
                station+=walkMps*Time.deltaTime;
                var d=r.At(station+1)-r.Right(station)*2.47f-player;d.y=0;
                WalkStep(Vector3.ClampMagnitude(d,walkMps*Time.deltaTime));
                yaw=Quaternion.LookRotation(r.Forward(station)).eulerAngles.y;
                pitch=9+60*SmoothStep(0,1,InverseLerp(2,4,Abs(t%12-6)));
            });
            Verify(motorSound.StepCount>plants+84&&motorSound.StepsHealthy(plants)&&
                (player-r.At(mid-36)).magnitude<7,"walking in six climates");
            yield break;
        }
        if(trial=="squall"){
            Course("alder");cockpit=true;FitWeather("day");yield return RestRegion();
            string[] stages={"day","low","rain","fog","snow","night"};
            int prior=0;AutoTarget=12;handbrake=false;AutoDriving=true;
            yield return RecordLive(72,t=>{
                int index=Min(5,(int)t/12);
                if(prior!=index){prior=index;FitWeather(stages[index]);}
                cockpit=t%12<7;
            });
            AutoDriving=false;handbrake=true;
            Verify(cursor2>170&&contacts>=3&&Rescues==0&&!crashed,"six weather stages");
            yield break;
        }
        if(trial=="passage"){
            Course("alder");cockpit=true;
            FitWeather("day");yield return RestRegion();
            AutoTarget=13;handbrake=false;AutoDriving=true;
            yield return RecordLive(32,t=>{cockpit=t<16;});
            AutoDriving=false;handbrake=true;
            Verify(cursor2>110&&contacts>=3&&Rescues==0&&!crashed,"asphalt to gravel under power");
            yield break;
        }
        if(trial=="nostalgia")motorSound.solo=3;
        // Face down the road, step out on the driver's side and cross behind the car.
        SetMode("drive");Teleport(r.At(mid+3));handbrake=true;ignition=false;
        FitWeather("rain");Weather("clear");hour=15;wipers=false;
        yield return RestRegion();
        Verify(TryStepOut(),"exit by lodge");
        var m=atlas.marks[0];var forward=r.Forward(mid);forward.y=0;forward.Normalize();
        var startEye=player;
        int first=motorSound.StepCount;
        float target=Quaternion.LookRotation(-m.forward).eulerAngles.y;
        yaw=target;pitch=65;
        bool shut=false,reopen=false,inside=false;
        float ahead=Vector3.Dot(m.position-startEye,forward);
        Vector3 cross=startEye+ahead*forward;
        yield return RecordLive(42,t=>{
            Vector3 goal=t<3?cross:t<22?m.position:t<36?cross:startEye;
            Vector3 d=goal-player;d.y=0;
            if(t>1&&d.magnitude>.024f)WalkStep(Vector3.ClampMagnitude(d,walkMps*Time.deltaTime));
            if((player-m.position).sqrMagnitude<3.3f)inside=true;
            if(t>18&&inside&&!shut){ToggleLodge();shut=lodgeClosed;}
            if(t>21&&shut&&!reopen){ToggleLodge();reopen=!lodgeClosed;}
            yaw=target+180*SmoothStep(0,1,InverseLerp(15,17.5f,t))+180*SmoothStep(0,1,InverseLerp(36,39,t));
            pitch=Lerp(68,8,SmoothStep(0,1,InverseLerp(10,14,t)));
        });
        Verify(inside&&shut&&reopen,"entered lodge and operated door");
        if(trial=="nostalgia")Verify(motorSound.StepCount==first,"synth comparison isolated");
        else Verify(motorSound.StepsHealthy(first),"matching recorded foot plants");
        Verify(Vector3.Distance(player,car.position)<3.7f,"returned to vehicle");
        if(Vector3.Distance(player,car.position)<3.7f)ReturnToCab();
    }
    IEnumerator RecordLive(float duration,Action<float> act){
        string dest=Path.Combine(output,"motion");Directory.CreateDirectory(dest);
        using var log=new StreamWriter(Path.Combine(output,"sync.csv"));
        log.WriteLine("frame,wallSec,tapSec,dspSec,x,y,z,yaw,pitch,speed,mode,cockpit,closed,contacts");
        File.WriteAllText(Path.Combine(output,"pose.json"),JsonUtility.ToJson(InspectDev(),true));
        Vector3 previousEye=player;double previousAt=0;
        int i=0;double begin=Time.realtimeSinceStartupAsDouble,next=0;
        var eof=new WaitForEndOfFrame();
        while(true){
            double now=Time.realtimeSinceStartupAsDouble-begin;
            if(now>duration)break;
            act((float)now);
            yield return eof;
            now=Time.realtimeSinceStartupAsDouble-begin;
            if(now>=next){
                var pos=cam.transform.position;
                var groundSpeed=mode=="walk"?(player-previousEye).magnitude/Max(.00001f,(float)(now-previousAt)):speed;
                previousEye=player;previousAt=now;
                log.WriteLine(FormattableString.Invariant($"{i},{now:F6},{motorSound.TapeTime:F6},{AudioSettings.dspTime:F6},{pos.x:F3},{pos.y:F3},{pos.z:F3},{cam.transform.eulerAngles.y:F2},{DeltaAngle(0,cam.transform.eulerAngles.x):F2},{groundSpeed:F3},{mode},{cockpit},{lodgeClosed},{motorSound.StepCount}"));
                DevVideoFrame(dest,i++);next=now+1.0/30;
            }
            yield return null;
        }
        Verify(i>duration*18&&Time.captureDeltaTime==0&&Time.timeScale==1&&motorSound.callbackChannels==2,"real-time stereo frames "+i);
    }
}