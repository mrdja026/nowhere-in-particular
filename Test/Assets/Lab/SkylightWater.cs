using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

public partial class Lab {
    static readonly Material[] runoff=new Material[4];
    static Texture2D ripples,windWaves;
    Matrix4x4[][] shingle;
    bool clearWater;

    // Eight wave trains sampled once per process. Integral wave vectors let
    // the gradient wrap without a seam. B is crest height for breaking foam.
    static Texture2D PrepareSwell(){
        const int n=128;
        var sine=new float[n];
        for(int i=0;i<n;i++)sine[i]=Sin(2*PI*i/n);
        var data=new Color32[n*n];
        byte Pack(float v)=>(byte)RoundToInt(255*Clamp01(.5f+v));
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float crest=0,sx=0,sz=0;
            void Wave(int kx,int kz,int phase,float amplitude){
                int index=(kx*x+kz*y+phase)&(n-1);
                float slope=-amplitude*sine[(index+n/4)&(n-1)];
                crest+=amplitude*sine[index];
                sx+=kx*slope;
                sz+=kz*slope;
            }
            Wave(-3,5,18,1); Wave(-2,7,73,.82f); Wave(-5,9,3,.57f);
            Wave(-1,11,39,.35f); Wave(4,6,71,.48f); Wave(-7,13,58,.24f);
            Wave(-4,19,34,.18f); Wave(-12,21,99,.12f);
            data[y*n+x]=new Color32(Pack(sx*.042f),Pack(sz*.024f),Pack(crest*.151f),255);
        }
        var map=new Texture2D(n,n,TextureFormat.RGBA32,true,true){
            name="Wind sea",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Repeat};
        map.SetPixels32(data);
        map.Apply(true,true);
        return map;
    }

    // Follow the rising bank by inverting a radial height profile on each
    // bearing. Roll the outer margin back through the terrain on all sides.
    // The centreline stays behind the ballistic waterfall.
    void LowerBasin(System.Func<Vector3,float> ground,Vector3 side){
        const int columns=156,rows=55;
        const float dr=1.4f;
        var profile=new float[40];
        var previous=new Vector3[rows+1];
        var current=new Vector3[rows+1];
        var wall=new Faces(1);
        for(int i=0;i<=columns;i++){
            float a=3.72f*((float)i/columns-.5f);
            float width=44*a;
            var dir=atlas.drain*Cos(a)+side*Sin(a);
            // A running maximum gives a single, connected first intersection.
            for(int j=0;j<profile.Length;j++){
                float h=ground(atlas.pool+dir*(17+j*dr));
                profile[j]=j==0?h:Max(h,profile[j-1]);
            }
            float ceiling=Min(43,profile[profile.Length-1]-.9f);
            float limit=SmoothStep(0,1,InverseLerp(-1,12,ceiling));
            for(int j=0;j<=rows;j++){
                float t=j/(float)rows;
                float u=Sin(t*PI);
                float twist=1.49f*Sin(3.9f*a+.81f*t)+.83f*Sin(a*6.3f+2.2f*t);
                float warp=PerlinNoise(width*.12f+18,t*5+9)-.5f;
                float level=Lerp(-3.35f,Max(0,ceiling),t)+u*limit*(twist+1.74f*warp);
                int k=1;
                while(k<profile.Length-1 && profile[k]<level)k++;
                float w=InverseLerp(profile[k-1],profile[k],level);
                float radius=17+(k-1+w)*dr;
                float mantle=PerlinNoise(width*.103f+38,level*.098f+8);
                float cleavage=PerlinNoise(width*.35f+81,level*.167f+3);
                float split=PerlinNoise(width*.038f+17,level*.33f+29);
                float flute=PerlinNoise(width*.266f+34,.038f*level+.56f*mantle);
                float bed=Repeat(level*.153f+1.35f*split+.49f*Sin(width*.129f)+.061f*width,1);
                float relief=-1.34f+4.21f*mantle+3.73f*flute+1.36f*cleavage+1.75f*Sin(5.2f*a);
                relief+=1.3f*(SmoothStep(0,1,InverseLerp(.24f,.67f,bed))-bed);
                relief+=.94f*SmoothStep(0,1,InverseLerp(.44f,.57f,split));
                // Slot scars interrupt ledges. Mix vertical and horizontal
                // erosion so long bands don't continue through the fault.
                relief*=.36f+.64f*SmoothStep(0,1,InverseLerp(.14f,.58f,flute+warp*.33f));
                float edge=Min(Min(i,columns-i),Min(j,rows-j));
                float close=SmoothStep(0,1,edge*.28f)*limit;
                float spill=SmoothStep(0,1,InverseLerp(7.2f,14,Abs(radius*Sin(a))));
                float recess=Lerp(-2.8f,relief*Lerp(.16f,1,spill),close);
                current[j]=atlas.pool+dir*(radius-recess)+Vector3.up*level;
            }
            // Increasing elevation crossed with increasing azimuth faces in.
            if(i>0)for(int j=1;j<=rows;j++)
                wall.Quad(previous[j-1],previous[j],current[j],current[j-1],0);
            (current,previous)=(previous,current);
        }
        var mesh=wall.Mesh();
        mesh.name="Scoured lower basin";
        var points=mesh.vertices;
        var normals=mesh.normals;
        var uv=new Vector2[points.Length];
        for(int i=0;i<points.Length;i++){
            var delta=points[i]-atlas.pool;
            float a=Atan2(Vector3.Dot(delta,side),Vector3.Dot(delta,atlas.drain));
            float depth=Vector3.Dot(delta,atlas.drain*Cos(a)+side*Sin(a));
            uv[i]=new Vector2(a*6.4f+.171f*depth+.24f*Sin(a*9+.4f*delta.y),.143f*delta.y+.127f*depth+.41f*Sin(a*6));
            var broad=-(atlas.drain*Cos(a)+side*Sin(a))+Vector3.up*.28f;
            normals[i]=Vector3.Lerp(normals[i],broad,.23f).normalized;
        }
        mesh.normals=normals;
        mesh.uv=uv;
        mesh.RecalculateTangents();
        var stone=SilvaMaterial("Spray-touched greywacke","Talus",new Color(.83f,.87f,.89f));
        var basin=new Sector{root=archipelago};
        WorldMesh(basin,mesh.name,mesh,new[]{stone},false);
        regionMeshes.AddRange(basin.owned);
    }

    void PrepareRunoff(){
        clearWater=Arg("-runoff")!="old";
        if(!clearWater)return;
        if(!windWaves)windWaves=PrepareSwell();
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
                runoff[i].SetTexture("_Swell",windWaves);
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
            Block(p,s,s*(.59f+.68f*Pick()));
            for(int k=0;k<5;k++){
                var rubble=p+dir*(Pick()*8-7)+side*(Pick()*10-5);
                float h=1+Pick()*3;
                rubble.y=Ground(rubble)-.17f*h;
                if(rubble.y<2)Block(rubble,h,h*1.45f);
            }
        }
        LowerBasin(Ground,side);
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
        // Keep a batch below the non-uniform transform instancing limit.
        const int perBatch=480;
        shingle=new Matrix4x4[(rocks.Count+perBatch-1)/perBatch][];
        for(int batch=0;batch<shingle.Length;batch++){
            int offset=batch*perBatch;
            shingle[batch]=new Matrix4x4[Min(perBatch,rocks.Count-offset)];
            rocks.CopyTo(offset,shingle[batch],0,shingle[batch].Length);
        }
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
        if(lake)foreach(var batch in shingle)FirBatch(fernStone,fernBasalt,batch);
        var sun=-atelierSun.transform.forward;
        float brightness=Pow(2,atelierSky.exposure.value);
        Color horizon=atelierSky.middle.value.linear*brightness;
        Color zenith=atelierSky.top.value.linear*brightness;
        Shader.SetGlobalVector("_WaterCeiling",new Vector4(zenith.r,zenith.g,zenith.b,0));
        var direct=atelierSun.color.linear*atelierSun.intensity;
        var bank=horizon*.38f+direct*(.087f*Max(.21f,sun.y));
        Shader.SetGlobalVector("_WaterLight",new Vector4(bank.r,bank.g,bank.b,0));
        Shader.SetGlobalVector("_WaterAir",new Vector4(horizon.r,horizon.g,horizon.b,atelierFog.meanFreePath.value));
        Shader.SetGlobalVector("_WaterSun",new Vector4(sun.x,sun.y,sun.z,atelierSun.intensity*.00042f));
        Shader.SetGlobalVector("_Catchment",new Vector4(atlas.pool.x,atlas.pool.z,atlas.drain.x,atlas.drain.z));
        Shader.SetGlobalVector("_WeatherWater",new Vector4(tideClock,wind,precip,Min(flow,.8f)));
    }
}
