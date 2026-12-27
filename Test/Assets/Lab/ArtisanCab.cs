using System.Collections.Generic;
using UnityEngine;

// Mechanical pivots belong to IslandCab. Swap only the render data so the
// steering and reach solvers, trim glass, ink and telltales stay registered.
public partial class Lab
{
    static readonly List<CoachPart> artisanFittings = new();

    void FitArtisanCab()
    {
        if (Arg("-nipCab") == "stock") return;
        if (artisanFittings.Count == 0 || !artisanFittings[0].mesh || !artisanFittings[0].slots[0])
        {
            var wear = Resources.Load<Texture2D>("ArtisanCab/Patina");
            var normal = Resources.Load<Texture2D>("ArtisanCab/PatinaBump");
            if (!wear || !normal || wear.width != 2048 || normal.width != 2048 ||
                wear.height != 1024 || normal.height != 1024)
                throw new System.IO.InvalidDataException("Cab finish atlas missing or undersized");

            // These four tags belong to the new shell only. The rim keeps
            // the calibrated, full-scale hide and its circumferential UVs.
            void FinishPanel(string tag, float shine, float relief)
            {
                var m = CoachFinish(tag);
                m.EnableKeyword("_NORMALMAP");
                m.SetTexture("_BaseColorMap", wear);
                m.SetTexture("_NormalMap", normal);
                m.SetTextureScale("_BaseColorMap", Vector2.one);
                m.SetTextureScale("_NormalMap", Vector2.one);
                m.SetFloat("_NormalScale", relief);
                m.SetFloat("_Smoothness", shine);
            }
            FinishPanel("BCB4A1s", .48f, .74f);
            FinishPanel("D47D3Ep", .43f, .58f);
            FinishPanel("485D5Bp", .32f, .56f);
            FinishPanel("EDDCB8p", .39f, .45f);
            ReadCoach("ArtisanCab/Shell", artisanFittings);
            if (artisanFittings.Count != 13)
                throw new System.IO.InvalidDataException("Cab fittings missing");
        }
        foreach (var part in artisanFittings)
        {
            var target = coach[part.id];
            target.GetComponent<MeshFilter>().sharedMesh = part.mesh;
            target.GetComponent<MeshRenderer>().sharedMaterials = part.slots;
        }
    }
}