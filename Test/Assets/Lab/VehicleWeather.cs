using UnityEngine;
using UnityEngine.Rendering;
using WatchCoat = System.Diagnostics.Stopwatch;
using static UnityEngine.Mathf;

public partial class Lab
{
    public bool GlassFine = true;
    public float CoatMud { get; private set; }
    public float CoatDirt { get; private set; }
    public float CoatWet { get; private set; }
    public float CoatSnow { get; private set; }
    public float CoatFrost { get; private set; }
    public float GlassCover { get; private set; }
    public float CoatMs { get; private set; }

    // The two arms share one crank. Sector 96 is all glass beyond blade reach.
    const int Sectors = 96, PaneW = 224, PaneH = 80;
    readonly float[] paneSnow = new float[Sectors+1], paneFrost = new float[Sectors+1],
                     paneRain = new float[Sectors+1], opacity = new float[Sectors+1];
    readonly byte[] paneSectors = new byte[PaneW*PaneH], iceThreshold = new byte[PaneW*PaneH];
    readonly Color32[] icePixels = new Color32[PaneW*PaneH];
    Texture2D iceMap;
    Material iceFinish;
    Renderer icePane;
    float heater, prevCrank, iceClock, beadTime, shedClock, shedPower, coatAge;
    bool iceDirty;

    public void SetCoat(float mud, float snow, float frost)
    {
        CoatMud = Clamp01(mud);
        CoatDirt = 0;
        CoatSnow = Clamp01(snow);
        CoatFrost = Clamp01(frost);
        CoatWet = Max(CoatMud, temp >= 0 && weather != "fog" ? Clamp01(precip) : 0);
        float rain = temp >= 0 && weather != "fog" ? Clamp01(precip) : 0;
        System.Array.Fill(paneRain, rain);
        System.Array.Fill(paneSnow, CoatSnow);
        System.Array.Fill(paneFrost, CoatFrost);
        GlassCover = Clamp01(CoatSnow*.52f + CoatFrost*.37f + rain*.28f);
        heater=0;
        prevCrank = bladeSweep;
        coatAge = age;
        iceClock = beadTime = shedClock = shedPower = 0;
        iceDirty = true;
    }

    void ResetCoat()
    {
        GlassFine = true;
        SetCoat(0,0,0);
        CoatWet = GlassCover = 0;
        System.Array.Clear(paneRain, 0, paneRain.Length);
    }

    // CabCoach exports the rubber lips at y = 266 ± 196.5 mm in blade space.
    static byte BladeSector(float x, float y)
    {
        float dx = x - (x < .02f ? -.702f : .082f);
        float r2 = dx*dx + y*y;
        if (r2 < .0695f*.0695f || r2 > .4625f*.4625f) return Sectors;
        float theta = Atan2(-dx,y)*Rad2Deg + 89;
        return theta < 0 || theta >= Sectors ? (byte)Sectors : (byte)theta;
    }

    void BuildCoat()
    {
        BuildPanels();
        iceMap = new Texture2D(PaneW,PaneH,TextureFormat.RGBA32,false)
        {
            name = "Rimed screen", wrapMode = TextureWrapMode.Clamp
        };
        iceFinish = CoatMaterial("Ice crystals", iceMap, .48f);
        iceFinish.SetColor("_BaseColor", new Color(.82f,.91f,.98f));
        iceFinish.SetFloat("_Smoothness",.57f);
        var pane = GameObject.CreatePrimitive(PrimitiveType.Quad);
        pane.name = "Outer windscreen";
        pane.GetComponent<Collider>().enabled = false;
        Destroy(pane.GetComponent<Collider>());
        pane.transform.SetParent(car,false);
        pane.transform.localScale = new Vector3(1.58f,.54f,1);
        pane.transform.localPosition = new Vector3(0,1.61f,.682f);
        icePane = pane.GetComponent<Renderer>();
        icePane.shadowCastingMode = ShadowCastingMode.Off;
        icePane.sharedMaterial = iceFinish;
        icePane.enabled = false;
        var noise = new System.Random(534);
        for (int j=0,k=0; j<PaneH; j++)
        for (int i=0; i<PaneW; i++,k++)
        {
            float u = (i+.5f)/PaneW, v = (j+.5f)/PaneH;
            paneSectors[k] = BladeSector((u-.5f)*1.58f, v*.54f);
            float rim = Max(0,1-Min(Min(i,PaneW-1-i),Min(j,PaneH-1-j))*.072f);
            float grain = .51f*PerlinNoise(i*.076f,j*.12f) + .49f*(float)noise.NextDouble();
            iceThreshold[k] = (byte)(255*Clamp01(grain - .39f*rim - .14f*(1-v)));
            byte shade = (byte)(185+68*grain);
            icePixels[k] = new Color32(shade,shade,shade,0);
        }
        iceDirty = true;
    }

