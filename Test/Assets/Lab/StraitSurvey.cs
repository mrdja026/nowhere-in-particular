using System;
using System.IO;
using UnityEngine;
using Watch=System.Diagnostics.Stopwatch;

public static partial class Strait
{
    // Isolate layout from terrain, GPS, collision cooking and rendering.
    public static void Survey(string directory)
    {
        var seeds=new[]{711,1823,4819,25603,9973,61013,880013,512,11,82191,391,0,-71,795,17003,45679};
        using var output=new StreamWriter(Path.Combine(directory,"civil.csv"));
        using var detail=new StreamWriter(Path.Combine(directory,"roads.csv"));
        output.WriteLine("seed,layout,build_ms,km,peak_grade,peak_curvature,min_radius_m,max_seam_m,max_joint_m,replay_errors,nonlocal_conflicts");
        detail.WriteLine("seed,layout,road,surface,length_m,top_m,peak_grade,min_radius_m,bridge_m,bore_m,nonlocal_conflicts,midpoint_elevation_range_m");
        // Interleave order and prime both alternatives to exclude first-use JIT.
        foreach(bool alt in new[]{false,true})new Atlas(711,alt);
        for(int pass=0;pass<seeds.Length*2;pass++){
            int seed=seeds[pass/2];
            bool test=((pass+pass/2)&1)!=0;
            var sw=Watch.StartNew();
            var map=new Atlas(seed,test);
            sw.Stop();
            string method=test?"quadratic":"cubic";
            var replay=new Atlas(seed,test);
            float distance=0,grade=0,curve=0,seam=0,joint=0;
            int mismatch=0,conflicts=0;
            foreach(var road in map.roads){
                var a=road.points;
                int n=a.Length;
                float maxGrade=0,peak=0,top=0,bridge=0,bore=0,minPad=999,maxPad=0;
                int near=0;
                for(int j=0;j<n;j++){
                    if(!a[j].Equals(replay.roads[road.id].points[j]))mismatch++;
                    top=Mathf.Max(top,a[j].y);
                    if(Mathf.Abs(road.station[j]-.5f*road.length)<45){
                        minPad=Mathf.Min(minPad,a[j].y);
                        maxPad=Mathf.Max(maxPad,a[j].y);
                    }
                    if(j==0)continue;
                    float ds=road.station[j]-road.station[j-1];
                    if(road.Bridge(road.station[j]-.5f*ds))bridge+=ds;
                    if(road.Tunnel(road.station[j]-.5f*ds))bore+=ds;
                    var before=a[j]-a[j-1];
                    float rise=before.y;
                    before.y=0;
                    maxGrade=Mathf.Max(maxGrade,Math.Abs(rise)/before.magnitude);
                    if(j<n-1){
                        var after=a[j+1]-a[j];after.y=0;
                        // Inverse circumradius in plan, using three consecutive vertices.
                        float area2=Math.Abs(after.x*before.z-after.z*before.x);
                        peak=Mathf.Max(peak,2*area2/((before+after).magnitude*before.magnitude*after.magnitude));
                    }
                    bool Clashes(Vector3[] line,int limit){
                        var p=a[j];
                        for(int k=0;k<limit;k++){
                            float dx=p.x-line[k].x,dz=p.z-line[k].z;
                            if(dx*dx+dz*dz<12*12)return true;
                        }
                        return false;
                    }
                    if(Clashes(a,j-12))near++;
                    if(road.branch&&j>27&&j<n-27){
                        var trunk=map.roads[road.island].points;
                        if(Clashes(trunk,trunk.Length))near++;
                    }
                }
                if(!road.branch){
                    var b=map.roads[(road.id+1)%4].points;
                    seam=Mathf.Max(seam,Vector3.Distance(a[n-1],b[0]));
                }else{
                    var trunk=map.roads[road.island];
                    joint=Mathf.Max(joint,Vector3.Distance(a[0],trunk.At(Fork)));
                    joint=Mathf.Max(joint,Vector3.Distance(a[n-1],trunk.At(trunk.length-Fork)));
                }
                grade=Mathf.Max(grade,maxGrade);
                curve=Mathf.Max(curve,peak);
                distance+=road.length;
                conflicts+=near;
                detail.WriteLine(FormattableString.Invariant($"{seed},{method},{road.id},{road.surface},{road.length:F2},{top:F2},{maxGrade:F5},{1/peak:F2},{bridge:F2},{bore:F2},{near},{maxPad-minPad:F4}"));
            }
            output.WriteLine(FormattableString.Invariant($"{seed},{method},{sw.Elapsed.TotalMilliseconds:F4},{distance*.001f:F4},{grade:F5},{curve:F5},{1/curve:F2},{seam:F6},{joint:F6},{mismatch},{conflicts}"));
        }
    }
}
