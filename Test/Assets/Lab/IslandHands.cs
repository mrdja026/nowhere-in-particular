using System.IO;
using UnityEngine;

// Owns the two transient pose buffers. Shared authored meshes stay immutable on respawn.
public sealed class IslandHands : MonoBehaviour
{
    public Mesh left, right;
    void OnDestroy()
    {
        if (left) Destroy(left);
        if (right) Destroy(right);
    }
}

public partial class Lab
{
    Transform armsRoot;
    DriverArm leftArm, rightArm;

    // Blender hand topology is identical across the grip, release and press keys.
    // The render path changes vertices only during a gesture. Steering is rigid.
    sealed class GlovePart
    {
        public Mesh source;
        public Vector3[][] positions, normals;
        public Material[] slots;
        public GlovePart(BinaryReader file, string label, Material[] palette)
        {
            int count = file.ReadInt32(), keys = file.ReadInt32();
            positions = new Vector3[keys][];
            normals = new Vector3[keys][];
            Vector3 ReadVector() => new Vector3(file.ReadSingle(), file.ReadSingle(), file.ReadSingle());
            for (int frame=0; frame<keys; frame++)
            {
                positions[frame] = new Vector3[count];
                normals[frame] = new Vector3[count];
                for (int i=0; i<count; i++)
                {
                    positions[frame][i] = ReadVector();
                    normals[frame][i] = ReadVector();
                }
            }
            var uv = new Vector2[count];
            for (int i=0; i<count; i++) uv[i] = new Vector2(file.ReadSingle(), file.ReadSingle());
            source = new Mesh { name=label, vertices=positions[0], normals=normals[0], uv=uv };
            int next=0;
            var materials = new System.Collections.Generic.List<Material>();
            for (int m=0; m<palette.Length; m++)
            {
                int len=file.ReadInt32();
                if (len==0) continue;
                int[] triangles = new int[len];
                for (int j=0; j<len; j++) triangles[j]=file.ReadUInt16();
                source.subMeshCount=next+1;
                source.SetTriangles(triangles,next++,false);
                materials.Add(palette[m]);
            }
            slots=materials.ToArray();
            source.RecalculateTangents();
            source.RecalculateBounds();
            if (keys>1) source.bounds=new Bounds(Vector3.zero,Vector3.one*.31f);
        }

        public Transform Attach(Transform parent, Mesh geometry)
        {
            var obj=new GameObject(source.name);
            obj.transform.SetParent(parent,false);
            obj.AddComponent<MeshFilter>().sharedMesh=geometry;
            obj.AddComponent<MeshRenderer>().sharedMaterials=slots;
            return obj.transform;
        }
    }

    static GlovePart hide, forearm, upperArm;
    static Vector3[] gearGrip, wheelGrip;

    // The fingertips close around a torus, not a straight bar. Gently
    // compress the padded facing into the rim and fade out at 22 mm.
    static Vector3[] FitRim(Vector3[] grip)
    {
        var fitted=new Vector3[grip.Length];
        for(int i=0;i<grip.Length;i++){
            Vector3 p=grip[i]+Vector3.right*.177f;
            Vector3 nearest=new Vector3(p.x,p.y,0).normalized*.177f;
            Vector3 away=p-nearest;
            float weight=Mathf.InverseLerp(.022f,.0135f,away.magnitude);
            fitted[i]=grip[i]+away.normalized*(.0031f*Mathf.SmoothStep(0,1,weight));
        }
        return fitted;
    }

