using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

public partial class Lab {
    static readonly Material[] runoff=new Material[4];
    static Texture2D ripples;
    Matrix4x4[] shingle;
    bool clearWater;

    void PrepareRunoff(){
        clearWater=Arg("-runoff")!="old";
        if(!clearWater)return;
        if(!ripples){
            const int n=256;
            var pixels=new Color32[n*n];
            var random=new System.Random(9461);
            for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32((byte)random.Next(256),
                (byte)random.Next(256),(byte)random.Next(256),255);
            ripples=new Texture2D(n,n,TextureFormat.RGBA32,true,true){name="Cold front",filterMode=FilterMode.Trilinear};
            ripples.SetPixels32(pixels);ripples.Apply(true,true);
        }
        if(!runoff[0]){
            var shader=Resources.Load<Shader>("Skylight/Runoff");
            if(!shader||!shader.isSupported){
                clearWater=false;Debug.LogError("Missing Skylight/Runoff shader. Using legacy sheet.");return;
            }
            for(int i=0;i<4;i++){
                runoff[i]=new Material(shader){name="Runoff "+i,renderQueue=2934+i};
                runoff[i].SetFloat("_Channel",i);
                runoff[i].SetTexture("_Grain",ripples);
            }
        }
        var rocks=new System.Collections.Generic.List<Matrix4x4>();
        var rng=new System.Random(seed^773);
        float Pick()=>(float)rng.NextDouble();
        var side=Vector3.Cross(Vector3.up,atlas.drain);
        void Block(Vector3 p,float scale,float height){
            var rotation=Quaternion.Euler(8*Pick()-4,33+Pick()*68,21*Pick()-10);
            rocks.Add(Matrix4x4.TRS(p,rotation,new Vector3(scale,height,scale*(.67f+.51f*Pick()))));
        }
        // Follow the same triangles as the foreground tile, including steep banks.
        float Ground(Vector3 p){
            const float cell=Span/(float)Fine;
            float x=Floor(p.x/cell)*cell,z=Floor(p.z/cell)*cell;
            float u=(p.x-x)/cell,v=(p.z-z)/cell;
            float cross=u>v?atlas.Sample(x+cell,z).height:atlas.Sample(x,z+cell).height;
            return atlas.Sample(x,z).height*(1-Max(u,v))+atlas.Sample(x+cell,z+cell).height*Min(u,v)+cross*Abs(u-v);
        }
        // Sample separate radial rays to avoid a ring of equally spaced stones.
        for(int j=0;j<95;j++){
            float angle=Pick()*2*PI;
            var dir=atlas.drain*Cos(angle)+side*Sin(angle);
            if(Cos(angle)>.86f||Cos(angle)<-.87f)continue;
            float near=14,far=56;
            for(int i=0;i<6;i++){
                float t=(near+far)*.5f;
                var p=atlas.pool+t*dir;
                if(Ground(p)<0)near=t;else far=t;
            }
            var centre=atlas.pool+near*dir;
            float radius=1+Pick()*4.5f;
            for(int k=0;k<6;k++){
                var p=centre+side*(Pick()-.5f)*radius*2+atlas.drain*(Pick()-.5f)*radius*2;
                var site=atlas.Sample(p.x,p.z);
                if(site.distance<9||site.height>2)continue;
                float s=radius*(k==0?1:.08f+Pick()*.5f);
                p.y=Ground(p)-.47f*s;
                Block(p,s,s*(.96f+.55f*Pick()));
            }
        }
        // Colluvial aprons, confined to the steep non-road half of the basin.
        for(int i=0;i<55;i++){
            float a=(Pick()-.5f)*3.55f;
            if(Abs(a)<.34f)continue;
            var dir=atlas.drain*Cos(a)+side*Sin(a);
            float r=31+Pick()*9;
            var p=atlas.pool+dir*r;
            float s=3+Pick()*5;
            p.y=Min(1,Ground(p))-.3f*s;
            Block(p,s,s*(1.27f+Pick()));
            for(int k=0;k<5;k++){
                var rubble=p+dir*(Pick()*8-7)+side*(Pick()*10-5);
                float h=1+Pick()*3;
                rubble.y=Ground(rubble)-.17f*h;
                if(rubble.y<2)Block(rubble,h,h*1.45f);
            }
        }
        // Stack short overlapping slabs into the contour. Use actual triangle
        // height at each slab, excluding the walking bank and the plunge.
        for(int i=0;i<56;i++){
            float a=(i+.3f*Pick()-28)*.067f;
            if(Abs(a)<.26f)continue;
            var dir=atlas.drain*Cos(a)+side*Sin(a);
            float r=39+Pick()*3, top=-2;
            float pitch=3+Pick()*4;
            for(int j=0;j<12;j++){
                float size=pitch*(.72f+Pick()*.46f);
                while(r<68&&Ground(atlas.pool+dir*r)<top+.55f*size)r+=.8f;
                if(r>=68)break;
                var seat=atlas.pool+dir*(r+.25f*size);
                if(Ground(seat)<top)break;
                seat.y=top-.24f*size;
                Block(seat,size,1.05f*size);
                top+=size*(.39f+.31f*Pick());
                if(top>40)break;
            }
        }
        foreach(float x in new[]{-7.3f,-4.8f,3.3f,6.8f}){
            var p=atlas.lip+side*x;
            p.y=Ground(p)-.7f;
            Block(p,1.44f,2.93f);
        }
        for(int i=0;i<136;i++){
            float v=Pick()*.77f;
            float x=Atlas.StreamBend(v)+(i%2==0?-1:1)*Atlas.StreamWidth(v)*(.6f+Pick()*.57f);
            var p=atlas.pool+atlas.drain*(51+27*v)+side*x;
            p.y=Ground(p)-.4f;
            float s=.37f+Pick()*1.74f;
            Block(p,s,s*1.21f);
        }
        shingle=rocks.ToArray();
        for(int i=0;i<5;i++){
            var go=new GameObject("Drift / plunge spray");
            go.transform.SetParent(archipelago,false);
            go.transform.position=atlas.pool+atlas.drain*(29+3*Pick())+side*(i-2)*4+Vector3.up*1.52f;
            var mist=go.AddComponent<LocalVolumetricFog>();
            mist.parameters.size=new Vector3(12,7+6*Pick(),12);
            mist.parameters.meanFreePath=9+5*Pick();
            mist.parameters.positiveFade=mist.parameters.negativeFade=Vector3.one*.48f;
        }
    }

    void DrawRunoff(bool lake){
        if(!clearWater||!atelierSun)return;
        if(lake)FirBatch(fernStone,fernBasalt,shingle);
        var sun=-atelierSun.transform.forward;
        float brightness=Pow(2,atelierSky.exposure.value);
        Color horizon=atelierSky.middle.value.linear*brightness;
        var direct=atelierSun.color.linear*atelierSun.intensity;
        var bank=horizon*.38f+direct*(.087f*Max(.21f,sun.y));
        Shader.SetGlobalVector("_WaterLight",new Vector4(bank.r,bank.g,bank.b,0));
        Shader.SetGlobalVector("_WaterAir",new Vector4(horizon.r,horizon.g,horizon.b,atelierFog.meanFreePath.value));
        Shader.SetGlobalVector("_WaterSun",new Vector4(sun.x,sun.y,sun.z,atelierSun.intensity*.00042f));
        Shader.SetGlobalVector("_Catchment",new Vector4(atlas.pool.x,atlas.pool.z,atlas.drain.x,atlas.drain.z));
        Shader.SetGlobalVector("_WeatherWater",new Vector4(tideClock,wind,precip,Min(flow,.8f)));
    }
}
