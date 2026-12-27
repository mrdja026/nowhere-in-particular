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
 public string Album=>Arg("-nipAlbum")??(IsAtlas&&DevBusy?Path.Combine(output,"prints"):Path.Combine(Application.persistentDataPath,IsAtlas?"Soundings":"Silver Inlet","Prints"));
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
  if(IsAtlas)RegionTick(p);
  else if(!DevBusy||AutoDriving){
   var d=p.x-RoadX(p.z);
   surface=snow>.24f?"snow":Mathf.Abs(d)<3.5f?"asphalt":Mathf.Abs(d-Branch(p.z))<3?"gravel":wet>.36f?"mud":"dirt";
   if(p.y< -1.2f||p.z< -70||p.z>712||Mathf.Abs(p.x)>300){
    float z=Mathf.Clamp(p.z,3,628);
    Teleport(new Vector3(RoadX(z),RoadY(z),z));Note("Back on the road");
   }
  }
  Stream(mode=="free"?cam.transform.position:mode=="walk"?player:p);
  Climate();ArtLook();MixEngine();TickIslandLand();Soundscape();
 }
 void IslandLate(){
  TickDriver();
  if(IsAtlas)ChartTick();
  raiseLens=Mathf.MoveTowards(raiseLens,tool=="camera"?1:0,Time.deltaTime*4);
  if(tool=="camera"&&lens!=null)lens.active=true;
 }
 void IslandInput(){
  if(IsAtlas)ChartInput();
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
   if(mode=="drive"){leaves["door"].open=true;SetMode("walk");}
   else{leaves["door"].open=false;SetMode("drive");cockpit=true;}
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
 void LastPrint(){
  if(!Directory.Exists(Album)){Note("No prints yet");return;}
  var files=Directory.GetFiles(Album,"*.png");
  if(files.Length==0){Note("No prints yet");return;}
  Array.Sort(files,StringComparer.Ordinal);platePath=files[files.Length-1];
  if(!albumPreview)albumPreview=new Texture2D(2,2);
  if(!ImageConversion.LoadImage(albumPreview,File.ReadAllBytes(platePath))){Destroy(albumPreview);Note("Unreadable print");}
 }
}
