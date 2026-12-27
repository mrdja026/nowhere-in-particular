using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Lab {
    Material polar;
    Mesh dome;
    float clearing=-100;
    static readonly string[] optics={"none","aurora","meteor","rainbow","lenticular","halo"};
    public static string ForecastEvent(int seed,float seconds,float hour,Atlas.Site site,float cloud,float wind,float sinceRain){
        int epoch=FloorToInt(seconds/155);
        float chance=(uint)unchecked(seed*2654435761u+epoch*1597334677u)%100;
        bool dark=hour<5||hour>20;
        if(dark&&cloud<.42f){
            if(site.island==1&&chance<38)return "aurora";
            if(chance>=37&&chance<49)return "meteor";
        }
        if(!dark&&sinceRain>=0&&sinceRain<43&&cloud<.55f&&Abs(hour-12)>3&&chance<69)return "rainbow";
        if(!dark&&site.alpine+site.snow>.28f&&wind>4&&chance<25)return "lenticular";
        if(!dark&&hour>8&&hour<16&&site.snow>.25f&&cloud<.66f&&chance>75)return "halo";
        return "none";
    }
    Vector3 OpticalAxis=>rare=="halo"?-atelierSun.transform.forward:rare=="rainbow"?atelierSun.transform.forward:Vector3.forward;
    void SkyEvents(){
        if(weather=="rain"&&precip>.15f)clearing=age;
        if(skyAuto){
            var place=mode=="walk"?atlas.Sample(player.x,player.z):localSite;
            rare=ForecastEvent(seed,age,hour,place,cloud,wind,age-clearing);
        }
        float night=InverseLerp(.05f,-.31f,Sin((hour-6)*PI/12))*(1-cloud);
        if(rare=="none"&&night==0)return;
        if(!polar){
            polar=new Material(Resources.Load<Shader>("PolarLight"));
            var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome=sphere.GetComponent<MeshFilter>().sharedMesh;
            sphere.SetActive(false);Destroy(sphere);
        }
        polar.SetVector("_SkyTime",new Vector4(skyClock,System.Array.IndexOf(optics,rare),night,0));
        polar.SetVector("_SunRay",OpticalAxis);
        var r=new RenderParams(polar){shadowCastingMode=ShadowCastingMode.Off,camera=cam};
        Graphics.RenderMesh(r,dome,0,Matrix4x4.TRS(cam.transform.position,Quaternion.identity,Vector3.one*cam.farClipPlane*1.8f));
    }
}
