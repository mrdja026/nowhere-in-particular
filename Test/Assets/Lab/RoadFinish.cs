using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// Alder can be restricted to the pilot road. The old assemblies use exactly
// the same alignment. All lengths here and in the layer UVs are metres.
public partial class Lab
{
    public bool RoadMapsReady {get; private set;}
    public int RoadScatterCount {get; private set;}
    static Material packedLane,highLane,chipSeal,oldWhite,oldYellow;
    static Mesh looseStone;
    float lastRoadRain=-1,lastRoadSnow=-1;
    const string ScanPath="Cutbank/";

    // A cyclic field roughed at several scales. Add to the vertex blend
    // instead of stamping dark lanes into the base colour.
    static Texture2D FlakeMask(){
        const int n=512;
        var pixels=new Color32[n*n];
        var rand=new System.Random(73013);
        var field=new float[pixels.Length];
        for(int cells=4;cells<=n;cells*=2){
            var v=new float[cells*cells];
            for(int i=0;i<v.Length;i++)v[i]=(float)rand.NextDouble()-.5f;
            int mask=cells-1;
            float Value(int x,int y)=>v[(y&mask)*cells+(x&mask)];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                float a=(float)(i*cells)/n,b=(float)(j*cells)/n;
                int x=(int)a,y=(int)b;
                float l=Lerp(Value(x,y),Value(x+1,y),a-x);
                float r=Lerp(Value(x,y+1),Value(x+1,y+1),a-x);
                field[j*n+i]+=Lerp(l,r,b-y)*(cells<16?.39f:.27f);
            }
        }
        for(int i=0;i<pixels.Length;i++){
            float k=.5f+field[i];
            pixels[i]=new Color(k,.5f+field[(i+29713)%pixels.Length],k,1);
        }
        var map=new Texture2D(n,n,TextureFormat.RGBA32,true,true){name="Unsealed patches",anisoLevel=4,filterMode=FilterMode.Trilinear};
        map.SetPixels32(pixels);map.Apply(true,true);return map;
    }

    void StartRoadFinish(){
        pilotOnly=Arg("-pilotOnly")=="1";
        gravelPatches.Clear();RoadScatterCount=0;lastRoadRain=lastRoadSnow=-1;
        if(packedLane){RoadMapsReady=true;return;}
        var template=Resources.Load<Material>(ScanPath+"Alluvium");
        if(!template||!template.shader.isSupported||!template.IsKeywordEnabled("_LAYEREDLIT_4_LAYERS"))
            throw new System.InvalidOperationException("Missing Cutbank HDRP LayeredLit variant");
        Texture2D Get(string source){
            var map=Resources.Load<Texture2D>(ScanPath+source);
            if(!map||map.width!=1024)throw new System.InvalidOperationException("Missing road map "+source);
            return map;
        }
        void Bind(Material m,int layer,string name,float metres,float normal){
            m.SetTexture("_BaseColorMap"+layer,Get(name+"_diff"));
            m.SetTexture("_MaskMap"+layer,Get(name+"_rough"));
            m.SetTexture("_NormalMap"+layer,Get(name+"_nor_gl"));
            m.SetTextureScale("_BaseColorMap"+layer,Vector2.one/metres);
            m.SetFloat("_MetallicRemapMax"+layer,0);
            m.SetFloat("_AORemapMin"+layer,1);
            m.SetFloat("_NormalScale"+layer,normal);
        }
        packedLane=new Material(template){name="Alder • compacted fines"};
        packedLane.SetTexture("_LayerMaskMap",FlakeMask());
        packedLane.SetTextureScale("_LayerMaskMap",Vector2.one/5.71f);
        Bind(packedLane,0,"asphalt_02",3,.75f);
        Bind(packedLane,1,"gravelly_sand",2.5f,.58f);
        Bind(packedLane,2,"gravel_road",2,1.02f);
        Bind(packedLane,3,"gravel",2,.76f);
        packedLane.SetTextureOffset("_BaseColorMap3",new Vector2(.29f,.47f));
        highLane=new Material(packedLane){name="Alder • angular scree"};
        Bind(highLane,1,"rocks_ground_01",2,.81f);
        chipSeal=new Material(packedLane){name="Alder • fresh bitumen"};
        chipSeal.SetTextureOffset("_BaseColorMap0",new Vector2(.31f,.72f));
        oldWhite=new Material(packedLane){name="Alder • chalk paint"};
        oldYellow=new Material(packedLane){name="Alder • ochre paint"};
        // Retain tarmac grain and gloss in the thin remaining paint.
        oldWhite.SetTexture("_BaseColorMap3",Texture2D.whiteTexture);
        oldYellow.SetTexture("_BaseColorMap3",Texture2D.whiteTexture);
        looseStone=StoneCluster();
        RoadMapsReady=true;
        Debug.Log("Cutbank: 15 road maps loaded • "+template.shader.name);
    }
    bool RoadLayer(Material m)=>m==packedLane||m==highLane||m==chipSeal||m==oldWhite||m==oldYellow;
    void UpdateRoadWeather(){
        if(!RoadMapsReady)return;
        DrawStone(cam.transform.position);
        if(Abs(wet-lastRoadRain)<.012f&&Abs(lastRoadSnow-snow)<.012f)return;
        lastRoadRain=wet;lastRoadSnow=snow;
        void Wash(Material m){
            bool scree=m==highLane;
            for(int i=0;i<4;i++){
                Color c=i switch{
                    0=>m==chipSeal?new Color(.55f,.56f,.59f):new Color(.79f,.81f,.84f),
                    1=>scree?new Color(.78f,.78f,.76f):new Color(.88f,.89f,.93f),
                    2=>scree?new Color(.83f,1.05f,1.29f):new Color(.96f,1.11f,1.28f),
                    _=>m==oldWhite?new Color(.76f,.745f,.70f):m==oldYellow?new Color(.94f,.69f,.22f):new Color(1.12f,1.27f,1.46f)
                };
                c*=1-wet*(i==0?.19f:.24f);
                // Saturated fines at the lip darken toward the adjoining soil.
                if(i==1&&!scree)c*=Color.Lerp(Color.white,new Color(.66f,.71f,.75f),wet);
                c=Color.Lerp(c,new Color(1.34f,1.45f,1.56f),.48f*snow);
                c.a=1;
                m.SetColor("_BaseColor"+i,c);
                // Roughness was imported into alpha. HDRP remaps alpha from
                // smooth to rough, preserving spatial variance even in rain.
                m.SetFloat("_SmoothnessRemapMin"+i,.77f+wet*.18f);
                m.SetFloat("_SmoothnessRemapMax"+i,.065f+wet*(i==0?.52f:i==3?.38f:i==1?.64f:.45f));
            }
        }
        Wash(packedLane);Wash(highLane);Wash(chipSeal);Wash(oldWhite);Wash(oldYellow);
    }

    float RoadHalfWidth(Atlas.Road road,float s){
        if(!road.branch)return 4.25f;
        if(!AlderRoad(road.id))return 3.4f;
        return 3.4f+(.17f*Sin(s*.043f+road.id)+.08f*Sin(s*.137f))*
            SmoothStep(0,1,InverseLerp(22,50,Min(s,road.length-s)));
    }
    readonly struct CrossCut {
        public readonly Section at;
        public readonly float width,bay,fall,roll,crown,flange,loose,gravel;
        public readonly bool spur;
        public CrossCut(Atlas.Road r,Section point,float w,float pocket){
            at=point;width=w;bay=pocket;spur=r.branch;
            float s=point.s,d=Min(s,r.length-s);
            float Ramp(float a,float b,float v)=>SmoothStep(0,1,InverseLerp(a,b,v));
            float free=spur?Ramp(12,38,d):Ramp(241,260,d)*Ramp(17,36,Abs(d-Strait.Fork))*Ramp(28,50,Abs(s-Strait.Parking));
            float tunnel=r.tunnelStart<0?1:Ramp(2,19,Max(r.tunnelStart-s,s-r.tunnelEnd));
            free*=tunnel;
            float Unsealed(float station)=>r.SurfaceAt(station)=="asphalt"?0:1;
            float Grit(float station)=>r.SurfaceAt(station)=="gravel"?1:0;
            loose=(Unsealed(s-2)+2*Unsealed(s)+Unsealed(s+2))*.25f;
            gravel=(Grit(s-8)+2*Grit(s)+Grit(s+8))*.25f;
            float turn=Vector3.Dot(r.Forward(s+12)-r.Forward(s-12),r.Right(s));
            roll=-Clamp(turn*.052f,-.006f,.006f)*free;
            fall=(.018f+.011f*loose)*free;
            crown=free*.032f;
            flange=tunnel*(spur?Ramp(11,25,d):Ramp(238,254,d)*Ramp(15,31,Abs(d-Strait.Fork)));
        }
        public float Edge(float sign)=>sign<0?-width-bay:width;
        public Vector3 Point(float x)=>at.At(x,crown-Abs(x)*fall+x*roll);
        public Vector3 Bank(float sign){
            float u=at.s;
            float wing= .68f+1.88f*PerlinNoise(89+sign*63,u*.39f)+.38f*Sin(u*.74f+sign);
            float edge=Edge(sign);
            return Vector3.Lerp(Point(edge),at.At(edge+wing*sign,-.29f+.115f*(PerlinNoise(15+sign,u*.213f)-.5f)),flange);
        }
        public Color32 Mixture(float x,float salt){
            float s=at.s;
            float grit=PerlinNoise(.18f*x+144,.058f*s);
            float noise=PerlinNoise(.62f*x+66,.31f*s);
            float broken=PerlinNoise(91+salt, .11f*s);
            float verge=InverseLerp(width-(spur?1.35f:1f),width,Abs(x)+1.45f*(noise-.5f));
            float wear=InverseLerp(.51f,.12f,Abs(Abs(x+.26f*(grit-.5f))-.91f))*InverseLerp(.41f,.74f,broken);
            float dark=.08f+.58f*(grit-.46f)+.29f*(noise-.5f)-.16f*wear;
            float pass=gravel*(.71f+.83f*(grit-.5f)+.45f*(noise-.5f)+.19f*wear);
            // Order after HDRP add blend: B loose stones, G compacted gravel,
            // R exposed soil or alpine scree, remaining weight bitumen.
            float exposed=Max(loose,verge*flange);
            float a=Lerp(-.58f,1.1f,exposed);
            float b=Lerp(-.56f,pass+.21f*verge,exposed);
            float c=Lerp(-.58f,dark+verge*(.26f+.63f*broken),exposed);
            return new Color(.25f+.5f*a,.25f+.5f*b,.25f+.5f*c,1);
        }
    }
}
