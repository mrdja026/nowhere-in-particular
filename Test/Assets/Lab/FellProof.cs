using System.Collections;
using System.IO;
using UnityEngine;

public partial class Lab
{
    IEnumerator WinterCheck()
    {
        handbrake=true;cockpit=false;
        int plants=0;
        foreach(int id in new[]{6,5,6}){
            var r=atlas.roads[id];
            float station=r.length*.5f-58;
            string name=id==5?"mountain":plants==0?"basin":"return";
            FitWeather(name=="basin"?"day":"snow");
            Teleport(r.At(station));
            yield return RestRegion();
            Verify(ResidentSucculents()==0,"no cactus slots "+name);
            int original=ResidentJunipers();
            if(id==6){
                Verify(original>0,"junipers "+name+" "+original);
                if(plants>0)Verify(plants==original,"same population after eviction");
                else plants=original;
            }
            if(name=="basin")yield return Plate("dry");
            FitWeather("snow");SetCoat(0,.55f,.17f);
            DevCommand("soil 0.65 0.27 0.12");
            yield return new WaitForSeconds(.85f);
            Verify(weather=="snow" && snow>.25f,"active snow "+name);
            Verify(ResidentSucculents()==0 && original==ResidentJunipers(),"same population in snowfall "+name);
            yield return Plate(name);
        }
        // At an actual road shoulder compare the sound to the uppermost
        // support over a grid, including the irregular loose apron.
        FitWeather("day");var route=atlas.roads[4];float mid=.5f*route.length;
        Teleport(route.At(mid));yield return RestRegion();
        DevCommand("soil 0 0.83 0.65");
        int gravel=0,muddy=0,wrong=0;
        using(var log=new StreamWriter(Path.Combine(output,"boundary.csv"))){
            log.WriteLine("station,distance,contact,expected,material");
            for(int j=-4;j<=4;j++){
                float s=mid+j*.44f;
                for(int k=0;k<=36;k++){
                    float off=3.65f+.065f*k;
                    var p=route.At(s)+route.Right(s)*off;
                    if(!Physics.Raycast(p+Vector3.up,Vector3.down,out var hit,2,1))continue;
                    string support=hit.collider.name;
                    if(!support.StartsWith("Causeway 4 ")&&!support.StartsWith("Bank "))continue;
                    string expect=support.StartsWith("Bank ")?"mud":"gravel";
                    if(expect=="mud")muddy++;else gravel++;
                    var label=SoleMaterial(hit.point);
                    if(label!=expect)wrong++;
                    log.WriteLine(System.FormattableString.Invariant($"{s:F3},{off:F3},{support},{expect},{label}"));
                }
            }
        }
        Verify(gravel>0&&muddy>0&&wrong==0,"upper shoulder supports "+gravel+" gravel "+muddy+" mud "+wrong+" mismatches");
        SetMode("free");
        cam.transform.position=route.At(mid)+route.Right(mid)*3+Vector3.up*1.87f;
        cam.transform.LookAt(route.At(mid)+route.Right(mid)*4.36f);
        yield return Plate("edge");
        SetMode("drive");cockpit=true;rate=1;
    }
}
