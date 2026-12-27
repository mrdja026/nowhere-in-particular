using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Lab
{
    // Aggregate stays in its road's local frame. Store one cluster transform
    // per pocket and draw only near the actual viewer. Stones are cosmetic.
    sealed class GravelPocket {
        public Vector3 center;
        public readonly List<Matrix4x4> chips=new();
    }
    readonly List<GravelPocket> gravelPatches=new();
    readonly Matrix4x4[] gravelInstances=new Matrix4x4[511];

    static Mesh StoneCluster(){
        var points=new List<Vector3>();var colors=new List<Color32>();
        var uv=new List<Vector2>();var tris=new List<int>();
        var rng=new System.Random(2953);
        float R()=>(float)rng.NextDouble();
        for(int j=0;j<5;j++){
            float size=j==0?1:.16f+.53f*R();
            var p=j==0?Vector3.zero:new Vector3(R()-.5f,0,R()-.5f)*.26f;
            var cap=p+new Vector3(.006f,.021f,-.003f)*size;
            var color=new Color(.92f,.064f,.16f+.153f*R(),1);
            var shape=new Vector3[6];
            for(int k=0;k<6;k++){
                float a=PI*k/3;
                shape[k]=p+new Vector3(.036f*Cos(a),-.009f,.022f*Sin(a))*((.67f+.5f*R())*size);
            }
            void Add(Vector3 v){
                tris.Add(points.Count);points.Add(v);
                uv.Add(new Vector2(v.x+j*.51f,v.z+j*.38f));colors.Add(color);
            }
            for(int k=0;k<6;k++){Add(cap);Add(shape[(k+1)%6]);Add(shape[k]);}
        }
        var m=new Mesh{name="Embedded road chips"};
        m.SetVertices(points);m.SetUVs(0,uv);m.SetColors(colors);m.SetTriangles(tris,0);
        m.RecalculateNormals();m.RecalculateTangents();m.UploadMeshData(true);return m;
    }
    void ScatterStone(GravelPocket patch,CrossCut a,CrossCut b,System.Random rng){
        if(a.flange<.97f||b.flange<.97f)return;
        float R()=>(float)rng.NextDouble();
        // Gravel is thrown beyond the shoulder in pockets at the outside of bends.
        float pile=PerlinNoise(.092f*a.at.s,patch.center.x*.05f);
        int n=a.loose<.5f?4:6+(int)(17*R());
        for(int k=0;k<n;k++){
            float sign=R()<.5f?-1:1;
            float d=R()<.7f||a.loose<.5f?1-.24f*R()*R():R();
            float t=R(),scale=.42f+R()*R()*(d>.74f?2.31f:.71f);
            var p=Vector3.Lerp(a.Point(a.Edge(sign)*d),b.Point(b.Edge(sign)*d),t);
            if(k<4&&a.loose>.49f&&pile>.22f){
                float spread=.18f+R()*R()*(.7f+pile*2.4f);
                p=Vector3.Lerp(a.Point(a.Edge(sign)+sign*spread),b.Point(b.Edge(sign)+sign*spread),t);
                float y=atlas.Height(p.x,p.z);
                p.y=Max(y-.009f,p.y-spread*.22f);
                scale=1.2f+R()*R()*3.6f*pile;
            }
            var angle=Quaternion.Euler(0,360*R(),0);
            patch.chips.Add(Matrix4x4.TRS(p,angle,new Vector3(scale,scale*(.57f+.44f*R()),scale)));
            RoadScatterCount+=5;
        }
    }
    void DrawStone(Vector3 eye){
        if(snow>.52f)return;
        int n=0;
        var args=new RenderParams(highLane){shadowCastingMode=ShadowCastingMode.Off};
        foreach(var p in gravelPatches){
            if((p.center-eye).sqrMagnitude>133*133)continue;
            foreach(var transform in p.chips){
                var m=transform;
                Vector3 v=m.GetColumn(3);
                float dist=(eye-v).sqrMagnitude;
                if(dist>42*42)continue;
                m.m13-=.043f*(SmoothStep(0,1,InverseLerp(26*26,42*42,dist))+snow*2);
                gravelInstances[n++]=m;
                if(n==gravelInstances.Length){
                    Graphics.RenderMeshInstanced(args,looseStone,0,gravelInstances,n);n=0;
                }
            }
        }
        if(n>0)Graphics.RenderMeshInstanced(args,looseStone,0,gravelInstances,n);
    }
}
