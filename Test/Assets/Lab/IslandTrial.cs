using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

public partial class Lab {
 IEnumerator Settle(int frames){while(frames-->0)yield return null;}
 IEnumerator Plate(string name){
  yield return Settle(22);
  yield return new WaitForEndOfFrame();
  Texture2D p=ScreenCapture.CaptureScreenshotAsTexture();
  File.WriteAllBytes(Path.Combine(output,name+".png"),p.EncodeToPNG());Destroy(p);
  File.WriteAllText(Path.Combine(output,name+".json"),JsonUtility.ToJson(InspectDev(),true));
 }
 void Verify(bool test,string name){
  File.AppendAllText(Path.Combine(output,"checks.tsv"),(test?"PASS":"FAIL")+"\t"+name+"\n");
  if(!test)devFailed=true;
 }
 void ParkAt(string site){
  Teleport(IslandSite(site));SetMode("drive");cockpit=true;handbrake=true;tool="none";
 }
 void FrameCar(Vector3 offset,float angle){
  SetMode("free");cam.transform.position=car.TransformPoint(offset);cam.transform.LookAt(car.position+Vector3.up*1.23f);cam.fieldOfView=angle;
 }
 IEnumerator IslandTrial(string trial){
  yield return Settle(55);
  Verify(IsIsland&&scene==9&&cockpit&&contacts>2&&fuel>99&&gear==1&&ignition&&armsRoot.gameObject.activeInHierarchy,"spawn on wheels with driver");
  if(trial=="reopen"){
   LastPrint();
   Verify(albumPreview!=null,"photo loaded after restart");
   if(platePath!=null){
    var prior=JsonUtility.FromJson<DevState>(File.ReadAllText(Path.ChangeExtension(platePath,"json")));
    Verify(prior.journey!=journey&&prior.journey.Length==32&&prior.width==albumPreview.width&&prior.height==albumPreview.height,"prior journey metadata and dimensions");
   }
   var start=IslandSite("start");var saved=IslandSite("hut");int oldSeed=seed;
   ResetLab(9971);yield return Settle(20);
   Verify((saved-IslandSite("hut")).sqrMagnitude>.01f,"new seed produces different geography");
   ResetLab(oldSeed);yield return Settle(40);
   Verify((saved-IslandSite("hut")).sqrMagnitude<.0001f&&contacts>2&&chunks==14&&fuel>99,"repeat seed restores geography and clean vehicle");
   Verify(!devLogs.Exists(x=>x.StartsWith("Error")||x.StartsWith("Exception")),"no reset errors");
   yield break;
  }
  if(trial=="native"||trial=="scaled"||trial=="film"||trial=="film67"){
   yield return IslandProfile(trial);
   yield break;
  }
  yield return Plate("wheel");
  study=true;yield return new WaitForSeconds(.48f);yield return Plate("console");
  RequestCab("lights");yield return new WaitUntil(()=>HandProgress>.91f);
  yield return new WaitForEndOfFrame();
  var reach=ScreenCapture.CaptureScreenshotAsTexture();
  File.WriteAllBytes(Path.Combine(output,"reach.png"),reach.EncodeToPNG());Destroy(reach);
  yield return new WaitUntil(()=>!Operating);
  Verify(lights&&ContactCount==1,"single delayed contact");
  if(trial=="full"){
   SuppressUI=false;hintUntil=0;yield return Plate("controls");SuppressUI=true;
   AimIsland("locker");RequestCab("locker");yield return new WaitUntil(()=>!Operating);
   Verify(gloveOpen,"open glovebox");yield return Plate("locker");
   RequestCab("locker");yield return new WaitUntil(()=>!Operating);
  }
  study=false;SetMode("drive");cockpit=false;yield return Plate("chase");
  FrameCar(new Vector3(-3.4f,1.59f,5.4f),33);yield return Plate("front");
  if(trial!="look"){
   foreach(int seat in new[]{33,69}){
    AdjustSeat(seat*.01f,seat==33?1.54f:1.71f,11,65);SetMode("drive");cockpit=true;
    yield return Plate("seat"+seat);
    foreach(var id in cabPoints.Keys){
     AimIsland(id);
     yield return null;
     var pick=PickControl(new Vector2(Screen.width*.5f,Screen.height*.5f));
     int count=ContactCount;
     RequestCab(pick);
     bool defers=count==ContactCount;
     yield return new WaitUntil(()=>!Operating);
     Verify(defers&&pick==id&&count+1==ContactCount&&LastContact==id,"project and operate "+id+" seat "+seat);
    }
   }
   AdjustSeat(.52f,1.635f,11,65);
   foreach(string panel in leaves.Keys)leaves[panel].open=true;
   FrameCar(new Vector3(-4.3f,3.1f,5.4f),41);
   yield return new WaitForSeconds(.72f);yield return Plate("panels");
   foreach(var kv in leaves)Verify(kv.Value.swing>.99f,"hinge "+kv.Key);
   FrameCar(new Vector3(-4,2.05f,-4.2f),49);yield return Plate("tail");
   foreach(var panel in leaves.Values)panel.open=false;
   yield return new WaitForSeconds(.7f);
   SetMode("drive");cockpit=true;seatPanel=true;SuppressUI=false;yield return Plate("adjust");SuppressUI=true;seatPanel=false;
   guide=true;SuppressUI=false;yield return Plate("guide");SuppressUI=true;guide=false;
   ignition=true;lights=true;wipers=true;Weather("rain");yield return new WaitForSeconds(2.2f);yield return Plate("rain");
   hour=22;yield return Plate("night");
   Weather("snow");snow=.46f;hour=11;cockpit=false;yield return Plate("snow");
   Weather("clear");snow=wet=0;skyCover=-1;hour=16;
  }
  foreach(string site in new[]{"bridge","tunnel","station","fork","cabin","lake","end"}){
   ParkAt(site);yield return Settle(27);cockpit=false;
   Verify(contacts>2&&Mathf.Abs(car.position.y-RoadY(car.position.z))<.8f,site+" wheel contacts "+contacts);
   if(site=="cabin")FrameCar(new Vector3(-3,2,-5),61);
   yield return Plate(site);
  }
  ParkAt("lake");SetMode("walk");player=IslandSite("lake")+new Vector3(14,1.65f,-10);
  float ground=Ground(player.x,player.z);
  if(ground>0)player.y=ground+1.65f;
  var a=Quaternion.LookRotation(IslandSite("lip")-player-Vector3.up*14).eulerAngles;
  yaw=a.y;pitch=Mathf.DeltaAngle(0,a.x);tool="camera";zoom=42;focus=80;
  yield return new WaitForSeconds(.55f);
  SuppressUI=false;yield return Plate("finder");
  TakePlate();yield return new WaitUntil(()=>!PhotoPending);
  Verify(platePath!=null&&File.Exists(platePath)&&File.Exists(Path.ChangeExtension(platePath,"json")),"photo and metadata");
  LastPrint();Verify(albumPreview&&albumPreview.width==Screen.width,"reopen full-size print");
  SuppressUI=true;tool="none";SetMode("free");
  cam.transform.position=IslandSite("hut")+new Vector3(-6,1.56f,-1.7f);cam.transform.LookAt(IslandSite("hut")+Vector3.up*1.6f);
  yield return Plate("porch");
  cam.transform.position=new Vector3(-84,117,-86);cam.transform.LookAt(new Vector3(15,6,219));cam.fieldOfView=62;
  yield return Plate("inlet");
  Verify(!devLogs.Exists(x=>x.StartsWith("Error")||x.StartsWith("Exception")),"no application errors");
 }
 [System.Runtime.InteropServices.DllImport("psapi.dll")]
 static extern bool GetProcessMemoryInfo(System.IntPtr process,out ProcessMemory info,int cb);
 [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
 struct ProcessMemory {public uint cb,faults;public ulong peak,working,paged,quota,peakNonPaged,nonPaged,pageFile,peakPageFile;}
 long WorkingSetBytes(){
  int bytes=System.Runtime.InteropServices.Marshal.SizeOf<ProcessMemory>();
  return GetProcessMemoryInfo(new IntPtr(-1),out var m,bytes)?(long)m.working:-1;
 }
 IEnumerator IslandProfile(string trial){
  cinematic=trial.StartsWith("film");upscale=trial=="scaled"||trial=="film67";ApplyLook();
  AutoTarget=13;AutoDriving=true;branchRoute=true;
  yield return Settle(160);
  using var log=new StreamWriter(Path.Combine(output,"frames.csv"));
  log.WriteLine("frame,ms,cpuMs,renderMs,gpuMs,memoryMiB,rssMiB,z,speed,contacts,chunks,chunkMs,physicsMs,x,surface");
  float started=Time.realtimeSinceStartup;
  double rss=0;
  int n=0;
  File.WriteAllText(Path.Combine(output,"initial.json"),JsonUtility.ToJson(InspectDev(),true));
  while(car.position.z<614&&n<76000&&Time.realtimeSinceStartup-started<90){
   if(n%120==0){rss=WorkingSetBytes()/1048576.0;}
   log.WriteLine(FormattableString.Invariant($"{n},{Time.unscaledDeltaTime*1000:F4},{devCPU:F4},{devRenderCPU:F4},{devGPU:F4},{Profiler.GetTotalAllocatedMemoryLong()/1048576.0:F1},{rss:F1},{car.position.z:F3},{speed:F2},{contacts},{chunks},{chunkMs:F3},{physicsMs:F4},{car.position.x:F3},{surface}"));
   n++;yield return null;
  }
  AutoDriving=false;
  File.WriteAllText(Path.Combine(output,"arrival.json"),JsonUtility.ToJson(InspectDev(),true));
  Verify(car.position.z>=614&&!crashed,"gravel loop traversed clear");
 }
}
