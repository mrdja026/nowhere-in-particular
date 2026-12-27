using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
public partial class Lab {
 Camera glassCam;
 RenderTexture glassImage;
 Material glassFinish,wetDrop;
 Light courtesy;
 float mirrorRefresh;
 readonly Camera[] wingCams=new Camera[2];
 readonly Material[] wingSilver=new Material[2];
 readonly RenderTexture[] wingImages=new RenderTexture[2];
 int mirrorSlot;
 readonly float[] rainAge=new float[720];
 Mesh unitDrop;
 readonly Matrix4x4[] sheet=new Matrix4x4[720];
 void FreeGlass(){
  FreeCoat();
  for(int i=0;i<2;i++){
   if(wingCams[i])wingCams[i].targetTexture=null;
   if(wingImages[i]){wingImages[i].Release();Destroy(wingImages[i]);}
   if(wingSilver[i])Destroy(wingSilver[i]);
  }
  if(glassCam)glassCam.targetTexture=null;
  if(glassImage){glassImage.Release();Destroy(glassImage);}
 }
 void BuildGlass(){
  FreeGlass();
  glassImage=new RenderTexture(448,144,24,RenderTextureFormat.ARGB32){name="Rear glazing"};
  glassFinish=Paint("Silvering",Color.white,.38f);
  glassFinish.SetTexture("_BaseColorMap",glassImage);
  glassFinish.SetFloat("_AlbedoAffectEmissive",1);
  var trim=Paint("Mirror rubber",new Color(.076f,.09f,.095f),.28f);
  var silver=Paint("Clip",new Color(.47f,.45f,.43f),.61f,.72f);
  void Surface(Transform root,Vector3 local,float w,float h,float crop,int wing=-1){
   var t=GameObject.CreatePrimitive(PrimitiveType.Quad);
   t.name="Rear reflection";t.transform.SetParent(root,false);t.transform.localPosition=local;
   t.transform.localScale=new Vector3(w,h,1);
   t.GetComponent<Collider>().enabled=false;Destroy(t.GetComponent<Collider>());
   var mesh=t.GetComponent<MeshFilter>().mesh;
   var uv=mesh.uv;
   for(int i=0;i<uv.Length;i++)uv[i]=new Vector2(.5f+(.5f-uv[i].x)*crop,uv[i].y);
   mesh.uv=uv;
   var r=t.GetComponent<MeshRenderer>();r.sharedMaterial=wing<0?glassFinish:wingSilver[wing];r.shadowCastingMode=ShadowCastingMode.Off;
  }
  var bracket=Knob(car,new Vector3(-.016f,1.793f,.495f),"Centre mirror");
  bracket.localRotation=Quaternion.Euler(-6,18,0);
  Box("Arm",bracket,new Vector3(0,.064f,.014f),new Vector3(.014f,.087f,.021f),silver);
  Box("Rubber bezel",bracket,Vector3.zero,new Vector3(.249f,.08f,.028f),trim);
  Surface(bracket,Vector3.back*.015f,.235f,.069f,1);
  for(int i=0;i<2;i++){
   if(IsAtlas){
    wingImages[i]=new RenderTexture(156,240,24,RenderTextureFormat.ARGB32){name="Wing glass "+i};
    wingSilver[i]=new Material(glassFinish);
    wingSilver[i].SetTexture("_BaseColorMap",wingImages[i]);
   }
   Surface(streetPoints[i==0?"door":"passenger"].parent,new Vector3(i==0?-1.097f:1.097f,1.421f,.442f),.121f,.187f,IsAtlas?1:.23f,IsAtlas?i:-1);
  }
  var rear=Knob(car,new Vector3(0,1.68f,-2.2f),"Rear view");
  rear.localRotation=Quaternion.Euler(6,180,0);
  glassCam=rear.gameObject.AddComponent<Camera>();glassCam.enabled=false;
  glassCam.targetTexture=glassImage;glassCam.depth=-2;glassCam.fieldOfView=31;
  glassCam.farClipPlane=240;glassCam.cullingMask=1;
  var rearHD=rear.gameObject.AddComponent<HDAdditionalCameraData>();
  rearHD.volumeLayerMask=1;rearHD.clearColorMode=HDAdditionalCameraData.ClearColorMode.Sky;
  rearHD.antialiasing=HDAdditionalCameraData.AntialiasingMode.FastApproximateAntialiasing;
  if(IsAtlas)SetMirrorBudget(rearHD);
  if(IsAtlas)for(int i=0;i<2;i++){
   var c=wingCams[i]=Instantiate(glassCam,car);
   float side=i==0?-1:1;
   c.name="Wing "+i;c.targetTexture=wingImages[i];
   c.fieldOfView=54;c.aspect=.65f;
   c.transform.localPosition=new Vector3(side*1.10f,1.45f,.42f);
   c.transform.localRotation=Quaternion.Euler(8,180-side*14,0);
  }
  mirrorSlot=0;mirrorRefresh=0;
  var light=Knob(car,new Vector3(-.31f,1.776f,-.27f),"Instrument spill");
  courtesy=light.gameObject.AddComponent<Light>();courtesy.type=LightType.Point;
  light.gameObject.AddComponent<HDAdditionalLightData>();courtesy.color=new Color(1,.68f,.43f);
  courtesy.range=1.1f;courtesy.shadows=LightShadows.None;
  wetDrop=Paint("Rain on glass",new Color(.33f,.47f,.55f),.99f,.46f);
  if(IsAtlas){wetDrop.SetColor("_EmissiveColor",new Color(63,91,108));BuildCoat();MountPorter();}
  if(!unitDrop){
   var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);unitDrop=sphere.GetComponent<MeshFilter>().sharedMesh;
   sphere.SetActive(false);Destroy(sphere);
  }
 }
 void TickGlass(){
  bool inside=mode=="drive"&&cockpit&&tool!="camera";
  bool refresh=inside&&Time.unscaledTime>=mirrorRefresh;
  glassCam.enabled=refresh&&mirrorSlot==0;
  if(IsAtlas)for(int i=0;i<2;i++){
   wingCams[i].enabled=refresh&&mirrorSlot==i+1;
   wingSilver[i].SetColor("_EmissiveColor",glassFinish.GetColor("_EmissiveColor"));
  }
  if(refresh){
   mirrorRefresh=Time.unscaledTime+(IsAtlas?.016f:.046f);
   if(IsAtlas)mirrorSlot=(mirrorSlot+1)%3;
  }
  glassFinish.SetColor("_EmissiveColor",Color.white*Mathf.Lerp(88,470,Mathf.Clamp01(Mathf.Sin((hour-6)*Mathf.PI/12))));
  courtesy.enabled=inside;courtesy.intensity=lights?158:43;
  if(IsAtlas){TickCoat();TickPorter();ReflectionAtRest();WindowLight(inside);return;}
  int n=0;float dt=Time.deltaTime;
  if(!inside||weather!="rain")return;
  var matrix=car.localToWorldMatrix;
  float theta=-89+48*(1-Mathf.Cos(bladeSweep));
  for(int i=0;i<rainAge.Length;i++){
   float x=Mathf.Repeat(.781694f*i,1.53f)-.766f;
   float y=Mathf.Repeat(i*.31572f-Time.time*Mathf.Pow((i%31)/30f,4)*.024f,.533f);
   float pivot=x<.082f?-.702f:.082f;
   float angle=Mathf.Atan2(pivot-x,y)*Mathf.Rad2Deg;
   float r2=(x-pivot)*(x-pivot)+y*y;
   if(bladeMotor&&Mathf.Abs(angle-theta)<12&&r2>.004f&&r2<.219f)rainAge[i]=0;
   rainAge[i]=Mathf.Min(1,rainAge[i]+dt*.51f);
   float scale=rainAge[i]*storm*(.002f+i%7*.00084f);
   if(scale<.001f)continue;
   sheet[n++]=matrix*Matrix4x4.TRS(new Vector3(x,1.335f+y,.685f),Quaternion.identity,new Vector3(scale,scale*(1+i%5*.18f),scale*.26f));
  }
  if(n>0)Graphics.RenderMeshInstanced(new RenderParams(wetDrop){shadowCastingMode=ShadowCastingMode.Off,layer=8},unitDrop,0,sheet,n);
 }
}
