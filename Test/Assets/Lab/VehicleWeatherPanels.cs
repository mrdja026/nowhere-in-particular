using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Lab
{
    // Cache only immutable geometry and noise across journey resets. Each
    // vehicle owns the materials whose thresholds change while driving.
    static readonly Dictionary<string,Mesh> panelSkins = new();
    static Texture2D slushNoise, powderNoise;
    static Mesh coatBead;
    readonly List<Renderer> dirtyPanels = new(), snowyPanels = new();
    Material roadSpray, powder, snowDust, wetEnamel, wetTrim;

    static Material CoatMaterial(string name, Texture2D grain, float cutoff)
    {
        // Clone the project's already-included HDRP Lit alpha test variant.
        var m = new Material(Resources.Load<Material>("GroveLeaf")) {name=name};
        m.SetTexture("_BaseColorMap",grain);
        m.SetFloat("_AlphaCutoff",cutoff);
        return m;
    }

    void BuildPanels()
    {
        if (!slushNoise) slushNoise = CoatNoise(true);
        if (!powderNoise) powderNoise = CoatNoise(false);
        if (!coatBead) coatBead = FacetedBead();
        roadSpray = CoatMaterial("Wheel spray",slushNoise,1);
        powder = CoatMaterial("Packed powder",powderNoise,1);
        powder.SetColor("_BaseColor",new Color(.92f,.96f,1f));
        powder.SetFloat("_Smoothness",.21f);
        snowDust = Paint("Windblown powder",new Color(.82f,.9f,.97f),.26f);
        void Attach(Transform panel)
        {
            var finish = panel.GetComponent<MeshRenderer>();
            var slots = finish.sharedMaterials;
            for(int i=0;i<slots.Length;i++)
            {
                if(slots[i].name=="Atelier E88539p") slots[i]=wetEnamel??=new Material(slots[i]);
                else if(slots[i].name=="Atelier F0E1BFp") slots[i]=wetTrim??=new Material(slots[i]);
            }
            finish.sharedMaterials=slots;
            Mesh source=panel.GetComponent<MeshFilter>().sharedMesh;
            for(int layer=0;layer<2;layer++)
            {
                bool snowLayer=layer==1;
                string key=panel.name+(snowLayer?" • snow":" • spatter");
                if(!panelSkins.TryGetValue(key,out var skin) || !skin)
                    panelSkins[key]=skin=PanelSkin(source,key,snowLayer,slots);
                if(skin.vertexCount==0) continue;
                var t=Knob(panel,Vector3.zero,key);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=skin;
                var r=t.gameObject.AddComponent<MeshRenderer>();
                r.sharedMaterial=snowLayer?powder:roadSpray;
                r.shadowCastingMode=ShadowCastingMode.Off;
                r.enabled=false;
                (snowLayer?snowyPanels:dirtyPanels).Add(r);
            }
        }
        Attach(car.Find("Kestrel"));
        foreach(var leaf in leaves.Values) Attach(leaf.pivot.GetChild(0));
    }

    void FreePanels()
    {
        dirtyPanels.Clear();
        snowyPanels.Clear();
        if (roadSpray) Destroy(roadSpray);
        if (powder) Destroy(powder);
        if (wetTrim) Destroy(wetTrim);
        if (wetEnamel) Destroy(wetEnamel);
        wetTrim=wetEnamel=null;
    }

    static Texture2D CoatNoise(bool mud)
    {
        const int side=192;
        var map = new Texture2D(side,side,TextureFormat.RGBA32,true) {name=mud?"Silt":"Drifts"};
        var pixels = new Color32[side*side];
        var rng = new System.Random(mud?385:458);
        for(int y=0,k=0;y<side;y++)
        for(int x=0;x<side;x++,k++)
        {
            float u=(float)x/side,v=(float)y/side;
            float grain=(float)rng.NextDouble();
            float tone=.44f*PerlinNoise(u*7.1f,v*7.1f)+.32f*PerlinNoise(u*34,v*39)+.24f*grain;
            // Let heavy mud settle low. High flecks break away from the main stain.
            float alpha=mud ? .66f*tone+.37f*(1-v)+.13f*grain : tone;
            byte shade=(byte)(mud?145+104*grain:205+49*tone);
            pixels[k]=new Color32(shade,shade,shade,(byte)(255*Clamp01(alpha)));
        }
        map.SetPixels32(pixels);
        map.Apply(true,true);
        return map;
    }

    static Mesh PanelSkin(Mesh source,string name,bool frost,Material[] slots)
    {
        // ReadProp imports unique vertices in triangle order and preserves the
        // common vehicle frame across door, bonnet, tailgate and fixed shell.
        var points=source.vertices;
        var verts=new List<Vector3>();
        var tex=new List<Vector2>();
        for(int slot=0;slot<slots.Length;slot++)
        {
        if(slots[slot].name.StartsWith("Laminated "))continue;
        var range=source.GetSubMesh(slot);
        for(int i=range.firstVertex;i<range.firstVertex+range.vertexCount;i+=3)
        {
            var p=(points[i]+points[i+1]+points[i+2])/3;
            var n=Vector3.Cross(points[i+1]-points[i],points[i+2]-points[i]).normalized;
            bool bonnet=p.z>.72f && p.y>1.28f;
            bool ledge=Abs(p.x)>.845f || Abs(p.z)>1.98f;
            bool outside=Abs(p.x)>.85f && p.x*n.x>.2f || Abs(p.z)>2.02f && p.z*n.z>.3f;
            if(frost)
            {
                if(n.y<.64f || !(p.y>1.90f || bonnet || ledge && p.y>.68f)) continue;
            }
            else if(p.y>1.68f || !(outside || ledge && n.y>.44f && p.y<1.15f)) continue;
            for(int j=i;j<i+3;j++)
            {
                var q=points[j];
                verts.Add(q+n*(frost?.005f:.0028f));
                if(frost) tex.Add(new Vector2(q.x*.61f,q.z*.61f));
                else
                {
                    float u=Abs(n.x)>Abs(n.z)?q.z:q.x;
                    if(n.y>.75f)u=q.x+q.z;
                    tex.Add(new Vector2(u*.66f+q.y*.21f,Clamp((q.y-.30f)/1.53f,.015f,.985f)));
                }
            }
        }
        }
        var mesh=new Mesh{name=name};
        if(verts.Count>65535)mesh.indexFormat=IndexFormat.UInt32;
        if(verts.Count==0) return mesh;
        int[] order=new int[verts.Count];
        for(int i=0;i<order.Length;i++) order[i]=i;
        mesh.SetVertices(verts); mesh.SetUVs(0,tex); mesh.SetTriangles(order,0);
        mesh.RecalculateNormals();mesh.RecalculateTangents();
        mesh.UploadMeshData(true);
        return mesh;
    }

    void DrawPanels()
    {
        float stain=Clamp01(CoatMud+CoatDirt);
        float damp=Clamp01(CoatWet+CoatMud*1.4f);
        SetPolish(wetTrim,CoatWet);SetPolish(wetEnamel,CoatWet);
        roadSpray.SetColor("_BaseColor",Color.Lerp(new Color(.73f,.56f,.36f),new Color(.36f,.21f,.104f),damp));
        roadSpray.SetFloat("_Smoothness",.14f+.47f*damp);
        roadSpray.SetFloat("_AlphaCutoff",.965f-.53f*Sqrt(stain));
        powder.SetFloat("_AlphaCutoff",.88f-.61f*Sqrt(CoatSnow));
        foreach(var r in dirtyPanels) r.enabled=stain>.008f;
        foreach(var r in snowyPanels) r.enabled=CoatSnow>.008f;
    }

    static Mesh FacetedBead()
    {
        var v = new Vector3[14];
        var t = new int[72];
        v[0]=Vector3.forward*.50f;
        v[1]=Vector3.back*.50f;
        for(int i=0,k=0;i<6;i++)
        {
            var p=Quaternion.Euler(0,0,i*60)*Vector3.right*.46f;
            int a=i+2,b=(i+1)%6+2;
            v[a]=p+Vector3.forward*.19f;
            v[a+6]=p-Vector3.forward*.19f;
            t[k++]=0;t[k++]=a;t[k++]=b;
            t[k++]=a;t[k++]=a+6;t[k++]=b;
            t[k++]=b;t[k++]=a+6;t[k++]=b+6;
            t[k++]=1;t[k++]=b+6;t[k++]=a+6;
        }
        var mesh=new Mesh{name="Melt bead",vertices=v,triangles=t};
        mesh.RecalculateNormals();
        mesh.UploadMeshData(true);
        return mesh;
    }

    void DrawShedding()
    {
        shedClock=Repeat(shedClock+Time.deltaTime*1.8f,1);
        var matrix=car.localToWorldMatrix;
        for(int i=0;i<22;i++)
        {
            float t=Repeat(shedClock+.4781f*i,1);
            float scale=(.015f+.011f*(i%5))*shedPower*(1-t);
            float side=(i%2)*2-1;
            var p=new Vector3(side*(.23f+.085f*(i%8)+t*.22f),2.044f+t*(.4f-t*1.51f),-2.045f-t*2.3f);
            sheet[i]=matrix*Matrix4x4.TRS(p,Quaternion.Euler(230*t,0,150*i),new Vector3(scale,scale*.4f,scale*.8f));
        }
        Graphics.RenderMeshInstanced(new RenderParams(snowDust)
            {shadowCastingMode=ShadowCastingMode.Off,layer=8},coatBead,0,sheet,22);
    }
}