    // Fit the authored grip to a 37 mm shift ball. Fade the widening out
    // before the cuff so the wrist still joins the original sleeve.
    static Vector3[] FitBall(Vector3[] grip)
    {
        var fitted = new Vector3[grip.Length];
        for(int i=0;i<fitted.Length;i++){
            float radius=grip[i].magnitude;
            float weight=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.018f,.084f,radius));
            fitted[i]=grip[i]+grip[i].normalized*(.021f*weight);
        }
        return fitted;
    }

    sealed class DriverArm
    {
        readonly Transform glove, sleeve, shoulder;
        readonly Mesh geometry;
        readonly Vector3[] xyz, normals;
        readonly float side;
        float lastPose;

        public DriverArm(Transform root, IslandHands lifetime, float sign)
        {
            side=sign;
            geometry=UnityEngine.Object.Instantiate(hide.source);
            geometry.MarkDynamic();
            geometry.vertices=wheelGrip;
            if(sign<0) lifetime.left=geometry; else lifetime.right=geometry;
            xyz=new Vector3[geometry.vertexCount];
            normals=new Vector3[geometry.vertexCount];
            glove=hide.Attach(root,geometry);
            glove.localScale=new Vector3(sign,1,1);
            sleeve=forearm.Attach(root,forearm.source);
            shoulder=upperArm.Attach(root,upperArm.source);
        }

        static float Ease(float a, float b, float x) =>
            Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));

        void Flex(float reach,int lever)
        {
            float pose=Ease(0,.2f,reach)+(lever==0?Ease(.32f,.78f,reach):Ease(.79f,1,reach));
            if (pose==lastPose) return;
            lastPose=pose;
            int i=pose>1?1:0;
            int key=i>0&&lever!=0 ? 0 : i+1;
            float blend=pose-i;
            var a=i==0?wheelGrip:hide.positions[i];
            var b=i>0&&lever==1?gearGrip:hide.positions[key];
            var c=hide.normals[i]; var d=hide.normals[key];
            for(int j=0;j<xyz.Length;j++)
            {
                xyz[j]=Vector3.LerpUnclamped(a[j],b[j],blend);
                normals[j]=Vector3.LerpUnclamped(c[j],d[j],blend).normalized;
            }
            geometry.SetVertices(xyz,0,xyz.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
            geometry.SetNormals(normals);
        }

        static void Join(Transform sleeve, Vector3 from, Vector3 to, float length)
        {
            Vector3 line=to-from;
            sleeve.SetLocalPositionAndRotation(from,Quaternion.LookRotation(line,Vector3.right));
            sleeve.localScale=new Vector3(1,1,line.magnitude/length);
        }

        public void Animate(Vector3 center, Quaternion wheel, Vector3 eye, Vector3 contact, float reach,
                            float clear=0,int lever=0,Quaternion grasp=default,bool chartKey=false,bool column=false)
        {
            Flex(reach,lever);
            Quaternion angle=wheel*Quaternion.AngleAxis(side*(10-77*clear),Vector3.forward);
            // clear slides along the leather rim in wheel-local coordinates.
            Vector3 position=center+angle*new Vector3(side*.177f,0,0);
            if (reach>0)
            {
                // Uncurl before crossing the rim. Move around its outer edge for dashboard controls.
                bool behind=contact.z>center.z+.035f;
                bool low=contact.y<1.16f;
                Vector3 aim=new Vector3(behind?-side*.25f:0,low?-.86f:-.12f,1);
                if(chartKey)aim=new Vector3(.52f,-.20f,1);
                if(contact.x>.28f)aim=new Vector3(.89f,-.12f,.56f);
                if(contact.x<-.63f) aim=new Vector3(-1,-.43f,.56f);
                // The door handle and the stalk share a side, but the stalk
                // needs a forward press from below, clear of the left spoke.
                if(column)aim=new Vector3(.01f,.24f,1);
                var up=column?new Vector3(.08f,1,0):new Vector3(-side*.48f,1,0);
                Quaternion pointing=Quaternion.LookRotation(aim,up);
                Vector3 tip=new Vector3(side*.031f,.03616f,.07488f);
                Vector3 end=contact-pointing*tip;
                if(lever!=0){pointing=grasp;end=contact;}
                float f=Ease(.23f,1,reach);
                Vector3 around=behind
                    ? new Vector3(center.x+side*.365f,center.y,center.z-.145f)
                    : Vector3.Lerp(position,end,.55f)+new Vector3(side*.032f,.04f,-.12f);
                position=Vector3.Lerp(Vector3.Lerp(position,around,f),Vector3.Lerp(around,end,f),f);
                Vector3 withdrawal=new Vector3(side*.041f,0,-.102f*Ease(.16f,.32f,reach));
                position+=angle*withdrawal*(Ease(.11f,.225f,reach)*(1-Ease(.36f,.74f,reach)));
                angle=Quaternion.Slerp(angle,pointing, Ease(.24f,.84f,reach));
            }
            glove.SetLocalPositionAndRotation(position,angle);

            // Analytic two-link elbow with an outboard, downward bend. Allow the shoulder
            // to advance on long reaches from the rear-most seat.
            Vector3 wrist=position+angle*new Vector3(side*.034f,-.035f,-.114f);
            Vector3 pivot=eye+new Vector3(side*.188f,-.207f,-.053f);
            Vector3 axis=(wrist-pivot).normalized;
            float distance=Vector3.Distance(wrist,pivot);
            pivot+=axis*Mathf.Max(0,distance-.604f);
            distance=Mathf.Clamp(distance,.08f,.604f);
            const float upper=.313f, lower=.305f;
            float along=(upper*upper-lower*lower+distance*distance)/(2*distance);
            float drop=Mathf.Sqrt(Mathf.Max(0,upper*upper-along*along));
            Vector3 pole=Vector3.ProjectOnPlane(new Vector3(side*.45f,-1,-.13f),axis).normalized;
            Vector3 elbow=pivot+axis*along+pole*drop;
            Join(sleeve,elbow,wrist,lower);
            Join(shoulder,elbow,pivot,upper);
        }
    }

    void BuildIslandHands()
    {
        if (hide==null || !hide.source || !hide.slots[0])
        {
            Material MaterialFor(string label, string rgb, float smooth, float metal=0)
            {
                ColorUtility.TryParseHtmlString("#"+rgb,out var color);
                var m=Paint("Driver / "+label,color,smooth,metal);
                if (metal==0) CoachStock(m,label=="Twill" || label=="Ribs" || label=="Waxed thread",35,.88f);
                return m;
            }
            Material[] palette={
                MaterialFor("Buckskin","DF9861",.37f),MaterialFor("Oiled welting","8D5433",.44f),
                MaterialFor("Waxed thread","F5CB83",.25f),MaterialFor("Snap","D9A362",.45f,.72f),
                MaterialFor("Twill","4E7172",.24f),MaterialFor("Ribs","334547",.15f)
            };
            using var file=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Glove").bytes));
            hide=new GlovePart(file,"Cedar gloves",palette);
            gearGrip=FitBall(hide.positions[0]);
            wheelGrip=FitRim(hide.positions[0]);
            forearm=new GlovePart(file,"Jacket sleeve",palette);
            upperArm=new GlovePart(file,"Jacket shoulder",palette);
        }
        armsRoot=new GameObject("Driver").transform;
        armsRoot.SetParent(car,false);
        var lifetime=armsRoot.gameObject.AddComponent<IslandHands>();
        leftArm=new DriverArm(armsRoot,lifetime,-1);
        rightArm=new DriverArm(armsRoot,lifetime,1);
        TickIslandHands(Vector3.zero,0,false);
    }

    void TickIslandHands(Vector3 contact,float reach,bool left)
    {
        if (!armsRoot || !armsRoot.gameObject.activeSelf || !helm) return;
        Vector3 hub=car.InverseTransformPoint(helm.position);
        Quaternion rotation=Quaternion.Inverse(car.rotation)*helm.rotation;
        float clear=IsAtlas?Mathf.Max(consoleGrip,restGrip*(62f/77)):
            consoleGrip*(1-Mathf.SmoothStep(0,1,reach));
        int lever=!IsAtlas?0:reaching=="gear"?1:reaching=="brake"?2:0;
        Quaternion grasp=lever==1?coach["gear"].localRotation:
                         lever==2?coach["brake"].localRotation*Quaternion.Euler(90,0,0):Quaternion.identity;
        leftArm.Animate(hub,rotation,SeatEye,contact,left?reach:0,IsAtlas?columnGrip*(46f/77):0,
                        column:IsAtlas&&reaching=="beam");
        bool chartKey=IsAtlas&&(reaching=="scale"||reaching=="north"||reaching=="places");
        rightArm.Animate(hub,rotation,SeatEye,contact,left?0:reach,clear,lever,grasp,chartKey);
    }
}
