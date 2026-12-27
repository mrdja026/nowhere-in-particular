using System;
using System.IO;
using UnityEngine;

// Geometry-only test executable for the pinned local Mono. Never starts
// an Editor and uses no native terrain, PhysX, player or lighting APIs.
static class CivilAudit
{
    static void Main(string[] args){
        Strait.Survey(".");
        var baseline=new Atlas(711);
        using var output=new StreamWriter("stress.csv");
        output.WriteLine("seed,variant,peak_grade,min_radius_m,min_join_angle,max_join_angle,peak_join_gap_m,max_bridge_error_m,main_rms_from711_m,pass_rms_from711_m,landmark_road_gap_min_m,max_branch_pad_delta_m");
        int[] specials={711,1823,4819,0,-1,int.MaxValue,int.MinValue};
        for(int i=0;i<256;i++)
        foreach(bool alternate in new[]{false,true}){
            int seed=i<specials.Length?specials[i]:1237721*i;
            var map=new Atlas(seed,alternate);
            float grade=0,peak=0,min=90,max=0,gap=0,bridge=0,clear=999,pad=0;
            double[] sum={0,0};
            foreach(var mark in map.marks)clear=Math.Min(clear,map.Nearest(mark.position.x,mark.position.z).distance);
            foreach(var road in map.roads){
                var a=road.points;
                var b=baseline.roads[road.id];
                for(int n=0;n<128;n++){
                    float f=(n+.5f)/128;
                    sum[road.branch?1:0]+=(road.At(f*road.length)-b.At(f*b.length)).sqrMagnitude;
                }
                if(road.branch){
                    var trunk=map.roads[road.island];
                    foreach(bool start in new[]{false,true}){
                        float s=start?0:road.length,t=start?Strait.Fork:trunk.length-Strait.Fork;
                        var angle=Vector3.Angle(road.Forward(s),trunk.Forward(t));
                        min=Math.Min(min,angle);
                        max=Math.Max(max,angle);
                        gap=Math.Max(gap,Vector3.Distance(road.At(s),trunk.At(t)));
                    }
                    float mid=road.length*.5f;
                    pad=Math.Max(pad,Math.Abs(road.At(mid).y-road.At(mid-45).y));
                    pad=Math.Max(pad,Math.Abs(road.At(mid).y-road.At(mid+45).y));
                }else{
                    var next=map.roads[(road.id+1)%4];
                    bridge=Math.Max(bridge,Vector3.Distance(road.At(road.length),next.At(0)));
                }
                for(int j=1;j<a.Length;j++){
                    var d=a[j]-a[j-1];
                    float dh=d.y;d.y=0;
                    grade=Math.Max(grade,Math.Abs(dh)/d.magnitude);
                    if(j<a.Length-1){
                        var e=a[j+1]-a[j];e.y=0;
                        float invRadius=2*Math.Abs(e.x*d.z-e.z*d.x)/(d.magnitude*e.magnitude*(d+e).magnitude);
                        peak=Math.Max(peak,invRadius);
                    }
                }
            }
            output.WriteLine(FormattableString.Invariant($"{seed},{(alternate?"quadratic":"cubic")},{grade:F5},{1/peak:F3},{min:F2},{max:F2},{gap:F6},{bridge:F6},{Math.Sqrt(sum[0]/512):F2},{Math.Sqrt(sum[1]/512):F2},{clear:F3},{pad:F5}"));
        }
    }
}
