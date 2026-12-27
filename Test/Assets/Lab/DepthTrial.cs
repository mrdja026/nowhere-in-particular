using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab {
    bool skyAuto;
    IEnumerator DepthTrial(string name){
        yield return RestRegion();
        void Run(string command){
            var result=DevCommand(command);
            File.AppendAllText(Path.Combine(output,"depth.ndjson"),JsonUtility.ToJson(result)+"\n");
            Verify(result.ok,command+" "+result.diagnostic);
        }
        if(name=="body"||name=="depth"){
            Run("weather snow");Run("temp -8");Run("advance 48");
            yield return Settle(12);
            Verify(snow>.5f&&CoatSnow>.4f&&GlassCover>.3f,"snow settles on cold road and car");
            Run("weather clear");Run("temp -7");
            Verify(TryStepOut(),"exit to snow");
            pitch=86;hour=13;skyCover=-1;
            yield return Plate("boots");
            if(name=="body"){
                pitch=57;
                foreach(string item in new[]{"can","wrench","camera"}){
                    tool=item;yield return Settle(25);yield return Plate(item);
                }
                tool="none";pitch=86;yield return Settle(24);
            }
            Verify(WalkerVisible&&Vector3.Distance(LeftBoot,RightBoot)>.1f,"both feet visible");
            var origin=player;
            yaw-=59; // Walk out across the shoulder onto soft ground.
            var direction=Quaternion.Euler(0,yaw,0)*Vector3.forward;
            bool seen=false;
            float deadline=Time.time+4;
            while((player-origin).magnitude<6&&Time.time<deadline){
                WalkStep(direction*(3.4f*Time.deltaTime));
                if(!seen&&(player-origin).magnitude>2.25f){seen=true;yield return Plate("stride");}
                yield return null;
            }
            Verify((player-origin).magnitude>3&&bootStamps>=4,"walk leaves prints "+bootStamps);
            yaw+=180;pitch=36;
            yield return Plate("prints");
            float Indentation(){
                float depth=0;
                foreach(var t in nearTiles.Values)depth=Max(depth,t.rutDepth);
                return depth;
            }
            float beforeUnload=Indentation();
            Verify(beforeUnload>.001f,"terrain vertices compressed by boots "+beforeUnload+" m");
            var home=car.position;
            int prior=TrailCount;
            SetMode("drive");leaves[exitPanel].open=false;
            Run("island 2");yield return RestRegion();
            Verify(!WalkerVisible&&!nearTiles.ContainsKey(TileKey(origin)),"footprint terrain evicted, body hidden");
            Teleport(Shoulder(startupIsland));yield return RestRegion();
            Verify(Vector3.Distance(home,car.position)<1&&TrailCount>=prior&&prior>0&&snow>.45f,"unloaded water and boot state retained");
            Verify(Indentation()>.001f,"deformed bank republished "+Indentation()+" m");
            SetMode("free");cam.transform.position=origin+Vector3.up*.7f;
            cam.transform.LookAt(origin+direction*3-Vector3.up*1.65f);
            yield return Plate("return");
            Run("temp 18");Run("advance 24");yield return Settle(10);
            Verify(snow<.15f&&wet>.3f,"thaw to liquid");
            Run("weather rain");Run("advance 38");yield return Settle(12);
            Verify(wet>.42f&&mud>.15f&&PoolDepth>0,"rain and mud");
            SetMode("drive");cockpit=false;
            Run("route 4 240");yield return RestRegion();
            Run("weather clear");Run("soil 0 0.92 0.62");Run("coat 0 0 0");
            handbrake=false;pedalOverride=1;
            yield return new WaitForSeconds(3);
            pedalOverride=0;handbrake=true;
            yield return new WaitForSeconds(2);
            FrameCar(new Vector3(-2,2.4f,-7),54);yield return Plate("ruts");
            Verify(wheelStamps>8&&rut>0&&traction<.65f,"tyre pressure and mud grip "+wheelStamps);
            Verify(CoatMud>.001f,"driving picks up mud "+CoatMud);
            float dirt=CoatDirt;
            Run("weather clear");Run("temp 30");Run("advance 600");yield return Settle(12);
            Verify(CoatMud<.01f&&CoatDirt>dirt+.001f,"mud dries into dirt "+CoatDirt);
            Verify(Indentation()==0&&TrailCount==0&&wet<.01f&&mud<.02f&&rut<.01f,"surface dries and impressions weather away");
        }else if(name=="glass"){
            Run("weather snow");Run("temp -7");
            foreach(string model in new[]{"coarse","fine"}){
                Run("glass "+model);wipers=false;
                yield return new WaitUntil(()=>!bladeMotor);
                yield return new WaitForSeconds(1.55f);
                Time.captureDeltaTime=1/120f;
                Run("coat 0.78 0.85 0.65");yield return Plate(model+"-ice");
                float opaque=GlassCover;
                wipers=true;yield return new WaitForSeconds(1.6f);
                yield return Plate(model+"-clear");Time.captureDeltaTime=0;
                Verify(GlassCover<opaque-.08f,"blade clears "+model+" "+opaque+" to "+GlassCover);
            }
            FrameCar(new Vector3(-4,3.3f,5),46);yield return Plate("snowcoat");
            Run("weather clear");Run("temp -8");Run("route 0 390");yield return RestRegion();
            Run("coat 0.78 0.85 0.65");Run("soil 0 0 0");
            float load=CoatSnow;
            handbrake=false;pedalOverride=1;
            yield return new WaitForSeconds(3.7f);
            Verify(speed>6&&CoatSnow<load-.008f&&temp<0,"cold shedding at "+speed+" m/s from "+load+" to "+CoatSnow);
            pedalOverride=0;handbrake=true;
            FrameCar(new Vector3(4,3.3f,-5),46);yield return Plate("shed");
            Run("temp 15");Run("weather rain");Run("advance 16");yield return Settle(15);
            yield return Plate("wash");Verify(CoatSnow<.05f&&CoatFrost<.08f,"warm rinse");
            SetMode("drive");cockpit=true;yield return Plate("beads");
        }else if(name=="wild"){
            Run("route 4 240");yield return RestRegion();
            foreach(var animal in new[]{"deer","hare","gull"}){
                SetMode("drive");Run("wildlife "+animal);yield return null;
                Run("wildlife watch");yield return Plate(animal);
                Verify(WildlifeCount>0,"live "+animal);
                int escapes=WildlifeEscapes;
                Run("wildlife alert");yield return new WaitForSeconds(.24f);
                Verify(WildlifeEscapes>escapes||WildlifeFleeing>0,"flight "+animal);
                yield return new WaitForSeconds(1.2f);
            }
            SetMode("drive");Run("wildlife dense");yield return Settle(24);
            Verify(WildlifeCount>=12,"dense population "+WildlifeCount);
            yield return Plate("herd");
            yield return WildlifeStudy();
        }else if(name=="sky"){
            Run("weather clear");SetMode("free");
            var way=atlas.roads[0];
            cam.transform.position=way.At(14)+Vector3.up*16;
            cam.fieldOfView=75;
            foreach(string effect in new[]{"aurora","meteor","rainbow","lenticular","halo"}){
                Run("time "+(effect=="rainbow"?"17.7":effect=="halo"?"11":effect=="lenticular"?"16.6":"23"));
                Run("rare "+effect);
                yield return Settle(10);
                var axis=OpticalAxis;
                cam.transform.rotation=Quaternion.LookRotation(axis.y<0?Vector3.ProjectOnPlane(axis,Vector3.up)+Vector3.up*.25f:axis.y>.4f?axis:Vector3.forward+Vector3.up*.42f);
                yield return Plate(effect);
                Verify(polar&&polar.shader.isSupported&&rare==effect,"sky renderer "+effect);
            }
            Run("island 1");yield return RestRegion();
            Run("time 23");Run("cloud 0.11");Run("rare auto");
            int epoch=1;
            while(epoch<50&&ForecastEvent(seed,epoch*155,23,localSite,.11f,wind,99)!="aurora")epoch++;
            // Advance the simulation to the sampled forecast window without forcing the effect.
            while(epoch*155+5-age>900)Run("advance 900");
            Run("advance "+CeilToInt(epoch*155+5-age));Run("time 23");
            yield return Settle(12);
            Verify(skyAuto&&rare=="aurora","forecast at epoch "+epoch+" in "+localSite.biome);
            SetMode("walk");tool="camera";pitch=-27;yaw=0;zoom=65;focus=130;
            yield return new WaitForSeconds(.5f);
            yield return Plate("forecast");
            TakePlate();yield return new WaitUntil(()=>!PhotoPending);
            Verify(platePath!=null&&JsonUtility.FromJson<DevState>(File.ReadAllText(Path.ChangeExtension(platePath,"json"))).rare=="aurora","optics recorded on exported print");
        }else if(name=="soak"||name=="ab"){
            using var table=new StreamWriter(Path.Combine(output,"hydro.csv"));
            table.WriteLine("method,step,seconds,ms,snow,wet,mud,runoff,filling,marks,rss");
            foreach(bool method in new[]{false,true}){
                var sim=new Catchments(atlas);
                for(int i=0;i<(name=="soak"?43200:1200);i++){
                    int period=i%600;
                    float temperature=period<140?-8:period<240?11:26;
                    long t=System.Diagnostics.Stopwatch.GetTimestamp();
                    sim.Advance(.5f,period<215?.86f:0,temperature,true,method);
                    double ms=1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-t)/System.Diagnostics.Stopwatch.Frequency;
                    if(i%10==0){
                        var sample=sim.state[Catchments.Index(car.position)];
                        double sum=0;foreach(var e in sim.state)sum+=e.water;
                        table.WriteLine(FormattableString.Invariant($"{method},{i},{(i+1)*.5f},{ms:F6},{sample.powder:F5},{sample.water:F5},{sample.soil:F5},{sample.runoff:F5},{sum:F4},{TrailCount},{WorkingSetBytes()/1048576.0:F2}"));
                    }
                    if(i%64==0)yield return null;
                }
                Verify(Array.TrueForAll(sim.state,s=>s.water>=0&&s.water<=1&&s.powder>=0&&s.powder<=1&&s.soil>=0&&s.soil<=1),"bounded catchments "+method);
                basins=sim;
                for(int i=0;i<47;i++)basins.Advance(.5f,.77f,12,true,method);
                StepWeather(0);yield return Plate(method?"routed":"local");
            }
            Run("weather clear");Run("temp 19");Run("advance 200");
            hour=15;
            var r=atlas.roads[0];FrameCar(new Vector3(0,16,-38),64);cam.transform.LookAt(r.At(850)+Vector3.up*25);
            foreach(bool enabled in new[]{false,true}){
                canopyEnabled=enabled;yield return Settle(45);
                float t=Time.realtimeSinceStartup;
                yield return Settle(240);
                File.AppendAllText(Path.Combine(output,"canopy.csv"),FormattableString.Invariant($"{enabled},240,{(Time.realtimeSinceStartup-t)*1000/240:F4}\n"));
                yield return Plate(enabled?"layered":"near");
            }
            if(name=="ab")yield return TideStudy();
        }else if(name=="listen"||name=="film")yield return Reel(name=="film");
        else throw new ArgumentException(name);
    }
}
