using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public partial class Lab
{
    static Texture2D varnish, rub, peel;
    static Texture2D FieldMap(string id,bool linear)
    {
        var t=new Texture2D(2,2,TextureFormat.RGBA32,true,linear){
            name=id,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,anisoLevel=6};
        if(!t.LoadImage(Resources.Load<TextAsset>("Coach/"+id).bytes,true))
            throw new System.IO.InvalidDataException(id);
        return t;
    }
    static Vector2 PanelUV(Vector3 p,Vector3 n)
    {
        bool top=Mathf.Abs(n.y)>Mathf.Max(Mathf.Abs(n.x),Mathf.Abs(n.z));
        if(top)return new Vector2(.5f+p.z/4.8f,.685f+p.x*.158f);
        return new Vector2(.5f+(Mathf.Abs(n.x)>Mathf.Abs(n.z)?p.z:p.x)/4.8f,p.y/2.4f);
    }
    static Material CoachSkin(string tag)
    {
        if(Arg("-finish")=="plain" && tag[6]!='g')return FinishFor(tag);
        string key="Vehicle "+tag;
        if(paints.TryGetValue(key,out var cached)&&cached)return cached;
        ColorUtility.TryParseHtmlString("#"+tag.Substring(0,6),out var tint);
        Material m;
        if(tag[6]=='p'){
            m=new Material(Resources.Load<Material>("Coach/AutoLit")){name="Atelier "+tag};
            if(!varnish){
                varnish=FieldMap("Lacquer",false);
                rub=FieldMap("Polish",true);
                peel=FieldMap("Peel",true);
            }
            m.EnableKeyword("_MASKMAP");m.EnableKeyword("_MATERIAL_FEATURE_CLEAR_COAT");m.EnableKeyword("_NORMALMAP");
            m.SetTexture("_BaseColorMap",varnish);m.SetTexture("_MaskMap",rub);m.SetTexture("_NormalMap",peel);
            m.SetColor("_BaseColor",tint);m.SetFloat("_NormalScale",.39f);
            SetPolish(m,0);
        }else if(tag[6]=='g'){
            m=new Material(Resources.Load<Material>("Coach/CoachGlass")){name="Laminated "+tag};
            var alpha=tag=="709399g"?.09f:.215f;
            m.SetColor("_BaseColor",new Color(.088f,.166f,.174f,alpha));
            m.SetFloat("_Smoothness",.965f);
            m.SetFloat("_EnableBlendModePreserveSpecularLighting",1);
        }else{
            bool chrome=tag[6]=='m',metal=tag[6]=='s';
            m=Paint(key,tint,chrome?.79f:metal?.47f:.315f,chrome?.93f:metal?.57f:0);
            if(tag[6]=='l')CoachStock(m,false,1000,.72f);
            if(tag[6]=='t'||tag[6]=='w')m.SetTexture("_BaseColorMap",Grain(tag[6]));
        }
        return paints[key]=m;
    }
    static void SetPolish(Material m,float rain)
    {
        m.SetFloat("_Smoothness",.62f+rain*.27f);
        if(!m.IsKeywordEnabled("_MASKMAP"))return;
        m.SetFloat("_SmoothnessRemapMin",.105f+.34f*rain);
        m.SetFloat("_SmoothnessRemapMax",.828f+.146f*rain);
        m.SetFloat("_CoatMask",.39f+.52f*rain);
    }

    // The input is unindexed triangle soup. Keep the UV seams but average
    // shallow bevels by corner angle, excluding unrelated faces and materials.
    static void PressedNormals(Mesh mesh,List<Vector3> v,int[][] groups)
    {
        var n=mesh.normals;
        var result=new Vector3[v.Count];
        var previous=new int[v.Count];
        var weight=new float[v.Count];
        var heads=new Dictionary<Vector3Int,int>();
        foreach(var ids in groups){
            heads.Clear();
            foreach(int i in ids){
                var hash=Vector3Int.RoundToInt(v[i]*50000);
                previous[i]=heads.TryGetValue(hash,out var last)?last:-1;heads[hash]=i;
                int baseIndex=i-i%3;
                var a=v[baseIndex+(i+1)%3]-v[i];var b=v[baseIndex+(i+2)%3]-v[i];
                weight[i]=Mathf.Atan2(Vector3.Cross(a,b).magnitude,Vector3.Dot(a,b));
            }
            foreach(var head in heads.Values)
            for(int i=head;i>=0;i=previous[i]){
                var sum=Vector3.zero;
                for(int j=head;j>=0;j=previous[j])
                    if(Vector3.Dot(n[i],n[j])>.809f)sum+=n[j]*weight[j];
                result[i]=sum.sqrMagnitude>1e-9f?sum.normalized:n[i];
            }
        }
        mesh.SetNormals(result);
    }
    static void SetMirrorBudget(HDAdditionalCameraData data)
    {
        if(Arg("-mirrors")=="full")return;
        data.customRenderingSettings=true;
        foreach(var f in new[]{FrameSettingsField.ShadowMaps,FrameSettingsField.ContactShadows,
            FrameSettingsField.SSR,FrameSettingsField.SSAO,FrameSettingsField.SSGI,
            FrameSettingsField.Volumetrics,FrameSettingsField.VolumetricClouds,
            FrameSettingsField.Decals,FrameSettingsField.Distortion,FrameSettingsField.SubsurfaceScattering,
            FrameSettingsField.MotionVectors,FrameSettingsField.CustomPass}){
            data.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)f]=true;
            data.renderingPathCustomFrameSettings.SetEnabled(f,false);
        }
    }
}
