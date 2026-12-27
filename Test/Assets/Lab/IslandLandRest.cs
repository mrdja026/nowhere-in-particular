using UnityEngine;
using UnityEngine.Rendering;

public partial class Lab
{
    void FernRest(Sector c)
    {
        // Leave an open walking path between the turnout and falls.
        float z=495,x=RoadX(z)+35;
        var p=new Vector3(x,c.Ground(x,z,out _),z);
        var yaw=Quaternion.LookRotation(Vector3.ProjectOnPlane(IslandSite("lip")-p,Vector3.up));
        var bench=new GameObject("Timber rest").transform;
        bench.SetParent(c.root,false);bench.SetPositionAndRotation(p,yaw);
        var wood=Paint("Oxide slats",new Color(.53f,.227f,.104f),.25f);
        wood.SetTexture("_BaseColorMap",Grain('w'));
        for(int side=-1;side<=1;side+=2){
            float t=side*.726f;
            Box("Steel foot",bench,new Vector3(t,.174f,0),new Vector3(.084f,.438f,.433f),iron,true);
            Box("Backstay",bench,new Vector3(t,.624f,-.217f),new Vector3(.055f,.686f,.06f),iron,true)
                .transform.localEulerAngles=Vector3.left*11;
            Box("Plinth",bench,new Vector3(t,.022f,0),new Vector3(.285f,.092f,.64f),stone);
        }
        for(int i=0;i<3;i++){
            Box("Larch",bench,new Vector3(0,.443f,.156f*(i-1)),new Vector3(2,.083f,.135f),wood,true);
            Box("Larch",bench,new Vector3(0,.641f+.134f*i,-.176f-.024f*i),new Vector3(2,.119f,.05f),wood,true)
                .transform.localEulerAngles=Vector3.left*11;
            for(int side=-1;side<=1;side+=2)
                Disc("Rivet",bench,new Vector3(.726f*side,.641f+.134f*i,-.147f-.024f*i),.026f,.015f,iron,Vector3.right*79);
        }
        // Broken slip faces frame either side of the channel. Use only
        // exposed terrain, keeping the actual plunge pool clear.
        var shore=new System.Collections.Generic.List<Matrix4x4>();
        for(int side=-1;side<=1;side+=2)
        for(int j=0;j<28;j++){
            float px=93+side*(12.6f+.46f*j+1.24f*Mathf.Cos(j*1.33f));
            float pz=516+1.92f*(j%11)+1.1f*Mathf.Cos(j*3);
            float h=c.Ground(px,pz,out _);
            if(h< -1.47f||h>24)continue;
            float size=.93f+Mathf.Abs(Mathf.Sin(7.52f*j))*1.84f;
            var scale=new Vector3(size,size*1.27f,size*.89f);
            var rot=Quaternion.Euler(j%16,23*j,side*11);
            shore.Add(Matrix4x4.TRS(new Vector3(px,h-size*.41f,pz),rot,scale));
        }
        c.bank=shore.ToArray();
    }

    readonly Matrix4x4[] fernSplashes=new Matrix4x4[248];
    Mesh fernSpray;
    void FernSpray(float t)
    {
        if(IsAtlas){
            if((cam.transform.position-atlas.pool).sqrMagnitude>180*180)return;
        }else if(!sectors.ContainsKey(6)||(cam.transform.position-new Vector3(93,5,522)).sqrMagnitude>156*156)return;
        if(!fernSpray){
            var f=new Faces(1);
            for(int j=0;j<4;j++){
                var a=Quaternion.Euler(0,j*90,0)*Vector3.right;
                var b=Quaternion.Euler(0,(j+1)*90,0)*Vector3.right;
                f.Tri(a,b,Vector3.up,0);f.Tri(b,a,Vector3.down,0);
            }
            fernSpray=f.Mesh();
        }
        for(int j=0;j<fernSplashes.Length;j++){
            bool upper=j<93;
            float w=Mathf.Repeat(t*(.7f+j%19*.026f)+j*.618f,1);
            float rise=4*w*(1-w);
            float px=93+(upper?7.36f:10.53f)*Mathf.Sin(j*2.4f)+w*Mathf.Sin(j);
            float py=(upper?7.32f:.17f)+rise*(.6f+.071f*(j%23));
            float pz=(upper?535.5f:522.8f)-w*(2.3f+j%7*.21f);
            float r=(.056f+j%9*.012f)*(1-.74f*w);
            Vector3 pos=IsAtlas?atlas.pool+atlas.drain*(34-4*w+Mathf.Sin(j*13))+
                Vector3.Cross(Vector3.up,atlas.drain)*(px-93)+Vector3.up*(.21f+rise*(.48f+.085f*(j%23))):new Vector3(px,py,pz);
            fernSplashes[j]=Matrix4x4.TRS(pos,Quaternion.identity,new Vector3(r,r*1.65f,r));
        }
        var rp=new RenderParams(fernFoam){shadowCastingMode=ShadowCastingMode.Off};
        Graphics.RenderMeshInstanced(rp,fernSpray,0,fernSplashes);
    }
}
