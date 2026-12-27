using System;
using System.IO;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Experimental.Rendering;

public partial class Lab {
 float raiseLens,forecast,hintUntil;
 bool exposing,writing,hud=true;
 string journey;
 public string Album=>Arg("-nipAlbum")??(IsAtlas&&DevBusy?Path.Combine(output,"prints"):Path.Combine(Application.persistentDataPath,IsAtlas?"Alder":"Silver Inlet","Prints"));
 void InitIsland(){
  if(!int.TryParse(Arg("-nipSeed"),out seed))seed=Application.isEditor||Arg("-nipRun")!=null?711:UnityEngine.Random.Range(1,99999);
  cam.nearClipPlane=.022f;
  if(IsAtlas)cam.farClipPlane=1900;
 }
 void ResetIsland(){
  journey=Guid.NewGuid().ToString("N");
  study=false;cockpit=true;hour=16.3f;seatPanel=guide=false;forecast=96;
  hover=null;raiseLens=0;ContactCount=0;LastContact=null;
  hintUntil=Time.unscaledTime+13;
 }
 void BeginIsland(){
  if(Arg("-nipTrial")!=null){
   DevBusy=SuppressUI=true;
   StartCoroutine(DevGuard(IsAtlas?RegionTrial(Arg("-nipTrial")):IslandTrial(Arg("-nipTrial")),true));
  }
 }
 void CloseIsland(){FreeGlass();if(albumPreview)Destroy(albumPreview);}
 void IslandUpdate(){
  if(Input.GetMouseButtonUp(1)||DevPanel||seatPanel||guide){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
  if(!DevBusy&&!DevPanel&&!exposing){
   if(Input.GetKeyDown(KeyCode.Escape)){guide=!guide&&!seatPanel;seatPanel=false;}
   if(Input.GetKeyDown(KeyCode.Tab)&&mode=="drive"){seatPanel=!seatPanel;study=false;guide=false;cockpit=true;tool="none";yaw=pitch=0;}
   if(!guide&&!seatPanel)IslandInput();
  }
  if(guide||seatPanel||DevPanel)hover=null;
  if(!guide&&!DevBusy&&rate>0&&(forecast-=Time.deltaTime*rate)<=0){
   Weather(weather=="clear"?"rain":weather=="rain"&&seed%2==0?"fog":"clear");forecast=75+Mathf.Repeat(seed,61);
  }
  var p=car.position;
  if(IsAtlas){RegionTick(p);TickLodge();}
  else if(!DevBusy||AutoDriving){
   var d=p.x-RoadX(p.z);
   surface=snow>.24f?"snow":Mathf.Abs(d)<3.5f?"asphalt":Mathf.Abs(d-Branch(p.z))<3?"gravel":wet>.36f?"mud":"dirt";
   if(p.y< -1.2f||p.z< -70||p.z>712||Mathf.Abs(p.x)>300){
    float z=Mathf.Clamp(p.z,3,628);
    Teleport(new Vector3(RoadX(z),RoadY(z),z));Note("Back on the road");
   }
  }
  Stream(mode=="free"?cam.transform.position:mode=="walk"?player:p);
  if(!IsAtlas)Climate();ArtLook();MixEngine();TickIslandLand();Soundscape();
 }
 void IslandLate(){
  TickDriver();
  if(IsAtlas)ChartTick();
  raiseLens=Mathf.MoveTowards(raiseLens,tool=="camera"?1:0,Time.deltaTime*4);
  if(tool=="camera"&&lens!=null)lens.active=true;
 }
 string exitPanel="door";
 bool TryStepOut(){
  // Check the body path as well as the footprint. A deck can still be
  // below the player on the wrong side of a rail.
  var center=car.TransformPoint(0,0,-.78f);
  // Prefer a landing beyond the swept edge of a fully open front door.
  // On narrow verges retain the close landing only where the capsule fits.
  for(int pass=0;pass<2;pass++)
  for(int side=-1;side<=1;side+=2){
   float reach=pass==0?2.68f:1.85f;
   var delta=car.right*side;
   var landing=center+delta*reach;
   if(Physics.CapsuleCast(center+Vector3.up*.48f,center+Vector3.up*1.48f,.21f,delta,reach,trackMask,QueryTriggerInteraction.Ignore))continue;
   if(!Physics.Raycast(landing+Vector3.up*.43f,Vector3.down,out var floor,1.06f,trackMask)||
      floor.normal.y<.65f||floor.point.y<-.46f)continue;
   if(Physics.CheckCapsule(floor.point+Vector3.up*.3f,floor.point+Vector3.up*1.48f,.21f,trackMask,QueryTriggerInteraction.Ignore))continue;
   exitPanel=side<0?"door":"passenger";
   leaves[exitPanel].open=true;SetMode("walk");player=floor.point+Vector3.up*1.65f;
   return true;
  }
  Note("Move to clear ground before stepping out");
  return false;
 }
 void ReturnToCab(){
  leaves[IsAtlas?exitPanel:"door"].open=false;
  SetMode("drive");cockpit=true;
 }
 void StartPedal(float axis){
  if(!handbrake)parkedAtStart=false;
  if(parkedAtStart&&mode=="drive"&&!Operating&&tool=="none"&&axis!=0){
   RequestCab("brake");parkedAtStart=false;
  }
 }
 void IslandInput(){
  if(IsAtlas){
   ChartInput();
   if(tool=="camera"&&Input.GetKeyDown(KeyCode.Y))tiltPrint=!tiltPrint;
   if(!Input.GetKeyDown(KeyCode.B))StartPedal(Input.GetAxisRaw("Vertical"));
  }
  bool Key(KeyCode k)=>Input.GetKeyDown(k);
  if(Input.GetMouseButtonDown(1)){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
  if(Key(KeyCode.C)&&mode=="drive"){study=!study;cockpit=true;tool="none";if(!study)yaw=pitch=0;}
  if(Key(KeyCode.F)||Key(KeyCode.Home)){study=false;if(mode!="walk")yaw=0;pitch=0;}
  if(Key(KeyCode.U))hud=!hud;
  if(Key(KeyCode.V)){study=false;tool="none";if(mode=="drive"){cockpit=!cockpit;yaw=pitch=0;}else if(mode=="free")SetMode("drive");}
  if(Key(KeyCode.R)){Recover();tool="none";}
  if(Key(KeyCode.Q)&&!Operating){study=false;
   if(mode=="drive"&&Mathf.Abs(speed)>1){Note("Stop to step out");return;}
   if(mode=="walk"&&Vector3.Distance(player,car.position)>3.7f){Note("Walk back to the vehicle");return;}
   tool="none";
   if(mode=="drive"){
    if(IsAtlas){if(!TryStepOut())return;}
    else{leaves["door"].open=true;SetMode("walk");}
   }else ReturnToCab();
   Foley("door");
  }
  if(Key(KeyCode.G)){Weather(weather=="clear"?"rain":weather=="rain"?"snow":weather=="snow"?"fog":"clear");forecast=120;}
  if(Key(KeyCode.T))hour=Mathf.Repeat(hour+6,24);
  if(Key(KeyCode.Alpha1))tool=tool=="camera"?"none":"camera";
  if(Key(KeyCode.Alpha2))tool=tool=="wrench"?"none":"wrench";
  if(Key(KeyCode.Alpha3))tool=tool=="can"?"none":"can";
  if(mode=="drive"&&tool=="none"){
   if(Key(KeyCode.H))RequestCab("lights");
   if(Key(KeyCode.I))RequestCab("ignition");
   if(Key(KeyCode.J))RequestCab("wipers");
   if(Key(KeyCode.K))RequestCab("radio");
   if(Key(KeyCode.M))RequestCab("manual");
   if(Key(KeyCode.L))RequestCab("lock");
   if(Key(KeyCode.B))RequestCab("brake");
   if(Key(KeyCode.N))RequestCab("horn");
   if(Key(KeyCode.RightBracket))RequestCab("gear");
   if(Key(KeyCode.LeftBracket)&&!Operating){RequestCab("gear");shiftDown=true;}
  }
  hover=tool=="none"?PickControl(Input.GetMouseButton(1)?new Vector2(Screen.width*.5f,Screen.height*.5f):(Vector2)Input.mousePosition):null;
  if(Key(KeyCode.E)||Input.GetMouseButtonDown(0)){
   if(IsAtlas&&AtSwitch){SetLantern(!lanternOn);Foley("lights");}
   else if(IsAtlas&&ByDoor)ToggleLodge();
   else if(tool=="camera")TakePlate();
   else if(tool!="none"){if(Vector3.Distance(player,car.position)<4){Interact(tool);Foley("gear");}else Note("Stand beside the vehicle");}
   else if(hover!=null)RequestCab(hover);
  }
  if(tool=="camera"&&Key(KeyCode.X)){
   if(Physics.Raycast(Aim(),out var hit,400,trackMask|(1<<8)))focus=Mathf.Clamp(hit.distance,.5f,300);
  }
 }
 bool shiftDown;
 Texture2D albumPreview;
 string platePath;
 public bool PhotoPending=>writing||exposing;
 public void TakePlate(){if(!PhotoPending)StartCoroutine(Expose());}
 IEnumerator Expose(){
  exposing=true;Foley("shutter");
  yield return null;yield return new WaitForEndOfFrame();
  var state=InspectDev();state.journey=journey;
  string stamp=DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff");
  string path=Path.Combine(Album,stamp+"-"+journey.Substring(0,8));
  var json=JsonUtility.ToJson(state,true);
  var shot=ScreenCapture.CaptureScreenshotAsTexture();
  exposing=false;
  if(!shot){Note("Capture unavailable");yield break;}
  writing=true;
  byte[] raw=shot.GetRawTextureData();
  uint w=(uint)shot.width,h=(uint)shot.height;
  var fmt=shot.graphicsFormat;Destroy(shot);
  var task=Task.Run(()=>{
   if(state.tiltShift)TiltPrint(raw,(int)w,(int)h);
   byte[] image=ImageConversion.EncodeArrayToPNG(raw,fmt,w,h);
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   File.WriteAllBytes(path+".tmp",image);
   File.WriteAllText(path+".json",json);File.Move(path+".tmp",path+".png");
  });
  while(!task.IsCompleted)yield return null;
  writing=false;
  if(task.IsFaulted){Debug.LogWarning(task.Exception.Message);Note("Could not write photograph");yield break;}
  platePath=path+".png";Note("Print saved   /   Esc to view");
 }
 // Optional miniature-print treatment. Two variable-radius separable passes
 // soften the foreground and background outside an oblique band of focus.
 // Only the exported copy is filtered. The finder retains the live HDRP lens.
 static void TiltPrint(byte[] raw,int width,int height){
  int stride=raw.Length/(width*height);
  if(stride!=3&&stride!=4)return;
  byte[] temp=new byte[raw.Length];
  for(int pass=0;pass<2;pass++){
   byte[] src=pass==0?raw:temp,dst=pass==0?temp:raw;
   for(int y=0;y<height;y++)for(int x=0;x<width;x++){
    float d=Mathf.Abs(y-height*.49f-(x-width*.5f)*.046f);
    int k=(y*width+x)*stride;
    int radius=(int)(Mathf.Max(0,d-height*.078f)*.031f);
    if(radius<1){for(int c=0;c<stride;c++)dst[k+c]=src[k+c];continue;}
    int delta=pass==0?stride:stride*width;
    int a=pass==0?x:y,b=(pass==0?width:height)-1-a;
    int left=Math.Min(radius,a),right=Math.Min(radius,b);
    int red=0,green=0,blue=0,total=0;
    for(int j=-left;j<=right;j++){
     int idx=k+j*delta,weight=radius+1-Math.Abs(j);
     red+=src[idx]*weight;green+=src[idx+1]*weight;blue+=src[idx+2]*weight;total+=weight;
    }
    dst[k]=(byte)(red/total);dst[k+1]=(byte)(green/total);dst[k+2]=(byte)(blue/total);
    if(stride==4)dst[k+3]=src[k+3];
   }
  }
 }
 void LastPrint(){
  if(!Directory.Exists(Album)){Note("No prints yet");return;}
  var files=Directory.GetFiles(Album,"*.png");
  if(files.Length==0){Note("No prints yet");return;}
  Array.Sort(files,StringComparer.Ordinal);platePath=files[files.Length-1];
  if(!albumPreview)albumPreview=new Texture2D(2,2);
  if(!ImageConversion.LoadImage(albumPreview,File.ReadAllBytes(platePath))){Destroy(albumPreview);Note("Unreadable print");}
 }
}
