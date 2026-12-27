using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class Lab
{
    // These CoachFinish tints are reserved for this set. The tab shares the
    // webbing finish and only the overlay uses a journey-specific material.
    static readonly List<CoachPart> roofLoad = new();
    static Color[] porterColours;
    static float[] porterSmoothness;
    static bool[] porterWoven;
    Transform porterTab;
    Vector3 porterVelocity;
    Vector2 porterAngles, porterSpring;
    float porterDamp;
    bool porterHasVelocity;

    void MountPorter()
    {
        if (roofLoad.Count == 0 || !roofLoad[0].mesh || !roofLoad[0].slots[0])
        {
            ReadCoach("Porter/Carrier",roofLoad);
            var finishes = roofLoad[0].slots;
            porterColours = new Color[finishes.Length];
            porterSmoothness = new float[finishes.Length];
            porterWoven = new bool[finishes.Length];
            for (int i=0; i<finishes.Length; i++)
            {
                var m = finishes[i];
                // Re-establish dry values if the mesh was unloaded but the
                // material cache survived a journey change.
                var name = m.name;
                ColorUtility.TryParseHtmlString("#" + name.Substring(name.Length-7,6),out porterColours[i]);
                char finish = name[name.Length-1];
                porterWoven[i] = finish=='f';
                porterSmoothness[i] = finish switch
                {
                    's' => .53f, 'm' => .74f, 'p' => .37f, 't' => .26f, _ => .18f
                };
                m.SetColor("_EmissiveColor",Color.black);
            }
        }
        foreach (var part in roofLoad)
        {
            var node = Knob(car,part.origin,part.id);
            node.gameObject.AddComponent<MeshFilter>().sharedMesh = part.mesh;
            var renderer = node.gameObject.AddComponent<MeshRenderer>();
            if (part.id == "Porter snow")
            {
                renderer.sharedMaterial = powder;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.enabled = false;
                snowyPanels.Add(renderer);
            }
            else
            {
                renderer.sharedMaterials = part.slots;
                if (part.id == "Porter tab") porterTab = node;
            }
        }
        porterDamp = -1;
        porterHasVelocity = false;
        porterAngles = porterSpring = Vector2.zero;
        WetPorter();
    }

    void WetPorter()
    {
        if (Mathf.Abs(CoatWet-porterDamp)<.01f) return;
        porterDamp = CoatWet;
        var finishes = roofLoad[0].slots;
        for (int i=0; i<finishes.Length; i++)
        {
            var m = finishes[i];
            bool woven = porterWoven[i];
            var dry = porterColours[i];
            float shade = 1 - porterDamp*(woven ? .25f : .08f);
            m.SetColor("_BaseColor",new Color(dry.r*shade,dry.g*shade,dry.b*shade,dry.a));
            m.SetFloat("_Smoothness",Mathf.Lerp(porterSmoothness[i],woven ? .47f : .83f,porterDamp));
        }
    }

    void TickPorter()
    {
        if (!porterTab) return;
        WetPorter();
        float dt = Time.deltaTime;
        if (!body || dt<=0) return;
        // Only the free strap end swings. Damp between fixed physics samples
        // and cap movement inside the rail clearance even after a reset.
        Vector3 velocity = body.linearVelocity;
        Vector3 change = porterHasVelocity ? velocity-porterVelocity : Vector3.zero;
        porterVelocity = velocity;
        porterHasVelocity = true;
        var accel = car.InverseTransformDirection(change)/dt;
        float windLoad = Mathf.Clamp01(speed*.048f);
        var target = new Vector2(Mathf.Clamp(accel.z*1.15f+windLoad*9,-2,14),
                                 Mathf.Clamp(-accel.x*1.6f,-19,19));
        porterAngles = Vector2.SmoothDamp(porterAngles,target,ref porterSpring,.115f,180,dt);
        porterTab.localRotation = Quaternion.Euler(porterAngles.x,0,porterAngles.y);
    }
}
