using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab
{
    // Locate a contiguous strip of ankle-deep, gently sloping rendered triangles.
    // The trial may stage the start, but all movement afterwards goes through WalkStep.
    bool Shallows(out Vector3 start,out Vector3 heading){
        float best=float.PositiveInfinity;
        start=heading=Vector3.zero;
        for(int i=0;i<144;i++){
            var radial=Quaternion.Euler(0,i*2.5f,0)*atlas.drain;
            for(int j=0;j<94;j++){
                var p=atlas.pool+radial*(31+j*.23f);
                p.y=TreadFloor(p);
                if(p.y>-.065f||p.y<-.36f)continue;
                float dx=TreadFloor(p+Vector3.right*.32f)-TreadFloor(p-Vector3.right*.32f);
                float dz=TreadFloor(p+Vector3.forward*.32f)-TreadFloor(p-Vector3.forward*.32f);
                var tangent=new Vector3(-dz,0,dx).normalized;
                if(tangent.sqrMagnitude<.98f)continue;
                for(int sign=-1;sign<=1;sign+=2){
                    var dir=tangent*sign;
                    float cost=0;
                    for(int k=0;k<=8;k++){
                        var q=p+dir*(k*.22f);
                        if(!nearTiles.TryGetValue(TileKey(q),out var tile)){cost=float.PositiveInfinity;break;}
                        float h=tile.Ground(q.x,q.z,out float up);
                        if(h<-.41f||h>.02f||up<.71f){cost=float.PositiveInfinity;break;}
                        cost+=Abs(h+.183f)+.16f*(1-up);
                    }
                    if(cost>=best)continue;
                    if(!Physics.Raycast(p+Vector3.up*.4f,Vector3.down,out var floor,.7f,trackMask)||
                       floor.normal.y<.7f||Abs(p.y-floor.point.y)>.055f)continue;
                    if(Physics.CapsuleCast(p+Vector3.up*.57f,p+Vector3.up*1.49f,.22f,dir,1.79f,trackMask))continue;
                    start=p;heading=dir;best=cost;
                }
            }
        }
        return !float.IsInfinity(best);
    }

    IEnumerator TideStudy(){
        bool detail=TideDetail;
        float initial=Time.captureDeltaTime;
        try{
            SetMode("drive");handbrake=true;tool="none";
            Teleport(RegionSite("lake"));
            yield return RestRegion();
            SetMode("free");
            var eye=cam.transform;
            var side=Vector3.Cross(Vector3.up,atlas.drain);
            eye.position=atlas.pool-atlas.drain*31+side*11+Vector3.up*7;
            eye.LookAt(atlas.pool+atlas.drain*32+Vector3.up*14);
            cam.fieldOfView=52;
            float phase=tideClock;
            var table=new System.Text.StringBuilder(16000);
            table.AppendLine("detail,frame,waterMs,foam,glints");
            Time.captureDeltaTime=1/120f;
            foreach(bool enabled in new[]{false,true}){
                TideDetail=enabled;tideClock=phase;
                yield return Settle(44);
                for(int frame=0;frame<240;frame++){
                    yield return null;
                    table.AppendLine(FormattableString.Invariant($"{enabled},{frame},{WaterDetailMs:F6},{(enabled?laceCount:0)},{(enabled?waveCount:0)}"));
                }
                yield return Plate(enabled?"estuary-on":"estuary-off");
            }
            File.WriteAllText(Path.Combine(output,"tide.csv"),table.ToString());
            Verify(laceCount>0&&waveCount>0,"plunge pool and shoreline have active crests");
            eye.position=atlas.pool+atlas.drain*40-side*14+Vector3.up*54;
            eye.LookAt(atlas.pool+atlas.drain*55+Vector3.up*34);
            cam.fieldOfView=59;
            yield return Plate("source");
            bool found=Shallows(out var start,out var direction);
            Verify(found,"walkable strip of real shallows");
            if(!found)yield break;
            SetMode("walk");
            player=start+Vector3.up*1.65f;
            yaw=Quaternion.LookRotation(direction).eulerAngles.y;pitch=74;
            yield return Settle(10);
            int before=WaterContacts;
            for(int i=0;i<75;i++){
                if(!WalkStep(direction*.022f))break;
                yield return null;
            }
            yield return Plate("wade");
            var delta=Vector3.ProjectOnPlane(player-start,Vector3.up);
            Verify(WaterContacts>before&&delta.magnitude>.6f,
                "walking in shallows "+delta.magnitude+" m, water impulses "+(WaterContacts-before));
            SetMode("drive");cockpit=false;handbrake=true;
            // Use the road-facing shelf and the ordinary drivetrain for the crossing.
            var bank=atlas.pool-atlas.drain*44;
            bank.y=TreadFloor(bank);
            Teleport(bank);
            yield return new WaitForSeconds(.85f);
            var departure=car.position;
            before=WaterContacts;
            handbrake=false;pedalOverride=1;
            yield return new WaitForSeconds(1.45f);
            pedalOverride=0;handbrake=true;
            var travel=Vector3.Distance(car.position,departure);
            Verify(travel>1&&WaterContacts>before&&contacts>=3,"wheels forded "+travel+" m and made "+(WaterContacts-before)+" wakes");
            yield return Plate("ford");
            Teleport(atlas.pool-Vector3.up*4);
            yield return Settle(12);
            Verify(body.isKinematic&&!ignition&&speed==0,"deep water stalls vehicle");
            Recover();yield return RestRegion();
            Verify(!body.isKinematic&&ignition&&car.position.y>0,"recovery from deep water");
        }finally{
            TideDetail=detail;
            Time.captureDeltaTime=initial;
            SetMode("drive");
        }
    }
}
