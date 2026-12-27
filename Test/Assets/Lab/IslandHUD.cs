using UnityEngine;

public partial class Lab {
 static readonly Color panelColor=new Color(.033f,.075f,.083f,.94f);
 static readonly Color hintColor=new Color(.038f,.068f,.08f,.79f);
 static readonly Color seaGlass=new Color(.53f,.83f,.76f);
 bool IslandButton(string text,float x,float y,float width,bool selected=false){
  var r=new Rect(x,y,width,42);
  bool hot=r.Contains(Event.current.mousePosition);
  Fill(x,y,width,42,hot?cream:selected?amber:new Color(.18f,.247f,.24f,.93f));
  TypeAt(text,x+14,y+9,16,selected||hot?ink:cream,true);
  return GUI.Button(r,GUIContent.none,GUIStyle.none);
 }
 float Rail(float x,float y,string name,string unit,float value,float lo,float hi){
  TypeAt(name,x,y,16,cream);TypeAt(Mathf.RoundToInt(value)+unit,x+266,y,16,amber,true);
  Rect r=new Rect(x,y+29,340,26);float t=Mathf.InverseLerp(lo,hi,value);
  Fill(x,y+40,340,3,new Color(.18f,.31f,.31f));Fill(x,y+40,340*t,3,seaGlass);
  Fill(x+340*t-5,y+33,10,17,cream);
  int id=GUIUtility.GetControlID(FocusType.Passive);
  var e=Event.current;
  if(e.type==EventType.MouseDown&&r.Contains(e.mousePosition)){GUIUtility.hotControl=id;e.Use();}
  if(GUIUtility.hotControl==id){
   value=Mathf.Lerp(lo,hi,(e.mousePosition.x-x)/340);
   if(e.type==EventType.MouseUp){GUIUtility.hotControl=0;e.Use();}
  }
  return value;
 }
 void IslandHUD(){
  var mat=GUI.matrix;
  float s=Mathf.Min(Screen.width/1440f,Screen.height/810f);
  GUI.matrix=Matrix4x4.Scale(Vector3.one*s);
  float w=Screen.width/s,h=Screen.height/s;
  if(DevPanel){GUI.matrix=mat;return;}
  if(seatPanel){
   float x=w-407,y=(h-498)*.5f;
   Fill(x-24,y,388,498,panelColor);Fill(x,y+28,27,3,amber);
   TypeAt("K E S T R E L     /     4 × 4",x+42,y+17,14,seaGlass,true);
   TypeAt("Driving position",x,y+52,31,cream,true);
   float fore=Rail(x,y+119,"Seat setback"," cm",-100*SeatEye.z,33,69);
   float rise=Rail(x,y+193,"Eye height"," cm",100*SeatEye.y,154,171);
   float tilt=Rail(x,y+267,"Downward tilt","°",seatPitch,0,27);
   float field=Rail(x,y+341,"Vertical field of view","°",seatFov,48,88);
   AdjustSeat(fore*.01f,rise*.01f,tilt,field);
   if(IslandButton("Reset",x,y+427,124))AdjustSeat(.52f,1.635f,11,65);
   if(IslandButton("Drive     /     Tab",x+137,y+427,203,true))seatPanel=false;
  }else if(guide){
   float x=60,y=(h-695)*.5f;
   Fill(28,y,482,695,panelColor);Fill(x,y+33,30,3,amber);
   TypeAt((IsAtlas?"A L D E R     /     ":"S I L V E R   I N L E T     /     ")+seed,x+45,y+23,14,seaGlass,true);
   TypeAt("Nowhere in Particular",x,y+50,34,cream,true);
   string[] lines={"WASD      Drive or walk      /      Space   Brake","Hold right mouse to look     /     F   Face ahead","C   Console view     /     Click a switch or lever","Tab   Adjust seat     /     Wheel   Change view","V   Chase view    Q   Get in or out    R   Recover","I   Ignition   H   Lamps   J   Wipers   K   Radio","B   Park   N   Horn   L   Diff   M   Auto   [ ]   Shift","G   Weather   T   Time   U   HUD   F1   Tools","1   Camera      2   Wrench      3   Fuel can","X   Focus   , .   Fine focus   – +   EV   Click   Save"};
   for(int i=0;i<lines.Length;i++)TypeAt(lines[i],x,y+123+31*i,16,cream);
   if(IsAtlas)TypeAt("P   GPS      O   Scale      Y   North      Z   Places",x,y+429,16,seaGlass,true);
   if(IslandButton("Back to road   /   Esc",x,y+461,218,true))guide=false;
   if(IslandButton("Last photograph",x+229,y+461,188))LastPrint();
   if(IslandButton(cinematic?"Quality   /   Film":"Quality   /   Fast",x,y+516,218)){cinematic=!cinematic;ApplyLook();}
   if(IslandButton(upscale?"Scale   /   67%":"Scale   /   Native",x+229,y+516,188)){upscale=!upscale;ApplyLook();}
   if(IslandButton("New journey",x,y+571,218)&&!PhotoPending){ResetLab(UnityEngine.Random.Range(1,99999));}
   if(IslandButton("Quit",x+229,y+571,188)&&!PhotoPending)Application.Quit();
   TypeAt("A new journey keeps your photographs.",x,y+640,15,seaGlass);
   if(albumPreview){GUI.DrawTexture(new Rect(543,56,w-590,h-155),albumPreview,ScaleMode.ScaleToFit);TypeAt(PathName(platePath),545,h-78,14,cream);}
  }else if(hud){
   bool photo=tool=="camera";
   if(photo||Input.GetMouseButton(1)){
    Fill(w/2-5,h/2,10,1,cream);Fill(w/2,h/2-5,1,10,cream);
   }
   if(study&&mode=="drive"&&tool=="none"){
    foreach(var pair in cabPoints){
     Vector2 q=ProjectButton(pair.Key)/s;
     if(q.x<10||q.x>w-10||q.y<10||q.y>h-10)continue;
     var tint=hover==pair.Key?amber:seaGlass;
     Fill(q.x-6,h-q.y-6,12,2,tint);Fill(q.x-6,h-q.y+5,12,2,tint);
    }
    TypeAt("C    Return to road",32,28,16,cream,true);
   }
   if(hover!=null&&!Operating){
    var pt=Input.GetMouseButton(1)?new Vector2(w/2,h/2):new Vector2(Input.mousePosition.x/s,h-Input.mousePosition.y/s);
    float x=Mathf.Clamp(pt.x+18,15,w-248),y=Mathf.Clamp(pt.y-21,15,h-60);
    Fill(x,y,223,37,panelColor);Fill(x,y,3,37,amber);TypeAt(LabelCab(hover),x+15,y+6,16,cream,true);
   }
   if(photo){
    Fill(28,28,489,63,hintColor);TypeAt($"{zoom:0}°     /     {focus:0.0} m     /     EV  {artExposure:+0.0;-0.0;0}",43,32,18,cream,true);
    if(IsAtlas)TypeAt(tiltPrint?"Y    Tilt-shift print":"Y    Standard print",43,98,16,amber,true);
    TypeAt("Wheel  Zoom      X  Focus      – +  Exposure      Click  Save",43,61,14,seaGlass);
   }else if(mode=="drive"){
    Fill(26,h-62,264,38,hintColor);
    TypeAt($"{Mathf.Abs(speed)*3.6f:0} km/h      {(manual?"M":"A")}{gear}      {fuel:0}%      {(handbrake?"PARK":!ignition?"OFF":diff?"4WD":"")}",42,h-56,17,cream,true);
   }
   if(!photo&&IsAtlas)ChartToast(w,h);
   if(IsAtlas&&AtSwitch){
    Fill(w*.5f-104,h-98,208,40,panelColor);
    TypeAt(lanternOn?"E    Extinguish lamp":"E    Light the lamp",w*.5f-87,h-91,16,cream,true);
   }
   else if(IsAtlas&&ByDoor){
    Fill(w*.5f-104,h-98,208,40,panelColor);
    TypeAt(lodgeClosed?"E    Open lodge door":"E    Close lodge door",w*.5f-87,h-91,16,cream,true);
   }
   if(!photo&&Time.unscaledTime<hintUntil){
    Fill(w-564,24,539,40,hintColor);TypeAt(IsAtlas?"P   GPS     Tab   Seat     C   Console     RMB   Look     Esc   Guide":"Tab   Seat    C   Console    RMB   Look    Click   Use    Esc   Guide",w-548,31,16,cream,true);
   }
   if(tool=="wrench"||tool=="can"){Fill(24,25,320,38,hintColor);TypeAt("Click by vehicle   /   "+tool,40,32,16,cream);}
  }
  if(Time.unscaledTime<messageUntil||writing){
   Fill(w/2-167,26,334,36,hintColor);TypeAt(writing?"Printing…":message,w/2-151,32,15,amber,true);
  }
  GUI.matrix=mat;
 }
 static string PathName(string p)=>System.IO.Path.GetFileName(p);
}
