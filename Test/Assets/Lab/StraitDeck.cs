using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Resident decks provide a solid route even while nearby terrain is rebuilding.
// Batch by 160 m lengths. Keep paint, handrails and thin posts out of suspension rays.
public partial class Lab
{
    sealed class CivilBatch
    {
        readonly List<Vector3> pos=new();
        readonly List<Vector2> uv=new();
        readonly Dictionary<Material,List<int>> panels=new();
        readonly List<Vector3> collider=new();
        readonly List<int> triangles=new();

        // Shared cross-section vertices keep lighting continuous through bends.
        readonly List<Color32> layers=new();
        int previousRow=-1;
        static readonly float[] branchX={0,.11f,.22f,.34f,.46f,.69f,.84f,.93f,1};
        static readonly float[] trunkX={0,.067f,.54f,1.42f,2.51f,3.48f,3.60f,3.81f,4.25f};
        int RoadRow(CrossCut cut,System.Func<Vector3,bool,Vector3> clip){
            int first=pos.Count;
            for(int k=-9;k<=9;k++){
                int i=Mathf.Abs(k);
                float sign=k<0?-1:1;
                float x=i>=8?cut.Edge(sign):sign*(cut.spur?branchX[i]*cut.width:trunkX[i]);
                var p=clip(i==9?cut.Bank(sign):cut.Point(x),false);
                pos.Add(p);
                // World scale, rotated away from the major grid axes. The low
                // frequency warp breaks rows without stretching the local stones.
                uv.Add(new Vector2(.8f*p.x+.6f*p.z+.19f*Mathf.Sin(.27f*p.z),
                    -.6f*p.x+.8f*p.z+.21f*Mathf.Cos(p.x*.21f)));
                // Let the exposed earth take over at the outside vertex.
                layers.Add(i==9 && cut.spur
                    ? new Color32(204,4,3,255)
                    : i==8 && cut.spur && cut.loose>.5f
                        ? new Color(.82f,.26f+.14f*Mathf.PerlinNoise(sign+44,cut.at.s*.4f),.18f,1)
                        : cut.Mixture(x,sign));
            }
            return first;
        }
        List<int> Cells(Material m){
            if(!panels.TryGetValue(m,out var list))panels[m]=list=new List<int>();
            return list;
        }
        public void Surface(CrossCut a,CrossCut b,System.Func<Vector3,bool,Vector3> clip,
            Material finish,bool gate,bool continuous,int j){
            int last=previousRow<0?RoadRow(a,clip):previousRow;
            int next=previousRow=RoadRow(b,clip);
            var bed=Cells(finish);
            bool sealedRoad=!a.spur;
            int patch=(int)(a.at.s/151);
            bool repair=sealedRoad&&!continuous&&(a.at.s-151*patch)<4&&patch%3!=1;
            for(int k=-9;k<9;k++){
                int l=last+k+9,r=next+k+9;
                if((pos[l]-pos[r]).sqrMagnitude<1e-9f&&(pos[l+1]-pos[r+1]).sqrMagnitude<1e-9f)continue;
                if((pos[l]-pos[l+1]).sqrMagnitude<1e-9f&&(pos[r]-pos[r+1]).sqrMagnitude<1e-9f)continue;
                bool edge=k==5||k==-6&&!gate;
                bool center=(k==-1||k==0)&&(continuous||j%6<2);
                if(sealedRoad&&(edge||center)){
                    // A different blend attribute only on the thin paint itself.
                    int index=pos.Count;
                    void PaintAt(int i,float station){
                        float value=.53f+.39f*Mathf.PerlinNoise(14+k,station*.37f);
                        pos.Add(pos[i]);uv.Add(uv[i]);layers.Add(new Color(0,0,.25f+.5f*value,1));
                    }
                    PaintAt(l,a.at.s);PaintAt(r,b.at.s);PaintAt(r+1,b.at.s);PaintAt(l+1,a.at.s);
                    Split(Cells(center?oldYellow:oldWhite),index);
                }else{
                    int lane=patch%2==0?k:-k-1;
                    var list=repair&&lane>=2&&lane<=3?Cells(chipSeal):bed;
                    list.Add(l);list.Add(r);list.Add(r+1);list.Add(r+1);list.Add(l+1);list.Add(l);
                }
            }
            for(int sign=-1;sign<=1;sign+=2){
                var x=clip(a.Point(a.Edge(sign)),true);
                var y=clip(b.Point(b.Edge(sign)),true);
                var z=clip(a.Point(0),true);var w=clip(b.Point(0),true);
                if(sign<0)Solid(x,y,w,z);else Solid(z,w,y,x);
                // Carry wheel support into the bank, beneath terrain height.
                var v=clip(a.Bank(sign),true);var u=clip(b.Bank(sign),true);
                if(sign<0)Solid(v,u,y,x);else Solid(x,y,u,v);
            }
        }

