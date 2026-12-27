using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Phase 2. The first two indices share the Phase 1 bough texture and use
// distance from the road corridor, not the moving observer, to choose detail.
public partial class Lab
{
    enum Species { Fir, FirFar, Hoarfrost, SaltPine, Column, Young, Agave, Stone, Ochre, Sedge, Straw, Count }

    static readonly Dictionary<string,Prop> pressed = new();
    readonly Prop[] species = new Prop[(int)Species.Count];

    static Prop Herbarium(string name)
    {
        if (pressed.TryGetValue(name,out var cached) && cached.mesh && cached.slots[0]) return cached;
        using var file = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Botany"+name).bytes));
        int nv = file.ReadInt32(), nf = file.ReadInt32(), nm = file.ReadInt32();
        var mats = new Material[nm];
        var phases = new List<int>[nm];
        for (int j=0;j<nm;j++) {
            var key = new string(file.ReadChars(7));
            if (key[6]=='b') mats[j] = fernNeedles[1];
            else {
                mats[j] = FinishFor(key);
                if (key[6]=='e') mats[j].SetColor("_EmissiveColor",new Color(1,.71f,.32f)*5400);
            }
            phases[j] = new List<int>();
        }
        var pts = new Vector3[nv];
        var normals = new Vector3[nv];
        var uv = new Vector2[nv];
        Vector3 Read3() => new(file.ReadSingle(),file.ReadSingle(),file.ReadSingle());
        for (int i=0;i<nv;i++) {
            pts[i] = Read3();
            normals[i] = Read3();
            uv[i] = new Vector2(file.ReadSingle(),file.ReadSingle());
        }
        for (int i=0;i<nf;i++) {
            int a = file.ReadInt32(), b = file.ReadInt32(), c = file.ReadInt32();
            var sub = phases[file.ReadInt32()];
            sub.Add(a); sub.Add(b); sub.Add(c);
        }
        var mesh = new Mesh{name=name,vertices=pts,normals=normals,uv=uv,subMeshCount=nm};
        for (int j=0;j<nm;j++) mesh.SetTriangles(phases[j],j,false);
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();
        return pressed[name] = new Prop{mesh=mesh,slots=mats};
    }

    void PrepareBotany()
    {
        if (species[0]!=null && species[0].mesh && species[0].slots[0]) return;
        species[(int)Species.Fir] = new Prop{mesh=fernFir,slots=fernNeedles};
        species[(int)Species.FirFar] = new Prop{mesh=fernFar,slots=fernNeedles};
        var frost = PaintLeaves("Bough","Rime / ice",.18f,new Color(2.61f,1.89f,1.84f));
        species[(int)Species.Hoarfrost] = new Prop{mesh=fernFir,slots=new[]{fernNeedles[0],frost}};
        species[(int)Species.SaltPine] = Herbarium("Flag");
        species[(int)Species.Column] = Herbarium("Column");
        species[(int)Species.Young] = Herbarium("Young");
        species[(int)Species.Agave] = Herbarium("Rosette");
        species[(int)Species.Stone] = new Prop{mesh=fernStone,slots=fernBasalt};
        var ochre = Paint("Cross-bedded sandstone",new Color(.93f,.481f,.293f),.21f);
        FernMap(ochre,"Schist",.47f);
        species[(int)Species.Ochre] = new Prop{mesh=fernStone,slots=new[]{ochre}};
        species[(int)Species.Sedge] = new Prop{mesh=fernTuft,slots=fernMeadow};
        var straw = PaintLeaves("Heath","Wind / bent grass",.35f,new Color(.73f,.71f,.59f));
        species[(int)Species.Straw] = new Prop{mesh=fernTuft,slots=new[]{straw}};
    }

    static Material PaintLeaves(string texture,string name,float cut,Color tint)
    {
        if (paints.TryGetValue(name,out var mat) && mat) return mat;
        mat = Leaf(texture,cut);
        mat.name = name;
        mat.SetColor("_BaseColor",tint);
        return paints[name] = mat;
    }

    partial class Tile
    {
        [ThreadStatic] static List<Matrix4x4>[] sow;
        public Matrix4x4[][] growth;
        public Matrix4x4[] skyline;
        // Retain a sparse generation of mature trees across near tile swaps.
        // Use the same regional lattice at either resolution.
        public void Canopy(Atlas atlas){
            var trees=new List<Matrix4x4>(40);
            var random=new System.Random(unchecked(atlas.seed*2129+key*7919));
            float R()=>(float)random.NextDouble();
            for(int i=0;i<100;i++){
                float px=x*Span+9.6f*(i%10+.12f+.76f*R()),pz=z*Span+9.6f*(i/10+.12f+.76f*R());
                float y=Ground(px,pz,out float up);
                if(y<2||y>128||up<.73f)continue;
                var s=atlas.Sample(px,pz);
                if(s.pad<37||s.distance<26||R()>.43f*s.forest+.11f*(s.alpine+s.coast))continue;
                var h=.78f+.77f*R();
                trees.Add(Matrix4x4.TRS(new Vector3(px,y-.61f,pz),Quaternion.Euler(0,360*R(),0),new Vector3(h*.88f,h,h*.88f)));
            }
            if(trees.Count>0)skyline=trees.ToArray();
        }
        public List<(Vector3 center,float radius,float height)> trunks;

