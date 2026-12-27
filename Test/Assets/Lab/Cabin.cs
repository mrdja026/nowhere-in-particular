using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Rendering;
using System.IO;
using Timer=System.Diagnostics.Stopwatch;
public partial class Lab {
 readonly string[] switches={"ignition","lights","wipers","radio","handbrake"};
 Transform[] toggles=new Transform[5];
 Transform needle,wiper,steering,handheld;
 Material tailGlow,lampGlow;
 Light[] beams=new Light[2];
 float yaw,pitch,focus=23,zoom=46;
 string message="";
 float messageUntil;
 DepthOfField lens;
 void BuildDash(){
  var red=Paint("Tail lenses",new Color(.98f,.1f,.04f));
  var frontLamp=Paint("Front lamps",new Color(1,.97f,.79f));
  tailGlow=red;lampGlow=frontLamp;
  var carbon=Paint("Graphite",new Color(.085f,.103f,.094f),.47f);
  var ivory=Paint("Gauge",new Color(.98f,.855f,.63f));
  var orange=Paint("Sienna",new Color(.92f,.25f,.06f));
  var steel=Paint("Toggle",Color.gray,.66f,.86f);
  Box("Fascia",car,new Vector3(0,1.16f,.56f),new Vector3(1.75f,.34f,.26f),carbon);
  for(int i=0;i<5;i++){
   var t=Box(switches[i],car,new Vector3(-.14f+i*.12f,1.24f,.393f),new Vector3(.065f,.078f,.06f),i==0?orange:ivory,true);
   t.GetComponent<Collider>().isTrigger=true;
   toggles[i]=t.transform;
   Box("Notch",car,new Vector3(-.14f+i*.12f,1.30f,.423f),new Vector3(.04f,.008f,.014f),steel);
  }
  for(int i=0;i<2;i++){
   var center=new Vector3(-.475f+i*.155f,1.24f,.419f);
   Disc("Chrome",car,center,.153f,.026f,steel,Vector3.right*90);
   Disc("Dial",car,center-Vector3.forward*.01f,.139f,.027f,carbon,Vector3.right*90);
   for(int j=-6;j<=6;j++){
    var r=Quaternion.Euler(0,0,j*21);
    Box("Index",car,center+r*Vector3.up*.057f-Vector3.forward*.025f,new Vector3(.005f,.011f,.003f),ivory).transform.localRotation=r;
   }
   var pin=new GameObject("Needle").transform;pin.SetParent(car,false);pin.localPosition=center-Vector3.forward*.03f;
   Box("Pointer",pin,Vector3.up*.024f,new Vector3(.007f,.057f,.004f),orange);
   if(i==0)needle=pin;
   float side=i==0?-1:1;
   Box("Tail",car,new Vector3(.728f*side,.945f,-2.1f),new Vector3(.15f,.10f,.019f),red);
   Disc("Front lens",car,new Vector3(.603f*side,1.032f,2.162f),.271f,.018f,frontLamp,Vector3.right*90);
   var lamp=new GameObject("Dipped").transform;lamp.SetParent(car,false);lamp.localPosition=new Vector3(i==0?-.6f:.6f,1.03f,2.21f);
   lamp.localRotation=Quaternion.Euler(6,0,0);
   var l=beams[i]=lamp.gameObject.AddComponent<Light>();l.type=LightType.Spot;lamp.gameObject.AddComponent<HDAdditionalLightData>();
   l.range=66;l.spotAngle=48;l.color=new Color(1,.86f,.57f);l.intensity=390000;l.enabled=lights;
  }
  wiper=new GameObject("Wiper").transform;wiper.SetParent(car,false);wiper.localPosition=new Vector3(-.43f,1.335f,.753f);
  Box("Arm",wiper,Vector3.up*.25f,new Vector3(.014f,.49f,.013f),carbon);
  steering=new GameObject("Wheel").transform;steering.SetParent(car,false);steering.localPosition=new Vector3(-.42f,1.135f,.215f);
  for(int j=0;j<28;j++){
   var q=Quaternion.Euler(0,0,360f*j/28);
   Box("Leather",steering,q*Vector3.up*.185f,new Vector3(.046f,.03f,.03f),carbon).transform.localRotation=q;
  }
  Box("Spoke",steering,Vector3.zero,new Vector3(.36f,.022f,.015f),steel);
  Disc("Horn",steering,Vector3.zero,.086f,.052f,carbon,Vector3.right*90);
 }
 void AnimateDash(){
  needle.localRotation=Quaternion.Euler(0,0,126-6*Mathf.Abs(speed));
  wiper.localRotation=Quaternion.Euler(0,0,wipers?Mathf.Cos(Time.time*5)*68:84);
  steering.localRotation=Quaternion.Euler(19,0,-steer*3);
  foreach(var l in beams)l.enabled=lights;
  tailGlow.SetColor("_EmissiveColor",new Color(1,.016f,.004f)*(handbrake||Input.GetKey(KeyCode.Space)?3800:lights?1240:0));
  lampGlow.SetColor("_EmissiveColor",new Color(1,.87f,.49f)*(lights?4300:0));
  Paint("Gauge",Color.white).SetColor("_EmissiveColor",new Color(1,.7f,.32f)*(lights?285:38));
  for(int i=0;i<5;i++)toggles[i].localRotation=Quaternion.Euler((i switch{0=>ignition,1=>lights,2=>wipers,3=>radio,_=>handbrake})?29:-29,0,0);
 }
 bool WalkStep(Vector3 step){
  if(collision&&(IsIsland?!WalkClear(step):Physics.SphereCast(player-Vector3.up*.4f,.22f,step.normalized,out _,step.magnitude,trackMask)))return false;
  var p=player+step;
  if(Physics.Raycast(p+Vector3.up*.16f,Vector3.down,out var hit,4,trackMask))p.y=hit.point.y+1.65f;
  else if(IsIsland)return false;
  player=p;return true;
 }
 public void SetMode(string m){
  mode=m;yaw=pitch=0;
  if(m=="walk"){player=car.TransformPoint(IsIsland?-1.85f:-1.53f,1.68f,IsIsland?-.78f:0);yaw=car.eulerAngles.y;}
  if(m!="free")cam.fieldOfView=60;
  else{yaw=cam.transform.eulerAngles.y;pitch=Mathf.DeltaAngle(0,cam.transform.eulerAngles.x);}
 }
 public void Photo(){if(IsIsland){TakePlate();return;}DevCapture("photo");Note("Shutter   /   Writing field notes");}
 void Note(string s){message=s;messageUntil=Time.unscaledTime+2.5f;}
 public void Interact(string target){
  switch(target){
   case "ignition":ignition=!ignition;break;
   case "lights":lights=!lights;break;
   case "wipers":wipers=!wipers;break;
   case "radio":radio=!radio;break;
   case "handbrake":handbrake=!handbrake;break;
   case "wrench":damage=Mathf.Max(0,damage-35);break;
   case "can":fuel=Mathf.Min(100,fuel+25);break;
   case "door":SetMode(mode=="walk"?"drive":"walk");break;
   case "photo":Photo();return;
   default:return;
  }
  Note(target.ToUpperInvariant());
 }
 string Target(Ray ray,bool explicitTarget){
  if(!explicitTarget){
   if(Physics.Raycast(ray,out var hit,1.65f,1<<9,QueryTriggerInteraction.Collide)&&hit.collider.isTrigger)return hit.collider.name;
   return "";
  }
  float best=.995f;string selected="";
  foreach(var t in toggles){
   Vector3 v=t.position-ray.origin;float score=Vector3.Dot(v.normalized,ray.direction);
   if(score>best&&v.sqrMagnitude<2.73f){best=score;selected=t.name;}
  }
  return selected;
 }
 Ray Aim()=>new Ray(cam.transform.position,cam.transform.forward);
 void UseTarget(){
  if(tool=="camera"){Photo();return;}
  if(tool=="wrench"||tool=="can"){
   if(Vector3.Distance(cam.transform.position,car.position)<4)Interact(tool);else Note("Stand beside the vehicle");
   return;
  }
  var t=Target(Aim(),interactB);
  if(t!="")Interact(t);else Note("Aim at a switch   /   Hold right mouse to look");
 }
 void Follow(bool input){
  bool photo=tool=="camera";
  var eye=cam.transform;
  if(input&&Input.GetMouseButton(1)){
   yaw+=Input.GetAxis("Mouse X")*2.8f;pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2.5f,-80,IsAtlas&&mode=="walk"?86:80);
  }
  if(input&&photo){
   zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*4,14,85);
   focus=Mathf.Clamp(focus+(Input.GetKey(KeyCode.Period)?1:Input.GetKey(KeyCode.Comma)?-1:0)*12*Time.deltaTime,.5f,IsAtlas?300:100);
   artExposure=Mathf.Clamp(artExposure+(Input.GetKey(KeyCode.Equals)?1:Input.GetKey(KeyCode.Minus)?-1:0)*Time.deltaTime,-3,3);
  }
  if(!photo)artExposure=0;
  if(photo&&!handheld){
   handheld=Model("camera",eye).transform;
   handheld.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
  }
  if(handheld){
   handheld.gameObject.SetActive(photo&&!SuppressUI&&!exposing);
   float size=Mathf.Tan(Mathf.Deg2Rad*cam.fieldOfView*.5f);
   handheld.localPosition=new Vector3(.18f*size,-.25f*size-(IsIsland?.22f*(1-raiseLens):0),.31f);
   handheld.localRotation=Quaternion.Euler(2,-9,-3);
   handheld.localScale=Vector3.one*size*2;
  }
  if(photo&&lens==null){
   var v=gameObject.AddComponent<Volume>();v.isGlobal=true;v.priority=90;
   lens=v.profile.Add<DepthOfField>();
   lens.focusMode.Override(DepthOfFieldMode.Manual);
  }
  if(lens!=null){
   lens.active=photo;
   lens.nearFocusStart.Override(0);lens.nearFocusEnd.Override(focus*.72f);
   lens.farFocusStart.Override(focus*1.45f);lens.farFocusEnd.Override(focus*4);
  }
  if(mode=="free"){
   if(input){
    if(Input.GetMouseButtonDown(1)){yaw=eye.eulerAngles.y;pitch=Mathf.DeltaAngle(0,eye.eulerAngles.x);}
    if(Input.GetMouseButton(1))eye.rotation=Quaternion.Euler(pitch,yaw,0);
    eye.Translate(new Vector3(Input.GetAxisRaw("Horizontal"),Input.GetKey(KeyCode.Space)?1:Input.GetKey(KeyCode.LeftControl)?-1:0,Input.GetAxisRaw("Vertical"))*Time.deltaTime*(Input.GetKey(KeyCode.LeftShift)?45:9));
   }
   return;
  }
  if(!IsAtlas||!ChartFocus||photo)cam.fieldOfView=photo?zoom:cockpit?78:60;
  Quaternion look=Quaternion.Euler(pitch,yaw,0);
  if(mode=="walk"){
   if(input){
    var step=Quaternion.Euler(0,yaw,0)*Vector3.ClampMagnitude(new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")),1)*Time.deltaTime*(IsAtlas?walkMps:3.4f);
    WalkStep(step);
   }
   eye.SetPositionAndRotation(player,look);return;
  }
  if(IsIsland&&cockpit){DriveView(input,photo);return;}
  player=car.TransformPoint(-.42f,1.64f,-.12f);
  if(cockpit||photo){
   float lean=input&&Input.GetKey(KeyCode.LeftShift)?-.26f:0;
   eye.SetPositionAndRotation(player+car.right*lean-car.up*.078f,car.rotation*look*Quaternion.Euler(photo?0:13,0,0));return;
  }
  var q=Quaternion.Euler(Mathf.Clamp(pitch+12,-20,75),car.eulerAngles.y+yaw,0);
  var center=car.position+Vector3.up*1.35f;
  var offset=q*Vector3.back;
  float len=Physics.SphereCast(center,.18f,offset,out var wall,7.5f,trackMask)?Mathf.Max(2.7f,wall.distance-.1f):7.5f;
  eye.SetPositionAndRotation(center+offset*len,q);
 }
 void AimSwitch(string name){
  if(IsIsland){AimIsland(name=="handbrake"?"brake":name);return;}
  var target=System.Array.Find(toggles,t=>t.name==name);
  if(!target)throw new System.ArgumentException("Unknown switch");
  SetMode("drive");cockpit=true;
  var axis=car.InverseTransformDirection(target.position-car.TransformPoint(-.42f,1.562f,-.12f));
  var rot=Quaternion.LookRotation(axis).eulerAngles;
  pitch=Mathf.DeltaAngle(0,rot.x)-13;yaw=Mathf.DeltaAngle(0,rot.y);
  Follow(false);
  var observed=Target(Aim(),interactB);
  if(observed!=name)throw new System.InvalidOperationException("Missed "+name+" ("+observed+")");
  UseTarget();
 }
 void TestCabin(string folder){
  Physics.SyncTransforms();
  using var log=new StreamWriter(Path.Combine(folder,"interactions.csv"));
  log.WriteLine("method,target,tests,correct,us");
  foreach(bool choice in new[]{false,true})foreach(var t in toggles){
   int hits=0;
   var pos=car.TransformPoint(-.42f,1.64f,-.12f);
   var timer=Timer.StartNew();
   for(int i=0;i<1000;i++){
    var ray=new Ray(pos,t.position-pos+car.right*((i%11-5)*.004f));
    if(Target(ray,choice)==t.name)hits++;
   }
   log.WriteLine(System.FormattableString.Invariant($"{(choice?"explicit":"ray")},{t.name},1000,{hits},{timer.Elapsed.TotalMilliseconds*1000:F2}"));
  }
 }
}