        public void Face(Material m,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            // Project onto the dominant axis so the tunnel cheeks and abutments
            // receive the same real texture scale as the upper surface.
            var normal=Vector3.Cross(c-a,d-b);
            if(normal.sqrMagnitude<1e-10f)return;
            float x=Mathf.Abs(normal.x),z=Mathf.Abs(normal.z);
            bool floor=Mathf.Abs(normal.y)>=Mathf.Max(x,z);
            void Add(Vector3 p){
                pos.Add(p);layers.Add(Color.white);
                uv.Add(floor?new Vector2(p.x,p.z):new Vector2(x>z?p.z:p.x,p.y));
            }
            int n=pos.Count;
            Add(a);Add(b);Add(c);Add(d);
            if(!panels.TryGetValue(m,out var cells))panels[m]=cells=new List<int>();
            Split(cells,n);
        }
        static void Split(List<int> into,int k){
            into.Add(k);into.Add(k+1);into.Add(k+2);into.Add(k+2);into.Add(k+3);into.Add(k);
        }
        public void Solid(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
            if(Vector3.Cross(c-a,d-b).sqrMagnitude<1e-10f)return;
            Split(triangles,collider.Count);
            collider.Add(a);collider.Add(b);collider.Add(c);collider.Add(d);
        }
        public void Bar(Material m,Vector3 a,Vector3 b,Vector3 axis,float breadth,float thickness){
            var dir=(b-a).normalized;
            var v=Vector3.Cross(dir,axis).normalized;
            var u=Vector3.Cross(v,dir)*(breadth*.5f);
            v*=thickness*.5f;
            var p=u+v;var q=u-v;
            Face(m,a+q,b+q,b-p,a-p);Face(m,a-q,b-q,b+p,a+p);
            Face(m,a+p,b+p,b+q,a+q);Face(m,a-p,b-p,b-q,a-q);
            Face(m,a-p,a-q,a+p,a+q);Face(m,b-p,b+q,b+p,b-q);
        }
        public void Commit(Lab owner,string name){
            var o=new GameObject(name);o.transform.SetParent(owner.archipelago,false);
            var mesh=new Mesh{name=name};
            if(pos.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(pos);mesh.SetUVs(0,uv);mesh.subMeshCount=panels.Count;
            var mats=new Material[panels.Count];
            int k=0;
            foreach(var p in panels){
                mats[k]=p.Key;
                mesh.SetTriangles(p.Value,k++,false);
            }
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            if(previousRow>=0){mesh.SetColors(layers);mesh.RecalculateTangents();mesh.UploadMeshData(true);}
            owner.KeepMesh(mesh);
            var solid=new Mesh{name=name+" • collision"};
            solid.SetVertices(collider);solid.SetTriangles(triangles,0);
            owner.KeepMesh(solid);
            // Attach collision before the visual mesh. Unity can otherwise
            // attempt to cook all the render geometry during AddComponent.
            o.AddComponent<MeshCollider>().sharedMesh=solid;
            o.AddComponent<MeshFilter>().sharedMesh=mesh;
            o.AddComponent<MeshRenderer>().sharedMaterials=mats;
            for(int j=0;j<mats.Length;j++){
                var m=mats[j];
                if(owner.RoadLayer(m)||m==owner.gravel||m==owner.asphalt||m==owner.yellowLine||m==owner.whiteLine||
                   m.name=="Burnt sand"||m.name=="Scree"||m.name=="Rutted wheel line"||m.name.StartsWith("Granular ice"))
                    owner.snowDecks.Add((mesh,j,mesh.bounds.center));
            }
        }
    }

    readonly struct Section
    {
        readonly Vector3 point,right;
        public readonly float s;
        public Section(Atlas.Road road,int i){
            s=road.station[i];point=road.points[i];right=road.Right(s);
        }
        public Vector3 At(float offset,float y=0)=>point+right*offset+Vector3.up*y;
    }

