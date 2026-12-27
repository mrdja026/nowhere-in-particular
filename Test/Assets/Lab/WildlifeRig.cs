using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab
{
    // Each visible animal is a single skinned draw with a swatch texture. Reuse
    // bind poses and the immutable mesh between all animals of one species.
    sealed class AnimalRig
    {
        public Mesh mesh;
        public Material coat;
        public int[] parent;
        public Vector3[] pivot;
        public AnimalRig(string kind){
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Wildlife"+kind).bytes));
            Vector3 Read()=>new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
            int n=input.ReadInt32();
            parent=new int[n];pivot=new Vector3[n];
            var poses=new Matrix4x4[n];
            var points=new List<Vector3>();
            var weights=new List<BoneWeight>();
            var uv=new List<Vector2>();
            var palette=new List<Color32>();
            for(int i=0;i<n;i++){
                parent[i]=input.ReadByte();pivot[i]=Read();
                poses[i]=Matrix4x4.Translate(-pivot[i]);
                int count=input.ReadInt32();
                var weight=new BoneWeight{boneIndex0=i,weight0=1};
                for(int j=0;j<count;j++){
                    Color32 tint=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                    int swatch=palette.IndexOf(tint);
                    if(swatch<0){swatch=palette.Count;palette.Add(tint);}
                    for(int k=0;k<3;k++){
                        points.Add(Read());weights.Add(weight);
                        uv.Add(new Vector2((swatch+.5f)/64,.5f));
                    }
                }
            }
            int[] tris=new int[points.Count];
            for(int i=0;i<tris.Length;i++)tris[i]=i;
            mesh=new Mesh{name=kind};
            mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.triangles=tris;
            mesh.RecalculateNormals();mesh.RecalculateTangents();
            mesh.boneWeights=weights.ToArray();mesh.bindposes=poses;
            coat=Paint("Fell "+kind,Color.white,.14f);
            if(coat.GetTexture("_BaseColorMap")?.name!="Fell "+kind){
                var map=new Texture2D(64,1,TextureFormat.RGBA32,false){name="Fell "+kind,filterMode=FilterMode.Point};
                for(int i=0;i<palette.Count;i++)map.SetPixel(i,0,palette[i]);
                map.Apply(false,true);coat.SetTexture("_BaseColorMap",map);
            }
        }
    }

    sealed class Animal
    {
        public readonly int kind;
        public readonly Transform root;
        readonly Transform[] joint;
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
                    joint[3+2*j].localRotation=Quaternion.Euler(0,0,side*(flap*17-7-6*Cos(stride)));
                }
            }else{
                bool roe=kind==0;
                float lift=Max(0,Sin(stride)),motion=Clamp01(pace*(roe?1.8f:4));
                var step=rotation*Vector3.forward*(roe?.23f:.115f)*scale;
                float a=world.FaunaHeight(at+step,at.y),b=world.FaunaHeight(at-step,at.y);
                p.y=(a+b)*.5f+lift*lift*motion*(roe?.115f*flinch:.067f+.135f*flinch);
                rotation*=Quaternion.Euler(-Atan2(a-b,step.magnitude*2)*Rad2Deg,0,0);
                eat=MoveTowards(eat,grazing?1:0,dt*(run>0?6:1.65f));
                float look=Sin(age*1.9f);
                joint[0].localRotation=Quaternion.Euler((roe?5:10)*eat+motion*(roe?3:12)*Cos(stride),0,0);
                joint[1].localRotation=Quaternion.Euler((roe?105:52)*eat+Sin(age*2.3f)*(1.8f-eat)+flinch*15,4*look,0);
                joint[2].localRotation=Quaternion.Euler((roe?-49:-17)*eat+Sin(age*8)*eat*4,
                    (1-eat)*(22*look+watch),5*Sin(age));
                for(int j=0;j<2;j++){
                    float flick=Pow(Max(0,Sin(age*4.14f+j)),11);
                    joint[j+3].localRotation=Quaternion.Euler(-32*flinch-14*flick,0,(2*j-1)*flick*15);
                }
                for(int j=0;j<4;j++){
                    bool fore=j<2;
                    float phase=stride+(roe?Lerp(j==0||j==3?0:PI,(fore?0:2.61f)+j%2*.41f,flinch):(fore?0:PI));
                    float swing=motion*(roe?13+flinch*26:28)*Sin(phase);
                    float flex=motion*(roe?19+flinch*24:36)*Max(0,Cos(phase))*(fore?1:-1);
                    joint[5+2*j].localRotation=Quaternion.Euler(swing-flex*.55f+(fore?-13*eat:0),0,0);
                    joint[6+2*j].localRotation=Quaternion.Euler(flex+(fore?11*eat:0),0,0);
                }
            }
            root.SetPositionAndRotation(p,rotation);
        }
    }

    float FaunaHeight(Vector3 p,float fallback){
        return nearTiles.TryGetValue(TileKey(p),out var t)?t.Ground(p.x,p.z,out _):fallback;
    }
}
