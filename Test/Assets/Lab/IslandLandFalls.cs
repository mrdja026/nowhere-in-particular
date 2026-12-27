using UnityEngine;
using UnityEngine.Rendering;

public partial class Lab
{
    void FernDetail(Sector c,int i)
    {
        if(i==0){
            var span=new Faces(1);
            span.Quad(new Vector3(-1370,0,-1060),new Vector3(-1370,0,1720),
                      new Vector3(1370,0,1720),new Vector3(1370,0,-1060),0);
            var sea=span.Mesh();
            var p=sea.vertices;
            var uv=new Vector2[p.Length];
            for(int j=0;j<p.Length;j++)uv[j]=new Vector2(p[j].x*.036f,p[j].z*.074f);
            sea.uv=uv;sea.RecalculateTangents();
            WorldMesh(c,"Tidal water",sea,new[]{fernWater},false).GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        }
        if(i==5)FernHut(c);
        if(i==6)FernRest(c);
        if(i==0||i==7)FernTurn(c,i==7);
        if(i==6||i==7)FernFall(c,i);
        if(i>=0&&i<8)FernRoadside(c,i);
        if(i>=-2&&i<10)FernWaves(c,i);
    }

    void FernHut(Sector c)
    {
        var p=IslandSite("hut");
        WorldLandmark("Fern lodge",p,c.root);
        var brass=Paint("Lantern brass",new Color(.65f,.462f,.26f),.63f,.72f);
        var lamp=Paint("Mantle",new Color(.99f,.761f,.512f),.43f);
        lamp.SetColor("_EmissiveColor",new Color(2740,1510,613));
        var roof=p+new Vector3(.19f,2.44f,.56f);
        Disc("Pendant",c.root,roof,.24f,.3f,lamp,Vector3.zero);
        Disc("Reflector",c.root,roof+Vector3.up*.18f,.51f,.061f,brass,Vector3.zero);
        Disc("Chain",c.root,roof+Vector3.up*.92f,.023f,1.48f,iron,Vector3.zero);
        var lightObject=new GameObject("Window light");
        lightObject.transform.SetParent(c.root,false);
        lightObject.transform.position=roof-Vector3.up*.23f;
        var bulb=lightObject.AddComponent<Light>();bulb.type=LightType.Point;
        lightObject.AddComponent<UnityEngine.Rendering.HighDefinition.HDAdditionalLightData>();
        bulb.color=new Color(1,.667f,.405f);
        bulb.range=4.73f;bulb.intensity=820;bulb.shadows=LightShadows.None;
        // Packed bags, field notebook and folded blanket leave the central
        // 1.35 metre route between the threshold and hearth unobstructed.
        var log=Paint("Birch",new Color(.563f,.42f,.25f));log.SetTexture("_BaseColorMap",Grain('w'));
        var wool=Paint("Fjord wool",new Color(.17f,.375f,.384f));
        wool.SetTexture("_BaseColorMap",Grain('f'));
        Box("Duffel",c.root,p+new Vector3(.37f,.35f,-2.8f),new Vector3(1.1f,.62f,.55f),wool,true);
        Box("Folded quilt",c.root,p+new Vector3(.37f,.706f,-2.8f),new Vector3(.89f,.104f,.49f),yellowLine);
        Box("Pages",c.root,p+new Vector3(1.55f,.823f,-1.72f),new Vector3(.235f,.043f,.357f),whiteLine)
           .transform.localEulerAngles=new Vector3(0,31,0);
        Disc("Tin cup",c.root,p+new Vector3(1.45f,.864f,-1.36f),.114f,.123f,brass,Vector3.zero);
        for(int j=0;j<5;j++){
            var r=p+new Vector3(-3.16f,.02f,j*.34f+1.3f);
            Disc("Split birch",c.root,r+Vector3.up*.17f,.29f,.75f,log,Vector3.forward*90);
            if(j<4)Disc("Split birch",c.root,r+new Vector3(0,.42f,.17f),.29f,.75f,log,Vector3.forward*90);
        }
    }

    void FernTurn(Sector c,bool end)
    {
        float z=end?640:0;
        var panel=new Faces(1);
        Vector3 Point(float t,float fraction){
            float u=z+(end?1:-1)*Mathf.Cos(t)*8.35f*fraction;
            return new Vector3(RoadX(u)+Mathf.Sin(t)*8.7f*fraction,RoadY(u),u);
        }
        for(int j=0;j<20;j++){
            float a=(j-10)*Mathf.PI/20,b=(j-9)*Mathf.PI/20;
            if(!end)(a,b)=(b,a);
            panel.Tri(Point(a,0),Point(a,1),Point(b,1),0);
        }
        WorldMesh(c,"Turning head",panel.Mesh(),new[]{gravel},true);
    }