    void FreeCoat()
    {
        if (iceFinish) Destroy(iceFinish);
        if (iceMap) Destroy(iceMap);
        FreePanels();
    }

    void TickCoat()
    {
        long start = WatchCoat.GetTimestamp();
        // Use journey age so explicit advance and a frozen weather rate affect
        // both ground and vehicle. The crank still follows real elapsed time.
        float dt = Max(0,age-coatAge);
        coatAge=age;
        float rush = Clamp01(Abs(speed)/19);
        bool tunnel = localSite.road>=0 && localSite.distance<5 && atlas.roads[localSite.road].Tunnel(localSite.station)
            && car.position.y < localSite.gradeY+6;
        float input = tunnel || weather=="fog" ? 0 : Clamp01(precip);
        float rain = temp>=0 ? input : 0, flakes = input-rain;
        float warm = Clamp01(temp/14), cold = Clamp01(-temp/7);
        float dry = (1-input)*(.001f+.014f*warm+.011f*rush);
        float thaw = Min(CoatSnow, dt*(.023f*warm + .055f*rain));
        // Advancing weather by minutes does not advance wheel travel.
        float motion = Min(Time.deltaTime,dt);
        float shed = Min(CoatSnow-thaw, motion*rush*rush*.093f);
        CoatSnow = Clamp01(CoatSnow-thaw-shed + flakes*dt*.033f*(1-.78f*rush));
        CoatWet = Clamp01(CoatWet + dt*(rain*.21f-dry) + thaw);

        float drive = contacts>0 ? rush : 0;
        float soil = surface=="mud" ? 1 : surface=="dirt" ? .78f : surface=="gravel" ? .4f : .025f;
        float muck = Max(mud, surface=="mud" ? .6f : wet*.35f);
        float rinse = dt*(rain*.011f + (surface=="water" ? drive*.11f : 0));
        // The lower panels stay damp in spray, even after the rain ends.
        float crust = Min(CoatMud,dt*dry*.42f*(1-.85f*drive*wet));
        CoatMud = Clamp01(CoatMud-crust-rinse + motion*drive*soil*muck*.15f);
        CoatDirt = Clamp01(CoatDirt+crust-rinse + motion*drive*soil*(1-muck)*.035f);
        DrawPanels();
        shedPower = Max(shed>0 ? rush : 0, shedPower-Time.deltaTime*2.5f);
        if (shedPower>.12f) DrawShedding();

        UpdateFilm(dt, rush, rain, flakes, warm, cold, dry);
        CoatMs = (float)(1000.0*(WatchCoat.GetTimestamp()-start)/WatchCoat.Frequency);
    }