    void BuildStraits()
    {
        StartRoadFinish();
        Material Aggregate(string name,Color color,float scale,float smooth=.19f){
            var material=Paint(name,color,smooth);
            FernMap(material,"Shingle",scale);
            return material;
        }
        var dirt=Aggregate("Burnt sand",new Color(.73f,.431f,.266f),.4f);
        var track=Aggregate("Scree",new Color(.506f,.482f,.456f),.72f);
        var silt=Aggregate("Rutted wheel line",new Color(.418f,.352f,.275f),.62f);
        var frostBands=new Material[8];
        for(int i=0;i<frostBands.Length;i++){
            var fraction=i/(frostBands.Length-1f);
            frostBands[i]=Aggregate("Granular ice "+i,Color.Lerp(new Color(.506f,.482f,.456f),
                new Color(.815f,.855f,.878f),fraction),Mathf.Lerp(.72f,.45f,fraction));
        }
        var pipe=Paint("Galvanised rolled steel",new Color(.564f,.609f,.583f),.42f,.56f);
        var zinc=Paint("Sealed reinforcement",new Color(.156f,.21f,.242f),.44f,.34f);
        var cement=Aggregate("Salt bleached concrete",new Color(.632f,.625f,.583f),.225f);
        var basalt=Aggregate("Cold joint",new Color(.314f,.339f,.368f),.38f);
        var vermilion=Paint("Signal oxide",new Color(.73f,.211f,.089f),.35f,.23f);
        var lamp=Paint("Sodium arc diffuser",new Color(1f,.75f,.49f));
        lamp.SetColor("_EmissiveColor",new Color(3430,1860,795));
        var enamel=Paint("Amber reflector",new Color(1f,.572f,.115f));
        enamel.SetColor("_EmissiveColor",new Color(135,52,6));
        var railColors=new[]{zinc,vermilion,pipe,zinc};
        const float half=4.25f;
        foreach(var road in atlas.roads){
            bool spur=road.branch;
            bool pilot=AlderRoad(road.id);
            var random=new System.Random(unchecked(seed*8191+road.id*113));
            GravelPocket stones=null;
            var trunk=atlas.roads[road.island];
            var pointCount=road.points.Length;
            var a=new Section(road,0);
            var batch=new CivilBatch();
            float Bay(float station){
                float t=Mathf.InverseLerp(34,14,Mathf.Abs(station-Strait.Parking));
                return 3.1f*t*t*(3-2*t);
            }
            // Clip the pass at the through road's left verge. Only the hidden
            // collision apron overlaps (30 mm), leaving a clean visible seam.
            for(int j=1;j<pointCount;j++){
                var b=new Section(road,j);
                float s=.5f*(a.s+b.s);
                float end=Mathf.Min(s,road.length-s);
                bool entering=s<road.length*.5f;
                var side=(b.At(1)-b.At(0)).normalized;
                bool junction=spur&&end<30;
                float joinS=entering?Strait.Fork:trunk.length-Strait.Fork;
                var edge=junction?trunk.At(joinS):Vector3.zero;
                var axis=junction?trunk.Right(joinS):Vector3.zero;
                Vector3 Clip(Vector3 p,bool solid=false){
                    if(!junction)return p;
                    float d=Vector3.Dot(p-edge,axis)+half-(solid?.03f:0);
                    return p-axis*Mathf.Max(d,0);
                }
                void Tape(Material material,float l,float r,float y=0){
                    batch.Face(material,Clip(a.At(l,y)),Clip(b.At(l,y)),Clip(b.At(r,y)),Clip(a.At(r,y)));
                }
                void Bar(Material m,float x,float y,float w,float h){
                    batch.Bar(m,a.At(x,y),b.At(x,y),side,w,h);
                }
                void Pillar(Material m,float x,float low,float high,float w,float d){
                    batch.Bar(m,a.At(x,low),a.At(x,high),side,w,d);
                }
                void Barrier(float x,float h){
                    var lo=a.At(x,-.1f);var hi=a.At(x,h);
                    var p=b.At(x,-.1f);var q=b.At(x,h);
                    if(x>0)batch.Solid(lo,p,q,hi);
                    else batch.Solid(hi,q,p,lo);
                }
                bool waterSpan=road.Bridge(s);
                bool tunnel=road.Tunnel(s);
                if(pilot){
                    bool gate=Mathf.Abs(end-Strait.Fork)<19||Bay(s)>0;
                    var start=new CrossCut(road,a,RoadHalfWidth(road,a.s),spur?0:Bay(a.s));
                    var finish=new CrossCut(road,b,RoadHalfWidth(road,b.s),spur?0:Bay(b.s));
                    batch.Surface(start,finish,Clip,road.id==5?highLane:packedLane,gate,waterSpan||tunnel,j);
                    if((j-1)%80==0){
                        stones=new GravelPocket{center=road.At(Mathf.Min(road.length,a.s+80))};
                        gravelPatches.Add(stones);
                    }
                    ScatterStone(stones,start,finish,random);
                }else if(spur){
                    var path=road.id==6?dirt:road.id==5?track:gravel;
                    if(road.id==5){
                        float fraction=Mathf.InverseLerp(31,60,road.At(s).y-3*Mathf.Sin(s*.064f));
                        path=frostBands[Mathf.RoundToInt(7*fraction)];
                    }
                    // A wide crowned verge runs into two darker rolled ruts.
                    Tape(path,-2.95f,-1.18f);Tape(silt,-1.18f,-.59f);
                    Tape(path,-.59f,.59f);Tape(silt,.59f,1.18f);Tape(path,1.18f,2.95f);
                    for(int sign=-1;sign<=1;sign+=2){
                        float x=sign*2.95f,y=sign*3.4f;
                        var p=Clip(a.At(x));var q=Clip(b.At(x));
                        var r=Clip(b.At(y,-.085f));var t=Clip(a.At(y,-.085f));
                        if(sign>0){
                            batch.Face(track,p,q,r,t);
                            batch.Solid(p,q,r,t);
                        }else{
                            batch.Face(track,t,r,q,p);
                            batch.Solid(t,r,q,p);
                        }
                    }
                    batch.Solid(Clip(a.At(-2.95f),true),Clip(b.At(-2.95f),true),
                        Clip(b.At(2.95f),true),Clip(a.At(2.95f),true));
                }else{
                    bool gate=Mathf.Abs(end-Strait.Fork)<19||Bay(s)>0;
                    float bay1=Bay(a.s),bay2=Bay(b.s);
                    batch.Face(waterSpan||tunnel?asphalt:gravel,a.At(-half-bay1),b.At(-half-bay2),b.At(-3.6f),a.At(-3.6f));
                    Tape(gate?asphalt:whiteLine,-3.6f,-3.48f);
                    Tape(asphalt,-3.48f,-.067f);
                    Tape(waterSpan||tunnel||j%6<2?yellowLine:asphalt,-.067f,.067f);
                    Tape(asphalt,.067f,3.48f);
                    Tape(whiteLine,3.48f,3.6f);
                    Tape(waterSpan||tunnel?asphalt:gravel,3.6f,half);
                    batch.Solid(a.At(-half-bay1),b.At(-half-bay2),b.At(half),a.At(half));
                }
                if(waterSpan){
                    int bridge=(road.island+(entering?0:1))%4;
                    var rail=railColors[bridge];
                    Bar(cement,0,-.31f,9.25f,.61f);
                    int support=Mathf.FloorToInt(end/35f);
                    bool bearing=Mathf.Abs(end-35*support)<2;
                    bool arch=bridge==1||bridge==2;
                    float High(float d)=>.7f+Mathf.Max(0,1-d*d/(105*105))*(bridge==1?24:18);
                    float h1=High(entering?a.s:road.length-a.s),h2=High(entering?b.s:road.length-b.s);
                    if(bearing&&(!arch||support>=3)&&(support>0||entering)){
                        Bar(basalt,0,-1.7f,8.3f,1);
                        Pillar(cement,0,-27,-2.2f,5.6f,1.46f);
                        Pillar(basalt,0,-9,-6.7f,6.1f,1.83f);
                        batch.Bar(zinc,a.At(-3.45f,-.016f),a.At(-.1f,-.016f),Vector3.up,.042f,.093f);
                        batch.Bar(zinc,a.At(.1f,-.016f),a.At(3.45f,-.016f),Vector3.up,.042f,.093f);
                    }
                    for(int sign=-1;sign<=1;sign+=2){
                        Bar(rail,sign*3.4f,-.96f,.53f,.86f);
                        Bar(basalt,sign*4.19f,.098f,.46f,.204f);
                        Bar(pipe,sign*4.09f,.48f,.144f,.109f);
                        Bar(rail,sign*4.09f,.932f,.16f,.151f);
                        Pillar(rail,sign*4.135f,.18f,.93f,.094f,.091f);
                        if(j%5==1)Pillar(enamel,sign*4.028f,.623f,.758f,.121f,.068f);
                        Barrier(sign*4,.98f);
                        if(arch&&end<106){
                            float x=sign*4.46f;
                            batch.Bar(rail,a.At(x,h1),b.At(x,h2),side,.62f,.87f);
                            if(j%4==1)Pillar(pipe,x,.15f,h1,.111f,.111f);
                        }
                    }
                    if(arch&&j%8==1&&h1>7)
                        batch.Bar(rail,a.At(-4.45f,h1),a.At(4.45f,h1),Vector3.up,.46f,.45f);
                }else if(tunnel){
                    bool first=a.s<=road.tunnelStart+1;
                    bool last=b.s>=road.tunnelEnd-1;
                    bool rib=j%6==1||first||last;
                    // Horseshoe lining with a separate outer shell. Slope the
                    // haunches above 3 m, retaining 4 m over the marked lanes.
                    Vector3 Ring(Section at,int k,float dr){
                        if(k<0||k>12)return at.At((k<0?-1:1)*(4.78f+dr),-.6f);
                        float t=Mathf.PI*k/12;
                        return at.At(-Mathf.Cos(t)*(4.78f+dr),3+Mathf.Sin(t)*(3.24f+dr));
                    }
                    float flange=1.47f;
                    for(int k=-1;k<=12;k++){
                        var p=Ring(a,k,0);var q=Ring(a,k+1,0);var r=Ring(b,k+1,0);var t=Ring(b,k,0);
                        batch.Face(rib?basalt:cement,q,r,t,p);
                        batch.Solid(q,r,t,p);
                        var u=Ring(a,k,flange);var v=Ring(b,k,flange);
                        var w=Ring(b,k+1,flange);var z=Ring(a,k+1,flange);
                        batch.Face(stone,u,v,w,z);
                        if(first)batch.Face(cement,p,u,z,q);
                        if(last)batch.Face(cement,r,w,v,t);
                    }
                    for(int sign=-1;sign<=1;sign+=2){
                        Bar(basalt,sign*4.34f,.41f,.71f,.94f);
                        Bar(whiteLine,sign*4.34f,.924f,.72f,.071f);
                        Bar(vermilion,sign*4.73f,1.57f,.15f,.19f);
                        Bar(zinc,sign*2.47f,5.71f,.33f,.23f);
                        if(j%4==1)Bar(lamp,sign*2.47f,5.549f,.292f,.113f);
                        Barrier(sign*3.97f,1);
                        if(first||last){
                            Pillar(cement,sign*6.05f,-2.2f,5.6f,2.17f,2.1f);
                            Pillar(vermilion,sign*4.996f,.2f,2.6f,.153f,2.23f);
                        }
                    }
                }else{
                    // A buried edge and gravel drain ease the shoulder into the cut.
                    bool open=spur?end<36||Mathf.Abs(s-road.length*.5f)<35:
                        Mathf.Abs(end-Strait.Fork)<31||Mathf.Abs(s-Strait.Parking)<41;
                    for(int sign=-1;sign<=1;sign+=2){
                        float w=spur?3.4f:half;
                        float x=(w+(spur||sign>0?0:Bay(a.s)))*sign;
                        float y=(w+(spur||sign>0?0:Bay(b.s)))*sign;
                        float h=spur?-.085f:0;
                        var l=Clip(a.At(x,h));var r=Clip(b.At(y,h));
                        var g=Clip(b.At(y+.63f*sign,-.29f));var f=Clip(a.At(x+.63f*sign,-.29f));
                        if(!pilot){
                            if(sign>0)batch.Face(gravel,l,r,g,f);else batch.Face(gravel,f,g,r,l);
                        }
                        if(open)continue;
                        if(pilot?(spur?road.id==5&&j%43==0:j%29==0):j%12==0){
                            Pillar(whiteLine,sign*(w+.55f),-.54f,.79f,.113f,.153f);
                            Pillar(zinc,sign*(w+.55f),.41f,.665f,.119f,.164f);
                            Pillar(enamel,sign*(w+.55f),.49f,.585f,.122f,.181f);
                        }
                        if(road.id==7&&sign<0||road.id==5&&road.At(s).y>32){
                            Bar(pipe,sign*3.59f,.52f,.116f,.231f);
                            if((j&1)==0)Pillar(zinc,sign*3.65f,-.53f,.58f,.092f,.122f);
                            Barrier(sign*3.52f,.65f);
                        }
                    }
                }
                if(j%80==0||j==pointCount-1){
                    batch.Commit(this,"Causeway "+road.id+" · "+j);
                    batch=new CivilBatch();
                }
                a=b;
            }
        }
    }
}
