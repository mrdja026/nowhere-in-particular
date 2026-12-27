using UnityEngine;

public partial class Lab
{
    public void Landmark(string kind,Vector3 p)=>WorldLandmark(kind,p,archipelago);
    void WorldLandmark(string kind,Vector3 p,Transform parent)
    {
        var house=Model("cabin",parent);
        house.transform.position=p;
        house.transform.rotation=Quaternion.Euler(0,-90,0);
        house.name=kind;
        house.AddComponent<MeshCollider>().sharedMesh=house.GetComponent<MeshFilter>().sharedMesh;
        Box("Plinth",house.transform,new Vector3(0,-.42f,0),new Vector3(7.1f,.8f,5.1f),stone,true);
        Box("Porch",house.transform,new Vector3(0,-.26f,3),new Vector3(4,.38f,1.2f),gravel,true);
        if(kind!="station")return;
        var red=Paint("Garnet",new Color(.68f,.168f,.087f));
        Box("Canopy",house.transform,new Vector3(0,3,4.5f),new Vector3(6,.27f,4.2f),red,true);
        for(int i=-1;i<=1;i+=2){
            Box("Column",house.transform,new Vector3(2.7f*i,1.4f,5),new Vector3(.15f,3,.15f),iron,true);
            Box("Pump",house.transform,new Vector3(1.9f*i,.66f,5),new Vector3(.8f,1.54f,.47f),red,true);
            Box("Dial",house.transform,new Vector3(1.9f*i,1.18f,5.25f),new Vector3(.63f,.33f,.04f),whiteLine);
        }
    }
    void Civil(Sector c,int start)
    {
        var tunnelLamp=IsIsland?Paint("Portal sodium",new Color(.99f,.623f,.28f)):yellowLine;
        if(IsIsland)tunnelLamp.SetColor("_EmissiveColor",new Color(2880,1470,516));
        var paving=new Faces(1);
        var marks=new Faces(3);
        float local=Mathf.Repeat(start,640);
        if(!IsIsland&&(local==80||local==160))Cataract(c,start);
        if((!IsIsland&&local==0)||local==320){
            int z=start+(local==0?16:48);
            WorldLandmark(local==0?"cabin":"station",new Vector3(RoadX(z)+14,RoadY(z)-.09f,z),c.root);
        }
        for(int j=0;j<80;j+=2){
            float z=start+j,u=local+j;
            Vector3 a=new Vector3(RoadX(z),RoadY(z),z),b=new Vector3(RoadX(z+2),RoadY(z+2),z+2);
            void Strip(Faces f,float from,float to,float height,int mat)
            {
                var l=new Vector3(from,height,0);
                var r=new Vector3(to,height,0);
                f.Quad(a+l,b+l,b+r,a+r,mat);
            }
            Strip(paving,-4.2f,4.2f,0,0);
            if(j%8==0||j%8==2)Strip(marks,-.07f,.07f,.015f,0);
            Strip(marks,-3.84f,-3.72f,.016f,1);
            if(u<400||u>=560||Branch(z)>8)Strip(marks,3.72f,3.84f,.016f,1);
            if(u>=400&&u<560){
                // The spur tapers into the right lane at each end. Never place coplanar road surfaces.
                float l=Branch(z),r=Branch(z+2);
                marks.Quad(a+Vector3.right*Mathf.Max(4.196f,l-3),b+Vector3.right*Mathf.Max(4.196f,r-3),
                    b+Vector3.right*Mathf.Max(4.2f,r+4.2f),a+Vector3.right*Mathf.Max(4.2f,l+4.2f),2);
            }
            if(j%8!=0)continue;
            Vector3 end=new Vector3(RoadX(z+8),RoadY(z+8),z+8);
            var centre=Vector3.Lerp(a,end,.5f);
            var rot=Quaternion.LookRotation(end-a);
            float length=Vector3.Distance(a,end);
            void Beam(string name,float x,float y,float width,float height,Material m,bool solid=true)
            {
                var box=Box(name,c.root,centre+rot*new Vector3(x,y,0),new Vector3(width,height,length+.05f),m,solid);
                box.transform.rotation=rot;
            }
            if(u>=80&&u<152){
                Beam("Slab",0,-.49f,8.47f,.78f,stone);
                if(j%24==8)Box("Pier",c.root,centre-Vector3.up*9,new Vector3(6.1f,17,1.5f),stone,true).transform.rotation=rot;
                for(int side=-1;side<=1;side+=2){
                    Beam("Rail",4*side,.92f,.12f,.16f,iron);
                    Beam("Curb",4*side,.1f,.27f,.31f,stone);
                    for(int k=-3;k<=3;k+=2)
                        Box("Baluster",c.root,centre+rot*new Vector3(side*4,.45f,k),new Vector3(.11f,.94f,.12f),iron,false).transform.rotation=rot;
                }
            }
            else if(u>=240&&u<312){
                Beam("Bore",-5,2,1.45f,9,stone);
                Beam("Bore",5,2,1.45f,9,stone);
                Beam("Crown",0,6.1f,12,1.78f,stone);
                Beam("Liner",-4.1f,.55f,.35f,1.22f,gravel);
                Beam("Liner",4.1f,.55f,.35f,1.22f,gravel);
                for(int side=-1;side<=1;side+=2){
                    var q=Box("Haunch",c.root,centre+rot*new Vector3(4*side,5,0),new Vector3(1.6f,1.6f,length+.11f),stone,true);
                    q.transform.rotation=rot*Quaternion.Euler(0,0,45);
                    Box("Lamp",c.root,centre+rot*new Vector3(2.7f*side,5.14f,0),new Vector3(.23f,.17f,2.45f),tunnelLamp).transform.rotation=rot;
                }
                for(int flank=-1;flank<=1;flank+=2){
                    if(IsIsland)continue;
                    var outcrop=Model("rock",c.root);
                    outcrop.transform.position=centre+rot*new Vector3(12*flank,1,0);
                    outcrop.transform.localScale=new Vector3(5,13+Mathf.Cos(z)*2,7);
                }
                if(IsIsland)continue;
                var boulder=Model("rock",c.root);
                boulder.transform.position=centre+Vector3.up*(9+1.18f*Mathf.Sin(j*.5f));
                boulder.transform.localScale=new Vector3(9,5+2*Mathf.Sin(j*.5f),6);
            }
            else if(j%24==0){
                for(int side=-1;side<=1;side+=2){
                    if(side==1&&u>=390&&u<=570)continue;
                    Box("Guide",c.root,a+new Vector3(4.82f*side,.16f,0),new Vector3(.1f,1.25f,.12f),whiteLine);
                    Box("Stud",c.root,a+new Vector3(4.82f*side,.63f,-.07f),new Vector3(.106f,.16f,.02f),yellowLine);
                }
            }
        }
        c.deck=WorldMesh(c,"Road",paving.Mesh(),new[]{asphalt},true).GetComponent<MeshCollider>();
        WorldMesh(c,"Paint and spur",marks.Mesh(),new[]{yellowLine,whiteLine,gravel},local==400||local==480);
    }
}
