using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

// P07. Palette + silhouette authored as a family. Files contain one group per
// surface, a seven-byte palette key and flat triangle positions in metres.
public partial class Lab
{
    sealed class Prop
    {
        public Mesh mesh;
        public Material[] slots;
    }

    struct Finish
    {
        public Material mat;
        public Color color;
        public char family;
        public float polish;
    }

    static readonly Dictionary<string, Prop> props = new Dictionary<string, Prop>();
    static readonly Dictionary<string, Finish> finishes = new Dictionary<string, Finish>();
    static readonly Dictionary<char, Texture2D> grains = new Dictionary<char, Texture2D>();

    // Projected, tileable grain in local metres, independent of the world seed.
    static Texture2D Grain(char family)
    {
        if (grains.TryGetValue(family,out var saved) && saved) return saved;
        const int res=128;
        var tex=new Texture2D(res,res,TextureFormat.RGBA32,true,false){name="Field "+family,anisoLevel=4};
        var pixels=new Color32[res*res];
        var rng=new System.Random(510+(int)family);
        for (int y=0;y<res;y++)
        for (int x=0;x<res;x++)
        {
            float u=x/(float)res,v=y/(float)res;
            float warp=Mathf.Sin(6.2832f*u+1.4f*Mathf.Cos(18.85f*v));
            float n=(float)rng.NextDouble();
            float shade;
            if(family=='w') shade=226+13*n+15*Mathf.Sin(151*v+warp*1.8f)+7*Mathf.Cos(308*v+warp);
            else if(family=='r') {
                float vein=Mathf.Abs(Mathf.Sin(6.2832f*(u+v)+warp*.9f));
                shade=204+23*n+22*vein+(vein<.09f?24:0);
            }
            else shade=222+26*n+7*warp;
            byte c=(byte)Mathf.Clamp(shade,0,255);
            pixels[x+res*y]=new Color32(c,c,c,255);
        }
        tex.SetPixels32(pixels);
        tex.Apply(true,true);
        grains[family]=tex;
        return tex;
    }

    static Material FinishFor(string tag)
    {
        if(finishes.TryGetValue(tag,out var existing) && existing.mat) return existing.mat;
        char family=tag[6];
        ColorUtility.TryParseHtmlString("#"+tag.Substring(0,6),out Color color);
        float shine=family=='m'?.79f:family=='p'?.62f:family=='s'?.44f:family=='t'?.17f:.24f;
        float metal=family=='m'?.79f:family=='s'?.51f:0;
        var mat=Paint("Atelier "+tag,color,shine,metal);
        if(family=='w'||family=='r'||family=='f') mat.SetTexture("_BaseColorMap",Grain(family));
        finishes[tag]=new Finish{mat=mat,color=color,family=family,polish=shine};
        return mat;
    }

