using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab {
    IEnumerator Reel(bool film){
        var motion=Path.Combine(output,"motion");
        if(film)Directory.CreateDirectory(motion);
        using var cue=new StreamWriter(Path.Combine(output,"cue.csv"));
        cue.WriteLine("chapter,time,frame");
        int frame=0;
        IEnumerator Clip(string title,int seconds,Action<float> step=null){
            float t=0;int first=frame;
            cue.WriteLine(FormattableString.Invariant($"{title},{motorSound.TapeTime:F4},{frame}"));
            while(film?frame-first<seconds*30:t<seconds){
                step?.Invoke(t);
                yield return new WaitForEndOfFrame();
                if(film)DevVideoFrame(motion,frame);
                t+=Time.deltaTime;frame++;
            }
        }
        if(film)Time.captureDeltaTime=1/30f;
        try{
            hour=13;skyCover=-1;
            Weather("snow");manualTemp=true;temp=-5;
            StepWeather(54);yield return Settle(10);
            Verify(TryStepOut(),"boot landing");pitch=85;
            var move=Quaternion.Euler(0,yaw,0)*Vector3.forward;
            yield return Clip("walk",4,t=>{
                if(t>.35f&&t<3.6f)WalkStep(move*(3.4f*Time.deltaTime));
                pitch=85-30*SmoothStep(0,1,t/4);
            });
            Verify((player-car.position).sqrMagnitude>55,"walked clear of open door");
            Verify(bootStamps>6,"timed boot stamps "+bootStamps);
            yaw+=180;pitch=24;
            yield return Clip("snow",2);
            SetMode("drive");leaves[exitPanel].open=false;
            SetCoat(.41f,.74f,.54f);
            yield return Clip("ice",3,t=>wipers=t>.43f);
            Weather("rain");temp=18;StepWeather(22);
            yield return Clip("rain",3);
            wipers=false;Weather("clear");temp=22;StepWeather(240);
            Teleport(atlas.roads[4].At(240));yield return RestRegion();
            SetWildlife("deer");yield return null;SetWildlife("watch");
            yield return Clip("roe",3,t=>{
                if(t>1.65f&&WildlifeEscapes==0)SetWildlife("alert");
                cam.transform.LookAt(WildlifeFocus);
            });
            SetMode("drive");Teleport(atlas.roads[1].At(33));yield return RestRegion();
            handbrake=false;pedalOverride=1;manualTemp=false;hour=16;
            yield return Clip("bridge",film?4:11);
            Verify(speed>6&&contacts==4&&!crashed,"physical crossing departure");
            pedalOverride=0;handbrake=true;
            Teleport(RegionSite("lake"));yield return RestRegion();
            SetMode("free");var eye=cam.transform;
            eye.position=atlas.pool-atlas.drain*27+Vector3.up*9;eye.LookAt(atlas.lip-Vector3.up*16);cam.fieldOfView=52;
            yield return Clip("falls",3);
            if(!film){
                foreach(var k in new[]{2,3}){
                    SetMode("drive");Teleport(Shoulder(k));yield return RestRegion();
                    SetMode("free");eye.position=atlas.marks[k].position+Vector3.up*4-atlas.marks[k].forward*16;
                    yield return Clip(k==2?"sand":"surf",4);
                }
            }
            SetMode("free");eye.position=atlas.roads[0].At(0)+Vector3.up*13;
            eye.rotation=Quaternion.Euler(-22,0,0);cam.fieldOfView=76;
            skyAuto=false;rare="aurora";hour=23;
            yield return Settle(25);
            yield return Clip("lights",4,t=>eye.rotation=Quaternion.Euler(-20-t*2,-8+t*4,0));
            Verify(frame>0,"completed chapters "+frame);
        }finally{
            Time.captureDeltaTime=0;skyAuto=true;SetMode("drive");pedalOverride=0;handbrake=true;
        }
    }
}
