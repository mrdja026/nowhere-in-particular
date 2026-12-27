using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.HighDefinition;

public partial class Lab:MonoBehaviour
{
 public int scene,seed=711,gear=1,contacts;
 public bool branchRoute;
 public float RouteX(float z)=>RoadX(z)+(branchRoute?Branch(z):0);
 public bool geoB,roadB,vehicleB,streamB,envB,interactB,artB,cinematic,upscale,manual,diff,ignition=true,lights,wipers,radio,handbrake,collision=true,overlays,shadows=true,vegetation=true,fault,cockpit,crashed;
 public float hour=16,temp=12,wind,cloud,precip,snow,wet,mud,flow,rut,rate=1,fuel=100,damage,rpm,speed,traction,travel,torque,envMs,physicsMs;
 public string weather="clear",mode="drive",tool="none",surface="asphalt",rare="none",output,buildId;
 public Transform car;
 public Camera cam;
 public Vector3 player;
 static readonly Dictionary<string,Material> paints=new();
 static readonly string[] scenes={"Launcher","Geography","Roads","Dynamics","Streaming","Weather","Cockpit","Lookout","Playground","ForestIsland","Archipelago"};
 public static Material Paint(string name,Color color,float smooth=.28f,float metal=0){
  if(paints.TryGetValue(name,out var mat)&&mat)return mat;
  mat=new Material(Resources.Load<Material>("LabLit")){name=name,enableInstancing=true};
  mat.SetColor("_BaseColor",color); mat.SetFloat("_Smoothness",smooth); mat.SetFloat("_Metallic",metal);
  return paints[name]=mat;
 }
 public static GameObject Box(string name,Transform parent,Vector3 local,Vector3 size,Material mat,bool solid=false){
  var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
  o.name=name;var t=o.transform;t.SetParent(parent,false);t.localPosition=local;t.localScale=size;
  o.GetComponent<MeshRenderer>().sharedMaterial=mat;
  if(!solid){var c=o.GetComponent<Collider>();c.enabled=false;Destroy(c);}
  return o;
 }
 public static string Arg(string key){
  var args=Environment.GetCommandLineArgs();int k=Array.IndexOf(args,key);
  return k>=0 && k+1<args.Length?args[k+1]:null;
 }
 RenderTexture scaled;
 HDAdditionalCameraData hd;
 bool ready;
 void Start(){
  scene=Array.IndexOf(scenes,SceneManager.GetActiveScene().name);
  if(scene<=0&&(Arg("-nipRun")!=null||Arg("-nipReplay")!=null)){SceneManager.LoadScene(8);return;}
  Application.targetFrameRate=-1;Application.runInBackground=true;
  output=Arg("-nipOut")??Path.Combine(Application.persistentDataPath,"FieldNotes",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
  Directory.CreateDirectory(output);
  buildId=Resources.Load<TextAsset>("Revision")?.text.Trim()??Application.buildGUID;
  var eye=new GameObject("Field camera",typeof(Camera),typeof(AudioListener));
  eye.tag="MainCamera";cam=eye.GetComponent<Camera>();cam.nearClipPlane=.035f;cam.farClipPlane=1200;
  hd=eye.AddComponent<HDAdditionalCameraData>();hd.volumeLayerMask=1;hd.clearColorMode=HDAdditionalCameraData.ClearColorMode.Sky;
  if(IsIsland)InitIsland();
  cinematic=IsIsland||scene==7||scene==0;streamB=scene!=4;
  ResetLab(seed);
  ConfigureScene();
  ready=true;
  if(scene>0)DevInit();
  if(IsIsland)BeginIsland();
  if(Arg("-nipLauncher")=="proof")StartCoroutine(LauncherProof());
 }
 void ConfigureScene(){
  if(scene==0||scene==7||scene==1){
   SetMode("free"); float y=RoadY(0);
   cam.transform.position=scene==1?new Vector3(-56,100,-32):new Vector3(4,y+1.67f,6);
   cam.transform.LookAt(scene==1?new Vector3(0,5,90):new Vector3(1.9f,y+1.26f,-1.4f));
   cam.fieldOfView=scene==1?65:52;
  }
  if(scene==0){rate=0;handbrake=true;}
  if(scene==2)Teleport(new Vector3(RoadX(62),RoadY(62),62));
  if(scene==5){Weather("snow");snow=.45f;surface="snow";}
  if(scene==3)surface="gravel";
  if(scene==4)Teleport(FindSite("bridge"));
  if(scene==6)cockpit=true;
  ApplyLook();Follow(false);
 }
 IEnumerator LauncherProof(){
  foreach(string label in scene==0?new[]{"launcher"}:new[]{"playground","instruments","held-camera","dashboard"}){
   if(label=="instruments")DevCommand("cockpit on");
   if(label=="held-camera"){DevCommand("mode walk");DevCommand("tool camera");}
   if(label=="dashboard"){DevCommand("tool none");DevToggle(3);}
   for(int i=0;i<90;i++)yield return null;
   yield return new WaitForEndOfFrame();
   var pixels=ScreenCapture.CaptureScreenshotAsTexture();
   File.WriteAllBytes(Path.Combine(output,label+".png"),pixels.EncodeToPNG());Destroy(pixels);
  }
  if(scene==0)SceneManager.LoadScene(8);else Application.Quit();
 }
 public void ApplyLook(){
  int q=cinematic?0:2;
  if(QualitySettings.GetQualityLevel()!=q)QualitySettings.SetQualityLevel(q,true);
  QualitySettings.vSyncCount=0;
  if(IsAtlas && Arg("-leadFrames")=="1")QualitySettings.maxQueuedFrames=1;
  hd.antialiasing=cinematic?HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing:HDAdditionalCameraData.AntialiasingMode.FastApproximateAntialiasing;
  if(scaled){cam.targetTexture=null;scaled.Release();Destroy(scaled);scaled=null;}
  if(upscale){
   scaled=new RenderTexture(Screen.width*2/3,Screen.height*2/3,24,RenderTextureFormat.ARGB32){filterMode=FilterMode.Bilinear};
   cam.targetTexture=scaled;
  }
  ArtLook();
 }
 public void ResetLab(int newSeed){
  skyCover=-1;
  seed=newSeed;branchRoute=false;fuel=100;damage=speed=rpm=0;gear=1;
  handbrake=crashed=fault=manual=diff=lights=wipers=radio=cockpit=false;
  ignition=collision=true;tool="none";mode="drive";surface="asphalt";rare="none";
  hour=16;rate=1;snow=wet=mud=flow=rut=0;Weather("clear");ResetGrid();
  BuildWorld();
  SpawnCar(IsIsland?IslandSite("start"):new Vector3(RoadX(0),RoadY(0),0));SetMode("drive");
  if(IsIsland)ResetIsland();
  if(IsAtlas)ResetRegion();
 }
 void Update(){
  if(!ready)return;
  if(scene>0)DevTick();
  if(IsIsland){IslandUpdate();return;}
  bool input=scene>0&&!DevBusy&&!DevPanel;
  if(Input.GetMouseButtonUp(1)||DevPanel){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
  if(input){
   if(Input.GetMouseButtonDown(1)){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
   if(Input.GetKeyDown(KeyCode.Tab)){SceneManager.LoadScene(0);return;}
   if(Input.GetKeyDown(KeyCode.Escape)){SetMode("drive");cockpit=false;}
   if(Input.GetKeyDown(KeyCode.V)){SetMode("drive");cockpit=!cockpit;}
   if(Input.GetKeyDown(KeyCode.R))Recover();
   if(Input.GetKeyDown(KeyCode.Q))SetMode(mode=="drive"?"walk":"drive");
   if(Input.GetKeyDown(KeyCode.H))Interact("lights");
   if(Input.GetKeyDown(KeyCode.M))manual=!manual;
   if(Input.GetKeyDown(KeyCode.L))diff=!diff;
   if(Input.GetKeyDown(KeyCode.LeftBracket))gear=Mathf.Max(1,gear-1);
   if(Input.GetKeyDown(KeyCode.RightBracket))gear=Mathf.Min(5,gear+1);
   if(Input.GetKeyDown(KeyCode.G))Weather(weather=="clear"?"rain":weather=="rain"?"snow":"clear");
   if(Input.GetKeyDown(KeyCode.T))hour=(hour+6)%24;
   if(Input.GetKeyDown(KeyCode.B)&&scene<=7){
    string system=new[]{"","geo","road","vehicle","stream","env","interact","art"}[scene];
    DevCommand("candidate "+system+" "+(Variant()?"a":"b"));
    ConfigureScene();
   }
   if(Input.GetKeyDown(KeyCode.E))UseTarget();
   if(Input.GetKeyDown(KeyCode.Alpha1))tool=tool=="camera"?"none":"camera";
   if(Input.GetKeyDown(KeyCode.Alpha2))tool="wrench";
   if(Input.GetKeyDown(KeyCode.Alpha3))tool="can";
   if(tool=="camera"&&Input.GetMouseButtonDown(0))Photo();
  }
  Stream(mode=="free"?cam.transform.position:mode=="walk"?player:car.position);
  if(mode=="free"&&Mathf.Abs(car.position.z-cam.transform.position.z)>306)body.isKinematic=true;
  else if(body.isKinematic)body.isKinematic=false;
  Climate();UpdateBed();ArtLook();MixEngine();AnimateDash();
 }
 bool Variant()=>scene switch{1=>geoB,2=>roadB,3=>vehicleB,4=>streamB,5=>envB,6=>interactB,7=>artB,_=>false};
 void LateUpdate(){if(ready){Follow(scene>0&&!DevPanel&&!DevBusy&&!seatPanel&&!guide);if(IsIsland)IslandLate();if(IsAtlas)TickWalker();Atmosphere();}}
 void OnDestroy(){
  if(!ready)return;
  Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
  if(scene>0)DevShutdown();
  if(IsIsland)CloseIsland();
  if(scaled){scaled.Release();Destroy(scaled);}
  if(polar)Destroy(polar);
  if(tread){Destroy(tread);Destroy(sole);Destroy(pond);}
  FreeGrid();ReleaseWorld();if(testBed)Destroy(testBed);
 }
 public IEnumerator RunExperiments(string folder){
  Directory.CreateDirectory(folder);WorldExperiments(folder);
  yield return null;
  MotorSound.Audit(folder);TestCabin(folder);TestGrid(folder);
  yield return CompareCapture(folder);
  yield return TestChassis(folder);
  ResetLab(seed);
 }
}