    void UpdateFilm(float dt,float rush,float rain,float flakes,float warm,float cold,float dry)
    {
        float a = 48*(1-Cos(prevCrank)), b = 48*(1-Cos(bladeSweep));
        float lo = Min(a,b), hi = Max(a,b);
        // Include reversal and park even if a long frame straddles an endpoint.
        if (prevCrank<PI && bladeSweep>=PI) hi = Sectors;
        if (bladeSweep<prevCrank) lo = 0;
        bool moving = prevCrank!=bladeSweep;
        prevCrank = bladeSweep;
        // Real elapsed crank time, even when a study fixes the weather clock.
        heater=MoveTowards(heater,ignition&&wipers?1:0,Time.deltaTime*(wipers?.69f:.087f));
        float freeze = cold*(.007f+.021f*flakes);
        float melt = .061f*warm + .18f*rain + (ignition ? .011f : 0);
        float glassSnow = 0, glassRain = 0, glassIce = 0, mean = 0;
        int stride=GlassFine ? 1 : Sectors;
        for (int i=0; i<=Sectors; i+=stride)
        {
            float heat=Time.deltaTime*heater;
            float thaw = Min(paneSnow[i],dt*melt+heat*.39f);
            float deice = Min(paneFrost[i],dt*melt*.51f+heat*.22f);
            float f = Clamp01(paneFrost[i]-deice+dt*freeze);
            float s = Clamp01(paneSnow[i]-thaw+dt*(flakes*(.064f+.024f*rush)-.045f*rush));
            float r = Clamp01(paneRain[i]+thaw+deice+dt*(rain*(.59f+.34f*rush)-dry*2.7f-cold*.18f));
            // A coarse candidate clears the entire swept area at midstroke.
            float index = GlassFine ? i+.5f : 48;
            if (moving && i!=Sectors && index>=lo-.65f && index<=hi+.65f)
            {
                s = Min(s,.014f);
                r = Min(r,.012f);
                f = Min(f,.27f);
            }
            paneSnow[i]=s; paneRain[i]=r; paneFrost[i]=f;
            opacity[i] = Clamp01(.52f*s+.37f*f);
            glassSnow=Max(glassSnow,s); glassRain=Max(glassRain,r); glassIce=Max(glassIce,f);
            // Two annular sectors cover approximately 41% of the screen.
            mean += Clamp01(opacity[i]+r*.28f)*(i==Sectors ? .59f : .41f*stride/Sectors);
        }
        if (!GlassFine)
        {
            // Broadcast to both render paths. This also allows a seamless
            // transition back to fine sectors without reviving stale deposits.
            System.Array.Fill(paneSnow,paneSnow[0],0,Sectors);
            System.Array.Fill(paneRain,paneRain[0],0,Sectors);
            System.Array.Fill(paneFrost,paneFrost[0],0,Sectors);
            System.Array.Fill(opacity,opacity[0],0,Sectors);
        }
        GlassCover = mean;
        CoatFrost = glassIce;
        if (glassSnow+glassIce>.018f)
        {
            iceClock-=Time.deltaTime;
            if (iceDirty || iceClock<=0)
            {
                for (int k=0; k<icePixels.Length; k++)
                {
                    float amount = opacity[paneSectors[k]];
                    icePixels[k].a = amount>.009f && iceThreshold[k] < amount*222 ? (byte)255 : (byte)0;
                }
                iceMap.SetPixels32(icePixels);
                iceMap.Apply(false,false);
                iceDirty = false;
                iceClock = moving ? .016f : .1f;
            }
            icePane.enabled=true;
        }
        else { icePane.enabled=false; iceDirty=true; }
        if (glassRain>.04f) DrawBeads(dt,rush);
    }

    void DrawBeads(float dt,float rush)
    {
        beadTime = Repeat(beadTime+dt*(1+rush),540);
        int count=0;
        var matrix = car.localToWorldMatrix;
        for (int i=0;i<sheet.Length;i++)
        {
            float x = Repeat(.781694f*i,1.56f)-.78f;
            float q = (i%31)/30f;
            float y = Repeat(i*.31572f-beadTime*q*q*q*q*.035f,.54f);
            float wetness = paneRain[BladeSector(x,y)];
            float size = wetness*(.0018f+(i%11)*.00052f);
            if (size<.0014f) continue;
            sheet[count++] = matrix*Matrix4x4.TRS(new Vector3(x,1.34f+y,.685f),Quaternion.identity,
                new Vector3(size,size*(1+q*q*1.62f),size*.4f));
        }
        if(count>0) Graphics.RenderMeshInstanced(new RenderParams(wetDrop)
            {shadowCastingMode=ShadowCastingMode.Off,layer=8},coatBead,0,sheet,count);
    }
}
