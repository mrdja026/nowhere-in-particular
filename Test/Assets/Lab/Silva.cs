using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Lab
{
    // Bundled Blender meshes are already in Unity coordinates and carry
    // averaged frond normals. Never recalculate normals from the twig planes.
    static readonly Dictionary<string, Mesh> silvaMeshes = new();
    static Mesh SilvaMesh(string name)
    {
        if (silvaMeshes.TryGetValue(name, out var found) && found) return found;
        var data = Resources.Load<TextAsset>("Silva/" + name);
        if (!data) throw new InvalidDataException("Missing Silva mesh " + name);
        using var reader = new BinaryReader(new MemoryStream(data.bytes));
        int count=reader.ReadInt32(), triangles=reader.ReadInt32(), slots=reader.ReadInt32();
        var p=new Vector3[count];
        var normal=new Vector3[count];
        var uv=new Vector2[count];
        Vector3 Three()=>new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
        for(int i=0;i<count;i++){
            p[i]=Three(); normal[i]=Three();
            uv[i]=new Vector2(reader.ReadSingle(),reader.ReadSingle());
        }
        var sections=new List<int>[slots];
        for(int i=0;i<slots;i++) sections[i]=new List<int>();
        for(int i=0;i<triangles;i++){
            int a=reader.ReadInt32(), b=reader.ReadInt32(), c=reader.ReadInt32();
            var indices=sections[reader.ReadInt32()];
            indices.Add(a); indices.Add(b); indices.Add(c);
        }
        ShapeStand(name,p,normal);
        var mesh=new Mesh{name=name,vertices=p,normals=normal,uv=uv,subMeshCount=slots};
        for(int i=0;i<slots;i++)mesh.SetTriangles(sections[i],i,false);
        mesh.RecalculateBounds();mesh.RecalculateTangents();mesh.UploadMeshData(true);
        return silvaMeshes[name]=mesh;
    }
    // Continuous deformation keeps bark and needle attachments together.
    // Apply once at import. Instance scales and yaw vary on every planting.
    static void ShapeStand(string name,Vector3[] points,Vector3[] normals)
    {
        bool grass=name=="Bent",fern=name=="Fern";
        if(grass||fern){
            for(int i=0;i<points.Length;i++){
                var p=points[i];
                // Break up the parallel flat tops. Anchor tufts at the soil.
                float t=InverseLerp(0,.52f,p.y);
                float phase=(grass?i/4:i/6)*2.4f;
                if(grass){
                    p.x*=.53f+.47f*t;
                    p.z*=.53f+.47f*t;
                    p.x+=.16f*t*Cos(phase+.81f);
                    p.z+=.16f*t*Sin(phase+.81f);
                    p.y*=1+.21f*t*Sin(i*1.57f+phase);
                }else{
                    float along=Sqrt(p.x*p.x+p.z*p.z);
                    p.y+=.12f*along*Sin(phase)-.22f*along*along;
                    p.y=Max(p.y,-.04f);
                }
                points[i]=p;
            }
            return;
        }
        if(name!="Pine"&&name!="Hemlock"&&name!="Spruce"&&name!="Ridge")return;
        float top=name=="Pine"?17:name=="Hemlock"?19:name=="Spruce"?15:16;
        for(int i=0;i<points.Length;i++){
            var p=points[i];
            float q=Clamp01((p.y-1)/(top-1));
            if(q<=0)continue;
            float radius=Sqrt(p.x*p.x+p.z*p.z);
            float limb=Clamp01((radius-.34f)*.69f)*Clamp01(q*7);
            float wave=Sin(p.y*1.73f+.65f*p.x-.38f*p.z);
            float open=.5f+.5f*Sin(p.y*.82f+.71f*p.z);
            float taper=1-limb*(.09f+.20f*open+.08f*wave);
            if(name=="Pine"){
                p.y+=limb*(.43f*wave-.14f*radius);
                p.x+=.59f*q*q;
            }else if(name=="Hemlock"){
                p.y-=limb*(.19f+.49f*open);
                p.z-=.79f*q*q;
            }else{
                p.y+=limb*(.26f*wave-.058f*radius);
                p.x+=.23f*q*q;
            }
            p.x*=taper;
            p.z*=taper;
            points[i]=p;
            var n=normals[i];
            normals[i]=new Vector3(n.x,n.y*taper,n.z).normalized;
        }
    }

    // Frost-tolerant, low juniper for exposed basin ground. Five bent
    // woody stems carry short upward sprays. Same materials and one shared
    // immutable mesh on every tile, including those loaded before snow.
    static Mesh BasinJuniper()
    {
        const string id="Basin juniper";
        if(silvaMeshes.TryGetValue(id,out var saved)&&saved)return saved;
        var points=new List<Vector3>(256);
        var normals=new List<Vector3>(256);
        var uv=new List<Vector2>(256);
        var wood=new List<int>(384);
        var leaves=new List<int>(256);
        void Vertex(Vector3 p,Vector3 n,float u,float v){
            points.Add(p);normals.Add(n.normalized);uv.Add(new Vector2(u,v));
        }
        void Quad(List<int> layer,int a,int b,int c,int d){
            layer.Add(a);layer.Add(b);layer.Add(c);
            layer.Add(c);layer.Add(d);layer.Add(a);
        }
        void Stem(Vector3 a,Vector3 b,float r,float s){
            Vector3 axis=(b-a).normalized;
            Vector3 right=Vector3.Cross(axis,Vector3.forward).normalized;
            Vector3 side=Vector3.Cross(axis,right);
            for(int j=0;j<=5;j++){
                float t=2*PI*j/5;
                Vector3 n=right*Cos(t)+side*Sin(t);
                int k=points.Count;
                Vertex(a+r*n,n,j*.2f,0);Vertex(b+s*n,n,j*.2f,.63f);
                if(j>0)Quad(wood,k-2,k,k+1,k-1);
            }
        }
        void Needles(Vector3 a,Vector3 b,Vector3 span,int variant){
            float u=(variant&1)==0?.25f:.75f;
            var f=(b-a).normalized;
            for(int j=0;j<2;j++){
                var p=j==0?a:b;
                for(int s=-1;s<=1;s+=2)
                    Vertex(p+s*span,Vector3.up*.65f+f*.52f+s*span,
                           u+s*.247f,.503f+.493f*j);
            }
            int k=points.Count;
            Quad(leaves,k-4,k-3,k-1,k-2);
        }
        for(int i=0;i<5;i++){
            float theta=i*2.39996f;
            var outwards=new Vector3(Cos(theta),0,Sin(theta));
            var across=Vector3.Cross(Vector3.up,outwards);
            var foot=outwards*.071f-Vector3.up*.27f;
            var bend=outwards*.24f+Vector3.up*(.36f+.08f*Sin(i*4));
            var tip=outwards*(.74f+.19f*Cos(theta))+Vector3.up*(.77f+.24f*Cos(i*2));
            Stem(foot,bend,.092f,.064f);
            Stem(bend,tip,.064f,.012f);
            for(int j=0;j<4;j++){
                float lean=.43f*Sin(i*3+j*2.31f);
                var a=Vector3.Lerp(bend,tip,j*.21f);
                var b=a+.35f*outwards+lean*across+Vector3.up*(.37f+.21f*Cos(theta+j));
                Needles(a,b,.33f*across+.16f*Vector3.up,i+j);
                Needles(a,b+.20f*Vector3.up,.26f*Vector3.up-.23f*across,j);
            }
        }
        var mesh=new Mesh{name=id,subMeshCount=2};
        mesh.SetVertices(points);mesh.SetNormals(normals);mesh.SetUVs(0,uv);
        mesh.SetTriangles(wood,0,false);mesh.SetTriangles(leaves,1,false);
        mesh.RecalculateBounds();mesh.RecalculateTangents();mesh.UploadMeshData(true);
        return silvaMeshes[id]=mesh;
    }

    static Texture2D SilvaTexture(string key)
    {
        var map=Resources.Load<Texture2D>("Silva/"+key);
        if(!map)throw new InvalidDataException("Missing Silva texture "+key);
        return map;
    }
    static Material SilvaMaterial(string id,string map,Color color)
    {
        if (paints.TryGetValue(id,out var saved) && saved) return saved;
        var mat=new Material(Resources.Load<Material>("BankLayer")){name=id,enableInstancing=true};
        mat.SetTexture("_BaseColorMap",SilvaTexture(map));
        mat.SetTexture("_DetailMap",SilvaTexture(map+"Relief"));
        mat.SetFloat("_DetailNormalScale",.94f);
        mat.SetFloat("_DetailSmoothnessScale",.42f);
        mat.SetFloat("_Smoothness",.29f);
        mat.SetColor("_BaseColor",color);
        return paints[id]=mat;
    }
    Texture2D forestFloor;
    void PrepareSilva()
    {
        forestFloor=SilvaTexture("LitterRelief");
        var bark=SilvaMaterial("Fissured pine","Bark",new Color(.89f,.93f,.96f));
        var stone=SilvaMaterial("Jointed greywacke","Talus",new Color(1.24f,1.27f,1.3f));
        var ochre=SilvaMaterial("Desert varnish","Talus",new Color(1.72f,1.06f,.74f));
        var foliage=SilvaTexture("Fronds");
        Material Spray(string name,Color tint,float cut=.39f){
            var mat=PaintLeaves("Bough","Silva "+name,cut,tint);
            mat.SetTexture("_BaseColorMap",foliage);
            return mat;
        }
        // The existing fixed horizon pass consumes these two shared bindings.
        fernFar=SilvaMesh("Ridge");
        fernNeedles=new[]{bark,Spray("high canopy",new Color(.85f,.89f,.82f),.345f)};
        fernStone=SilvaMesh("Joint");
        fernBasalt=new[]{stone};
        void Bind(Species id,string name,params Material[] slots)
        {
            var mesh=SilvaMesh(name);
            if(mesh.subMeshCount!=slots.Length)throw new InvalidDataException(name);
            species[(int)id]=new Prop{mesh=mesh,slots=slots};
        }
        Bind(Species.Fir,"Spruce",bark,Spray("spruce",new Color(.91f,.97f,.88f)));
        Bind(Species.FirFar,"Ridge",fernNeedles);
        Bind(Species.Hemlock,"Hemlock",bark,Spray("hemlock",new Color(.79f,.87f,.79f)));
        Bind(Species.Pine,"Pine",bark,Spray("pine",new Color(1.08f,1.01f,.87f)));
        Bind(Species.Snag,"Snag",bark);
        Bind(Species.Deadfall,"Deadfall",bark);
        Bind(Species.Hoarfrost,"Spruce",bark,Spray("rime",new Color(2.76f,2.18f,2.84f)));
        species[(int)Species.Juniper]=new Prop{mesh=BasinJuniper(),
            slots=new[]{bark,Spray("basin sage",new Color(1.05f,1.01f,1.11f),.395f)}};
        Bind(Species.Stone,"Joint",stone);
        Bind(Species.Scree,"Shelf",stone);
        Bind(Species.Ochre,"Shelf",ochre);
        Bind(Species.Sedge,"Bent",Spray("bent grass",new Color(.67f,.74f,.64f),.43f));
        Bind(Species.Straw,"Bent",Spray("oat grass",new Color(.83f,.72f,.62f),.43f));
        Bind(Species.Fern,"Fern",Spray("sword fern",new Color(.79f,.82f,.73f),.46f));
        Debug.Log("Silva loaded. "+silvaMeshes.Count+" meshes, "+forestFloor.name+" floor, "+foliage.name+" foliage.");
    }

    readonly Matrix4x4[] bentPlants=new Matrix4x4[511];
    void DrawStand(Prop prop,Matrix4x4[] frames,bool ground,bool shade,float distance)
    {
        if(distance>137||frames.Length>511){
            FirBatch(prop.mesh,prop.slots,frames,shade);
            return;
        }
        float gain=Clamp01((137-distance)/38)*Clamp01(wind/18);
        float phase=Time.time*(ground?2.13f:1.09f);
        Vector3 foot=mode=="walk"?player:car.position;
        for(int j=0;j<frames.Length;j++){
            var t=frames[j];
            // Keep the root stationary. A passing gust changes shear rather
            // than translating an entire tile or rotating cards to the camera.
            float wave=phase+.13f*t.m03+.071f*t.m23;
            float lean=(ground?.36f:.011f)*gain*(.47f+.51f*Sin(wave)+.23f*Sin(2.41f*wave));
            t.m01+=lean*t.m11;
            t.m21+=lean*.36f*t.m11;
            if(ground){
                float x=t.m03-foot.x,z=t.m23-foot.z;
                float d=x*x+z*z;
                if(d<3&&Abs(t.m13-foot.y+(mode=="walk"?1.65f:0))<1.5f){
                    float press=Clamp01(1-d*(mode=="walk"?2.3f:.44f));
                    t.m01+=press*x*t.m11;t.m21+=press*z*t.m11;
                    t.m11*=1-press*.77f;
                }
            }
            bentPlants[j]=t;
        }
        for(int j=0;j<prop.slots.Length;j++)
            Graphics.RenderMeshInstanced(new RenderParams(prop.slots[j]){
                shadowCastingMode=shade?ShadowCastingMode.On:ShadowCastingMode.Off,
                receiveShadows=true
            },prop.mesh,j,bentPlants,frames.Length);
    }
}