using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Lab {
    readonly List<(Mesh mesh,int slot,Vector3 center)> snowDecks=new();
    static readonly Material[] mantle=new Material[32];
    void ResetMantle(){
        if(mantle[0])return;
        for(int j=0;j<mantle.Length;j++){
            var m=mantle[j]=CoatMaterial("Wind crust",powderNoise,.838f-.041f*(j%16));
            m.SetTextureScale("_BaseColorMap",Vector2.one*(j>=16?13f:.155f));
            m.SetColor("_BaseColor",new Color(.902f,.94f,.96f));
            m.SetFloat("_Smoothness",.29f);
        }
    }
    void DrawMantle(Mesh mesh,int slot,Vector3 center,bool bank){
        var sample=basins.state[Catchments.Index(center)];
        float fraction=sample.powder;
        if(fraction<.02f||!mantle[0])return;
        var m=mantle[(bank?16:0)+RoundToInt(15*Sqrt(fraction))];
        var args=new RenderParams(m){shadowCastingMode=ShadowCastingMode.Off,receiveShadows=true};
        Graphics.RenderMesh(args,mesh,slot,Matrix4x4.Translate(Vector3.up*.005f));
    }
}