    void FernWaves(Sector c,int i)
    {
        var waves=new Faces(3);
        var rng=new System.Random(unchecked(2143*seed+i*57));
        float Next()=>(float)rng.NextDouble();
        for(int k=0;k<1300;k++){
            float z=80*(i+Next()),x=-232+Next()*390;
            float y=c.Ground(x,z,out _);
            if(y>0||y< -7.5f)continue;
            float w=.06f+Next()*.19f;
            var p=new Vector3(x,.038f+Next()*.018f,z);
            var a=new Vector3(.5f+Next()*2.86f,0,.19f);
            var b=new Vector3(.3f,.013f,w);
            waves.Quad(p,p+b,p+a+b*.27f,p+a,y>-.94f?0:k%3==0?1:2);
        }
        // Extract water level from the actual triangulated banks so
        // shoreline foam hugs the bottom of the crags independently of seed.
        int n=c.heights.GetLength(1);
        Vector3 Point(int j,int k){
            int col=k-(n-1)/2;
            return new Vector3(c.rowCenters[j]+Mathf.Sign(col)*firProfile[Mathf.Abs(col)],c.heights[j,k],80*i+j*4);
        }
        void Wash(Vector3 a,Vector3 b,Vector3 d){
            if((a.y>=0)==(b.y>=0)&&(a.y>=0)==(d.y>=0))return;
            if((a.y>=0)==(b.y>=0))(a,d)=(d,a);
            else if((a.y>=0)==(d.y>=0))(a,b)=(b,a);
            var s=Vector3.Lerp(a,b,Mathf.InverseLerp(a.y,b.y,0))+Vector3.up*.063f;
            var t=Vector3.Lerp(a,d,Mathf.InverseLerp(a.y,d.y,0))+Vector3.up*.063f;
            Vector3 normal=Vector3.Cross(t-s,Vector3.up).normalized;
            bool invert=(Vector3.Dot(normal,a-s)>0)==(a.y>0);
            if(invert)normal=-normal;
            if(Next()<.19f)return;
            if(Vector3.Cross(t-s,normal).y<0)(s,t)=(t,s);
            waves.Quad(s,t,t+normal*.18f,s+normal*(.19f+.47f*Next()),0);
        }
        for(int j=0;j<20;j++)for(int k=0;k<n-1;k++){
            var a=Point(j,k);var b=Point(j+1,k);var d=Point(j+1,k+1);var e=Point(j,k+1);
            Wash(a,b,d);Wash(d,e,a);
        }
        if(waves.Count==0)return;
        var sunlit=Paint("Rippling sky",new Color(.26f,.603f,.627f),.66f);
        var eddy=Paint("Deep current",new Color(.118f,.421f,.477f),.81f);
        WorldMesh(c,"Tide line",waves.Mesh(),new[]{fernFoam,sunlit,eddy},false)
          .GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
    }

