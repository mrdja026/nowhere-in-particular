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
        var mesh=new Mesh{name=name,vertices=p,normals=normal,uv=uv,subMeshCount=slots};
        for(int i=0;i<slots;i++)mesh.SetTriangles(sections[i],i,false);
        mesh.RecalculateBounds();mesh.RecalculateTangents();mesh.UploadMeshData(true);
        return silvaMeshes[name]=mesh;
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
        Material Spray(string name,Color tint){
            var mat=PaintLeaves("Bough","Silva "+name,.34f,tint);
            mat.SetTexture("_BaseColorMap",foliage);
            return mat;
        }
        // The existing fixed horizon pass consumes these two shared bindings.
        fernFar=SilvaMesh("Ridge");
        fernNeedles=new[]{bark,Spray("high canopy",Color.white)};
        fernStone=SilvaMesh("Joint");
        fernBasalt=new[]{stone};
        void Bind(Species id,string name,params Material[] slots)
        {
            var mesh=SilvaMesh(name);
            if(mesh.subMeshCount!=slots.Length)throw new InvalidDataException(name);
            species[(int)id]=new Prop{mesh=mesh,slots=slots};
        }
        Bind(Species.Fir,"Spruce",bark,Spray("spruce",new Color(.89f,.96f,1.02f)));
        Bind(Species.FirFar,"Ridge",fernNeedles);
        Bind(Species.Hemlock,"Hemlock",bark,Spray("hemlock",new Color(.83f,.94f,.89f)));
        Bind(Species.Pine,"Pine",bark,Spray("pine",new Color(1.19f,1.13f,1.03f)));
        Bind(Species.Snag,"Snag",bark);
        Bind(Species.Deadfall,"Deadfall",bark);
        Bind(Species.Hoarfrost,"Spruce",bark,Spray("rime",new Color(2.76f,2.18f,2.84f)));
        Bind(Species.Stone,"Joint",stone);
        Bind(Species.Scree,"Shelf",stone);
        Bind(Species.Ochre,"Shelf",ochre);
        Bind(Species.Sedge,"Bent",Spray("bent grass",new Color(.73f,.86f,.76f)));
        Bind(Species.Straw,"Bent",Spray("oat grass",new Color(.91f,.74f,.59f)));
        Bind(Species.Fern,"Fern",Spray("sword fern",new Color(.82f,.79f,.79f)));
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
