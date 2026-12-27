using System.Collections.Generic;
using UnityEngine;

public partial class Lab
{
    // The island is shorter than one kilometre. Preload its finite strips once
    // and retain exact road and grade queries for physics, walking and replays.
    static float EaseFern(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
    float FernX(float z)
    {
        float p=island.phase;
        return 7.7f*(Mathf.Sin(.015f*z+p)-Mathf.Sin(p))
             + 6.4f*(Mathf.Sin(.029f*z-p)+Mathf.Sin(p));
    }
    float FernY(float z)
    {
        float wave=0.81f*Mathf.Sin(z*.032f+island.phase);
        float high=7.75f*EaseFern(137,286,z)*EaseFern(425,293,z);
        return 5.2f+high+wave*EaseFern(24,84,Mathf.Abs(z-470))-2.15f*EaseFern(388,465,z);
    }
    public Vector3 IslandSite(string name)
    {
        if(name=="lip")return new Vector3(93,32,548);
        float z=name switch {
            "coast"=>64,"bridge"=>116,"tunnel"=>276,"station"=>368,"fork"=>390,
            "hut" or "cabin" or "building"=>470,"lake"=>486,"falls"=>498,"end"=>628,_=>0
        };
        bool spur=name=="hut"||name=="cabin"||name=="building"||name=="lake"||name=="falls";
        float x=RoadX(z)+(spur?Branch(z):0);
        return new Vector3(x+(name=="hut"?14:0),RoadY(z)-(name=="hut"?.145f:0),z);
    }
    float FernGround(float x,float z)
    {
        float phase=island.offset;
        float n=Mathf.PerlinNoise(x*.011f+phase,z*.011f+11);
        float f=Mathf.PerlinNoise(x*.044f+13,z*.044f+phase);
        float rough=Mathf.PerlinNoise(x*.094f+phase,z*.084f);
        float ax=Mathf.Abs(x);
        float shape=1-Mathf.Abs(n-.52f)*1.69f;
        float crags=Mathf.Abs(Mathf.PerlinNoise(x*.028f+.25f*rough,z*.031f+phase)-.49f);
        float foothill=EaseFern(6,105,ax);
        float highlands=EaseFern(199,41,Mathf.Abs(z-280))+.7f*EaseFern(160,60,Mathf.Abs(z-626));
        float h=3+9*(n-.25f)+4*(f-.45f)+2*rough+
            foothill*(6+14*n+highlands*(14+76*shape+23*f-28*crags))*EaseFern(324,183,ax);
        h+=foothill*(2+8*highlands)*(rough-.58f)+12*foothill*Mathf.Max(.38f,highlands)*(f-.46f);
        h+=.91f*Mathf.Sin(.66f*h+.89f*rough);
        // Arcuate coast, rising crags and two coves. The bridge spans
        // a western tidal arm which ends before reaching the eastern sea.
        float ellipse=x*x/(303*303f)+(z-320)*(z-320)/(508*508f);
        h=Mathf.Lerp(h,-13,EaseFern(.66f,1.02f,ellipse+.29f*(.51f-n)));
        if(ellipse>1.21f)return -13;
        float coast=EaseFern(270,99,Mathf.Abs(z-44)+37*(n-.48f))*EaseFern(-6,-23,x+11*f);
        h=Mathf.Lerp(h,-6,coast);
        float inlet=Mathf.Abs(z-116-7*Mathf.Sin(.044f*x)-5*(f-.55f));
        h=Mathf.Lerp(h,-6,EaseFern(55,18,inlet)*EaseFern(83,31,x));
        // Lake between the gravel loop and the ledge. Bounded spillway
        // shares the same height samples used by the visible waterfall.
        float lake=(x-104)*(x-104)/(58f*58)+(z-478)*(z-478)/(66f*66);
        h=Mathf.Lerp(h,-5,EaseFern(1.68f,.81f,lake+.29f*(f-.42f)));
        float pool=EaseFern(34,53,x)*EaseFern(165,125,x)*EaseFern(439,478,z)*EaseFern(535,518,z);
        h=Mathf.Lerp(h,-3.4f+rough,pool);
        float rockWall=EaseFern(46,16,Mathf.Abs(x-93))*EaseFern(519,544,z+4*(rough-.4f))*EaseFern(613,572,z);
        h=Mathf.Lerp(h,35+15*(f-.55f)+7*rough,rockWall);
        float stream=EaseFern(18,10,Mathf.Abs(x-93))*EaseFern(503,516,z)*EaseFern(580,563,z);
        float run=-3+8*EaseFern(516,528,z)+2*EaseFern(528,536,z)+24*EaseFern(536,547,z)+.044f*(z-536);
        h=Mathf.Lerp(h,run,stream);
        // Carve a varying cross section with level pads at the station
        // and hut. Always leave a clear apron below the whole road deck.
        float dx=x-RoadX(z);
        float road=RoadY(z);
        float shoulder=5.5f+3*EaseFern(54,36,Mathf.Abs(z-276));
        shoulder+=5*EaseFern(16,9,Mathf.Min(Mathf.Abs(z),Mathf.Abs(z-640)));
        float excess=Mathf.Abs(dx)-shoulder;
        if(dx>0){
            float pads=Mathf.Max(16*EaseFern(21,8,Mathf.Abs(z-368)),36*EaseFern(110,72,Mathf.Abs(z-480)));
            excess-=Mathf.Max(pads,46*EaseFern(22,10,Mathf.Abs(z-470)));
        }
        float flat=road-.115f-.06f*EaseFern(4.3f,5.4f,Mathf.Abs(dx));
        float bridge=EaseFern(39,31,Mathf.Abs(z-116));
        float cut=Mathf.Lerp(flat,Mathf.Min(h,flat),bridge);
        float blend=EaseFern(0,14,excess)*EaseFern(5.4f,6.8f,Mathf.Abs(dx));
        float gap=Mathf.Max(-z,z-640);
        return Mathf.Lerp(cut,h,Mathf.Max(blend,EaseFern(9,34,gap)));
    }

    static float[] FirProfile()
    {
        var d=new List<float>{0,4.2f,5.5f,7,9};
        for(int x=11;x<68;x+=2)d.Add(x);
        for(int x=68;x<176;x+=3)d.Add(x);
        for(int x=176;x<=344;x+=6)d.Add(x);
        return d.ToArray();
    }
    static readonly float[] firProfile=FirProfile();

    void FernRelief(Sector c,int start)
    {
        int n=firProfile.Length*2-1;
        c.fernProfile=firProfile;c.origin=start;c.heights=new float[21,n];
        var pos=new Vector3[21*n];var uv=new Vector2[pos.Length];
        var sub=new List<int>[5];
        for(int i=0;i<sub.Length;i++)sub[i]=new List<int>();
        for(int j=0;j<=20;j++){
            float z=start+4*j;
            float center=c.rowCenters[j]=RoadX(z);
            for(int k=0;k<n;k++){
                int col=k-firProfile.Length+1;
                float dx=Mathf.Sign(col)*firProfile[Mathf.Abs(col)];
                float x=center+dx,y=TerrainY(x,z);
                c.heights[j,k]=y;
                int v=k+j*n;
                pos[v]=new Vector3(x,y,z);
                uv[v]=new Vector2(x*.213f+.037f*y,z*.203f+.127f*y);
                if(k==0||j==0)continue;
                float slope=Mathf.Max(Mathf.Abs(y-pos[v-n].y)*.25f,
                    Mathf.Abs(y-pos[v-1].y)/(x-pos[v-1].x));
                float border=Mathf.Abs(.5f*(pos[v-1].x+x)-center);
                float noise=Mathf.PerlinNoise(x*.038f,z*.047f);
                int mat=y>115+noise*23?4:
                    slope>1.04f||y>71+noise*17?3:
                    y<.75f||border<5.5f&&z>=0&&z<=644?2:
                    noise>.49f?0:1;
                var t=sub[mat];
                t.Add(v-n-1);t.Add(v-1);t.Add(v);
                t.Add(v);t.Add(v-n);t.Add(v-n-1);
            }
        }
        var mesh=new Mesh{name="Hearth / continuous banks",vertices=pos,uv=uv,subMeshCount=5};
        for(int i=0;i<sub.Length;i++)mesh.SetTriangles(sub[i],i,false);
        mesh.RecalculateBounds();mesh.RecalculateNormals();mesh.RecalculateTangents();
        WorldMesh(c,"Ridges",mesh,new[]{turf,moss,gravel,stone,ice},true);
    }
}
