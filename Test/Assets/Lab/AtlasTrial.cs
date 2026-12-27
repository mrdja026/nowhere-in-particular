using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;
using static UnityEngine.Mathf;

public partial class Lab
{
    readonly List<Vector3> path=new();
    int cursor2;
    float deviation;
    void Pilot(ref float drive,ref float turn,ref bool brake){
        if(path.Count<2||cursor2>=path.Count-2){drive=turn=0;brake=true;return;}
        var p=body.position;
        while(cursor2<path.Count-1&&(p-path[cursor2+1]).sqrMagnitude<(p-path[cursor2]).sqrMagnitude)cursor2++;
        float v=Max(speed,0),d=Clamp(5+v*.45f,5,17);
        Vector3 Sight(float distance)=>path[Min(path.Count-1,cursor2+RoundToInt(distance*.5f))]-p;
        var near=Sight(d);
        var facing=body.rotation*Vector3.forward;
        float angle=Vector3.SignedAngle(facing,near,Vector3.up);
        float curvature=Abs(Vector3.SignedAngle(near,Sight(d*2.6f),Vector3.up));
        var way=path[Min(cursor2+1,path.Count-1)]-path[Max(0,cursor2-1)];
        deviation=Vector3.Cross(way.normalized,p-path[cursor2]).magnitude;
        turn=Clamp(Atan2(5.36f*Sin(angle*Deg2Rad),near.magnitude)*Rad2Deg/Lerp(31,10,v/30)*1.28f,-1,1);
        float goal=Min(AutoTarget,Clamp(24-curvature*.61f,9,25));
        // Preview the next bends before committing to a junction. Leave braking
        // room on ice even for a sharp change just beyond the immediate target.
        bool winter=surface=="snow";
        float grip=Grip(surface,snow,wet,mud);
        if(grip<.55f)goal=Min(goal,Lerp(6.8f,12,InverseLerp(.16f,.55f,grip)));
        // Keep headroom before entering a saturated bend. Grip at the current
        // tyre alone misses a muddy verge several seconds down the road.
        if(weather=="rain"||weather=="snow"||wet>.28f||snow>.08f)
            goal=Min(goal,Lerp(16,11.75f,Clamp01(Max(wet*1.65f,snow*4))));
        if(localSite.road>=4)goal=Min(goal,13.5f);
        for(int k=0;k<=30;k+=5){
            int j=cursor2+k;
            if(j+5>=path.Count)break;
            var a=path[j]-path[Max(0,j-5)];var b=path[j+5]-path[j];
            float bend=Vector3.Angle(a,b);
            float safe=Clamp(Sqrt((4.85f*grip)*573/Max(1,bend)),winter?4.25f:7.5f,winter?6.8f:25);
            goal=Min(goal,Sqrt(safe*safe+Max(0,k*2-4)*(winter?1.7f:6.8f*grip)));
        }
        if(!winter&&localSite.road==5)goal=Min(goal,9);
        // Leave stopping distance before the full-circuit photography halt.
        // About 2 m/s² requested, below the measured 3.6 m/s² on the damp span.
        if(devCase=="loop")goal=Min(goal,Sqrt(9+8*Max(0,path.Count-6-cursor2)));
        drive=Clamp01((goal-speed)*.51f);brake=speed>goal+(winter?.35f:.85f);
    }
    void Course(string trial){
        path.Clear();cursor2=0;
        void Leg(int id,float start,float end){
            var r=atlas.roads[id];
            for(float s=start;s<end;s+=2)path.Add(r.At(s));
        }
        bool passes=trial=="passes"||trial=="backroads";
        if(trial=="alder")Leg(4,60,2540);
        else if(trial=="cross"||trial=="sound"||trial=="upload"){
            Leg(0,atlas.roads[0].length-365,atlas.roads[0].length);
            Leg(1,0,trial=="upload"?405:atlas.roads[1].length-278);
        }else{
            for(int k=0;k<4;k++){
                var r=atlas.roads[k];
                if(passes){
                    Leg(k,0,352);Leg(k+4,0,atlas.roads[k+4].length);Leg(k,r.length-352,r.length);
                }else Leg(k,0,r.length);
            }
            if(trial=="repeat")path.AddRange(path.ToArray());
            Leg(0,0,60);
        }
        if(trial=="reverse"||trial=="backroads")path.Reverse();
        Teleport(path[0]);
        body.rotation=Quaternion.LookRotation(path[2]-path[0]);
        car.rotation=body.rotation;
        Physics.SyncTransforms();
    }
    IEnumerator RegionTrial(string trial){
        devCase=trial;
        Verify(IsAtlas&&fuel==100&&ignition&&handbrake,"journey starts ready with full tank");
        File.WriteAllText(Path.Combine(output,"startup.json"),JsonUtility.ToJson(InspectDev(),true));
        handbrake=true;
        yield return Settle(120);
        Verify(contacts>=3&&chunks>0,"shoulder contact");
        if(trial=="winter")yield return WinterCheck();
        else if(trial=="garage")yield return Garage();
        else if(trial=="alder")yield return RunCourse(trial);
        else if(trial is "nostalgia" or "stride" or "footing" or "wear" or "listenbank" or "ramble" or "squall" or "passage" or "contact" or "survey4" or "sabotage" or "repair")yield return AlderTrial(trial);
        else if(trial is "depth" or "sky" or "wild" or "body" or "soak" or "glass" or "ab" or "listen" or "film")yield return DepthTrial(trial);
        else if(trial=="park"){
            var begin=body.position;
            yield return new WaitForSeconds(3);
            Verify(!crashed&&Rescues==0&&contacts==4&&Vector3.Distance(begin,body.position)<.45f&&localSite.distance>=4.2f,"rest on verge "+localSite.biome);
            yield return Plate("verge");
            Verify(TryStepOut(),"leave car on verge");StartPedal(1);
            Verify(handbrake&&!Operating,"parking retained on foot");
            yield return Settle(6);
            Verify(WalkerVisible&&Vector3.Distance(player,car.position)<3.7f,"walker in range of door");
            ReturnToCab();yield return Settle(6);
            Verify(!WalkerVisible&&cockpit&&!leaves[exitPanel].open,"body hidden after return to cockpit");
            StartPedal(1);yield return new WaitUntil(()=>!Operating);
            Verify(!handbrake,"parking grip released");
            pedalOverride=1;yield return new WaitForSeconds(.9f);pedalOverride=0;
            Verify(speed>1&&!crashed,"move off");
        }else if(trial=="survey"||trial=="views"){
            ExportGraph();OriginSurvey();
            yield return Scenic();
            if(trial=="survey")Strait.Survey(output);
        }else if(trial=="fault"||trial=="video")yield return DeckProof(trial=="video");
        else if(trial=="brake")yield return Reversal();
        else if(trial=="restart"){
            LastPrint();
            Verify(albumPreview&&File.Exists(platePath),"print restored on restart");
            if(platePath!=null){
                var photo=JsonUtility.FromJson<DevState>(File.ReadAllText(Path.ChangeExtension(platePath,"json")));
                Verify(photo.journey!=journey&&photo.width==albumPreview.width&&photo.height==albumPreview.height&&photo.generator==Atlas.Version,"metadata across restart");
            }
            Verify(Array.IndexOf(discovered,true)<0,"locations hidden in new journey");
        }else if(trial=="field")yield return FieldChecks();
        else if(trial is "loop" or "repeat" or "reverse" or "passes" or "backroads" or "upload" or "cross" or "sound")yield return RunCourse(trial);
        else throw new ArgumentException("Unknown trial "+trial);
        transitions?.Flush();
        Verify(!devLogs.Exists(x=>x.StartsWith("Error")||x.StartsWith("Exception")),"no player errors");
    }
    IEnumerator Scenic(){
        yield return Plate("wheel");
        ChartFocus=true;
        yield return new WaitForSeconds(.75f);yield return Plate("chart");
        hour=23;lights=true;yield return new WaitForSeconds(.42f);yield return Plate("chart-night");
        ChartFocus=false;yaw=pitch=0;hour=15;
        study=true;yield return new WaitForSeconds(.75f);yield return Plate("controls");
        RequestCab("gear");yield return new WaitForSeconds(.34f);yield return Plate("gear");
        yield return new WaitUntil(()=>!Operating);study=false;
        foreach(int id in new[]{0,1,2,3,4,5,6,7}){
            var r=atlas.roads[id];
            float s=id==0?r.length-245:id==1?r.tunnelStart-29:r.length*.5f-58;
            SetMode("drive");cockpit=false;
            Teleport(r.At(s));yield return Settle(106);
            Verify(contacts>=3,"road "+id+" contact");
            yield return Plate("road"+id);
            FrameCar(new Vector3(-4,19,-28),57);
            var eye=cam.transform.position;eye.y=Max(eye.y,atlas.Height(eye.x,eye.z)+8);cam.transform.position=eye;
            cam.transform.LookAt(r.At(s+32)+Vector3.up*4);
            yield return Plate("rise"+id);
            if(id>=4){
                var m=atlas.marks[id-4];
                cam.transform.position=m.position+m.forward*(id==7?34:23)+Vector3.up*(id==7?9:4);
                cam.transform.LookAt(m.position+Vector3.up*(id==7?9:4));
                yield return Plate("mark"+id);
            }
        }
        Teleport(RegionSite("lake"));yield return Settle(120);
        var shelf=atlas.roads[4].At(atlas.roads[4].length*.5f)+atlas.drain*9;
        SetMode("walk");player=shelf+Vector3.up*1.45f;
        var basin=Quaternion.LookRotation(atlas.lip-Vector3.up*19-player).eulerAngles;
        yaw=basin.y;pitch=DeltaAngle(0,basin.x);
        Verify(Physics.Raycast(player,Vector3.down,out var tread,1.83f,1)&&tread.normal.y>.96f,"overlook support");
        yield return Plate("overlook");
        SetMode("walk");player=RegionSite("lake")+atlas.drain*15+Vector3.up*3.2f;
        var q=Quaternion.LookRotation(atlas.lip-Vector3.up*19-player).eulerAngles;
        yaw=q.y;pitch=DeltaAngle(0,q.x);tool="camera";zoom=42;focus=82;
        yield return new WaitForSeconds(.5f);yield return Plate("finder");
        TakePlate();yield return new WaitUntil(()=>!PhotoPending);
        Verify(platePath!=null,"export from shore");
    }