        // Local xorshift makes every placement repeatable on a revisit, with no
        // dependency on UnityEngine.Random state or background generation order.
        public void Scatter(Atlas atlas)
        {
            if (sow==null) {
                sow = new List<Matrix4x4>[(int)Species.Count];
                for (int k=0;k<sow.Length;k++) sow[k] = new List<Matrix4x4>(128);
            }
            uint state = unchecked((uint)(atlas.seed*36653+x*13371337+z*7919));
            if (state==0) state=0x80000000u;
            float Roll() {
                state ^= state<<13; state ^= state>>17; state ^= state<<5;
                return (state>>8)*(1f/16777216f);
            }
            foreach (var batch in sow) batch.Clear();
            float x0=this.x*Span, z0=this.z*Span;
            const int cells=18;
            for (int i=0;i<cells*cells;i++) {
                float x=x0+(Span/(float)cells)*((i%cells)+.15f+.7f*Roll());
                float z=z0+(Span/(float)cells)*((i/cells)+.15f+.7f*Roll());
                float y=Ground(x,z,out float up);
                if (y<-.75f) continue;
                var p=atlas.Sample(x,z);
                if (p.pad<20 || p.distance<7.2f) continue;
                var lakeOffset=new Vector3(x,0,z)-atlas.pool;
                float front=Vector3.Dot(lakeOffset,atlas.drain);
                if(front<0&&front>-57&&(lakeOffset-front*atlas.drain).sqrMagnitude<81)continue;
                bool bore=p.road>=0 && p.distance<15 && atlas.roads[p.road].Tunnel(p.station);
                if (bore) continue;

                float patch=Mathf.PerlinNoise(x*.049f,z*.056f);
                float lottery=Roll();
                bool dry=lottery<p.desert, salt=!dry&&lottery<p.desert+p.coast;
                bool frost=lottery>1-p.snow;
                bool mountain=!frost&&lottery>1-p.snow-p.alpine;

                // Short plants grow in clumps, not an unbroken carpet. Stay in the
                // tile whose triangles were sampled even where the ground is steep.
                if (y>.16f && up>.66f && p.distance<58 && !frost && patch>.29f) {
                    int n=p.distance<21 ? 11 : 4;
                    for (int j=0;j<n;j++) {
                        float a=x+6*Roll()-3, b=z+6*Roll()-3;
                        if (a<x0 || a>=x0+Span || b<z0 || b>=z0+Span) continue;
                        float h=Ground(a,b,out float upright);
                        if (h<.24f || upright<.87f) continue;
                        if (p.pad<23 || p.distance<10) {
                            var edge=atlas.Sample(a,b);
                            if (edge.pad<20 || edge.distance<7) continue;
                        }
                        var kind=dry&&j==0 ? Species.Agave : salt||dry||patch>.68f&&j%3==0 ? Species.Straw : Species.Sedge;
                        float width=.61f+.94f*Roll(), high=(.28f+patch*Roll()*1.26f)*(dry?.69f:1);
                        var tuft=sow[(int)kind];
                        if (tuft.Count<492)
                            tuft.Add(Matrix4x4.TRS(new Vector3(a,h-.097f,b),Quaternion.Euler(0,Roll()*360,0),new Vector3(width,high,width)));
                    }
                }

                bool outcrop=y<1.66f || up<.57f || Roll()<.092f+.099f*p.alpine+.078f*p.desert;
                float size, height, sink;
                float angle=Roll()*360, roll=0;
                Species type;
                if (outcrop) {
                    if (up<.68f || Roll()>.7f || (p.pad<65 && p.snow>.25f)) continue;
                    type=dry ? Species.Ochre : Species.Stone;
                    float limit=Mathf.Min((p.distance-4)*.51f,y<2.2f?3.9f:dry?3.2f:2.4f);
                    size=.38f+(limit-.38f)*Roll()*Roll();
                    height=size*(.59f+.77f*Roll());
                    roll=Roll()*34-17;
                    sink=(.64f+.52f*(1-up))*height;
                    // Reject unsupported ledges rather than placing a lone block
                    // across the air below the convex edge of a cutting.
                    float bearing=size*.56f;
                    if(x-x0<bearing||x0+Span-x<bearing||z-z0<bearing||z0+Span-z<bearing)continue;
                    if(Mathf.Min(Mathf.Min(Ground(x-bearing,z,out _),Ground(x+bearing,z,out _)),
                        Mathf.Min(Ground(x,z-bearing,out _),Ground(x,z+bearing,out _)))<y-sink*.76f)continue;
                } else {
                    if (patch<.285f || up<.63f) continue;
                    float chance = dry ? .153f : salt ? .176f : frost ? .128f :
                        mountain ? .411f : .35f+p.moisture*.59f;
                    if (Roll()>chance || y>109 && !frost) continue;
                    float age=Roll();
                    type=dry ? (age<.51f ? Species.Young : Species.Column) : salt ? Species.SaltPine : frost ? Species.Hoarfrost :
                        p.distance<42 ? Species.Fir : Species.FirFar;
                    if (salt) {angle=18+Roll()*126; if(Roll()<.40f)type=Species.Fir;}
                    size=.48f+age*.89f;
                    height=(.53f+age*.82f)*(.8f+.49f*Roll());
                    if (frost) {size*=.62f; height*=.32f;}
                    if (mountain) height*=.76f;
                    roll=Roll()*5-2.5f;
                    // Keep the entire leeward crown away from the swept road
                    // volume. Include the most tilted tree's vertical projection.
                    float crown=salt?7.8f:dry?1.38f:4.2f;
                    float reach=crown*size+height*(dry||salt?.36f:.62f);
                    if (reach>p.distance-4.1f) continue;
                    sink=height*.179f;
                }
                var position=new Vector3(x,y-sink,z);
                var rotation=Quaternion.Euler(0,angle,roll);
                sow[(int)type].Add(Matrix4x4.TRS(position,rotation,new Vector3(size,height,size)));
                if (p.distance<23 && (size>.62f || !outcrop)) {
                    trunks ??= new List<(Vector3,float,float)>();
                    trunks.Add((position+Vector3.up*(outcrop?.48f:1.84f)*height,
                        (outcrop?.79f:dry?.32f:.21f)*size,(outcrop?1.16f:3.97f)*height));
                }
            }
            growth=new Matrix4x4[sow.Length][];
            for (int i=0;i<sow.Length;i++) if (sow[i].Count>0) growth[i]=sow[i].ToArray();
        }
    }

