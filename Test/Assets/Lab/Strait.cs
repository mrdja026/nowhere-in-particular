using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clockwise tide roads. An island's (u,v) axes point to the previous and
/// next island respectively. Keep the first two tangents on the axes so
/// junctions and bridge seats have exact, seed-independent landing points.
/// </summary>
public static partial class Strait
{
    public const float Fork=352f, Parking=290f;
    static readonly string[] Surfaces={"gravel","track","dirt","gravel"};

    public static void Layout(Atlas map,bool alternative)
    {
        for(int id=0;id<8;id++){
            int n=id%4;
            bool pass=id>=4;
            var origin=map.centres[n];
            var u=(map.centres[(n+3)%4]-origin).normalized;
            var v=(map.centres[(n+1)%4]-origin).normalized;
            var rand=new System.Random(unchecked(map.seed*77617+id*3097));
            float Pick(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rand.NextDouble());
            var knots=new List<Vector3>();
            // Preserve bridge lengths and departure geometry in physical metres.
            // Extend the quiet approach before the first turn of each pass.
            void Add(float x,float z)=>knots.Add(2*(x*u+z*v));
            if(!pass){
                float bend=Pick(-52,134);
                // A sweep to the coast or a deep inland cut between the heads.
                Add(700,0); Add(398,0); Add(325,0); Add(252,0);
                Add(186,Pick(-38,48)+.32f*bend); Add(bend,bend+Pick(-19,19));
                Add(Pick(-38,48)+.32f*bend,186); Add(0,252); Add(0,325); Add(0,398); Add(0,700);
            }
            else{
                Add(700-Fork*.5f,0); Add(436,-32);
                switch(n){
                    case 0:
                        // The flat midway tangent borders the old falls and lodge.
                        float bay=Pick(269,370);
                        Add(Pick(206,256),-91); Add(Pick(147,259),-227);
                        Add(Pick(-24,88),-bay); Add(-86,-bay);
                        Add(-bay,-86); Add(-bay,Pick(10,135));
                        Add(Pick(-225,-139),Pick(167,250)); Add(-80,254);
                        break;
                    case 1:
                        // Two alternating contour folds. Keep the radii large
                        // enough for the Kestrel even on the full-lock ascent.
                        float spur=Pick(145,258);
                        Add(245,-93); Add(34,-86); Add(16,-221); Add(spur,-226);
                        Add(spur+10,-363); Add(Pick(-109,-27),-373);
                        Add(-245,-301); Add(-339,-147); Add(-169,-95);
                        Add(-41,-81); Add(-71,59); Add(-311,36);
                        Add(-314,177); Add(-154,222); Add(-99,275);
                        break;
                    case 2:
                        float mesa=Pick(228,335);
                        Add(240,-83); Add(Pick(242,339),-237);
                        Add(Pick(63,125),-354); Add(-68,-mesa);
                        Add(-216,-mesa); Add(-338,-95);
                        Add(-mesa,Pick(34,88)); Add(-118,169);
                        Add(-87,280);
                        break;
                    default:
                        // Tidal causeways on the exposed south-east shelf.
                        Add(275,-74);
                        for(int k=0;k<=8;k++){
                            float a=Mathf.Lerp(-38,-232,k/8f)*Mathf.Deg2Rad;
                            float r=Pick(468,532);
                            Add(r*Mathf.Cos(a),r*Mathf.Sin(a));
                            if(k==8)Add(-74,275);
                        }
                        break;
                }
                Add(-32,436); Add(0,700-Fork*.5f);
            }
            var points=Fair(knots,alternative,out float length);
            float inset=pass?53:471;
            float rise=pass?n switch {0=>3,1=>59,2=>27,_=>4}:n switch {0=>10,1=>18,2=>13,_=>3};
            float ramp=.5f*length-inset-(pass?53:16);
            // Parabolic vertical easements bracketing a uniform grade.
            rise=Mathf.Min(rise,.105f*.8f*ramp);
            for(int i=0;i<points.Length;i++){
                float d=length*Math.Min(i,points.Length-1-i)/(points.Length-1);
                float t=Mathf.Clamp01((d-inset)/ramp);
                float h=t<.2f?2.5f*t*t:t>.8f?.8f-2.5f*(1-t)*(1-t):t-.1f;
                // Two wooded saddles flank the falls. Preserve the inlet's
                // junctions, passing bays and low bench through the lodge.
                float crest=0;
                if(id==4){
                    float run=Mathf.Max(1,.5f*length-575);
                    float slope=Mathf.Sin(Mathf.PI*Mathf.Clamp01((d-305)/run));
                    crest=Mathf.Min(28,.025f*run)*slope*slope;
                }
                points[i]+=origin+Vector3.up*(8+crest+rise*h/.8f);
            }
            if(pass){
                var trunk=map.roads[n];
                points[0]=trunk.At(Fork);
                points[points.Length-1]=trunk.At(trunk.length-Fork);
            }
            bool bore=id==1;
            map.Add(n,pass,points,pass?Surfaces[n]:"asphalt",bore?length*.5f-53:-1,bore?length*.5f+53:-1);
        }
    }

    // Uniform cubic B-spline vs. quadratic midpoint rounding over identical
    // survey poles. Resample by plan distance before fitting grades.
    static Vector3[] Fair(List<Vector3> poles,bool quadratic,out float length)
    {
        int count=poles.Count;
        var dense=new List<Vector3>();
        Vector3 P(int i)=>poles[Math.Max(0,Math.Min(count-1,i))];
        for(int i=quadratic?0:-1;i<count;i++){
            var a=P(i-1);var b=P(i);var c=P(i+1);var d=P(i+2);
            for(int j=0;j<192;j++){
                float t=j/192f,u=1-t;
                dense.Add(quadratic?
                    ((a+b)*(u*u)+4*(u*t)*b+(b+c)*(t*t))*.5f:
                    (a*(u*u*u)+b*(4-6*t*t+3*t*t*t)+c*(4-6*u*u+3*u*u*u)+d*(t*t*t))/6);
            }
        }
        dense.Add(poles[count-1]);
        float[] chain=new float[dense.Count];
        for(int j=1;j<dense.Count;j++)chain[j]=chain[j-1]+Vector3.Distance(dense[j-1],dense[j]);
        length=chain[chain.Length-1];
        int segments=Mathf.CeilToInt(length/2);
        var line=new Vector3[segments+1];
        line[0]=poles[0];line[segments]=poles[count-1];
        int k=1;
        for(int j=1;j<segments;j++){
            float s=j*length/segments;
            while(chain[k]<s)k++;
            line[j]=Vector3.Lerp(dense[k-1],dense[k],Mathf.InverseLerp(chain[k-1],chain[k],s));
        }
        return line;
    }
}
