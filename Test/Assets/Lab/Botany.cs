using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Static road-distance detail tiers remain stable under camera motion.
public partial class Lab
{
    enum Species { Fir, FirFar, Hemlock, Pine, Hoarfrost, Snag, Deadfall, Column, Young, Agave, Juniper, Stone, Ochre, Scree, Sedge, Straw, Fern, Count }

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
        PrepareSilva();
        // The weather control can bring snow to any resident tile. Keep the
        // three old succulent slots vacant under all climates. A permanent
        // cold-tolerant planting keeps its collision and silhouette in winter.
    }

    public int ResidentSucculents() => ResidentPlants(Species.Column) +
        ResidentPlants(Species.Young) + ResidentPlants(Species.Agave);
    public int ResidentJunipers() => ResidentPlants(Species.Juniper);
    int ResidentPlants(Species kind)
    {
        int count=0;
        foreach(var tile in nearTiles.Values)
            count += tile.growth?[(int)kind]?.Length ?? 0;
        return count;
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
        // Test a complete root collar on the same published triangles as the
        // ground mesh. Do not clamp an out-of-tile point back onto the rim.
        bool Footing(float px,float pz,float level,float radius,float minUp,
                     float maxDrop,out float drop)
        {
            drop=0;
            float u=px-x*Span,v=pz-z*Span;
            if(u<radius||u>Span-radius||v<radius||v>Span-radius)return false;
            for(int i=0;i<8;i++){
                float d=i<4?radius:radius*.70710678f;
                float a=i<4 ? (i==0?d:i==1?-d:0) : ((i&1)==0?d:-d);
                float b=i<4 ? (i==2?d:i==3?-d:0) : (i<6?d:-d);
                float delta=level-Ground(px+a,pz+b,out float up);
                if(up<minUp||delta>maxDrop||delta< -1.5f*maxDrop)return false;
                if(delta>drop)drop=delta;
            }
            return true;
        }

        // Keep the approach from road to landmark clear of crowns. Allow
        // for lean and the full mature canopy, including horizon geometry.
        static bool InApproach(Atlas map,Atlas.Site site,float px,float pz,float reach)
        {
            if(site.pad>64)return false;
            var mark=map.marks[site.island];
            float dx=px-mark.position.x,dz=pz-mark.position.z;
            float along=dx*mark.forward.x+dz*mark.forward.z;
            float across=Mathf.Abs(dx*mark.forward.z-dz*mark.forward.x);
            return along> -reach && along<42+reach && across<5.5f+reach;
        }

        public void Canopy(Atlas atlas){
            var trees=new List<Matrix4x4>(40);
            var random=new System.Random(unchecked(atlas.seed*2129+key*7919));
            float R()=>(float)random.NextDouble();
            for(int i=0;i<100;i++){
                float px=x*Span+9.6f*(i%10+.12f+.76f*R()),pz=z*Span+9.6f*(i/10+.12f+.76f*R());
                float y=Ground(px,pz,out float up);
                if(y<2||y>128||up<.80f)continue;
                var s=atlas.Sample(px,pz);
                if(s.pad<37||s.distance<78||R()>.43f*s.forest+.11f*(s.alpine+s.coast))continue;
                // A coarse skyline tile can overlap its fine successor. Stay
                // under both surfaces and discard the sharpest ridge breaks.
                if(Mathf.Abs(s.height-y)>.78f || !Footing(px,pz,y,.42f,.74f,.42f,out _))continue;
                float h=.48f+.94f*R(),spread=.63f+.48f*R();
                if(InApproach(atlas,s,px,pz,5.5f*h))continue;
                trees.Add(Matrix4x4.TRS(new Vector3(px,Mathf.Min(y,s.height)-.61f,pz),
                    Quaternion.Euler(0,360*R(),4*R()-2),new Vector3(h*spread,h,h*(.62f+.41f*R()))));
            }
            if(trees.Count>0)skyline=trees.ToArray();
        }
        public List<(Vector3 center,float radius,float height)> trunks;

        // No rock is attached to a cliff face. Accumulate a low, fractured
        // pile on supported ground at its foot, on beaches and on flatter
        // ledges. Dimensions are multipliers on the Joint and Shelf meshes.
        bool Talus(float px,float pz,float radius,float rise,float width,float angle,
                   Species stone,bool solid)
        {
            var stones=sow[(int)stone];
            if(stones.Count>=214)return false;
            float h=Ground(px,pz,out float up);
            if(up<.77f||h<-.75f||
               !Footing(px,pz,h,.80f*radius,.69f,.48f*rise,out float drop))return false;
            float sink=Mathf.Max(.28f*rise,drop+.055f*rise);
            var origin=new Vector3(px,h-sink,pz);
            stones.Add(Matrix4x4.TRS(origin,Quaternion.Euler(0,angle,0),
                                     new Vector3(radius,rise,width*radius)));
            if(solid&&radius>.62f){
                trunks ??= new List<(Vector3,float,float)>();
                trunks.Add((origin+Vector3.up*(.42f*rise),.72f*radius,1.11f*rise));
            }
            return true;
        }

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
            // Denser irregular ground cover on the narrow strip along both road
            // edges. Sampling independently preserves close detail at clearings.
            // Walk the lattice in a coprime stride so capped instance lists
            // cover the entire tile, including its furthest row.
            for(int candidate=0;candidate<4096;candidate++){
                int index=(candidate*1597)&4095;
                int i=index&63,j=index>>6;
                float a=x0+1.5f*(i+Roll()),b=z0+1.5f*(j+Roll());
                float h=Ground(a,b,out float up);
                if(h<.24f||up<.71f)continue;
                var p=atlas.Sample(a,b);
                if(p.distance>12||p.distance<3.91f||p.pad<12||p.snow>.68f)continue;
                float edge=p.road>=0&&atlas.roads[p.road].branch?3.94f:4.85f;
                if(p.distance<edge||p.road>=0&&atlas.roads[p.road].Tunnel(p.station))continue;
                float shade=Mathf.PerlinNoise(.23f*a,.23f*b);
                float band=Mathf.InverseLerp(edge,edge+2.7f,p.distance);
                int n=(int)((2+shade*6)*(1-.78f*p.desert));
                for(int k=0;k<n;k++){
                    float u=a+.88f*(Roll()-.5f),v=b+.88f*(Roll()-.5f);
                    if(u<x0||u>=x0+Span||v<z0||v>=z0+Span)continue;
                    float floor=Ground(u,v,out float localUp);
                    if(localUp<.82f||floor<.20f)continue;
                    float r=Roll();
                    bool chip=r<.12f;
                    var kind=chip?Species.Scree:r<.23f&&band>.53f&&p.moisture>.54f?
                        Species.Fern:shade>.57f||p.desert>.24f?Species.Straw:Species.Sedge;
                    var list=sow[(int)kind];
                    if(list.Count>=494)continue;
                    float width=chip?.036f+Roll()*.19f:.40f+Roll()*.93f;
                    float high=chip?width*.86f:(.29f+band*.77f)*(.44f+Roll()*.83f);
                    float depth=width*(.66f+.47f*Roll());
                    list.Add(Matrix4x4.TRS(new Vector3(u,floor-(chip?.37f*high:.026f),v),
                        Quaternion.Euler(0,Roll()*360,0),new Vector3(width,high,depth)));
                }
            }
            const int cells=20;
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
                float aspect=Ground(x,z+1,out _)-Ground(x,z-1,out _);
                float shelter=Mathf.Clamp01(p.moisture-.19f*aspect-.0018f*y);
                float lottery=Roll();
                bool dry=lottery<p.desert, salt=!dry&&lottery<p.desert+p.coast;
                bool frost=lottery>1-p.snow;
                bool mountain=!frost&&lottery>1-p.snow-p.alpine;

                // Short plants grow in clumps, not an unbroken carpet. Stay in the
                // tile whose triangles were sampled even where the ground is steep.
                if (y>.16f && up>.66f && p.distance<76 && !frost && patch>.29f) {
                    int n=p.distance<21 ? 14 : 7;
                    for (int j=0;j<n;j++) {
                        float a=x+6*Roll()-3, b=z+6*Roll()-3;
                        if (a<x0 || a>=x0+Span || b<z0 || b>=z0+Span) continue;
                        float h=Ground(a,b,out float upright);
                        if (h<.24f || upright<.87f) continue;
                        if (p.pad<23 || p.distance<10) {
                            var edge=atlas.Sample(a,b);
                            if (edge.pad<20 || edge.distance<7) continue;
                        }
                        var kind=salt||dry||patch>.68f&&j%3==0 ? Species.Straw :
                            shelter>.46f&&j%3==0?Species.Fern:Species.Sedge;
                        float width=.43f+.83f*Roll(), high=(.27f+patch*Roll()*1.16f)*(dry?.69f:1);
                        float depth=width*(.61f+.55f*Roll());
                        var tuft=sow[(int)kind];
                        if (tuft.Count<492)
                            tuft.Add(Matrix4x4.TRS(new Vector3(a,h-.029f,b),Quaternion.Euler(0,Roll()*360,0),new Vector3(width,high,depth)));
                    }
                }

                if(up<.77f)continue;
                // Probe for a change of grade just uphill. The tall face
                // stays clear. Talus collects on a flatter apron below it.
                float climb=0;
                if(p.distance<94&&p.distance>10&&x>x0+4&&x<x0+Span-4&&z>z0+4&&z<z0+Span-4){
                    climb=Mathf.Max(Mathf.Max(Ground(x+4,z,out _),Ground(x-4,z,out _)),
                                    Mathf.Max(Ground(x,z+4,out _),Ground(x,z-4,out _)))-y;
                }
                bool apron=climb>2.55f&&patch>.31f;
                bool outcrop=y<1.66f || Roll()<(apron?.68f:.066f+.105f*p.alpine+.086f*p.desert);
                if (outcrop) {
                    if ((p.pad<65 && p.snow>.25f)||InApproach(atlas,p,x,z,3.2f))continue;
                    float limit=Mathf.Min((p.distance-4)*.44f,apron?2.46f:y<2.2f?2.09f:dry?1.81f:1.39f);
                    float radius=.31f+(limit-.31f)*(apron?.34f+.66f*Roll():Roll()*Roll());
                    float rise=radius*(.84f+.55f*Roll());
                    float width=.69f+.38f*Roll();
                    float yaw=Roll()*360;
                    Species rock=dry ? Species.Ochre : Species.Stone;
                    bool solid=p.distance<23;
                    if(!Talus(x,z,radius,rise,width,yaw,rock,solid))continue;
                    int count=apron?4:y<2.2f?2:radius>.67f?1:0;
                    if(p.pad<24||p.distance<10||p.distance>99)continue;
                    for(int j=0;j<count;j++){
                        float angle=(yaw+117*j+Roll()*54)*Mathf.Deg2Rad;
                        float r=radius*(.71f+.62f*Roll());
                        float chip=Mathf.Min(.58f,radius*(.18f+Roll()*.39f));
                        Talus(x+r*Mathf.Cos(angle),z+r*Mathf.Sin(angle),chip,
                              chip*(.84f+.55f*Roll()),.69f+.38f*Roll(),
                              yaw+Roll()*114,rock,false);
                    }
                    continue;
                }
                float size,height,sink;
                float angleTree=Roll()*360,roll;
                Species type;
                {
                    if (patch<.31f || up<.79f) continue;
                    float chance = dry ? .153f : salt ? .176f : frost ? .128f :
                        mountain ? .38f : .27f+shelter*.54f;
                    if (Roll()>chance || y>109 && !frost) continue;
                    // A small stand shares exposure and age, with juvenile
                    // trees at open edges and occasional emergent crowns.
                    float cohort=Mathf.PerlinNoise(x*.031f+78,z*.036f-63);
                    float age=Mathf.Clamp01(.68f*Roll()+.70f*cohort-.21f);
                    if(!dry&&patch<.43f)age*=.62f;
                    float lottery2=Roll();
                    type=dry ? (lottery2<.16f ? Species.Snag : Species.Juniper) :
                        p.distance>73?Species.FirFar : frost ? Species.Hoarfrost :
                        salt ? (lottery2<.08f?Species.Snag:lottery2<.53f?Species.Juniper:
                                lottery2<.71f?Species.Fir:Species.Pine) :
                        lottery2<.045f?Species.Snag : lottery2>.76f?Species.Pine :
                        shelter>.44f&&lottery2<.43f?Species.Hemlock:Species.Fir;
                    size=(.32f+age*1.01f)*(.73f+.42f*Roll());
                    height=(.26f+age*1.04f)*(.81f+.42f*Roll());
                    if (dry||type==Species.Juniper) {
                        // Broad low juniper or a short wind-killed snag.
                        size=.63f+age*.72f;
                        height=type==Species.Snag?.23f+.28f*age:.56f+.74f*age;
                    }
                    if (frost) {size*=.68f; height*=.45f;}
                    if (mountain) height*=.81f;
                    roll=Roll()*6-3;
                    if(salt){
                        // Exposed headlands carry shorter, wind-pruned crowns.
                        // The local +X axis points roughly toward the island.
                        var centre=atlas.centres[p.island];
                        angleTree=Mathf.Atan2(z-centre.z,centre.x-x)*Mathf.Rad2Deg+roll*11;
                        roll=-2.5f-Mathf.Abs(roll);
                        height*=.65f+.32f*patch;
                    }
                    bool compact=dry||type==Species.Juniper;
                    float reach=(compact?1.88f:5.2f)*size+height*(compact?.60f:salt?2.07f:1.13f);
                    if (reach>p.distance-4.1f||InApproach(atlas,p,x,z,reach)) continue;
                    if(!Footing(x,z,y,.55f*size,.72f,.37f*height+.12f,out float drop))continue;
                    sink=Mathf.Max(.058f,drop-.18f*height);
                    if(!dry&&!frost&&type!=Species.Juniper&&up>.87f&&p.distance<67&&Roll()<.17f){
                        var f=Quaternion.Euler(0,angleTree,0);
                        var centerLog=new Vector3(x,y,z)+f*Vector3.forward*1.49f;
                        var a=centerLog+f*Vector3.right*1.76f;
                        var b=centerLog-f*Vector3.right*1.76f;
                        if(x>x0+3&&x<x0+Span-3&&z>z0+3&&z<z0+Span-3){
                            a.y=Ground(a.x,a.z,out _);b.y=Ground(b.x,b.z,out _);
                            var mid=(a+b)*.5f;
                            if(Mathf.Abs(mid.y-Ground(mid.x,mid.z,out _))<.105f){
                                mid.y+=.073f;
                                var look=Quaternion.FromToRotation(Vector3.right,(a-b).normalized);
                                sow[(int)Species.Deadfall].Add(Matrix4x4.TRS(mid,look,new Vector3((a-b).magnitude/3.2f,1,1)));
                            }
                        }
                    }
                }
                var position=new Vector3(x,y-sink,z);
                var rotation=Quaternion.Euler(0,angleTree,roll);
                float breadth=dry?size:size*(.67f+.36f*Roll());
                sow[(int)type].Add(Matrix4x4.TRS(position,rotation,new Vector3(size,height,breadth)));
                if (p.distance<23) {
                    trunks ??= new List<(Vector3,float,float)>();
                    bool shrub=type==Species.Juniper;
                    trunks.Add((position+Vector3.up*(shrub?.51f:1.84f)*height,
                        (shrub?.27f:.21f)*size,(shrub?1.02f:3.97f)*height));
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
            if (i>=(int)Species.Sedge && distance>162) continue;
            if(i==(int)Species.Scree&&distance>125)continue;
            if(i>=(int)Species.Column && i<=(int)Species.Agave)continue;
            var p=species[i];
            bool ground=i>=(int)Species.Sedge;
            bool shade=distance<204&&(!ground||distance<105);
            if(ground||i<=(int)Species.Hoarfrost)
                DrawStand(p,tile.growth[i],ground,shade,distance);
            else FirBatch(p.mesh,p.slots,tile.growth[i],shade);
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