    static Prop ReadProp(string id)
    {
        var asset=Resources.Load<TextAsset>("Art/"+id);
        if(!asset) throw new FileNotFoundException("Missing P07 geometry "+id);
        using var r=new BinaryReader(new MemoryStream(asset.bytes));
        bool truck=id is "Kestrel" or "Bonnet" or "LeftLeaf" or "RightLeaf";
        int count=r.ReadInt32();
        var mats=new Material[count];
        var vertices=new List<Vector3>();
        var uv=new List<Vector2>();
        var indices=new int[count][];
        for (int s=0;s<count;s++)
        {
            string tag=new string(r.ReadChars(7));
            mats[s]=truck?CoachSkin(tag):FinishFor(tag);
            int vc=r.ReadInt32()*3;
            indices[s]=new int[vc];
            for(int i=0;i<vc;i+=3)
            {
                int k=vertices.Count;
                for(int j=0;j<3;j++)
                {
                    indices[s][i+j]=k+j;
                    vertices.Add(new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()));
                }
                Vector3 n=Vector3.Cross(vertices[k+1]-vertices[k],vertices[k+2]-vertices[k]);
                float a=Mathf.Abs(n.x),b=Mathf.Abs(n.y),c=Mathf.Abs(n.z);
                for(int j=0;j<3;j++)
                {
                    var p=vertices[k+j];
                    uv.Add(truck && tag[6]=='p'?PanelUV(p,n):b>Mathf.Max(a,c)?new Vector2(p.x,p.z):new Vector2(a>c?p.z:p.x,p.y));
                }
            }
        }
        var mesh=new Mesh{name="Field / "+id};
        if(vertices.Count>65535)mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetUVs(0,uv);
        mesh.subMeshCount=count;
        for(int i=0;i<count;i++) mesh.SetTriangles(indices[i],i,false);
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        if(truck)PressedNormals(mesh,vertices,indices);
        mesh.RecalculateTangents();
        return new Prop{mesh=mesh,slots=mats};
    }

    public static GameObject Model(string id,Transform parent)
    {
        if(!props.TryGetValue(id,out var p) || !p.mesh || !p.slots[0]) props[id]=p=ReadProp(id);
        var go=new GameObject(id);
        go.transform.SetParent(parent,false);
        go.AddComponent<MeshFilter>().sharedMesh=p.mesh;
        go.AddComponent<MeshRenderer>().sharedMaterials=p.slots;
        return go;
    }

    Light atelierSun;
    float skyCover=-1,storm=-1;
    GradientSky atelierSky;
    Fog atelierFog;
    Exposure atelierExposure;
    Tonemapping atelierTonemap;
    ColorAdjustments atelierGrade;
    Vignette atelierVignette;
    public float artExposure;
    Vector4 previousAir, previousSurface;
    int previousCount=-1;
    int previousStyle=-1;
    void PrepareLook()
    {
        var rig=new GameObject("P07 / light and atmosphere");
        rig.transform.SetParent(transform,false);
        var sun=new GameObject("Raking light");
        sun.transform.SetParent(rig.transform,false);
        atelierSun=sun.AddComponent<Light>();
        atelierSun.type=LightType.Directional;
        var key=sun.AddComponent<HDAdditionalLightData>();
        RenderSettings.sun=atelierSun;
        var volume=rig.AddComponent<Volume>();
        volume.isGlobal=true;
        volume.priority=70;
        var profile=volume.profile;
        var environment=profile.Add<VisualEnvironment>();
        environment.skyType.Override(SkySettings.GetUniqueID<GradientSky>());
        environment.skyAmbientMode.Override(SkyAmbientMode.Dynamic);
        atelierSky=profile.Add<GradientSky>();
        atelierSky.bottom.Override(new Color(.15f,.135f,.12f));
        atelierExposure=profile.Add<Exposure>();
        atelierExposure.mode.Override(ExposureMode.Fixed);
        atelierExposure.compensation.Override(0);
        atelierTonemap=profile.Add<Tonemapping>();
        atelierFog=profile.Add<Fog>();
        atelierFog.enabled.Override(true);
        atelierFog.colorMode.Override(FogColorMode.SkyColor);
        atelierFog.baseHeight.Override(12);
        atelierFog.maximumHeight.Override(116);
        atelierFog.enableVolumetricFog.Override(false);
        atelierGrade=profile.Add<ColorAdjustments>();
        atelierVignette=profile.Add<Vignette>();
        atelierVignette.smoothness.Override(.66f);
        PrepareSkylight(profile,environment,key);
        previousStyle=-1;
    }

    // A: warm painted enamel and golden hour. B: matt glacial palette and
    // diffused shadows. Moon brightness is an art control, not photometry.
    public void ArtLook()
    {
        if(!atelierSun) PrepareLook();
        EyeAdaptation();
        int style=(artB?1:0)+(shadows?2:0)+(cinematic?4:0);
        float h=lightAir?Mathf.Round(hour*120)/120f:Mathf.Round(hour*30)/30f;
        if(skyCover<0||rate==0){skyCover=cloud;storm=precip;}
        skyCover=Mathf.MoveTowards(skyCover,cloud,Time.deltaTime*.65f);
        storm=Mathf.MoveTowards(storm,precip,Time.deltaTime*.65f);
        var air=new Vector4(h,skyCover,storm,artExposure);
        var surfaceState=new Vector4(Mathf.Round(snow*50),Mathf.Round(wet*50),0,0);
        if(style==previousStyle && previousAir==air && previousSurface==surfaceState && previousCount==finishes.Count)return;
        previousAir=air; previousSurface=surfaceState; previousCount=finishes.Count; previousStyle=style;
        float sun=Mathf.Sin((h-6)*Mathf.PI/12);
        float day=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.23f,.24f,sun));
        float high=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.02f,.92f,sun));
        float weatherMix=Mathf.Clamp01(skyCover*.64f+storm*.57f);
        Color dawn=artB?new Color(.93f,.79f,.74f):new Color(1,.66f,.37f);
        Color light=Color.Lerp(dawn,artB?new Color(.92f,.96f,1):new Color(1,.97f,.88f),high);
        light=Color.Lerp(light,new Color(.77f,.85f,.94f),weatherMix);
        atelierSun.color=Color.Lerp(new Color(.45f,.63f,1),light,day);
        atelierSun.intensity=Mathf.Lerp(610,Mathf.Lerp(2750,4800,high),day)*Mathf.Lerp(1,.22f,weatherMix)*(artB?.77f:1);
        atelierSun.shadows=shadows?LightShadows.Soft:LightShadows.None;
        atelierSun.transform.rotation=Quaternion.Euler(10+Mathf.Abs(sun)*49,49+(h-16)*10,0);
        atelierExposure.fixedExposure.Override(9.32f-artExposure-(1-day)*(artB?1.04f:1.95f)-weatherMix*.43f);
        atelierTonemap.mode.Override(artB?TonemappingMode.Neutral:TonemappingMode.ACES);
        atelierGrade.contrast.Override(artB?9:3);
        atelierGrade.saturation.Override(artB?-6:6);
        atelierVignette.intensity.Override(artB?.17f:.24f);
        Color horizon=Color.Lerp(new Color(1.2f,.45f,.20f),new Color(.82f,.96f,1.14f),high);
        Color zenith=artB?new Color(.045f,.21f,.3f):new Color(.057f,.25f,.57f);
        if(IsAtlas){
            horizon=Color.Lerp(horizon,new Color(1.24f,.843f,.569f),Mathf.Max(0,regionAir)*.49f);
            zenith=Color.Lerp(zenith,new Color(.063f,.14f,.29f),Mathf.Max(0,-regionAir)*.67f);
        }
        horizon=Color.Lerp(horizon,new Color(.49f,.56f,.66f),weatherMix);
        zenith=Color.Lerp(zenith,new Color(.16f,.21f,.27f),weatherMix);
        atelierSky.exposure.Override(Mathf.Lerp(7.55f,artB?10.25f:10.3f,day));
        atelierSky.top.Override(Color.Lerp(new Color(.013f,.034f,.13f),zenith,day));
        atelierSky.middle.Override(Color.Lerp(new Color(.20f,.32f,.6f),horizon,day));
        atelierSky.gradientDiffusion.Override(artB?1.9f:2.16f);
        atelierFog.meanFreePath.Override(Mathf.Lerp(IsAtlas?465+regionAir*62:artB?170:215,IsAtlas&&weather=="fog"?44:72,IsAtlas&&weather=="fog"?Mathf.Clamp01(skyCover*1.1f):weatherMix));
        Skylight(h,day,high,weatherMix);
        foreach(var f in finishes.Values)
        {
            if(!f.mat) continue;
            Color c=f.color;
            if(artB) c*=f.family=='f'?new Color(.94f,1.17f,1.27f):new Color(.94f,1,1.02f);
            if(f.family=='r'||f.family=='f'){
                c=Color.Lerp(c,new Color(.85f,.9f,.93f),snow*(f.family=='f'?.75f:.48f));
                c*=1-.17f*wet;
            }
            c.a=1;
            f.mat.SetColor("_BaseColor",c);
            f.mat.SetFloat("_Smoothness",Mathf.Clamp01(f.polish*(artB?.69f:1)+wet*.19f));
        }
    }
}
