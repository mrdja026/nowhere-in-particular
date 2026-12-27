using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Lab
{
    // World-space sole centres, also the origins used by the imprint system.
    public Vector3 LeftBoot => WalkerVisible ? leftHiker.shoe.position : Vector3.zero;
    public Vector3 RightBoot => WalkerVisible ? rightHiker.shoe.position : Vector3.zero;
    public bool WalkerVisible => walker && walker.activeSelf;
    public int WalkerSteps { get; private set; }

    GameObject walker;
    Transform parka;
    WalkerSide leftHiker, rightHiker, swingFoot;
    Vector3 lastEye, swingOrigin, swingGoal;
    Quaternion swingAngle;
    float swingT, stepSpan, bodySwing, bodyDrop, legTurn;
    bool inStride;
    static GlovePart walkerBoot, walkerShin, walkerThigh, walkerCoat, walkerHood;
    static Mesh walkerGlove;

    void ResetWalker()
    {
        WalkerSteps=0;
        if (walker) walker.SetActive(false);
        inStride=false;
    }

    void DressWalker()
    {
        if (!walkerGlove || !walkerBoot.slots[0])
        {
            Material Finish(string label, string hex, float shine, float metal=0)
            {
                ColorUtility.TryParseHtmlString("#"+hex,out var rgb);
                var m=Paint("Walker / "+label,rgb,shine,metal);
                if(metal==0)m.SetTexture("_BaseColorMap",Grain('f'));
                return m;
            }
            Material[] palette={
                Finish("Waxed twill","406467",.18f),Finish("Storm flap","293D3F",.16f),
                Finish("Ticket pocket","54787A",.2f),Finish("Canvas","726751",.21f),
                Finish("Patch","4B4B40",.19f),Finish("Leather","9A5331",.37f),
                Finish("Rubber","282725",.26f),Finish("Lace","E7B35C",.24f),
                Finish("Hook","CB9254",.41f,.65f),Finish("Welt","613823",.44f)
            };
            using var file=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Walker").bytes));
            walkerBoot=new GlovePart(file,"Ridge boot",palette);
            walkerShin=new GlovePart(file,"Trouser cuff",palette);
            walkerThigh=new GlovePart(file,"Trail pocket",palette);
            walkerCoat=new GlovePart(file,"Storm parka",palette);
            walkerHood=new GlovePart(file,"Hood silhouette",palette);

            // Retain the driver's original leather gloves. A relaxed finger
            // curl shared by both hands needs no per-frame mesh writes.
            walkerGlove=Instantiate(hide.source);
            var xyz=walkerGlove.vertices;
            var normals=walkerGlove.normals;
            for(int i=0;i<xyz.Length;i++){
                xyz[i]=Vector3.Lerp(xyz[i],hide.positions[1][i],.85f);
                normals[i]=Vector3.Lerp(normals[i],hide.normals[1][i],.85f).normalized;
            }
            walkerGlove.vertices=xyz;
            walkerGlove.normals=normals;
            walkerGlove.RecalculateTangents();
        }
        walker=new GameObject("Surveyor");
        walker.transform.SetParent(transform,false);
        parka=walkerCoat.Attach(walker.transform,walkerCoat.source);
        var hood=walkerHood.Attach(parka,walkerHood.source);
        hood.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.ShadowsOnly;
        leftHiker=new WalkerSide(walker.transform,-1);
        rightHiker=new WalkerSide(walker.transform,1);
    }

    sealed class WalkerSide
    {
        public readonly int sign;
        public readonly Transform shoe;
        readonly Transform thigh, shin, shoulder, sleeve, glove;
        public WalkerSide(Transform root,int sign)
        {
            this.sign=sign;
            shoe=walkerBoot.Attach(root,walkerBoot.source);
            thigh=walkerThigh.Attach(root,walkerThigh.source);
            shin=walkerShin.Attach(root,walkerShin.source);
            glove=hide.Attach(root,walkerGlove);
            shoe.localScale=glove.localScale=new Vector3(sign,1,1);
            shoulder=upperArm.Attach(root,upperArm.source);
            sleeve=forearm.Attach(root,forearm.source);
        }

        public Vector3 Neutral(Vector3 centre, Quaternion facing) =>
            centre+facing*Vector3.right*(sign*.136f);

        public bool Place(Vector3 point,Quaternion facing,float lift=0,float toe=0)
        {
            bool grounded=Physics.Raycast(point+Vector3.up*.45f,Vector3.down,out var hit,
                                          .97f,trackMask,QueryTriggerInteraction.Ignore)
                          && hit.normal.y>.57f;
            Vector3 normal=grounded?hit.normal:Vector3.up;
            if(grounded)point=hit.point;
            var heading=facing*Quaternion.Euler(0,sign*9,0)*Vector3.forward;
            var angle=Quaternion.LookRotation(Vector3.ProjectOnPlane(heading,normal),normal);
            shoe.SetPositionAndRotation(point+normal*(lift+.002f),angle*Quaternion.Euler(toe,0,0));
            return grounded;
        }

        void Trouser(Transform t,Vector3 a,Vector3 b,float len,Vector3 forward)
        {
            Vector3 delta=b-a;
            t.SetPositionAndRotation(a,Quaternion.LookRotation(Vector3.ProjectOnPlane(forward,delta),delta));
            t.localScale=new Vector3(sign,delta.magnitude/len,1);
        }

        static void Sleeve(Transform t,Vector3 a,Vector3 b,float len,Vector3 right)
        {
            t.SetPositionAndRotation(a,Quaternion.LookRotation(b-a,right));
            t.localScale=new Vector3(1,1,(b-a).magnitude/len);
        }

        public void Pose(Vector3 pelvis, Quaternion facing,Transform coat,float sweep)
        {
            // Two-link knee, bent toward the toe. Stretch fabric at steep
            // changes in grade rather than pulling a planted sole off the ground.
            Vector3 forward=facing*Vector3.forward;
            Vector3 hip=pelvis+facing*new Vector3(sign*.102f,0,.031f);
            Vector3 ankle=shoe.TransformPoint(0,.105f,-.072f);
            Vector3 axis=(hip-ankle).normalized;
            float length=Vector3.Distance(hip,ankle);
            const float thighLength=.441f,shinLength=.421f;
            float along=(shinLength*shinLength-thighLength*thighLength+length*length)/(2*Max(.1f,length));
            float rise=Sqrt(Max(.0004f,shinLength*shinLength-along*along));
            Vector3 pole=Vector3.ProjectOnPlane(forward+shoe.forward*.5f,axis).normalized;
            Vector3 knee=ankle+axis*along+pole*rise;
            Trouser(shin,ankle,knee,shinLength,forward);
            Trouser(thigh,knee,hip,thighLength,forward);

            Vector3 right=coat.right;
            Vector3 pivot=coat.TransformPoint(sign*.201f,.464f,.008f);
            var upper=coat.rotation*Quaternion.Euler(9+sign*sweep*23,0,sign*13);
            var lower=coat.rotation*Quaternion.Euler(-27+sign*sweep*25,0,-sign*2);
            Vector3 elbow=pivot+upper*Vector3.down*.313f;
            Vector3 wrist=elbow+lower*Vector3.down*.305f;
            Sleeve(shoulder,elbow,pivot,.313f,right);
            Sleeve(sleeve,elbow,wrist,.305f,right);
            Quaternion palm=lower*Quaternion.Euler(93,sign*12,sign*8);
            glove.SetPositionAndRotation(wrist-palm*new Vector3(sign*.034f,-.035f,-.114f),palm);
        }
    }

    void TickWalker()
    {
        if (mode!="walk"){
            if (WalkerVisible) walker.SetActive(false);
            return;
        }
        bool replant=!WalkerVisible || (player-lastEye).sqrMagnitude>.64f;
        if(!walker)DressWalker();
        var facing=Quaternion.Euler(0,yaw,0);
        var floor=player-Vector3.up*1.65f;
        Vector3 motion=player-lastEye;
        motion.y=0;
        lastEye=player;
        // Pivot the hips towards a side step so the shins pass one another
        // instead of crossing through each other during lateral travel.
        var local=Quaternion.Inverse(facing)*motion;
        float turn=Atan2(local.x,Abs(local.z))*Rad2Deg*(local.z<-.0004f?-1:1);
        legTurn=replant?0:MoveTowards(legTurn,turn*.8f,Time.deltaTime*460);
        var legs=facing*Quaternion.Euler(0,legTurn,0);
        var centre=floor-facing*Vector3.forward*.116f;
        if(replant){
            walker.SetActive(true);
            leftHiker.Place(leftHiker.Neutral(centre,legs),legs);
            rightHiker.Place(rightHiker.Neutral(centre,legs),legs);
            swingFoot=leftHiker;
            inStride=false;
            bodySwing=bodyDrop=0;
        }
        else
            AdvanceWalker(centre,legs,motion);

        // Counter-rotate chest and arms. Breathing and weight shift stay
        // below the eye so the camera, interaction ray and framing are steady.
        float breath=Sin(Time.time*1.9f);
        Vector3 pelvis=floor+facing*new Vector3(.013f*bodySwing,.961f-bodyDrop,-.325f);
        parka.SetPositionAndRotation(pelvis+Vector3.up*(.004f*breath),
            facing*Quaternion.Euler(1.4f+.45f*breath,bodySwing*4,bodySwing*1.5f));
        leftHiker.Pose(pelvis,legs,parka,bodySwing);
        rightHiker.Pose(pelvis,legs,parka,bodySwing);
    }

    void AdvanceWalker(Vector3 centre,Quaternion facing,Vector3 motion)
    {
        float distance=motion.magnitude;
        bool moving=distance>.00001f;
        float dt=Time.deltaTime;
        const float pace=.735f;
        if(!inStride){
            // Turning in place and stopping both get short settling steps.
            Vector3 l=LeftBoot-leftHiker.Neutral(centre,facing);
            Vector3 r=RightBoot-rightHiker.Neutral(centre,facing);
            l.y=r.y=0;
            float dl=l.sqrMagnitude, dr=r.sqrMagnitude;
            if(!moving){
                bodySwing=MoveTowards(bodySwing,0,dt*6);
                bodyDrop=MoveTowards(bodyDrop,0,dt*.42f);
                if(Max(dl,dr)<.0081f)return;
                swingFoot=dl>dr?leftHiker:rightHiker;
            }
            else if(Max(dl,dr)<.03f){
                swingFoot=Vector3.Dot(facing*Vector3.right,motion)>0?rightHiker:leftHiker;
            }
            stepSpan=Max(dl,dr)<.03f?pace*.5f:pace;
            swingOrigin=swingFoot.shoe.position;
            swingGoal=swingFoot.Neutral(centre,facing)+motion.normalized*(stepSpan+pace*.5f-distance);
            swingAngle=swingFoot.shoe.rotation;
            swingT=0;
            inStride=true;
        }
        swingT=Min(1,swingT+(moving?distance/stepSpan:dt*3.45f));
        float p=SmoothStep(0,1,swingT);
        float arc=Sin(swingT*PI);
        Vector3 goal=swingFoot.Neutral(centre,facing);
        if(moving)goal+=motion.normalized*((1-swingT)*stepSpan+.5f*pace);
        swingGoal=Vector3.MoveTowards(swingGoal,goal,moving?distance*2:dt*3.8f);
        Vector3 point=Vector3.Lerp(swingOrigin,swingGoal,p);
        point.y=centre.y;
        bool contact=swingFoot.Place(point,facing,arc*(moving?.122f:.058f),
            moving?arc*(25-42*swingT):0);
        swingFoot.shoe.rotation=Quaternion.Slerp(swingAngle,swingFoot.shoe.rotation,Min(1,p*2));
        if(moving){
            bodySwing=MoveTowards(bodySwing,swingFoot.sign*(2*p-1),dt*17);
            bodyDrop=MoveTowards(bodyDrop,.066f-.05f*arc,dt*.84f);
        }
        if(swingT<1)return;
        if(contact && (swingOrigin-swingFoot.shoe.position).sqrMagnitude>.0025f){
            WalkerSteps++;
            stepWeight=moving?Lerp(.68f,1.04f,InverseLerp(.15f,1.6f,distance/Max(.001f,dt))):.46f;
            BootContact(swingFoot.shoe.position,swingFoot.shoe.rotation,swingFoot.sign<0);
        }
        swingFoot=swingFoot==leftHiker?rightHiker:leftHiker;
        inStride=false;
    }
}
