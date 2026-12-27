using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

public partial class Lab
{
    HDAdditionalReflectionData roadside;
    string lastSky;
    float lastExposureHour;
    int glassDelay;

    void WindowLight(bool inside)
    {
        if(!atelierSky||!atelierSun)return;
        bool valid=roadside && roadside.enabled && roadside.texture;
        if(valid)Shader.SetGlobalTexture("_WindowView",roadside.texture);
        float light=Pow(2,atelierSky.exposure.value);
        var sky=atelierSky.middle.value.linear*light;
        var top=atelierSky.top.value.linear*light;
        var sun=-atelierSun.transform.forward;
        Shader.SetGlobalVector("_WindowSky",new Vector4(sky.r,sky.g,sky.b,valid?1:0));
        Shader.SetGlobalVector("_WindowTop",new Vector4(top.r,top.g,top.b,inside?0:1));
        Shader.SetGlobalVector("_WindowSun",new Vector4(sun.x,sun.y,sun.z,atelierSun.intensity*.0014f));
    }
    void ReflectionAtRest()
    {
        // World-fixed while parked. Never drag a capture of the previous
        // forest down the road, or pay for six views each driving frame.
        if(!cinematic||Abs(speed)>1.1f||!handbrake){
            if(roadside && roadside.enabled)roadside.enabled=false;
            glassDelay=0;
            return;
        }
        if(++glassDelay<12)return;
        if(!roadside){
            if(Arg("-finish")=="plain"){glassDelay=-999999;return;}
            var go=new GameObject("Roadside light");
            go.transform.SetParent(archipelago,false);
            go.transform.position=car.position+Vector3.up*1.48f;
            var cubemap=go.AddComponent<ReflectionProbe>();
            cubemap.cullingMask=1;
            cubemap.size=new Vector3(7,5,8);
            roadside=go.AddComponent<HDAdditionalReflectionData>();
            roadside.mode=ProbeSettings.Mode.Realtime;
            roadside.realtimeMode=ProbeSettings.RealtimeMode.OnDemand;
            roadside.settingsRaw.cubeResolution.useOverride=true;
            roadside.settingsRaw.cubeResolution.@override=CubeReflectionResolution.CubeReflectionResolution128;
            roadside.settingsRaw.cameraSettings.culling.cullingMask=1;
            roadside.settingsRaw.cameraSettings.frustum.farClipPlaneRaw=225;
            roadside.settingsRaw.cameraSettings.frustum.nearClipPlaneRaw=.34f;
            roadside.timeSlicing=true;
            roadside.influenceVolume.boxSize=cubemap.size;
            roadside.influenceVolume.boxBlendDistancePositive=Vector3.one;
            roadside.influenceVolume.boxBlendDistanceNegative=Vector3.one;
            lastSky=null;
        }
        var at=car.position+Vector3.up*1.48f;
        if(roadside.enabled && (roadside.transform.position-at).sqrMagnitude<.81f &&
           weather==lastSky && Abs(hour-lastExposureHour)<.32f)return;
        roadside.transform.position=at;
        roadside.enabled=true;
        roadside.RequestRenderNextUpdate();
        lastExposureHour=hour;lastSky=weather;
    }

    // Shallow pressed reflector with vertical flutes and radial optical rings.
    // Tangents follow the disc so both lamp sizes can share one curved lens.
    static Mesh optic;
    static Texture2D silvering;
    static Transform LampLens(string name,Transform frame,Vector3 where,float diameter,Material m,bool rear)
    {
        if(!optic){
            const int n=48;
            var points=new Vector3[(n+1)*(n+1)];
            var uv=new Vector2[points.Length];
            var faces=new int[n*n*6];
            int k=0;
            for(int y=0;y<=n;y++)
            for(int x=0;x<=n;x++){
                int i=x+(n+1)*y;
                float a=2f*x/n-1,b=2f*y/n-1;
                float u=a*Sqrt(1-.5f*b*b),v=b*Sqrt(1-.5f*a*a);
                float r2=u*u+v*v;
                uv[i]=new Vector2(.5f+u*.5f,.5f+v*.5f);
                points[i]=new Vector3(.5f*u,.5f*v,.009f+.045f*(1-r2)+.0016f*Sin(45*u));
                if(x==n||y==n)continue;
                faces[k++]=i;faces[k++]=i+1;faces[k++]=i+n+2;
                faces[k++]=i;faces[k++]=i+n+2;faces[k++]=i+n+1;
            }
            optic=new Mesh{name="Pressed optic",vertices=points,triangles=faces,uv=uv};
            optic.RecalculateNormals();optic.RecalculateTangents();
            const int pixels=256;
            silvering=new Texture2D(pixels,pixels,TextureFormat.RGB24,true){name="Lens facets"};
            for(int y=0;y<pixels;y++)
            for(int x=0;x<pixels;x++){
                float u=(x-128)/128f,v=(y-128)/128f,r=Sqrt(u*u+v*v);
                float cell=Repeat(u*10+.06f*Floor(v*6),1);
                float mirror=.76f+.20f*Cos((r-.36f)*6)+.12f*cell+.075f*Sin(v*47);
                float value=mirror+.24f*Pow(Abs(Sin(PI*cell)),9)+.20f*Cos(115*r)*InverseLerp(.63f,.93f,r);
                if(r<.16f)value=.5f+3*r;
                if(Abs(v-.24f)<.038f||Abs(u+.29f)<.03f)value=1;
                if(r>.948f)value=.36f;
                silvering.SetPixel(x,y,new Color(value,value,value));
            }
            silvering.Apply(true,true);
        }
        m.SetTexture("_BaseColorMap",silvering);
        m.SetFloat("_AlbedoAffectEmissive",1);
        m.SetFloat("_Smoothness",.88f);
        m.SetFloat("_Metallic",rear?.08f:.11f);
        var t=new GameObject(name).transform;
        t.SetParent(frame,false);t.localPosition=where;t.localScale=Vector3.one*diameter;
        if(rear)t.localRotation=Quaternion.Euler(0,180,0);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=optic;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=m;
        return t;
    }
}