    IEnumerator RunCourse(string trial){
        bool fast=trial!="cross"&&trial!="sound"&&trial!="alder";
        upscale=Arg("-nipScale")=="1";cinematic=true;ApplyLook();
        ExportGraph();Course(trial);handbrake=true;cockpit=true;
        yield return Settle(160);
        if(fast)Time.timeScale=3;
        // Repeatable physics stress at 3 simulation ticks per rendered frame.
        if(trial is "passes" or "backroads" or "loop" or "repeat" or "reverse")Time.captureDeltaTime=Time.fixedDeltaTime;
        float began=Time.realtimeSinceStartup;
        float stretch=0,prev=began,peak=0;
        AutoTarget=trial=="sound"?22:24;handbrake=false;AutoDriving=true;
        File.WriteAllText(Path.Combine(output,"initial.json"),JsonUtility.ToJson(InspectDev(),true));
        using var log=new StreamWriter(Path.Combine(output,"frames.csv"));
        log.WriteLine("frame,ms,cpu,render,gpu,unity,rss,z,speed,contacts,chunks,chunkMs,physicsMs,x,y,surface,index,offset,loads,evictions,queued,alloc,gc,biome,road,bridge,tunnel,weather,hour,simTime,environmentMs,wildlifeMs,coatMs,marks,snow,wet,mud,flow,rut,animals,waterMs,audioMs,audioPeakMs,presentMs,mainMs,frameStart,allocatedBytes,tapSec");
        double rss=0;
        var row=new FrameRow();
        int n=0,last=0;bool guardTripped=false;
        while(cursor2<path.Count-6&&Time.realtimeSinceStartup-began<480){
            if(n%120==0)rss=WorkingSetBytes()/1048576.0;
            var p=car.position;var hit=localSite;
            var r=hit.road<0?null:atlas.roads[hit.road];
            var alloc=devAlloc.Valid&&devAlloc.Count>0?devAlloc.LastValue:-1;
            row.Put(n);row.Put(Time.unscaledDeltaTime*1000,"F4");row.Put(devCPU,"F4");row.Put(devRenderCPU,"F4");
            row.Put(devGPU,"F4");row.Put(Profiler.GetTotalAllocatedMemoryLong()/1048576.0,"F1");row.Put(rss,"F1");row.Put(p.z,"F3");
            row.Put(speed,"F2");row.Put(contacts);row.Put(chunks);row.Put(chunkMs,"F4");
            row.Put(physicsMs,"F4");row.Put(p.x,"F3");row.Put(p.y,"F3");row.Put(surface);
            row.Put(cursor2);row.Put(deviation,"F2");row.Put(Loads);row.Put(Evictions);
            row.Put(Pending);row.Put(alloc);row.Put(GC.CollectionCount(0));row.Put(hit.biome);
            row.Put(hit.road);row.Put(r?.Bridge(hit.station));row.Put(r?.Tunnel(hit.station));row.Put(weather);
            row.Put(hour,"F3");row.Put(Time.time,"F3");row.Put(envMs,"F4");row.Put(WildlifeMs,"F4");
            row.Put(CoatMs,"F4");row.Put(TrailCount);row.Put(snow,"F3");row.Put(wet,"F3");
            row.Put(mud,"F3");row.Put(flow,"F3");row.Put(rut,"F3");row.Put(WildlifeCount);
            row.Put(WaterDetailMs,"F4");row.Put(motorSound.audioMs,"F4");row.Put(motorSound.peakAudioMs,"F4");row.Put(devPresent,"F4");
            row.Put(devMain,"F4");row.Put(devFrameStart);row.Put(GC.GetAllocatedBytesForCurrentThread());row.Put(motorSound.TapeTime,"F6");
            row.Write(log);
            if(cursor2>last+3){prev=Time.realtimeSinceStartup;last=cursor2;}
            if(contacts==0)stretch+=Time.deltaTime;else stretch=0;
            peak=Max(peak,deviation);
            if(fast&&trial!="upload"){
                float progress=(float)cursor2/path.Count;
                hour=Repeat(14+progress*21,24);lights=true;
                string w=progress<.23f?"clear":progress<.34f?"snow":progress<.47f?"fog":progress<.69f?"rain":"clear";
                if(weather!=w)Weather(w);wipers=weather!="clear";
            }
            if(stretch>.5f||Time.realtimeSinceStartup-prev>6||Rescues>0||crashed||deviation>5){
                guardTripped=true;yield return Plate("failure");break;
            }
            n++;yield return null;
        }
        Time.captureDeltaTime=0;Time.timeScale=1;
        log.Flush();AutoDriving=false;handbrake=true;
        Verify(!guardTripped&&cursor2>=path.Count-6&&!crashed&&Rescues==0,"arrived without rescue or crash "+cursor2+"/"+path.Count+" peak deviation "+peak);
        File.WriteAllText(Path.Combine(output,"arrival.json"),JsonUtility.ToJson(InspectDev(),true));
        yield return Plate("arrival");
        if(trial=="loop"){
            yield return new WaitForSeconds(4);
            Verify(Abs(speed)<1,"stop after circuit at "+Abs(speed)+" m/s");
            if(Abs(speed)>=1)yield break;
            Verify(TryStepOut(),"exit after return");tool="camera";pitch=-6;zoom=62;focus=48;
            yield return new WaitForSeconds(.6f);
            TakePlate();yield return new WaitUntil(()=>!PhotoPending);
            var state=JsonUtility.FromJson<DevState>(File.ReadAllText(Path.ChangeExtension(platePath,"json")));
            Verify(state.journey==journey&&state.seed==seed&&state.region==atlas.names[0]&&
                state.biome=="coast"&&state.weather==weather&&Abs(state.hour-hour)<.1f&&
                Vector3.Distance(state.camera,player)<.1f,"coastal photograph after full circuit");
        }
    }
}
