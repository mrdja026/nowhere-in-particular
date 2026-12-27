using System;
using System.Collections;
using System.IO;
using UnityEngine;

public partial class Lab
{
    void StartRegionTest(string trial){
        if(DevBusy||PhotoPending)throw new InvalidOperationException("Runner or photo busy");
        DevPanel=false;DevBusy=SuppressUI=true;devFailed=false;
        output=Path.Combine(Application.persistentDataPath,"Diagnostics",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff"));
        Directory.CreateDirectory(output);
        ResetLab(seed);
        StartCoroutine(DevGuard(RegionTrial(trial),false));
    }
    // Use the same registry, camera, gear and suspension as an interactive run.
    IEnumerator DeckProof(bool capture){
        yield return null;
        Verify(DevCommand("weather rain").ok&&DevCommand("time 17").ok&&DevCommand("route 1 10").ok,"test setup through dashboard");
        yield return RestRegion();
        var r=atlas.roads[1];
        var ahead=r.At(188);
        var ray=new Ray(ahead+Vector3.up,Vector3.down);
        // A bank can sit just 17 cm below the deck. Require a deck collider at
        // design elevation, and independently prove a full gap over open water.
        bool OnDeck(RaycastHit h)=>h.collider is MeshCollider&&h.collider.name.StartsWith("Causeway 1 · ")&&
            Math.Abs(h.distance-1)<.02f;
        if(!Physics.Raycast(ray,out var hit,1.2f,1)||!OnDeck(hit)){
            Verify(false,"reference deck absent");yield break;
        }
        var span=new Ray(r.At(51)+Vector3.up,Vector3.down);
        if(!Physics.Raycast(span,out var open,1.2f,1)||!OnDeck(open)){
            Verify(false,"open span absent");yield break;
        }
        // This section can extend under the car. Restore before the next physics tick.
        var under=open.collider;
        try{
            under.enabled=false;Physics.SyncTransforms();
            Verify(!Physics.Raycast(span,1.2f,1),"open water interruption has no support");
        }finally{under.enabled=true;Physics.SyncTransforms();}
        Verify(Physics.Raycast(span,out var fixedSpan,1.2f,1)&&OnDeck(fixedSpan)&&fixedSpan.collider==under,
               "open water support restored");
        var collider=hit.collider;
        var render=collider.GetComponent<Renderer>();
        SetMode("free");
        cam.transform.position=r.At(137)+Vector3.up*17-r.Right(137)*7;
        cam.transform.LookAt(ahead);
        try{
            collider.enabled=false;render.enabled=false;Physics.SyncTransforms();
            fault=true;
            bool other=Physics.Raycast(ray,out var below,1.2f,1);
            string observation=other?below.collider.name+" gap "+(below.distance-1)+" m":"no hit";
            Verify(!other||(below.collider!=collider&&!OnDeck(below)&&below.distance>1.10f),
                   "support beneath disabled road "+observation);
            Verify(!other||!OnDeck(below),"isolated deck interruption detected");
            yield return Plate("fault");
        }finally{
            collider.enabled=true;render.enabled=true;Physics.SyncTransforms();fault=false;
        }
        Verify(Physics.Raycast(ray,out var restored,1.2f,1)&&OnDeck(restored)&&restored.collider==collider,"deck restored");
        yield return Plate("restored");
        SetMode("drive");cockpit=false;
        Weather("clear");hour=14;
        path.Clear();cursor2=0;
        for(int i=10;i<540;i+=2)path.Add(r.At(i));
        handbrake=false;AutoTarget=24;AutoDriving=true;
        float start=Time.time;
        int index=0;
        string folder=Path.Combine(output,"motion");
        if(capture){
            Directory.CreateDirectory(folder);
            Time.captureDeltaTime=1/30f;
        }
        while(cursor2<178&&Time.time-start<30){
            if(capture){
                yield return new WaitForEndOfFrame();
                DevVideoFrame(folder,index++);
            }else yield return null;
        }
        if(capture)Time.captureDeltaTime=0;
        Verify(cursor2>=178&&!crashed&&Rescues==0&&contacts>=3,"corrected crossing under power");
        handbrake=true;AutoDriving=false;
        yield return Plate("clear");
    }

    int pedalOverride;
    IEnumerator Reversal(){
        Verify(DevCommand("route 1 10").ok,"approach from Silver Inlet");
        yield return RestRegion();
        handbrake=false;pedalOverride=1;
        int target=TileKey(car.position);
        float start=Time.time;
        bool healthy=true;
        while(Time.time-start<7.5f){
            healthy&=contacts>=3;yield return null;
        }
        float high=speed;
        yield return Plate("straight");
        Verify(high>24&&healthy&&!crashed&&TileKey(car.position)!=target,"high speed across sector boundary "+high);
        pedalOverride=-1;start=Time.time;
        float low=0;
        while(Time.time-start<12){
            healthy&=contacts>=3;low=Mathf.Min(low,speed);
            if(low< -10&&TileKey(car.position)==target)break;
            yield return null;
        }
        pedalOverride=0;handbrake=true;
        Verify(low< -10&&healthy&&!crashed&&Rescues==0&&TileKey(car.position)==target,"abrupt reverse and return "+low);
        yield return Plate("reversal");
    }

    void OriginSurvey(){
        // Compare fixed float, region-relative metres, and double absolute positions
        // before projection. Translation is synthetic. No extra islands are implied.
        using var log=new StreamWriter(Path.Combine(output,"precision.csv"));
        log.WriteLine("seed,origin,points,floatMaxMetres,localMaxMetres,doubleMaxMetres");
        foreach(double offset in new[]{0d,10000d,100000d,1000000d,10000000d}){
            double world=0,local=0,wide=0;
            int count=0;
            foreach(var r in atlas.roads)foreach(var p in r.points){
                double x=p.x+.000173,z=p.z-.000193;
                double Error(double a,double b)=>Math.Sqrt((x-a)*(x-a)+(z-b)*(z-b));
                world=Math.Max(world,Error((float)(offset+x)-offset,(float)(offset+z)-offset));
                local=Math.Max(local,Error((float)x,(float)z));
                wide=Math.Max(wide,Error((x+offset)-offset,(z+offset)-offset));count++;
            }
            log.WriteLine(FormattableString.Invariant($"{seed},{offset},{count},{world:R},{local:R},{wide:R}"));
            Verify(local<.001&&wide<.001&&(offset>0||world<.001),"metre coordinates at "+offset);
        }
    }
}
