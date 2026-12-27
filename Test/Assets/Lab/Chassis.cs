using UnityEngine;
using System.Collections;
using System.IO;
using System.Globalization;
using Stopwatch=System.Diagnostics.Stopwatch;

public class Bumper:MonoBehaviour {
 public Lab lab;
 void OnCollisionEnter(Collision c){
  if(c.contactCount>0&&Mathf.Abs(c.GetContact(0).normal.y)<.65f&&c.relativeVelocity.magnitude>2){
   if(lab.IsAtlas)Debug.Log("Impact "+c.collider.name+" at "+c.GetContact(0).point+" normal "+c.GetContact(0).normal);
   lab.crashed=true;lab.damage=Mathf.Min(100,lab.damage+c.relativeVelocity.magnitude);
  }
 }
}
public partial class Lab{
 Rigidbody body;
 BoxCollider hull;
 WheelCollider[] axles=new WheelCollider[4];
 Transform[] rims=new Transform[4];
 float steer,spin,throttle;
 bool testing;
 const int trackMask=1;
 public float Ground(float x,float z){
  if(fault)return -1000;
  if(IsAtlas)return RegionGround(x,z);
  var p=new Vector3(x,RoadY(z)+1.6f,z);
  if(Mathf.Abs(x-RoadX(z))>5)p.y=Mathf.Max(p.y,TerrainY(x,z)+3);
  return Physics.Raycast(p,Vector3.down,out var hit,200,trackMask)?hit.point.y:-1000;
 }
 public void SpawnCar(Vector3 p){
  if(car){car.gameObject.SetActive(false);Destroy(car.gameObject);}
  car=new GameObject("Kestrel • 4x4").transform;
  body=car.gameObject.AddComponent<Rigidbody>();body.mass=1720;body.interpolation=RigidbodyInterpolation.Interpolate;
  body.angularDamping=1.7f;
  hull=car.gameObject.AddComponent<BoxCollider>();hull.center=new Vector3(0,1.01f,0);hull.size=new Vector3(1.8f,1.18f,4.22f);
  car.gameObject.AddComponent<Bumper>().lab=this;
  Model(IsIsland?"Kestrel":"truck",car);
  for(int i=0;i<4;i++){
   var socket=new GameObject("Spring "+i).transform;socket.SetParent(car,false);
   socket.localPosition=new Vector3(i%2==0?-.82f:.82f,.665f,i<2?1.34f:-1.34f);
   var w=axles[i]=socket.gameObject.AddComponent<WheelCollider>();
   w.radius=.41f;w.mass=34;w.suspensionDistance=.36f;
   w.suspensionSpring=new JointSpring{spring=46500,damper=5500,targetPosition=.55f};
   w.forceAppPointDistance=.23f;w.enabled=!vehicleB;
   var rim=rims[i]=new GameObject("Wheel").transform;rim.SetParent(car,false);
   rim.localPosition=socket.localPosition-Vector3.up*.25f;
   var rubber=Paint("Sidewall",new Color(.083f,.078f,.068f),.18f);
   Disc("Tyre",rim,Vector3.zero,.806f,.265f,rubber,Vector3.forward*90);
   Disc("Steel",rim,Vector3.zero,.456f,.284f,Paint("Ivory",new Color(.78f,.722f,.565f),.46f,.35f),Vector3.forward*90);
   Disc("Hub",rim,Vector3.zero,.228f,.30f,Paint("Hub",Color.gray,.5f,.8f),Vector3.forward*90);
   for(int j=0;j<20;j++){
    var q=Quaternion.Euler(18*j,0,0);
    Box("Tread",rim,q*Vector3.up*.395f,new Vector3(.263f,.035f,.08f),rubber).transform.localRotation=q;
   }
  }
  if(!vehicleB)axles[0].ConfigureVehicleSubsteps(6,5,2);
  body.centerOfMass=new Vector3(0,.69f,0);
  if(IsIsland)BuildVehicle();else BuildDash();
  foreach(var t in car.GetComponentsInChildren<Transform>())t.gameObject.layer=8;
  if(!IsIsland)foreach(var t in toggles)t.gameObject.layer=9;
  Teleport(p);
 }
 static Transform Disc(string id,Transform parent,Vector3 p,float diameter,float length,Material m,Vector3 rot){
  var o=GameObject.CreatePrimitive(PrimitiveType.Cylinder);o.name=id;var t=o.transform;t.SetParent(parent,false);
  t.localPosition=p;t.localScale=new Vector3(diameter,length*.5f,diameter);t.localEulerAngles=rot;
  o.GetComponent<Collider>().enabled=false;Destroy(o.GetComponent<Collider>());o.GetComponent<Renderer>().sharedMaterial=m;return t;
 }
 public void Teleport(Vector3 p){
  body.isKinematic=false;if(IsAtlas)PrimeTiles(p);Stream(p);Physics.SyncTransforms();
  var h=Ground(p.x,p.z);
  p.y=Mathf.Max(p.y,h)+.075f;
  var q=IsAtlas?RegionRotation(p):Quaternion.LookRotation(new Vector3(RoadX(p.z+1)-RoadX(p.z),RoadY(p.z+1)-RoadY(p.z),1));
  car.SetPositionAndRotation(p,q);body.position=p;body.rotation=q;body.linearVelocity=body.angularVelocity=Vector3.zero;
  speed=steer=0;crashed=false;player=p+Vector3.up*1.65f;
  Physics.SyncTransforms();
 }
 public void Recover(){
  if(IsAtlas){RegionRecovery();return;}
  var z=car.position.z;
  float x=RoadX(z),spur=x+Branch(z);
  if(Mathf.Abs(spur-car.position.x)<Mathf.Abs(x-car.position.x))x=spur;
  Teleport(new Vector3(x,RoadY(z),z));SetMode("drive");
 }
 public static float Grip(string kind,float snow,float wet,float mud){
  float g=kind switch{"snow"=>.36f,"mud"=>.46f,"water"=>.54f,"gravel"=>.72f,"dirt"=>.66f,_=>1f};
  return Mathf.Max(.16f,g*(1-.24f*wet)*(1-.58f*snow)*(1-.4f*mud));
 }
 void FixedUpdate(){
  if(!ready||testing||body.isKinematic)return;
  long start=Stopwatch.GetTimestamp();
  bool live=!seatPanel&&!guide&&mode=="drive"&&!DevBusy&&!DevPanel&&scene>0;
  float drive=live?Input.GetAxisRaw("Vertical"):0,turn=live?Input.GetAxisRaw("Horizontal"):0;
  bool brake=seatPanel||guide||handbrake||(live&&Input.GetKey(KeyCode.Space))||mode!="drive";
  if(IsAtlas&&pedalOverride!=0){drive=pedalOverride;turn=wearTurn;brake=false;}
  else if(IsAtlas&&AutoDriving)Pilot(ref drive,ref turn,ref brake);
  else if(AutoDriving){
   float look=5+Mathf.Abs(speed)*.52f,z=body.position.z+look;
   var point=new Vector3(RouteX(z),RoadY(z),z);
   turn=Mathf.Clamp(Vector3.SignedAngle(car.forward,point-car.position,Vector3.up)/14,-1,1);
   drive=Mathf.Clamp01((AutoTarget-speed)*.36f);brake=speed>AutoTarget+1;
  }
  Drive(drive,turn,brake);
  physicsMs=1000f*(Stopwatch.GetTimestamp()-start)/Stopwatch.Frequency;
 }
 void Drive(float input,float turn,bool brake){
  hull.enabled=collision;throttle=Mathf.Abs(input);
  var f=body.rotation*Vector3.forward;
  speed=Vector3.Dot(body.linearVelocity,f);
  var v=Mathf.Abs(speed);
  traction=Grip(surface,snow,wet,mud);
  if(!manual)gear=Mathf.Clamp(1+(int)(v/8),1,5);
  float ratio=gear switch{1=>16,2=>9,3=>6,4=>4.4f,_=>3.3f};
  rpm=ignition&&fuel>0?Mathf.Clamp(800+v*23.3f*ratio+throttle*340,820,5700):0;
  if(rpm>0)fuel=Mathf.Max(0,fuel-.02f*(.002f+.05f*throttle));
  if(speed*input<-.7f)brake=true;
  torque=brake||rpm<=0||rpm>=5700?0:input*330*ratio*(1-damage*.0075f);
  steer=Mathf.MoveTowards(steer,turn*Mathf.Lerp(31,10,v/30),2.1f);
  spin+=speed*2.8f;
  contacts=0;travel=0;
  if(IsAtlas&&testSettlement&&contactsOnSoil>0){
   float resistance=Mathf.Min(184,contactsOnSoil*47)*Mathf.Clamp01(v/.6f);
   body.AddForce(-f*Mathf.Sign(speed)*resistance);
  }
  body.AddForce(-body.linearVelocity*(26+v*(surface=="water"?16:1.2f)));
  for(int i=0;i<4;i++){
   var w=axles[i];float angle=i<2?steer:0;
   float motor=torque*(diff?.25f:i<2?.16f:.34f);
   float drop=.36f;
   if(!vehicleB){
    var fr=w.forwardFriction;fr.stiffness=traction;w.forwardFriction=fr;
    fr=w.sidewaysFriction;fr.stiffness=traction*1.28f;w.sidewaysFriction=fr;
    w.motorTorque=motor;w.steerAngle=angle;w.brakeTorque=brake?3100:input==0?42:0;
    if(w.GetGroundHit(out var hit)){
     drop=Mathf.Clamp(Vector3.Dot(w.transform.position-hit.point,car.up)-.41f,0,.36f);contacts++;
    }
   }else{
    Vector3 a=body.position+body.rotation*w.transform.localPosition,up=body.rotation*Vector3.up;
    if(Physics.Raycast(a,-up,out var hit,.77f,trackMask)){
     contacts++;drop=hit.distance-.41f;
     var vel=body.GetPointVelocity(hit.point);
     float load=Mathf.Clamp((.348f-drop)*46500-Vector3.Dot(vel,up)*5500,0,28000);
     var forward=Vector3.ProjectOnPlane(Quaternion.AngleAxis(angle,up)*f,hit.normal).normalized;
     var side=Vector3.Cross(hit.normal,forward);
     float longitudinal=brake?Mathf.Clamp(-Vector3.Dot(vel,forward)*6200,-7800,7800):motor/.41f-speed*4;
     var tire=Vector3.ClampMagnitude(forward*longitudinal-side*Vector3.Dot(vel,side)*5200,load*traction);
     body.AddForceAtPosition(up*load+tire,hit.point+up*.23f);
    }
   }
   travel+=drop*.25f;
   rims[i].localPosition=w.transform.localPosition-Vector3.up*drop;
   rims[i].localRotation=Quaternion.Euler(0,angle,0)*Quaternion.Euler(spin,0,0);
  }
 }
 IEnumerator TestChassis(string folder){
  var saved=Physics.simulationMode;var old=vehicleB;testing=true;
  Physics.simulationMode=SimulationMode.Script;
  try{
   using var log=new StreamWriter(Path.Combine(folder,"dynamics.csv"));
   log.WriteLine("solver,surface,step,z,speed,grip,contacts,drop,gear,rpm,torque,stepUs");
   foreach(bool b in new[]{false,true})foreach(string kind in new[]{"asphalt","gravel","mud","snow","water"}){
    vehicleB=b;surface=kind;gear=1;SpawnCar(new Vector3(RoadX(0),RoadY(0),0));
    yield return null;
    for(int i=0;i<640;i++){
     var tick=Stopwatch.GetTimestamp();
     Drive(i>=40&&i<240?1:0,0,i<40||i>=240);Physics.Simulate(.02f);
     double us=(Stopwatch.GetTimestamp()-tick)*1e6/Stopwatch.Frequency;
     log.WriteLine(System.FormattableString.Invariant($"{(b?"ray":"wheel")},{kind},{i},{body.position.z:F3},{speed:F3},{traction:F3},{contacts},{travel:F4},{gear},{rpm:F1},{torque:F1},{us:F2}"));
    }
   }
  }finally{Physics.simulationMode=saved;vehicleB=old;testing=false;}
 }
}
