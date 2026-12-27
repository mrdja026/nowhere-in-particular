using System.Collections.Generic;
using UnityEngine;

// Rigid components follow the existing suspension samples. No extra bodies,
// collision shapes, transforms on the physics side, or fixed updates.
public partial class Lab
{
    static readonly List<CoachPart> hardware = new();
    readonly Transform[] bridges = new Transform[2], dampers = new Transform[4];
    Material treadRubber, sideRubber;
    float lastTreadStain, lastTreadDamp, lastTreadSnow;

    // A shared HDRP tangent-space variant is serialized in CoachLit.mat so
    // player shader stripping cannot discard the material's normal pass.
    static void CoachStock(Material m, bool twill, float uvMillimetres, float depth=1)
    {
        string stock=twill ? "Coach/Twill" : "Coach/Hide";
        var dye=Resources.Load<Texture2D>(stock);
        var bump=Resources.Load<Texture2D>(stock+"Bump");
        if(!dye || !bump || dye.height!=1024 || bump.height!=1024)
            throw new System.IO.InvalidDataException("Missing or incorrect stock " + stock);
        m.EnableKeyword("_NORMALMAP");
        m.SetTexture("_BaseColorMap",dye);
        m.SetTexture("_NormalMap",bump);
        m.SetFloat("_NormalScale",depth);
        var scale=twill ? new Vector2(uvMillimetres/43.75f,uvMillimetres/100f)
                       : Vector2.one*(uvMillimetres/400f);
        m.SetTextureScale("_BaseColorMap",scale);
        m.SetTextureScale("_NormalMap",scale);
    }

    static Transform MountCoachPart(string name, Transform parent)
    {
        var part = hardware.Find(x => x.id == name);
        var node = new GameObject(name).transform;
        node.SetParent(parent,false);
        node.localPosition=part.origin;
        node.gameObject.AddComponent<MeshFilter>().sharedMesh=part.mesh;
        node.gameObject.AddComponent<MeshRenderer>().sharedMaterials=part.slots;
        return node;
    }

    void MountRunningGear()
    {
        if (hardware.Count == 0 || !hardware[0].mesh || !hardware[0].slots[0])
            ReadCoach("Coach/Hardware", hardware);

        // Keep the hinge, latch, rear view camera and panel precipitation hook.
        // As in the source panel, vertices are relative to the vehicle origin.
        var gate = leaves["boot"].pivot.GetChild(0);
        var part = hardware.Find(x => x.id == "Gate");
        gate.GetComponent<MeshFilter>().sharedMesh = part.mesh;
        gate.GetComponent<MeshRenderer>().sharedMaterials = part.slots;
        MountCoachPart("Left trim",leaves["door"].pivot.GetChild(0));
        MountCoachPart("Right trim",leaves["passenger"].pivot.GetChild(0));
        MountCoachPart("Rear glass",gate);
        MountCoachPart("Cab trim",car);
        MountCoachPart("Dipping lever",car).localRotation=Quaternion.Euler(-6,18,0);
        var spare = MountCoachPart("Rubber",gate);
        spare.SetLocalPositionAndRotation(new Vector3(.15f,1.185f,-2.18f),
                                          Quaternion.Euler(0,180,0));
        MountCoachPart("Underside",car);
        for (int i=0; i<4; i++)
        {
            // The rain effect obtains a pooled cube from one of the original
            // tread children. Preserve its mesh reference and child ordering.
            foreach (Transform child in rims[i]) child.gameObject.SetActive(false);
            var hub = MountCoachPart("Rubber",rims[i]);
            hub.localRotation = Quaternion.Euler(0,(i%2==0 ? -90 : 90),0);
            dampers[i] = MountCoachPart("Shock",car);
            if (i<2) bridges[i] = MountCoachPart("Live axle",car);
        }
        treadRubber = CoachFinish("393733u");
        sideRubber = CoachFinish("242423u");
        lastTreadStain = lastTreadDamp = lastTreadSnow = -1;
    }

    void TickRunningGear()
    {
        for(int j=0; j<2; j++)
        {
            Vector3 a = rims[2*j].localPosition, b = rims[2*j+1].localPosition;
            var axis = Quaternion.FromToRotation(Vector3.right,b-a);
            var middle = (a+b)*.5f;
            bridges[j].SetLocalPositionAndRotation(middle,axis);
            for(int k=0; k<2; k++)
            {
                int sign = k*2-1;
                var damper = dampers[2*j+k];
                Vector3 socket = middle + axis*new Vector3(sign*.422f,-.042f,0);
                Vector3 travel = new Vector3(sign*.303f,.713f,a.z)-socket;
                damper.SetLocalPositionAndRotation(socket,Quaternion.FromToRotation(Vector3.up,travel));
                damper.localScale = new Vector3(1,travel.magnitude/.35f,1);
            }
        }

        float stain = Mathf.Clamp01(CoatMud+CoatDirt), water = CoatWet;
        if (Mathf.Abs(stain-lastTreadStain)<.01f && Mathf.Abs(water-lastTreadDamp)<.01f
            && Mathf.Abs(CoatSnow-lastTreadSnow)<.01f) return;
        lastTreadStain = stain;
        lastTreadDamp = water;
        lastTreadSnow = CoatSnow;
        var clay = Color.Lerp(new Color(.51f,.39f,.26f),new Color(.31f,.22f,.15f),water);
        var pack = new Color(.73f,.75f,.77f);
        treadRubber.SetColor("_BaseColor",Color.Lerp(Color.Lerp(new Color(.245f,.238f,.217f),clay,stain),pack,CoatSnow*.52f));
        sideRubber.SetColor("_BaseColor",Color.Lerp(Color.Lerp(new Color(.17f,.168f,.159f),clay,stain*.72f),pack,CoatSnow*.22f));
        sideRubber.SetFloat("_Smoothness",.25f+water*.33f);
        treadRubber.SetFloat("_Smoothness",.21f+water*.26f);
    }
}
