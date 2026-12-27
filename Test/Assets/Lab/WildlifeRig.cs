using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab
{
    // Each visible animal is a single skinned draw with a coat atlas. Reuse
    // bind poses and the immutable mesh between all animals of one species.
    sealed class AnimalRig
    {
        public Mesh mesh;
        public Material coat;
        public int[] parent;
        public Vector3[] pivot;
        static Texture2D CoatMap(string kind,List<Color32> palette){
            const int side=128,width=side*4;
            if(palette.Count>16)throw new InvalidDataException("Wildlife coat atlas full");
            var pixels=new Color32[width*width];
            uint seed=337;
            for(int y=0;y<side;y++)for(int x=0;x<side;x++){
                seed=unchecked(seed*1664525u+1013904223u);
                // The guard hairs run along the flank, with softer mottling underneath.
                float v=y+.13f*x+2*Sin(x*.087f+y*.04f);
                float fibre=.32f*(PerlinNoise(.22f*x,.87f*v)-.5f)+.17f*((seed>>24)/255f-.5f);
                float patch=.26f*(PerlinNoise(.056f*x,.12f*y)-.5f);
                for(int i=0;i<palette.Count;i++){
                    Color c=palette[i];
                    if(kind=="Roe"&&i==0)c=new Color(.61f,.42f,.28f);
                    float amount=kind=="Gull"?.35f:1;
                    c*=1+amount*(fibre+patch);c.a=1;
                    pixels[(y+i/4*side)*width+x+i%4*side]=c;
                }
            }
            var map=new Texture2D(width,width,TextureFormat.RGBA32,4,false){name="Fell "+kind,filterMode=FilterMode.Trilinear};
            map.SetPixels32(pixels);map.Apply(true,true);return map;
        }
        public AnimalRig(string kind){
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Wildlife"+kind).bytes));
            Vector3 Read()=>new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
            int n=input.ReadInt32();
            parent=new int[n];pivot=new Vector3[n];
            var poses=new Matrix4x4[n];
            var points=new List<Vector3>();
            var normals=new List<Vector3>();
            var weights=new List<BoneWeight>();
            var uv=new List<Vector2>();
            var palette=new List<Color32>();
            for(int i=0;i<n;i++){
                parent[i]=input.ReadByte();pivot[i]=Read();
                poses[i]=Matrix4x4.Translate(-pivot[i]);
                int count=input.ReadInt32();
                var weight=new BoneWeight{boneIndex0=i,weight0=1};
                // Weld normals across the triangle soup, including belly colour seams.
                // Keep the joints separate so a rotating leg cannot shade the flank.
                var smooth=new Dictionary<Vector3,Vector3>();
                void Add(Vector3 p,Vector3 normal){
                    smooth.TryGetValue(p,out var other);
                    smooth[p]=other+normal;
                }
                var faces=new (Vector3 a,Vector3 b,Vector3 c,int slot)[count];
                for(int j=0;j<count;j++){
                    Color32 tint=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                    int swatch=palette.IndexOf(tint);
                    if(swatch<0){swatch=palette.Count;palette.Add(tint);}
                    Vector3 a=Read(),b=Read(),c=Read();
                    faces[j]=(a,b,c,swatch);
                    var normal=Vector3.Cross(b-a,c-a);
                    normal/=Max(1e-10f,normal.magnitude);
                    Add(a,normal);Add(b,normal);Add(c,normal);
                }
                foreach(var face in faces){
                    var a=face.a;var b=face.b;var c=face.c;
                    int slot=face.slot;
                    var flat=Vector3.Cross(b-a,c-a);
                    flat/=Max(1e-10f,flat.magnitude);
                    void Vertex(Vector3 p,Vector3 normal){
                        points.Add(p);weights.Add(weight);
                        normals.Add(normal.sqrMagnitude<1e-9f?flat:normal.normalized);
                        float u=kind=="Gull"?.5f+.58f*p.x:kind=="Hare"?.5f+1.56f*p.z:.42f+.78f*p.z;
                        float v=kind=="Gull"?.5f+1.3f*p.z:kind=="Hare"?.1f+1.8f*p.y:.08f+.72f*p.y;
                        uv.Add(new Vector2((slot%4+u)*.25f,(slot/4+v)*.25f));
                    }
                    var na=smooth[a].normalized;var nb=smooth[b].normalized;var nc=smooth[c].normalized;
                    // Project edge midpoints towards both tangent planes. Limit the
                    // bulge at narrow joints and leave feet and feather tips intact.
                    if(i<=2&&kind!="Gull"){
                        Vector3 Mid(Vector3 x,Vector3 y,Vector3 nx,Vector3 ny){
                            var d=y-x;
                            var offset=(ny*Vector3.Dot(ny,d)-nx*Vector3.Dot(nx,d))*.105f;
                            return (x+y)*.5f+Vector3.ClampMagnitude(offset,kind=="Roe"?.009f:.004f);
                        }
                        var ab=Mid(a,b,na,nb);var bc=Mid(b,c,nb,nc);var ca=Mid(c,a,nc,na);
                        Vertex(a,na);Vertex(ab,na+nb);Vertex(ca,nc+na);
                        Vertex(ab,na+nb);Vertex(b,nb);Vertex(bc,nb+nc);
                        Vertex(ca,nc+na);Vertex(bc,nb+nc);Vertex(c,nc);
                        Vertex(ab,na+nb);Vertex(bc,nb+nc);Vertex(ca,nc+na);
                    }else{
                        Vertex(a,na);Vertex(b,nb);Vertex(c,nc);
                    }
                }
            }
            int[] tris=new int[points.Count];
            for(int i=0;i<tris.Length;i++)tris[i]=i;
            mesh=new Mesh{name=kind};
            mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.triangles=tris;
            mesh.SetNormals(normals);mesh.RecalculateTangents();
            mesh.boneWeights=weights.ToArray();mesh.bindposes=poses;
            coat=Paint("Fell "+kind,Color.white,kind=="Gull"?.18f:.085f);
            if(coat.GetTexture("_BaseColorMap")?.name!="Fell "+kind){
                coat.SetTexture("_BaseColorMap",CoatMap(kind,palette));
            }
        }
    }

    sealed class Animal
    {
        public readonly int kind;
        public readonly Transform root;
        readonly Transform[] joint;
        readonly Vector3[] bind;
        public float detour;
        public Vector3 at,home;
        public float yaw,bearing,turn,wait,run,age,stride,eat,pace,sound,elapsed,watch,flinch,scale;
        public bool live,grazing;
        public int key;
        public uint state;
        public float Roll(){
            state=state*1664525+1013904223;
            return (state>>8)*(1f/16777216f);
        }
        public Vector3 Forward=>Quaternion.Euler(0,yaw,0)*Vector3.forward;
        public Vector3 Centre=>at+Vector3.up*(kind==0?.57f:kind==1?.17f:0);
        public Animal(AnimalRig rig,Transform owner,int species){
            kind=species;
            bind=rig.pivot;
            root=new GameObject(rig.mesh.name).transform;
            root.SetParent(owner,false);
            root.gameObject.SetActive(false);
            joint=new Transform[rig.parent.Length];
            for(int i=0;i<joint.Length;i++){
                var t=joint[i]=new GameObject("Joint "+i).transform;
                t.SetParent(i==0?root:joint[rig.parent[i]],false);
                t.localPosition=rig.pivot[i]-(i==0?Vector3.zero:rig.pivot[rig.parent[i]]);
            }
            var renderer=root.gameObject.AddComponent<SkinnedMeshRenderer>();
            renderer.rootBone=root;renderer.bones=joint;renderer.sharedMesh=rig.mesh;
            renderer.sharedMaterial=rig.coat;
            renderer.localBounds=new Bounds(new Vector3(0,.39f,0),Vector3.one*2.6f);
            renderer.quality=SkinQuality.Bone1;
        }
        public void Hide(){live=false;root.gameObject.SetActive(false);}
        public void Pose(Lab world,float dt){
            var rotation=Quaternion.Euler(0,yaw,0);
            var p=at;
            if(kind==2){
                float flap=Sin(stride)*(.16f+.84f*SmoothStep(0,1,Clamp01(Sin(age*1.4f)*2+flinch)));
                p.y+=.09f*flap+.35f*Sin(age*1.73f);
                rotation*=Quaternion.Euler(-6*flinch,0,-Clamp(turn,-36,36));
                joint[1].localRotation=Quaternion.Euler(6+6*Sin(age),12*Sin(age*.84f),0);
                for(int j=0;j<2;j++){
                    int side=2*j-1;
                    joint[2+2*j].localRotation=Quaternion.Euler(0,0,side*(flap*25+3));
                    joint[3+2*j].localRotation=Quaternion.Euler(0,side*(6+9*flinch+5*Cos(stride)),side*(flap*17-7-6*Cos(stride)));
                }
            }else{
                bool roe=kind==0;
                float lift=Max(0,Sin(stride)),motion=Clamp01(pace*(roe?1.8f:4));
                var step=rotation*Vector3.forward*(roe?.23f:.115f)*scale;
                float a=world.FaunaHeight(at+step,at.y),b=world.FaunaHeight(at-step,at.y);
                float bound=lift*lift*motion*(roe?.115f*flinch:.067f+.135f*flinch);
                p.y=(a+b)*.5f+bound;
                var across=rotation*Vector3.right*(roe?.098f:.058f)*scale;
                float cross=world.FaunaHeight(at+across,at.y)-world.FaunaHeight(at-across,at.y);
                rotation*=Quaternion.Euler(-Atan2(a-b,step.magnitude*2)*Rad2Deg,0,
                    Clamp(Atan2(cross,2*across.magnitude)*Rad2Deg,-12,12));
                eat=MoveTowards(eat,grazing?1:0,dt*(run>0?6:1.65f));
                float look=Sin(age*1.9f);
                joint[0].localRotation=Quaternion.Euler((roe?5:10)*eat+motion*(roe?3:12)*Cos(stride),0,0);
                joint[1].localRotation=Quaternion.Euler((roe?105:52)*eat+Sin(age*2.3f)*(1.8f-eat)+flinch*15,4*look,0);
                joint[2].localRotation=Quaternion.Euler((roe?-49:-17)*eat+Sin(age*8)*eat*4,
                    (1-eat)*(22*look+watch),5*Sin(age));
                for(int j=0;j<2;j++){
                    float flick=Pow(Max(0,Sin(age*4.14f+j)),11);
                    joint[j+3].localRotation=Quaternion.Euler(-32*flinch-14*flick-(roe?0:21*eat),
                        (2*j-1)*(8+9*look)+watch*.53f,(2*j-1)*flick*15);
                }
                for(int j=0;j<4;j++){
                    bool fore=j<2;
                    float phase=stride+(roe?Lerp(j==0||j==3?0:PI,(fore?0:2.61f)+j%2*.41f,flinch):(fore?0:PI));
                    float swing=motion*(roe?13+flinch*26:28)*Sin(phase);
                    float flex=motion*(roe?19+flinch*24:36)*Max(0,Cos(phase))*(fore?1:-1);
                    int hip=5+2*j,knee=hip+1;
                    var upper=Quaternion.Euler(swing-flex*.55f+(fore?-13*eat:0),0,0);
                    var lower=Quaternion.Euler(flex+(fore?11*eat:0),0,0);
                    joint[hip].localRotation=upper;
                    joint[knee].localRotation=lower;
                    // Evaluate the sole in bind space. Keep the stance phase on
                    // the published triangle without cancelling airborne motion.
                    var sole=new Vector3(bind[hip].x,0,bind[hip].z+(roe?.012f:fore?.025f:.043f));
                    var limb=bind[knee]-bind[hip];
                    var foot=bind[hip]+upper*(limb+lower*(sole-bind[knee]));
                    var body=rotation*joint[0].localRotation;
                    var contact=p+rotation*(bind[0]*scale)+body*((foot-bind[0])*scale);
                    float floor=world.FaunaHeight(contact,contact.y);
                    float swingLift=motion*Max(0,-Cos(phase))*(roe?.047f:.023f);
                    float reach=roe?.048f:.017f;
                    float adjust=Clamp((floor+bound+swingLift-contact.y)/scale,-reach,reach);
                    joint[hip].localPosition=bind[hip]-bind[0]+Quaternion.Inverse(body)*(Vector3.up*adjust);
                }
            }
            root.SetPositionAndRotation(p,rotation);
        }
    }

    float FaunaHeight(Vector3 p,float fallback){
        return nearTiles.TryGetValue(TileKey(p),out var t)?t.Ground(p.x,p.z,out _):fallback;
    }
}
