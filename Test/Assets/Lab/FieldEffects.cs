using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using System.IO;

public partial class Lab {
 readonly Matrix4x4[] drops=new Matrix4x4[880];
 Mesh bead;
 float skyClock;
 void Atmosphere(){
  if(!bead)bead=rims[0].GetChild(4).GetComponent<MeshFilter>().sharedMesh;
  skyClock+=Time.deltaTime*Mathf.Min(3,rate);
  Vector3 center=cam.transform.position;
  float local=Mathf.Repeat(center.z,640);
  if(storm>.01f&&(IsAtlas?!InBore(center):local<240||local>312||Mathf.Abs(center.x-RoadX(center.z))>6)){
   bool flakes=temp<0;
   var mat=Paint(flakes?"Flakes":"Drops",flakes?Color.white:new Color(.63f,.77f,.83f),.54f);
   mat.SetColor("_EmissiveColor",Color.white*(flakes?400:120));
   int count=Mathf.Min(drops.Length,(int)(drops.Length*storm));
   float range=flakes?25:19;
   var size=flakes?new Vector3(.032f,.029f,.029f):new Vector3(.009f,.145f,.009f);
   var tilt=Quaternion.Euler(0,0,wind*.8f);
   int n=0;
   for(int i=0;i<count;i++){
    float t=skyClock*(1+(i%6)*.031f);
    var p=new Vector3(Mathf.Repeat(i*7.5324f+wind*.14f*t-center.x,range)-range*.5f,
      Mathf.Repeat(i*9.672f-t*(flakes?2.25f:17f)-center.y,12)-4,
      Mathf.Repeat(i*16.252f-center.z,range)-range*.5f);
    if(p.sqrMagnitude<4)continue;
    drops[n++]=Matrix4x4.TRS(center+p,tilt,size);
   }
   if(n>0)Graphics.RenderMeshInstanced(new RenderParams(mat){shadowCastingMode=ShadowCastingMode.Off},bead,0,drops,n);
  }
  if(IsAtlas)SkyEvents();
  else if(rare!="none"){
   var edge=Paint("Sky test",Color.white);
   edge.SetColor("_EmissiveColor",rare=="aurora"?new Color(62,540,380):new Color(1240,915,543));
   int count=rare=="meteor"?1:72;
   for(int i=0;i<count;i++){
    float a=i*Mathf.PI/71;
    Vector3 p=rare=="meteor"?new Vector3(Mathf.Repeat(skyClock*60,180)-90,75-Mathf.Repeat(skyClock*20,60),126)
     :new Vector3(90*Mathf.Cos(a),rare=="aurora"?46+9*Mathf.Cos(a*7+skyClock):70*Mathf.Sin(a),147);
    drops[i]=Matrix4x4.TRS(center+p,Quaternion.Euler(0,0,rare=="meteor"?-19:rare=="aurora"?0:a*Mathf.Rad2Deg),rare=="aurora"?new Vector3(1,9,2):new Vector3(5,.44f,1));
   }
   Graphics.RenderMeshInstanced(new RenderParams(edge){shadowCastingMode=ShadowCastingMode.Off},bead,0,drops,count);
  }
  if(!overlays)return;
  if(IsAtlas){RegionOverlay();return;}
  for(int i=-5;i<=5;i++){
   float z=(sectorIndex+i)*80;
   drops[i+5]=Matrix4x4.TRS(new Vector3(RoadX(z),RoadY(z)+.08f,z),Quaternion.identity,new Vector3(23,.08f,.16f));
  }
  Graphics.RenderMeshInstanced(new RenderParams(Paint("Sector",Color.cyan)),bead,0,drops,11);
 }
 IEnumerator CompareCapture(string folder){
  using var log=new StreamWriter(Path.Combine(folder,"capture.csv"));
  log.WriteLine("pair,method,frame,width,height,renderFrame,ms,match");
  for(int i=0;i<8;i++){
   yield return new WaitForEndOfFrame();
   Texture2D a=null,b=null;
   for(int j=0;j<2;j++){
    bool screen=(i+j)%2==0;
    var watch=System.Diagnostics.Stopwatch.StartNew();
    Texture2D t;
    if(screen)t=ScreenCapture.CaptureScreenshotAsTexture();
    else{
     t=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
     t.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0,false);t.Apply(false);
    }
    watch.Stop();
    if(screen)a=t;else b=t;
    int match=-1;
    if(j==1){
     match=0;
     for(int k=0;k<100;k++){
      int x=(k*353)%Screen.width,y=(k*997)%Screen.height;
      if(Vector3.Distance((Vector4)a.GetPixel(x,y),(Vector4)b.GetPixel(x,y))<.02f)match++;
     }
    }
    log.WriteLine(System.FormattableString.Invariant($"{i},{(screen?"screen":"pixels")},{Time.frameCount},{t.width},{t.height},{devRendered},{watch.Elapsed.TotalMilliseconds:F3},{match}"));
   }
   Destroy(a);Destroy(b);
  }
 }
}
