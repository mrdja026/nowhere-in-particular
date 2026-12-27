using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class Lab
{
    static readonly Vector3 chartOrigin = new(.052f,1.427f,.240f);
    static readonly List<CoachPart> chartParts = new();
    readonly Dictionary<string,Transform> chartButtons = new();
    readonly float[] sightTime = new float[4];
    public readonly bool[] discovered = new bool[4];
    public bool ChartFocus { get; set; }
    ChartMap chart;
    Material chartGlass;
    int chartScale, chartPlace;
    bool chartRotates;
    float chartRefresh, chartTimeout;

    // The case uses the same millimetre origins, finish library and moving
    // contact frames as the original vehicle. Only the face is a dynamic map.
    void BuildChart()
    {
        if(chartParts.Count==0 || !chartParts[0].mesh) ReadCoach("Chart",chartParts);
        chartButtons.Clear();
        var support=CoachFinish("141B1Et");
        Box("Swivel base",car,new(.049f,1.335f,.384f),new(.125f,.018f,.073f),support);
        Box("Chart bracket",car,new(.049f,1.374f,.375f),new(.068f,.087f,.025f),support);
        Box("Chart support",car,new(.049f,1.405f,.320f),new(.048f,.021f,.121f),support);
        var chassis=Knob(car,chartOrigin,"Field receiver");
        chassis.localRotation=Quaternion.Euler(12,27,0);
        foreach(var part in chartParts){
            var t=Knob(chassis,part.origin,part.id);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=part.mesh;
            var render=t.gameObject.AddComponent<MeshRenderer>();
            render.sharedMaterials=part.slots;
            render.shadowCastingMode=ShadowCastingMode.Off;
            if(part.id=="receiver")continue;
            chartButtons.Add(part.id,t);
            RegisterCab(part.id,Knob(t,Vector3.back*.005f,"Key cap"));
        }
        var glass=GameObject.CreatePrimitive(PrimitiveType.Quad);
        glass.name="Survey chart";
        glass.transform.SetParent(chassis,false);
        glass.transform.localPosition=Vector3.back*.015f;
        glass.transform.localScale=new Vector3(.196f,.1225f,1);
        var collider=glass.GetComponent<Collider>();
        collider.enabled=false;
        Destroy(collider);
        chartGlass=Paint("Littoral • LCD",Color.white,.21f);
        chartGlass.SetFloat("_AlbedoAffectEmissive",1);
        if(chart!=null)chartGlass.SetTexture("_BaseColorMap",chart.texture);
        glass.GetComponent<MeshRenderer>().sharedMaterial=chartGlass;
        glass.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
    }

    void ChartClose()
    {
        if(chart!=null)Destroy(chart.texture);
        chart=null;
        ChartFocus=false;
    }

    void ChartReset()
    {
        ChartClose();
        System.Array.Clear(discovered,0,discovered.Length);
        System.Array.Clear(sightTime,0,sightTime.Length);
        chartScale=0;
        chartPlace=-1;
        chartRotates=false;
        chartRefresh=0;
        chartTimeout=0;
        chart=new ChartMap(atlas);
        chartGlass.SetTexture("_BaseColorMap",chart.texture);
        DrawChart();
    }

    void ChartInput()
    {
        bool Press(KeyCode k)=>Input.GetKeyDown(k);
        if(mode!="drive"||Press(KeyCode.F)||Press(KeyCode.Home)||Press(KeyCode.Q)||
           Press(KeyCode.C)||Press(KeyCode.V)||Press(KeyCode.Alpha1)||Input.GetMouseButton(1))
            ChartFocus=false;
        if(mode!="drive" || tool!="none")return;
        if(Press(KeyCode.P)){
            study=false;
            cockpit=true;
            ChartFocus=!ChartFocus;
            if(!ChartFocus)yaw=pitch=0;
        }
        if(!cockpit)return;
        if(Press(KeyCode.O))RequestCab("scale");
        if(Press(KeyCode.Y))RequestCab("north");
        if(Press(KeyCode.Z))RequestCab("places");
    }

    void ChartPress(string id)
    {
        if(id=="scale")chartScale=(chartScale+1)%3;
        if(id=="north")chartRotates=!chartRotates;
        if(id=="places"){
            int at=chartPlace+1;
            while(at<discovered.Length&&!discovered[at])at++;
            if(at==discovered.Length&&chartPlace==-1) Note("No places recorded yet");
            chartPlace=at==discovered.Length?-1:at;
            chartTimeout=float.PositiveInfinity;
        }
        chartRefresh=0;
    }

    void LookForPlaces()
    {
        for(int i=0;i<discovered.Length;i++){
            if(discovered[i]){sightTime[i]=0;continue;}
            var place=atlas.marks[i];
            Vector3 aim=place.position+Vector3.up*3;
            var ray=aim-cam.transform.position;
            float range=ray.magnitude;
            var uv=cam.WorldToViewportPoint(aim);
            // Require a sustained look. Do not count free-camera flyovers,
            // objects behind a ridge or objects below the dashboard.
            if(mode=="free"||guide||seatPanel||DevPanel||ChartFocus||study||
               range>110||uv.z<0||uv.x<.23f||uv.x>.77f||uv.y>.81f||
               uv.y<(mode=="drive"&&cockpit&&tool!="camera"?.45f:.19f)||
               range>10&&Physics.Raycast(cam.transform.position,ray/range,range-10,trackMask,QueryTriggerInteraction.Ignore)){
                sightTime[i]=0;
                continue;
            }
            sightTime[i]+=Mathf.Min(Time.deltaTime,.1f);
            if(sightTime[i]<.4f)continue;
            discovered[i]=true;
            chartPlace=i;
            chartTimeout=Time.unscaledTime+16;
            chartRefresh=0;
        }
    }

    void ChartToast(float w,float h)
    {
        if(chartPlace<0||!discovered[chartPlace]||Time.unscaledTime>chartTimeout-10||
           float.IsInfinity(chartTimeout)||ChartFocus||study)return;
        var mark=atlas.marks[chartPlace];
        float x=w-504,y=h-92;
        Fill(x,y,478,68,panelColor);
        Fill(x,y,3,68,amber);
        TypeAt(mark.name,x+16,y+8,17,cream,true);
        TypeAt(mark.description,x+16,y+34,15,seaGlass);
    }

    void ChartTick()
    {
        if(chart==null)return;
        if(mode!="drive"||!cockpit||tool!="none"||seatPanel||guide)ChartFocus=false;
        LookForPlaces();
        foreach(var pair in chartButtons){
            var t=pair.Value;
            Vector3 p=t.localPosition;
            float target=reaching==pair.Key&&contacted&&actionClock<.41f?-.013f:-.017f;
            p.z=Mathf.MoveTowards(p.z,target,Time.deltaTime*.09f);
            t.localPosition=p;
        }
        if(chartPlace!=-1&&(!discovered[chartPlace]||Time.unscaledTime>chartTimeout)){
            chartPlace=-1;chartRefresh=0;
        }
        if(Time.unscaledTime>=chartRefresh)DrawChart();
    }

    void DrawChart()
    {
        float daylight=Mathf.Clamp01(Mathf.Sin((hour-6)*Mathf.PI/12));
        chartGlass.SetColor("_EmissiveColor",Color.white*Mathf.Lerp(95,445,Mathf.SmoothStep(0,1,daylight*2)));
        chart.Update(atlas,car.position,car.forward,chartScale,chartRotates,discovered,chartPlace);
        chartRefresh=Time.unscaledTime+.066f;
    }

    public Vector2 ChartPixel(Vector3 world)=>chart.Pixel(world);
    public string ChartInfo()
    {
        string result="scale "+chartScale+" / "+(chartRotates?"heading":"north")+" up";
        for(int i=0;i<discovered.Length;i++)if(discovered[i])result+=" / "+atlas.marks[i].name;
        return result;
    }
}
