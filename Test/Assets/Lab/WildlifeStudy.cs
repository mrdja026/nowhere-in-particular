using System;
using System.Collections;
using System.IO;
using UnityEngine;

public partial class Lab
{
    // Only used by the standalone wildlife verification trial.
    IEnumerator WildlifeStudy(){
        float before=Time.captureDeltaTime;
        const int frames=240;
        var csv=new System.Text.StringBuilder(25000);
        csv.AppendLine("method,frame,seconds,animals,grazing,flight,calls,wildlifeMs");
        try{
            Time.captureDeltaTime=1/120f;
            foreach(bool method in new[]{false,true}){
                fullWildlife=method;
                SetWildlife("dense");
                int initial=WildlifeCalls;
                for(int i=0;i<frames;i++){
                    yield return null;
                    csv.AppendLine(FormattableString.Invariant($"{(method?"full":"fixed")},{i},{(i+1)/120f:F5},{WildlifeCount},{WildlifeGrazing},{WildlifeFleeing},{WildlifeCalls-initial},{WildlifeMs:F6}"));
                }
                Verify(WildlifeCount>=12&&WildlifeGrazing>=1&&WildlifeCalls>initial,"wildlife scheduling "+(method?"full":"fixed"));
            }
            File.WriteAllText(Path.Combine(output,"wildlife.csv"),csv.ToString());

            SetWildlife("deer");
            yield return new WaitForSeconds(.85f);
            Verify(WildlifeGrazing==1,"grazing at rest");
            var target=WildlifeFocus;
            int previousEscapes=WildlifeEscapes;
            Verify(TryStepOut(),"exit for quiet approach");
            Vector3 origin=player;
            for(int i=0;i<480&&WildlifeEscapes==previousEscapes;i++){
                var to=Vector3.ProjectOnPlane(target-player,Vector3.up);
                yaw=WildBearing(to);
                var forward=Vector3.ProjectOnPlane(car.forward,Vector3.up).normalized;
                Vector3 step=(i<124?forward:to.normalized)*.028f;
                if(!WalkStep(step))WalkStep(forward*.028f);
                yield return null;
            }
            float travel=(player-origin).magnitude;
            Verify(travel>1&&WildlifeEscapes>previousEscapes&&WildlifeFleeing==1,
                   "deer reacts to walker after "+travel+" m");
            yield return new WaitForSeconds(.74f);
            Verify((target-WildlifeFocus).sqrMagnitude>1,"distance covered in flight");
            yield return Plate("walk-away");

            SetMode("drive");leaves[exitPanel].open=false;
            SetWildlife("deer");
            previousEscapes=WildlifeEscapes;
            origin=car.position;
            handbrake=false;pedalOverride=1;
            for(int i=0;i<360&&WildlifeEscapes==previousEscapes;i++)yield return null;
            travel=(car.position-origin).magnitude;
            Verify(travel>.1f&&speed>1&&WildlifeEscapes>previousEscapes&&WildlifeFleeing==1,
                   "deer reacts to driving after "+travel+" m, speed "+speed);
            pedalOverride=0;handbrake=true;
            yield return Plate("drive-away");
        }finally{
            Time.captureDeltaTime=before;
            fullWildlife=false;
            handbrake=true;pedalOverride=0;
            SetWildlife("auto");
        }
    }
}
