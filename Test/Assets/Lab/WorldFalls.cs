using UnityEngine;
public partial class Lab
{
    // Twin fans follow the same triangulated ledges as the land. The lip submerges
    // at the foot and the final shelf is lost under scree. No fluid solver here.
    void Cataract(Sector c,int start)
    {
        var falls=new Faces(3);
        var foam=Paint("Cataract",new Color(.61f,.832f,.82f),.53f);
        int first=Mathf.Repeat(start,640)==80?68:0;
        int last=first>0?80:30;
        for(int j=-6;j<=6;j++){
            float dx=j*.87f;
            Vector3 Point(float k,float side){
                float z=start+k;
                float t=(first>0?k-80:k);
                float x=51+(dx+side)*(1.27f-t*.016f)+.73f*Mathf.Sin(t*.29f);
                float floor=c.Ground(x,Mathf.Clamp(z,start+.001f,start+79.999f),out _);
                float y=floor+.31f+.07f*Mathf.Sin(j*3.13f+t*.71f);
                return new Vector3(x,y,z);
            }
            for(int k=first;k<last;k++){
                if(j==0&&k>4&&k<27)continue;
                var a=Point(k,-.51f);var b=Point(k+1,-.51f);
                var d=Point(k+1,.51f);var e=Point(k,.51f);
                int mat=Mathf.Abs((j*7+k/3)%5);
                falls.Quad(a,b,d,e,mat==0?0:mat<4?1:2);
            }
        }
        WorldMesh(c,"Lace falls",falls.Mesh(),new[]{water,foam,ice},false);
    }
    void Ripples(Sector c,int start)
    {
        if(Mathf.Repeat(start,640)>240)return;
        var ripples=new Faces(3);
        var rng=new System.Random(unchecked(seed*177+start));
        float Roll()=>(float)rng.NextDouble();
        var glint=Paint("Reflected sky",new Color(.27f,.578f,.61f),.66f);
        var crest=Paint("Wash",new Color(.524f,.748f,.732f),.55f);
        var dark=Paint("Eddy",new Color(.078f,.363f,.385f),.87f);
        // Short wind streaks with extra pale wavelets in the shallows.
        for(int j=0;j<465;j++){
            float x=Roll()*210-105,z=start+.25f+Roll()*79.5f;
            float h=c.Ground(x,z,out _);
            if(h>0||h< -50)continue;
            float length=.43f+1.44f*Roll();
            var a=new Vector3(x-length*.5f,.05f+Roll()*.02f,z);
            var b=a+new Vector3(length,.002f,.15f);
            var w=new Vector3(.32f,.008f,.038f+.092f*Roll());
            ripples.Quad(a,a+w,b+w*.47f,b,h>-.75f?1:j%3==1?0:2);
        }
        if(Mathf.Repeat(start,640)==80){
            // Scatter larger shoreline groups at the mouths of minor gullies.
            for(int j=0;j<22;j++){
                float x=12+Roll()*79;
                if(j%3==0)x*=-1;
                for(int k=0;k<12;k++){
                    float z=start+77-k*2.3f;
                    float y=c.Ground(x,z,out _);
                    if(y>.95f||y< -3.7f||Mathf.Abs(RoadX(z)-x)<9)continue;
                    var bank=Model("rock",c.root);
                    bank.transform.position=new Vector3(x,y-.3f,z);
                    bank.transform.localScale=new Vector3(1.6f+Roll()*2,1.2f+2*Roll(),1.5f+Roll());
                    bank.transform.rotation=Quaternion.Euler(0,Roll()*360,Roll()*27);
                    break;
                }
            }
        }
        if(ripples.Count>0)WorldMesh(c,"Wind streaks",ripples.Mesh(),new[]{glint,crest,dark},false);
    }
}
