using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public partial class Lab {
 public bool IsIsland => scene==9||IsAtlas;
 public Vector3 SeatEye {get;private set;}=new Vector3(-.42f,1.635f,-.52f);
 public float seatPitch=11,seatFov=65;
 float shoulder,consoleGrip,restGrip,columnGrip,rockerSide;
 bool study;
 bool seatPanel,guide;
 readonly Dictionary<string,Transform> cabPoints=new();
 readonly Dictionary<string,Transform> streetPoints=new();
 sealed class Panel {
  public Transform pivot;
  public Vector3 angle;
  public bool open;
  public float swing;
 }
 readonly Dictionary<string,Panel> leaves=new();
 string reaching,hover;
 float actionClock;
 bool contacted;
 Vector3 reachPoint;
 bool reachLeft;
 public float HandProgress {get;private set;}
 public string LastContact {get;private set;}
 public int ContactCount {get;private set;}
 public bool Operating=>reaching!=null;
 public IEnumerable<string> ControlIds=>cabPoints.Keys;
 public void AdjustSeat(float distance,float height,float pitchDegrees,float field){
  SeatEye=new Vector3(-.42f,Mathf.Clamp(height,1.54f,1.71f),-Mathf.Clamp(distance,.33f,.69f));
  seatPitch=Mathf.Clamp(pitchDegrees,0,27);seatFov=Mathf.Clamp(field,48,88);
 }
 void DriveView(bool input,bool photo){
  if(input&&!photo&&!ChartFocus&&!Input.GetMouseButton(1))seatFov=Mathf.Clamp(seatFov-Input.mouseScrollDelta.y*3,48,88);
  shoulder=Mathf.MoveTowards(shoulder,input&&Input.GetKey(KeyCode.LeftShift)?-.205f:0,Time.deltaTime);
  if(input&&Input.GetMouseButton(1))study=false;
  if(ChartFocus&&!photo){
   var target=Quaternion.LookRotation(chartOrigin-SeatEye).eulerAngles;
   yaw=Mathf.MoveTowardsAngle(yaw,target.y,240*Time.deltaTime);
   pitch=Mathf.MoveTowards(pitch,Mathf.DeltaAngle(0,target.x)-seatPitch,200*Time.deltaTime);
  }else if(study&&!photo){
   // Keep the entire switch bank in view at both seating limits.
   var target=Quaternion.LookRotation(new Vector3(-.074f,1.169f,.143f)-SeatEye).eulerAngles;
   yaw=Mathf.MoveTowardsAngle(yaw,target.y,220*Time.deltaTime);
   pitch=Mathf.MoveTowards(pitch,Mathf.DeltaAngle(0,target.x)-seatPitch,180*Time.deltaTime);
  }
  yaw=Mathf.Clamp(yaw,-135,135);
  float leanOver=reaching=="locker"?HandProgress:0;
  player=car.TransformPoint(SeatEye+Vector3.right*shoulder+new Vector3(.12f,0,.06f)*leanOver);
  cam.fieldOfView=photo?zoom:ChartFocus?Mathf.MoveTowards(cam.fieldOfView,18,195*Time.deltaTime):seatFov;
  cam.transform.SetPositionAndRotation(player,car.rotation*Quaternion.Euler(pitch+(photo?0:seatPitch),yaw,0));
 }
 void RegisterCab(string id,Transform contact)=>cabPoints.Add(id,contact);
 Transform Knob(Transform parent,Vector3 local,string id){
  var t=new GameObject(id).transform;t.SetParent(parent,false);t.localPosition=local;return t;
 }
 void Leaf(string id,string mesh,Vector3 axle,Vector3 angle,Vector3 handle){
  var pivot=Knob(car,axle,id);
  leaves[id]=new Panel{pivot=pivot,angle=angle};
  Transform leaf=Model(mesh,pivot).transform;leaf.localPosition=-axle;
  streetPoints[id]=Knob(leaf,handle,"Latch");
  if(id=="door")RegisterCab(id,Knob(leaf,new Vector3(-.726f,1.16f,-.187f),"Driver release"));
 }
 void BuildVehicle(){
  cabPoints.Clear();streetPoints.Clear();leaves.Clear();reaching=hover=null;HandProgress=0;
  consoleGrip=restGrip=columnGrip=0;
  Leaf("door","LeftLeaf",new Vector3(-.92f,1,.606f),Vector3.up*60,new Vector3(-.95f,1.11f,-.64f));
  Leaf("passenger","RightLeaf",new Vector3(.92f,1,.606f),Vector3.down*60,new Vector3(.95f,1.11f,-.64f));
  Leaf("bonnet","Bonnet",new Vector3(0,1.24f,.715f),Vector3.left*58,new Vector3(0,1.26f,2.08f));
  Leaf("boot","Tailgate",new Vector3(.633f,1,-2.045f),Vector3.down*87,new Vector3(-.496f,1.12f,-2.075f));
  tailGlow=Paint("Kestrel ruby",new Color(.76f,.043f,.018f),.66f);
  lampGlow=Paint("Kestrel fluted crystal",new Color(.95f,.87f,.64f),.7f);
  for(int i=0;i<2;i++){
   int side=i*2-1;
   Box("Stop lens",car,new Vector3(.728f*side,.945f,-2.101f),new Vector3(.144f,.085f,.012f),tailGlow);
   Disc("Halogen",car,new Vector3(.603f*side,1.032f,2.163f),.134f,.014f,lampGlow,Vector3.right*90);
   var t=Knob(car,new Vector3(.603f*side,1.032f,2.214f),"Dipped beam");
   t.localRotation=Quaternion.Euler(6,side*4,0);
   var l=beams[i]=t.gameObject.AddComponent<Light>();l.type=LightType.Spot;t.gameObject.AddComponent<HDAdditionalLightData>();
   l.range=66;l.spotAngle=56;l.color=new Color(1,.84f,.58f);l.intensity=260000;l.enabled=false;
  }
  BuildIslandCab();BuildIslandHands();BuildGlass();if(IsAtlas)return;
  var graphite=Paint("Powdercoat",new Color(.147f,.159f,.168f),.27f,.42f);
  var nickel=Paint("Hub alloy",new Color(.716f,.661f,.528f),.68f,.71f);
  var rust=Paint("Oxide cap",new Color(.674f,.287f,.079f),.32f,.48f);
  for(int i=0;i<4;i++){
   var side=Vector3.right*(i%2==0?-1:1);var axis=Vector3.forward*90;
   var t=rims[i];
   Disc("Inset",t,side*.146f,.34f,.012f,graphite,axis);
   Disc("Retainer",t,side*.16f,.194f,.026f,nickel,axis);
   Disc("Cap",t,side*.182f,.111f,.022f,graphite,axis);
   Disc("Spline",t,side*.194f,.058f,.004f,rust,axis);
   for(int j=0;j<6;j++){
    var o=Quaternion.Euler(j*60,0,0)*Vector3.up;
    Disc("Stud",t,side*.157f+o*.125f,.031f,.024f,nickel,axis);
    Disc("Vent",t,side*.143f+o*.195f,.038f,.006f,graphite,axis);
   }
  }
 }
 public Vector2 ProjectButton(string id){
  var p=cam.WorldToViewportPoint(cabPoints[id].position);
  return new Vector2(p.x*Screen.width,p.y*Screen.height);
 }
 public string PickControl(Vector2 cursor){
  if(mode=="free"||mode=="drive"&&!cockpit||tool=="camera")return null;
  bool walking=mode=="walk";
  float best=Screen.height*(walking?.074f:.036f);
  string id=null;
  foreach(var pair in walking?streetPoints:cabPoints){
   var pos=pair.Value.position;
   var v=cam.WorldToViewportPoint(pos);
   if(v.z<.025f||v.x<0||v.y<0||v.x>1||v.y>1)continue;
   var delta=pos-cam.transform.position;
   if(walking&&(delta.sqrMagnitude>6.25f||Physics.Raycast(cam.transform.position,delta.normalized,delta.magnitude-.04f,trackMask)))continue;
   float dist=Vector2.Distance(new Vector2(v.x*Screen.width,v.y*Screen.height),cursor);
   if(dist<best){best=dist;id=pair.Key;}
  }
  return id;
 }
 public void AimIsland(string id){
  ChartFocus=false;study=false;SetMode("drive");cockpit=true;tool="none";
  var q=Quaternion.LookRotation(car.InverseTransformPoint(cabPoints[id].position)-SeatEye).eulerAngles;
  pitch=Mathf.DeltaAngle(0,q.x)-seatPitch;yaw=Mathf.DeltaAngle(0,q.y);
  shoulder=0;DriveView(false,false);
 }
 public void RequestCab(string id){
  if(id==null||Operating)return;
  if(leaves.TryGetValue(id,out var panel)){
   if(Mathf.Abs(speed)>1){Note("Stop before opening a panel");return;}
   if(mode=="walk"){panel.open=!panel.open;Foley("door");return;}
  }
  if(mode!="drive"||!cabPoints.TryGetValue(id,out var button))return;
  reaching=id;contacted=false;actionClock=0;
  // Pick the proud half of a rocker before the detent changes. Follow that
  // same patch of enamel through the full travel, leaving the pick ray centred.
  rockerSide=0;
  if(IsAtlas)for(int i=0;i<rockerKeys.Length;i++)if(rockerKeys[i]==id)
   rockerSide=rockerLamps[i].activeSelf?.009f:-.009f;
  reachPoint=CabContact(button);
  reachLeft=id=="horn"||id=="door"||reachPoint.x<-.445f;
 }
 Vector3 CabContact(Transform button)=>car.InverseTransformPoint(button.position+button.up*rockerSide);
 string LabelCab(string id)=>id switch{
  "brake"=>handbrake?"Release parking brake":"Set parking brake",
  "manual"=>manual?"Automatic gearbox":"Manual gearbox",
  "gear"=>manual?"Shift up":"Select manual first",
  "lock"=>diff?"Unlock differential":"Lock differential",
  "ignition"=>ignition?"Stop engine":"Start engine",
  "lights"=>lights?"Lamps off":"Headlamps on",
  "radio"=>radio?"Radio off":"Radio on",
  "wipers"=>wipers?"Park wipers":"Run wipers",
  "horn"=>"Sound horn",
  "locker"=>gloveOpen?"Close glovebox":"Open glovebox",
  "beam"=>highBeams?"Dipped beam":"High beam",
  "scale"=>"GPS   /   Change scale",
  "north"=>"GPS   /   Rotate map",
  "places"=>"GPS   /   Field notes",
  null=>"",
  _=>(leaves[id].open?"Close ":"Open ")+(id=="passenger"?"passenger door":id)
 };
 void ApplyContact(string id){
  LastContact=id;ContactCount++;
  Foley(id);
  switch(id){
   case "manual":manual=!manual;break;
   case "gear":gear=shiftDown?Mathf.Max(1,gear-1):manual?gear%5+1:1;manual=true;shiftDown=false;break;
   case "brake":parkedAtStart=false;handbrake=!handbrake;break;
   case "lock":diff=!diff;break;
   case "horn":CabHorn();break;
   case "locker":gloveOpen=!gloveOpen;break;
   case "beam":highBeams=!highBeams;lights=true;break;
   case "north":case "scale":case "places":ChartPress(id);break;
   case "door":leaves[id].open=!leaves[id].open;break;
   case "down":manual=true;gear=Mathf.Max(1,gear-1);break;
   default:Interact(id);break;
  }
 }
 void TickDriver(){
  foreach(var x in leaves.Values){
   x.swing=Mathf.MoveTowards(x.swing,x.open?1:0,Time.deltaTime*1.85f);
   x.pivot.localRotation=Quaternion.Euler(x.angle*Mathf.SmoothStep(0,1,x.swing));
  }
  foreach(var l in beams){
   l.enabled=lights;
   l.intensity=highBeams?480000:245000;
   l.range=highBeams?110:66;
   l.spotAngle=highBeams?37:56;
   l.transform.localRotation=Quaternion.Euler(highBeams?1.5f:6,l.transform.localPosition.x*5,0);
  }
  tailGlow.SetColor("_EmissiveColor",new Color(1,.028f,.003f)*(handbrake||Input.GetKey(KeyCode.Space)?3400:lights?1100:5));
  lampGlow.SetColor("_EmissiveColor",new Color(1,.87f,.55f)*(lights?4100:0));
  TickIslandCab();
  TickGlass();
  if(!Operating){
   consoleGrip=Mathf.MoveTowards(consoleGrip,study||ChartFocus||yaw>=14&&pitch+seatPitch>=22?1:0,Time.deltaTime*3.6f);
   if(IsAtlas){
    // Rest low at a stop. Return to the driving grip when setting off.
    bool parked=handbrake&&Mathf.Abs(speed)<.5f;
    float dt=Time.deltaTime*3.6f;
    restGrip=Mathf.MoveTowards(restGrip,parked?1:0,dt);
    columnGrip=Mathf.MoveTowards(columnGrip,parked||yaw< -12&&pitch+seatPitch>16?1:0,dt);
   }
  }
  bool visible=mode=="drive"&&cockpit&&tool!="camera";
  armsRoot.gameObject.SetActive(visible);
  if(Operating){
   actionClock+=Time.deltaTime;
   if(contacted&&actionClock<.49f)reachPoint=CabContact(cabPoints[reaching]);
   if(!contacted){
    reachPoint=CabContact(cabPoints[reaching]);
    if(actionClock>=.295f){contacted=true;ApplyContact(reaching);}
   }
   HandProgress=Mathf.SmoothStep(0,1,Mathf.Min(actionClock/.295f,(.72f-actionClock)/.275f));
   if(actionClock>=.72f)reaching=null;
  }
  if(visible)TickIslandHands(reachPoint,HandProgress,reachLeft);
 }
 bool DoorBlocksStep(Panel panel,Vector3 step){
  if(panel.swing<.005f)return false;
  float Clearance(Vector3 eye){
   var p=panel.pivot.InverseTransformPoint(eye);
   float dz=p.z-Mathf.Clamp(p.z,-1.39f,0);
   return p.y<-.42f||p.y>2.3f?100:p.x*p.x+dz*dz;
  }
  float next=Clearance(player+step);
  return next<.32f*.32f&&next<Clearance(player);
 }
 bool WalkClear(Vector3 step){
  if(step.sqrMagnitude<.0000001f)return true;
  if(IsAtlas&&(player-car.position).sqrMagnitude<16&&
     (DoorBlocksStep(leaves["door"],step)||DoorBlocksStep(leaves["passenger"],step)))return false;
  if(Physics.CapsuleCast(player-Vector3.up*.12f,player-Vector3.up*1.18f,.204f,step.normalized,out _,step.magnitude+.018f,trackMask|(1<<8),QueryTriggerInteraction.Ignore))return false;
  if(!Physics.Raycast(player+step+Vector3.up*.16f,Vector3.down,out var hit,2.48f,trackMask))return false;
  return hit.normal.y>.63f&&hit.point.y-player.y< -1.24f&&hit.point.y>-.46f;
 }
}