    void FernFall(Sector c,int i)
    {
        var apron=new Faces(3);
        int first=i==6?519:560,last=i==6?560:571;
        Vector3 Shelf(float j,float z,float rise){
            float width=.56f+.19f*EaseFern(546,522,z);
            float x=93+j*width+.74f*Mathf.Sin(.22f*z)+.18f*Mathf.Sin(.49f*j+.32f*z);
            float y=c.Ground(x,z,out _)+rise+.112f*Mathf.Sin(j*.67f+z*.32f)+.058f*Mathf.Sin(j*1.51f-z*.47f);
            if(z>=536&&z<=548){
                float drop=(548-z)/12;
                float arc=32.18f-24.4f*drop*drop;
                float roll=.21f*Mathf.Sin(j*.49f+z*.51f)+.27f*Mathf.Cos(j*.78f);
                y=Mathf.Max(y,arc+roll);
            }
            return new Vector3(x,y,z);
        }
        for(int j=-14;j<14;j++){
            for(int z=first;z<last;z++){
                if((j==-4||j==7)&&z<546&&z>526)continue;
                float crown=.64f;
                var a=Shelf(j,z,crown);var b=Shelf(j,z+1,crown);
                var d=Shelf(j+1,z+1,crown);var e=Shelf(j+1,z,crown);
                apron.Quad(a,b,d,e,z>550||z<=521?1:0);
                // Rolling threads over the crest break up the broad sheet.
                if(j%2!=0&&z<549){
                    var lift=Vector3.up*.107f-Vector3.forward*(.126f+.11f*Mathf.Cos(j*1.68f));
                    float swell=.42f+.34f*Mathf.Sin(j*1.37f+z*.57f);
                    apron.Quad(a+lift,b+lift,Vector3.Lerp(b,d,swell)+lift,Vector3.Lerp(a,e,swell)+lift,2);
                }
            }
        }
        if(i==6){
            for(int k=0;k<220;k++){
                float x=93+9.42f*Mathf.Sin(k*2.4f),z=521-7.4f*Mathf.Sin(k*.165f);
                var a=new Vector3(x,.11f+.09f*Mathf.Sin(k),z);
                a.y+=.62f*EaseFern(518,522,z)*Mathf.Abs(Mathf.Sin(k*.84f));
                var b=a+Vector3.forward*(.31f+.15f*Mathf.Sin(k));
                apron.Quad(a,b,b+Vector3.right*1.25f,a+Vector3.right*.78f,2);
            }
        }
        var sheet=apron.Mesh();var p=sheet.vertices;var uv=new Vector2[p.Length];
        for(int k=0;k<p.Length;k++)uv[k]=new Vector2(p[k].x*.29f+.031f*Mathf.Sin(p[k].z*1.2f),p[k].y*.098f+p[k].z*.066f);
        sheet.uv=uv;sheet.RecalculateTangents();
        WorldMesh(c,"Twin ravine",sheet,new[]{fernFalls,fernWater,fernFoam},false);
    }

    void FernRoadside(Sector c,int i)
    {
        var bluffs=new System.Collections.Generic.List<Matrix4x4>();
        var wood=Paint("Oiled oak",new Color(.45f,.308f,.19f),.26f);
        wood.SetTexture("_BaseColorMap",Grain('w'));
        var enamel=Paint("Weathered ivory",new Color(.803f,.762f,.623f),.25f);
        for(int j=0;j<80;j+=8){
            int z=80*i+j;
            var a=new Vector3(RoadX(z),RoadY(z),z);
            var b=new Vector3(RoadX(z+8),RoadY(z+8),z+8);
            var q=Quaternion.LookRotation(b-a);
            if(z<80||z>=152&&z<200||z>=576&&z<632){
                var center=(a+b)*.5f-Vector3.right*4.63f;
                for(int k=-3;k<4;k+=2){
                    var p=center+q*new Vector3(0,.21f,k);
                    Box("Kingpost",c.root,p,new Vector3(.175f,1.23f,.165f),wood,true).transform.rotation=q;
                }
                var rail=Box("Crash rail",c.root,center+Vector3.up*.54f,new Vector3(.123f,.217f,(b-a).magnitude+.045f),iron,true);
                rail.transform.rotation=q;
                Box("Reflector",c.root,center+Vector3.up*.66f,new Vector3(.15f,.122f,.158f),enamel).transform.rotation=q;
            }
            if(z>=240&&z<312){
                var center=(a+b)*.5f;
                for(int side=-1;side<=1;side+=2){
                    // The rock bounds stay outside the bore in the same
                    // local frame as the liner. No world-axis or yaw drift.
                    Vector3 p=center+q*new Vector3(side*14,5,0);
                    bluffs.Add(Matrix4x4.TRS(p,q,new Vector3(5.94f,13+5*Mathf.Sin(z),7)));
                }
                bluffs.Add(Matrix4x4.TRS(center+q*(Vector3.up*12.36f),q,new Vector3(8.4f,7.35f+2*Mathf.Cos(z),7)));
                if(z==240||z==304){
                    var lintel=center+q*(Vector3.forward*(z==240?-4.15f:4.15f));
                    for(int side=-1;side<=1;side+=2){
                        Box("Portal",c.root,lintel+q*new Vector3(side*5.1f,3,0),new Vector3(2,7,.9f),stone,true).transform.rotation=q;
                        for(int n=0;n<5;n++)
                            Box("Marker",c.root,lintel+q*new Vector3(side*4.47f,.42f+n*.49f,z==240?-.49f:.49f),
                                new Vector3(.46f,.183f,.084f),yellowLine).transform.rotation=q*Quaternion.Euler(0,0,-33*side);
                    }
                    Box("Portal cap",c.root,lintel+Vector3.up*5.83f,new Vector3(12.51f,1.31f,1.3f),stone,true).transform.rotation=q;
                }
            }
        }
        c.bluffs=bluffs.ToArray();
    }
}
