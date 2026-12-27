using System;
using System.IO;
using System.Collections;
using UnityEngine;

public partial class Lab
{
    IEnumerator RestRegion(){
        for(int i=0;i<600&&Pending>0;i++)yield return null;
        yield return Settle(20);
        Verify(Pending==0&&chunks<=100,"bounded resident window drains");
    }
    IEnumerator FieldChecks(){
        Verify(Array.IndexOf(discovered,true)<0,"no hidden sites displayed");
        foreach(int seat in new[]{33,52,69}){
            AdjustSeat(seat*.01f,seat==33?1.54f:seat==69?1.71f:1.64f,seat==33?0:seat==69?27:11,seat==33?48:seat==69?88:65);
            yaw=pitch=0;study=false;ChartFocus=false;
            yield return Plate("seat"+seat);
            ChartFocus=true;
            yield return new WaitForSeconds(.62f);yield return Plate("gps"+seat);
            Verify(cam.fieldOfView<20,"map focus "+seat);
            ChartFocus=false;
            foreach(string id in cabPoints.Keys){
                AimIsland(id);yield return null;
                int before=ContactCount;
                var pick=PickControl(new Vector2(Screen.width,Screen.height)*.5f);
                RequestCab(pick);
                bool pending=Operating&&ContactCount==before;
                if(seat==52&&(id=="scale"||id=="brake"||id=="beam")){
                    yield return new WaitForSeconds(.312f);
                    yield return Plate("reach-"+id);
                }
                yield return new WaitUntil(()=>!Operating);
                Verify(pending&&pick==id&&LastContact==id&&ContactCount==before+1,"aimed timed contact "+id+" "+seat);
            }
            handbrake=true;
        }
        AdjustSeat(.52f,1.635f,11,65);
        foreach(var leaf in leaves.Values)leaf.open=true;
        FrameCar(new Vector3(-4,2.7f,5),44);yield return new WaitForSeconds(.8f);yield return Plate("panels");
        foreach(var kv in leaves)Verify(kv.Value.swing>.99f,"panel travel "+kv.Key);
        FrameCar(new Vector3(4,2.7f,-5),44);yield return Plate("boot");
        foreach(var leaf in leaves.Values)leaf.open=false;
        SetMode("drive");ignition=true;manual=false;lights=wipers=true;
        gloveOpen=false;highBeams=false;radio=false;
        Weather("rain");hour=21;
        yield return new WaitForSeconds(2);yield return Plate("night");
        ChartFocus=true;yield return new WaitForSeconds(.7f);yield return Plate("nightgps");ChartFocus=false;
        Weather("clear");wipers=false;wet=snow=0;hour=15;
        foreach(int k in new[]{0,1,2,3}){
            var r=atlas.roads[k+4];
            var m=atlas.marks[k];var mid=r.length*.5f;
            Teleport(r.At(mid-13));yield return RestRegion();
            SetMode("walk");tool="none";
            var at=m.position+m.forward*(k==0?11:18);
            player=at;player.y=Ground(at.x,at.z)+1.65f;
            var rot=Quaternion.LookRotation(m.position+Vector3.up*3-player).eulerAngles;
            yaw=rot.y;pitch=Mathf.DeltaAngle(0,rot.x);
            yield return new WaitForSeconds(.7f);
            Verify(discovered[k]&&ChartInfo().Contains(m.name),"observed "+m.id);
            SuppressUI=false;yield return Plate("observation"+k);SuppressUI=true;
            if(k==0){
                bool entered=true;
                for(int step=0;step<110;step++){
                    if(!WalkStep(-m.forward*.1f)){entered=false;break;}
                    if(step%5==0)yield return null;
                }
                Verify(entered&&Vector3.Distance(player,m.position+Vector3.up*1.65f)<.29f,"walked through lodge entrance");
                if(!entered)player=m.position+Vector3.up*1.65f;
                yaw+=90;yield return Plate("interior");
                for(int step=0;step<10;step++)WalkStep(m.forward*.1f);
                var switchView=Quaternion.LookRotation(lodgeLantern.position-player).eulerAngles;
                yaw=switchView.y;pitch=Mathf.DeltaAngle(0,switchView.x);
                yield return Settle(10);
                Verify(AtSwitch&&lanternOn,"lodge switch visible from inside");
                if(AtSwitch)SetLantern(false);
                yield return Plate("lamp");
            }
            SetMode("drive");cockpit=true;ChartFocus=true;
            yield return new WaitForSeconds(.65f);yield return Plate("card"+k);ChartFocus=false;
            if(k==2){
                tool="camera";SetMode("walk");player=at+Vector3.up*1.65f;yaw=rot.y;pitch=-10;zoom=50;focus=19;tiltPrint=true;
                yield return new WaitForSeconds(.65f);TakePlate();yield return new WaitUntil(()=>!PhotoPending);
                Verify(platePath!=null&&File.Exists(platePath),"photo file");
                var photo=JsonUtility.FromJson<DevState>(File.ReadAllText(Path.ChangeExtension(platePath,"json")));
                Verify(photo.tiltShift&&photo.region==atlas.names[2]&&photo.biome=="desert"&&photo.journey==journey&&photo.hour>0&&photo.weather=="clear"&&Vector3.Distance(photo.camera,player)<.1f,"journey photo metadata");
                tool="none";SetMode("drive");
            }
        }
        var old=journey;
        DevCommand("site cabin");yield return RestRegion();
        Verify(!lanternOn&&!shelter.enabled,"lodge lighting retained after unload");
        Verify(discovered[0]&&journey==old&&Array.IndexOf(discovered,false)<0,"all four survive eviction");
        DevCommand("roll");DevCommand("recover");yield return new WaitForSeconds(.4f);
        Verify(contacts>=3&&car.up.y>.85f,"rolled recovery");
        var span=atlas.roads[1];
        Teleport(span.At(100)-span.Right(100)*2.72f);
        yield return RestRegion();
        Verify(TryStepOut()&&exitPanel=="passenger"&&atlas.Nearest(player.x,player.z).distance<2,"exit away from bridge rail");
        leaves[exitPanel].open=false;SetMode("drive");
        Verify(DevCommand("weather rain").ok&&DevCommand("time 19").ok&&DevCommand("temp 8").ok,"dashboard overrides");
        Teleport(atlas.roads[4].At(105));yield return RestRegion();
        cockpit=false;handbrake=false;AutoDriving=false;
        // Controlled playback of real pedal input at low speed using the route driver.
        path.Clear();cursor2=0;
        for(float s=105;s<450;s+=2)path.Add(atlas.roads[4].At(s));
        AutoDriving=true;AutoTarget=10;
        yield return new WaitForSeconds(7);
        Verify(cursor2>16&&contacts>=3,"wet gravel drive");
        AutoDriving=false;handbrake=true;
        yield return new WaitForSeconds(2);
        SetMode("walk");Foley("door");yield return new WaitForSeconds(2);
        SetMode("drive");cockpit=true;
        ResetLab(9971);
        yield return RestRegion();
        Verify(Array.IndexOf(discovered,true)<0&&journey!=old&&lanternOn&&damage==0&&fuel>99,"new journey resets discoveries, condition and identity");
        LastPrint();Verify(albumPreview!=null,"export reopened in new journey");
    }
}