    void Grow(Tile tile)
    {
        if (tile.trunks==null) return;
        foreach (var proxy in tile.trunks) {
            var trunk=tile.root.gameObject.AddComponent<CapsuleCollider>();
            trunk.center=tile.root.InverseTransformPoint(proxy.center);
            trunk.radius=proxy.radius;
            trunk.height=proxy.height;
        }
        tile.trunks=null;
    }

    void DrawBotany(Tile tile,float distance)
    {
        if (tile.growth==null) return;
        for (int i=0;i<tile.growth.Length;i++) {
            if (tile.growth[i]==null) continue;
            if (!vegetation && i!=(int)Species.Stone && i!=(int)Species.Ochre) continue;
            if (i>=(int)Species.Sedge && distance>192) continue;
            if (i==(int)Species.Agave && distance>230) continue;
            var p=species[i];
            FirBatch(p.mesh,p.slots,tile.growth[i],distance<217 && i<(int)Species.Sedge);
        }
    }

    static Transform Exhibit(string id,Transform parent,Vector3 local,bool solid)
    {
        var p=Herbarium(id);
        var part=new GameObject(id);
        part.transform.SetParent(parent,false);
        part.transform.localPosition=local;
        part.AddComponent<MeshFilter>().sharedMesh=p.mesh;
        part.AddComponent<MeshRenderer>().sharedMaterials=p.slots;
        if (solid) part.AddComponent<MeshCollider>().sharedMesh=p.mesh;
        return part.transform;
    }

    void PlaceMonument(int index,Transform parent)
    {
        if (index==1) {
            Exhibit("Observatory",parent,Vector3.zero,true);
            var cups=Exhibit("Cups",parent,new Vector3(1.6f,12.76f,-.36f),false);
            cups.gameObject.AddComponent<BotanyVane>().Setup(this,Vector3.up,89);
        } else if (index==2) {
            Exhibit("Well",parent,Vector3.zero,true);
            var rotor=Exhibit("Rotor",parent,new Vector3(0,11.1f,1.16f),false);
            rotor.gameObject.AddComponent<BotanyVane>().Setup(this,Vector3.forward,-24);
        } else if (index==3) Exhibit("Light",parent,Vector3.zero,true);
    }
}
