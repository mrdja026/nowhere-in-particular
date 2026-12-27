using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab
{
    // Map steep slopes in metres along the strike and up the bed. These are
    // continuous surfaces embedded in the original terrain. Shared tile edges
    // use the same position, normal and displacement on both sides.
    partial class Tile
    {
        Mesh face;
        Vector3[] crag;
        Vector2[] rockUV,toneUV;
        Material exposedRock;
        List<int> strata;

        void CutFaces(Atlas.Site[] sites)
        {
            bool steep=false;
            for(int i=0;i<points.Length;i++)
                if(normals[i].y<.58f && points[i].y>2){steep=true;break;}
            if(!steep)return;
            var index=new int[points.Length];
            var coords=new List<Vector3>(512);
            var uv=new List<Vector2>(512);
            var tone=new List<Vector2>(512);
            strata=new List<int>(2048);
            int Vertex(int i)
            {
                if(index[i]!=0)return index[i]-1;
                var p=points[i];
                var n=normals[i];
                float u=p.x*.806f+p.z*.591f,v=p.z*.806f-p.x*.591f;
                float vein=PerlinNoise(.18f*u,.13f*v+.23f*p.y);
                float bedding=Repeat(.21f*p.y+.031f*u+.073f*v+.72f*vein,1);
                float shelf=SmoothStep(0,1,InverseLerp(.12f,.4f,bedding))*
                            SmoothStep(0,1,InverseLerp(.95f,.71f,bedding));
                float fault=Abs(PerlinNoise(.22f*u+.07f*p.y,.24f*v)-.48f);
                float h=.09f+.38f*shelf+.71f*vein+.21f*Sin(u*.63f+v*.75f)-.39f*Exp(-38*fault);
                float factor=InverseLerp(.78f,.48f,n.y)*InverseLerp(1,4,p.y)*
                             InverseLerp(9,14,sites[i].distance)*InverseLerp(9,13,sites[i].pad);
                var delta=n*Lerp(-.42f,h,factor);
                coords.Add(p+delta);
                tone.Add(tex[i]);
                uv.Add(new Vector2(u+.41f*v+1.2f*vein,p.y+.17f*v+.23f*u+.61f*vein)*.178f);
                index[i]=coords.Count;
                return index[i]-1;
            }
            for(int j=0;j<nearTris.Length;j+=3){
                int a=nearTris[j],b=nearTris[j+1],c=nearTris[j+2];
                if(Min(normals[a].y,Min(normals[b].y,normals[c].y))>.73f)continue;
                if(Max(points[a].y,Max(points[b].y,points[c].y))<1)continue;
                strata.Add(Vertex(a));strata.Add(Vertex(b));strata.Add(Vertex(c));
            }
            crag=coords.ToArray();rockUV=uv.ToArray();toneUV=tone.ToArray();
        }
        public void RockWeather(float wetness){
            if(!exposedRock)return;
            exposedRock.SetColor("_BaseColor",Color.white*(1-.31f*wetness));
            exposedRock.SetFloat("_Smoothness",.23f+.32f*wetness);
        }
        void HangFaces()
        {
            if(strata==null||strata.Count==0)return;
            var node=new GameObject("Exposed strata");
            node.transform.SetParent(root,false);
            face=new Mesh{name="Escarpment",vertices=crag,uv=toneUV,uv2=rockUV};
            face.SetTriangles(strata,0);
            face.RecalculateNormals();face.RecalculateTangents();face.UploadMeshData(true);
            node.AddComponent<MeshFilter>().sharedMesh=face;
            // Carry the same world pigment across the junction. Only the
            // metre-scale stone relief uses the second UV channel.
            exposedRock=new Material(mat){name="Exposed cut"};
            exposedRock.SetTexture("_DetailMap",CliffDetail());
            exposedRock.SetFloat("_DetailNormalScale",1.77f);
            exposedRock.SetFloat("_DetailAlbedoScale",2.35f);
            node.AddComponent<MeshRenderer>().sharedMaterial=exposedRock;
            crag=null;rockUV=null;toneUV=null;strata=null;
        }
    }
}
