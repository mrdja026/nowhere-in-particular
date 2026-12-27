using System.IO;
using UnityEngine;
using WatchSurface=System.Diagnostics.Stopwatch;

public partial class Lab {
 // Snow, liquid, depression, absolute incoming flux. Unitless patch, periodic boundary.
 Vector4[] cells=new Vector4[1024],nextCells=new Vector4[1024];
 ComputeBuffer front,back;
 ComputeShader climate;
 float tickSurface,lastSnow,lastWet;
 Transform[] prints;
 int printIndex;
 Vector3 lastPrint;
 public void Weather(string name){
  weather=name;precip=name=="clear"||IsAtlas&&name=="fog"?0:.9f;if(!IsAtlas||!manualTemp)temp=name=="snow"?-6:12;
  cloud=name=="clear"?.14f:.91f;wind=name=="clear"?2:11;
 }
 void FreeGrid(){front?.Release();back?.Release();front=back=null;}
 void ResetGrid(){
  if(!climate)climate=Resources.Load<ComputeShader>("Surface");
  System.Array.Clear(cells,0,cells.Length);
  tickSurface=lastSnow=lastWet=maxGroove=0;bedTime=0;
  if(bedObject)bedObject.SetActive(false);
  if(prints!=null)foreach(var t in prints)if(t)t.gameObject.SetActive(false);
  if(SystemInfo.supportsComputeShaders&&front==null){front=new ComputeBuffer(1024,16);back=new ComputeBuffer(1024,16);}
  front?.SetData(cells);
 }
 void SimPatch(float dt,int row,float compression,bool gpu,bool diffuse){
  float flakes=temp<0?precip*.024f:0,rain=temp>=0?precip*.075f:0,thaw=Mathf.Max(temp,0)*.0014f;
  float dry=precip==0?Mathf.Max(0,temp)*.0008f:0;
  if(gpu){
   climate.SetBuffer(0,"prev",front);climate.SetBuffer(0,"dest",back);
   climate.SetFloat("snowfall",flakes);climate.SetFloat("rain",rain);climate.SetFloat("melt",thaw);
   climate.SetFloat("evap",dry);climate.SetFloat("roll",compression);climate.SetFloat("dt",dt);
   climate.SetInt("wheel",row);climate.SetInt("variant",diffuse?1:0);
   climate.Dispatch(0,4,4,1);
   (front,back)=(back,front);
   front.GetData(cells); // explicit sync, compare end-to-end available traction costs
   return;
  }
  for(int i=0;i<1024;i++){
   int x=i%32,y=i/32;
   Vector4 p=cells[i];float melt=Mathf.Min(p.x,thaw*dt);
   float u=cells[(i+992)%1024].y;
   if(diffuse)u=(u+cells[(i+32)%1024].y+cells[(x+1)%32+y*32].y+cells[(x+31)%32+y*32].y)*.25f;
   float q=u-p.y,pressure=y==row&&Mathf.Abs(x-16)==3?compression:0;
   nextCells[i]=new Vector4(p.x+flakes*dt-melt,Mathf.Max(0,p.y+rain*dt+melt+q*Mathf.Min(.75f,dt*2)-dry*dt),
    Mathf.Clamp01((diffuse?Mathf.Max(p.z,pressure):p.z+pressure*dt)-dt*.002f),Mathf.Abs(q));
  }
  (cells,nextCells)=(nextCells,cells);
 }
 void Climate(){
  hour=Mathf.Repeat(hour+Time.deltaTime*rate/75,24);
  tickSurface+=Time.deltaTime*rate;
  if(tickSurface<.1f)return;
  var watch=WatchSurface.StartNew();
  if(snow!=lastSnow||wet!=lastWet){
   for(int i=0;i<1024;i++){if(snow!=lastSnow)cells[i].x=snow;if(wet!=lastWet)cells[i].y=wet;}
   if(envB)front?.SetData(cells);
  }
  int row=Mathf.FloorToInt(Mathf.Repeat(car.position.z-20,32));
  float depth=Mathf.Max(Mathf.Max(snow,mud),surface=="mud"?.6f:0);
  SimPatch(Mathf.Min(10,tickSurface),row,contacts>0?depth:0,envB&&front!=null,envB);
  tickSurface=0;
  Vector4 sample=cells[13+row*32];
  snow=lastSnow=Mathf.Clamp01(sample.x);wet=lastWet=Mathf.Clamp01(sample.y);
  mud=Mathf.Clamp01(Mathf.Lerp(mud,wet*.6f,.015f));flow=Mathf.Clamp01(sample.w+wet*.17f);rut=Mathf.Max(rut*.99f,sample.z);
  if(depth>.07f&&contacts>0&&Vector3.Distance(car.position,lastPrint)>.58f){
   prints??=new Transform[96];lastPrint=car.position;
   for(int j=2;j<4;j++){
    int k=printIndex++%prints.Length;
    var mark=prints[k];
    if(!mark)mark=prints[k]=Box("Compressed track",transform,Vector3.zero,new Vector3(.26f,.009f,.85f),Paint("Ruts",new Color(.29f,.265f,.234f))).transform;
    var pos=rims[j].position;pos.y=Ground(pos.x,pos.z)+.013f;
    mark.SetPositionAndRotation(pos,car.rotation);mark.gameObject.SetActive(true);
   }
  }
  envMs=(float)watch.Elapsed.TotalMilliseconds;
 }
 void TestGrid(string folder){
  using var log=new StreamWriter(Path.Combine(folder,"weather.csv"));
  log.WriteLine("device,scheme,step,snow,water,peakRut,flux,grip,us");
  foreach(bool gpu in new[]{false,true})foreach(bool diffuse in new[]{false,true}){
   if(gpu&&front==null)continue;
   ResetGrid();cells[123].y=1;front?.SetData(cells);
   for(int j=0;j<300;j++){
    precip=j<100?.9f:0;temp=j<100?-4:14;
    var start=WatchSurface.GetTimestamp();
    SimPatch(.1f,j%32,j<160?.4f:0,gpu,diffuse);
    var cost=1e6*(WatchSurface.GetTimestamp()-start)/WatchSurface.Frequency;
    Vector4 total=default;float peak=0;
    foreach(var c in cells){total+=c;peak=Mathf.Max(peak,c.z);}
    var grip=Grip("asphalt",cells[0].x,cells[0].y,0);
    log.WriteLine(System.FormattableString.Invariant($"{(gpu?"GPU":"CPU")},{(diffuse?"diffuse_stamp":"advect_compress")},{j},{total.x:F4},{total.y:F4},{peak:F5},{total.w:F5},{grip:F5},{cost:F2}"));
   }
  }
 }
}
