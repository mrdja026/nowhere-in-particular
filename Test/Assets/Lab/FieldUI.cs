using UnityEngine;
using UnityEngine.SceneManagement;
public partial class Lab {
 static readonly string[] notes={"","Drainage and island relief","Coast road, bridge and tunnel","Suspension and tyre grip","Forest detail and streaming","Snow, runoff and wheel tracks","Instruments and photography","Light, colour and materials","All systems   /   Open drive"};
 static Color cream=new Color(.98f,.952f,.824f),amber=new Color(1,.666f,.267f),ink=new Color(.048f,.098f,.10f,.94f);
 static void Fill(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 static void TypeAt(string s,float x,float y,int size,Color c,bool bold=false){
  var style=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal};
  style.normal.textColor=c;GUI.Label(new Rect(x,y,1100,size*1.55f),s,style);
 }
 void OnGUI(){
  if(!ready)return;
  GUI.depth=100;
  if(scaled&&Event.current.type==EventType.Repaint)GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),scaled);
  GUI.depth=0;
  if(SuppressUI||exposing)return;
  if(IsIsland){IslandHUD();DevGUI();return;}
  var initial=GUI.matrix;float s=Mathf.Min(Screen.width/1440f,Screen.height/810f);
  GUI.matrix=Matrix4x4.Scale(Vector3.one*s);float w=Screen.width/s,h=Screen.height/s;
  if(scene==0){
   Fill(0,0,483,h,ink);
   Fill(40,41,36,4,amber);
   TypeAt("F I E L D   T R I A L S      /      0 0",90,31,15,amber,true);
   TypeAt("Nowhere in",39,71,52,cream,true);TypeAt("Particular",39,124,52,cream,true);
   for(int i=1;i<=8;i++){
    float y=195+i*60;
    if(i==8)y+=12;
    Rect r=new Rect(36,y-8,413,56);
    bool hover=r.Contains(Event.current.mousePosition);
    Fill(r.x,r.y,r.width,i==8||hover?56:1,i==8||hover?amber:new Color(.32f,.38f,.33f));
    var col=hover||i==8?ink:cream;
    TypeAt("0"+i,46,y+6,18,i==8||hover?ink:amber,true);
    TypeAt(scenes[i],99,y-5,19,col,true);TypeAt(notes[i],100,y+18,14,col);
    if(GUI.Button(r,"",GUIStyle.none))SceneManager.LoadScene(i);
   }
   TypeAt("NORTH COAST      /      TEST BUILD",40,h-48,13,cream);
   if(GUI.Button(new Rect(370,h-54,74,32),"EXIT"))Application.Quit();
  }else if(!DevPanel){
   Fill(26,25,325,71,ink);Fill(26,25,4,71,amber);
   TypeAt("0"+scene+"    "+scenes[scene]+"    /    "+(scene==8?"LAB":Variant()?"B":"A"),43,33,19,cream,true);
   TypeAt($"SEED  {seed}      {weather.ToUpperInvariant()}      {(int)hour:00}:{(int)(hour*60)%60:00}",44,62,14,amber);
   if(tool=="camera"||cockpit){
    TypeAt("+",w*.5f-7,h*.5f-14,21,cream,true);
    string target=Target(Aim(),interactB);
    if(target!=""){Fill(w/2-87,h*.5f+25,174,34,ink);TypeAt("E   /   "+target,w/2-73,h*.5f+28,17,cream);}
   }
   if(tool=="camera"){
    Fill(26,112,395,76,ink);TypeAt($"{zoom:0}°   /   Focus {focus:0.0} m   /   EV {artExposure:+0.0;-0.0;0}",42,117,18,cream);
    TypeAt("Wheel   zoom      , .   focus      - +   EV      Click   save",42,149,14,amber);
   }
   if(overlays){
    Fill(26,200,530,62,ink);TypeAt(graphInfo,39,205,16,cream);
    TypeAt($"Sector {sectorIndex}   /   {chunks} active   /   {chunkMs:F2} ms   /   {QualitySettings.lodBias:F1}x LOD",39,230,15,amber);
   }
   Fill(26,h-100,w-52,74,ink);
   TypeAt(mode=="drive"?$"{Mathf.Abs(speed)*3.6f:0} km/h     {gear} {(manual?"M":"A")}     {fuel:0}%":mode.ToUpperInvariant(),43,h-89,20,cream,true);
   TypeAt("WASD   move      RMB   look      V   view      Q   walk      R   recover      G   weather      H   lamps      T   time      B   compare",340,h-89,16,cream);
   TypeAt($"{(tool=="none"?"E    INTERACT":tool.ToUpperInvariant())}      /      {(diff?"LOCKED":"OPEN")}",43,h-55,14,amber,true);
   TypeAt("1   camera      2   wrench      3   can      M   gears      L   lock      F1   controls      F6   fly      F8   capture      Tab   menu",340,h-55,15,amber);
   if(Time.unscaledTime<messageUntil){Fill(w-418,27,390,42,ink);TypeAt(message,w-400,34,16,cream);}
  }
  GUI.matrix=initial;
  if(scene>0)DevGUI();
 }
}
