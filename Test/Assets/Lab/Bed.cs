using UnityEngine;

public partial class Lab {
 // Local 32 m instrumented tyre bed. Static deck remains the minimum elevation.
 Mesh testBed;
 GameObject bedObject;
 float bedTime,maxGroove;
 Vector3[] bedPoints=new Vector3[1024];
 string bedSurface;
 void UpdateBed(){
  if((surface!="mud"&&surface!="snow"&&surface!="water")||Mathf.Abs(car.position.z-36)>200){
   if(bedObject)bedObject.SetActive(false);
   return;
  }
  if(!testBed){
   bedObject=new GameObject("P05 instrumented crossing",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));
   testBed=new Mesh{name="Local surface"};testBed.MarkDynamic();
   var indices=new int[31*31*6];int n=0;
   for(int y=0;y<31;y++)for(int x=0;x<31;x++){
    int a=x+y*32;
    indices[n++]=a;indices[n++]=a+32;indices[n++]=a+33;
    indices[n++]=a+33;indices[n++]=a+1;indices[n++]=a;
   }
   testBed.vertices=bedPoints;testBed.triangles=indices;
   bedObject.GetComponent<MeshFilter>().sharedMesh=testBed;
  }
  bedTime-=Time.deltaTime;
  if(bedObject.activeSelf&&bedTime>0&&bedSurface==surface)return;
  bedSurface=surface;bedTime=.12f;
  bool ford=surface=="water";bedObject.SetActive(true);
  bedObject.GetComponent<MeshRenderer>().sharedMaterial=ford?water:surface=="snow"?ice:Paint("Clay",new Color(.315f,.2f,.106f),.65f);
  for(int row=0;row<32;row++){
   float z=20+row,ramp=Mathf.Clamp01(Mathf.Min(row,31-row)*.33f);
   for(int x=0;x<32;x++){
    int k=x+row*32;
    float depth=ford?0:Mathf.Min(.11f,cells[k].z*.2f)*ramp;
    maxGroove=Mathf.Max(depth,maxGroove);
    bedPoints[k]=new Vector3(RoadX(z)+(x-16)*.26f,RoadY(z)+.013f+(.13f*ramp)-depth,z);
   }
  }
  testBed.vertices=bedPoints;testBed.RecalculateNormals();testBed.RecalculateBounds();
  var collider=bedObject.GetComponent<MeshCollider>();collider.enabled=!ford;
  if(!ford)collider.sharedMesh=testBed;
 }
}
