using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// CabCoach stores one full-scale mesh per mechanical pivot, batched by finish.
// Origins and positions are millimetres in the vehicle frame. Share immutable
// meshes between resets, never the active linkage transforms or input state.
public partial class Lab
{
    sealed class CoachPart
    {
        public string id;
        public Vector3 origin;
        public Mesh mesh;
        public Material[] slots;
    }

    static readonly List<CoachPart> fittings = new();
    static readonly string[] rockerKeys = { "lights", "wipers", "lock", "manual" };
    static Material printedFaces, lacqueredPointers;
    readonly Dictionary<string, Transform> coach = new();
    readonly Transform[] rockers = new Transform[4];
    readonly GameObject[] telltales = new GameObject[4], rockerLamps = new GameObject[4];
    Transform helm;
    Material beamJewel;
    float bladeSweep, hornPressedUntil, dashRPM;
    bool bladeMotor;

    static Material CoachFinish(string tag)
    {
        if(tag[6]=='g')return Resources.Load<Material>("Coach/CoachGlass");
        string name = "Coach / " + tag;
        if (paints.TryGetValue(name, out var cached) && cached) return cached;
        var kind = tag[6];
        ColorUtility.TryParseHtmlString("#" + tag.Substring(0, 6), out var tint);
        var result = Paint(name, tint,
            kind switch { 'm'=> .82f, 's'=> .57f, 'p'=> .50f, 't'=> .24f, 'l'=> .38f, _=> .31f },
            kind switch { 'm'=> .76f, 's'=> .56f, _=>0 });
        result.SetFloat("_AlbedoAffectEmissive", 1);
        result.SetColor("_EmissiveColor", Color.white * (kind=='u' ? 0 : 12));
        if(kind=='u')result.SetTexture("_BaseColorMap",Grain('r'));
        if(kind=='l' || kind=='t')CoachStock(result,false,125,kind=='l' ? .96f : .46f);
        if(kind=='p' || kind=='s'){
            CoachStock(result,false,125,.12f);
            result.SetTexture("_BaseColorMap",Texture2D.whiteTexture);
        }
        if(kind=='f')CoachStock(result,true,400,.66f);
        if (kind == 'n') lacqueredPointers = result;
        if (kind == 'a')
        {
            var atlas = new Texture2D(2, 2, TextureFormat.RGB24, true, false)
            {
                name = "Kestrel • pad printing", anisoLevel = 8, filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var data = Resources.Load<TextAsset>("CabInk");
            if (!atlas.LoadImage(data.bytes, true)) throw new InvalidDataException("Unreadable CabInk");
            result.SetTexture("_BaseColorMap", atlas);
            printedFaces = result;
        }
        return result;
    }

    static void ReadCoach(string resource, List<CoachPart> destination)
    {
        destination.Clear();
        var asset = Resources.Load<TextAsset>(resource);
        using var reader = new BinaryReader(new MemoryStream(asset.bytes));
        Vector3 Triple() => new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        while (reader.BaseStream.Position < reader.BaseStream.Length)
        {
            var id = new string(reader.ReadChars(16)).TrimEnd('\0');
            var origin = Triple() * .001f;
            var count = reader.ReadInt32();
            var slots = new Material[count];
            var pos = new List<Vector3>();
            var normals = new List<Vector3>();
            var uv = new List<Vector2>();
            var indices = new int[count][];
            for (int s = 0; s < count; s++)
            {
                var tag = new string(reader.ReadChars(7));
                slots[s] = id=="Gate" && tag[6]=='p' ? FinishFor(tag) : CoachFinish(tag);
                int n = reader.ReadInt32();
                var part = indices[s] = new int[n];
                for (int i = 0; i < n; ++i)
                {
                    part[i] = pos.Count;
                    pos.Add(Triple() * .001f);
                    normals.Add(Triple());
                    uv.Add(new Vector2(reader.ReadSingle(), reader.ReadSingle()));
                }
            }
            var mesh = new Mesh { name = "Coach / " + id };
            if (pos.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(pos);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uv);
            mesh.subMeshCount = count;
            for (int s = 0; s < count; s++) mesh.SetTriangles(indices[s], s, false);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            // VehicleWeatherPanels samples the replacement rear gate at spawn.
            mesh.UploadMeshData(id!="Gate");
            destination.Add(new CoachPart { mesh = mesh, id = id, slots = slots, origin = origin });
        }
    }

    void BuildIslandCab()
    {
        if (fittings.Count == 0 || !fittings[0].mesh || !printedFaces || !lacqueredPointers) ReadCoach("CabCoach", fittings);
        coach.Clear();gloveOpen=highBeams=false;
        bladeSweep = hornPressedUntil = dashRPM = 0;
        bladeMotor = false;
        foreach (var part in fittings)
        {
            string id = part.id;
            var go = new GameObject(id);
            var parent = id == "horn" ? coach["helm"] : id.StartsWith("on") ? coach[id.Substring(2)] : car;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = part.origin;
            go.AddComponent<MeshFilter>().sharedMesh = part.mesh;
            var visual = go.AddComponent<MeshRenderer>();
            visual.sharedMaterials = part.slots;
            if (id != "fascia" && id != "helm") visual.shadowCastingMode = ShadowCastingMode.Off;
            coach.Add(id, go.transform);
        }
        helm = coach["helm"];
        void Handle(string id, Vector3 offset)
        {
            var finger = new GameObject(id + " • contact").transform;
            finger.SetParent(coach[id], false);
            finger.localPosition = offset;
            RegisterCab(id, finger);
        }
        for (int i = 0; i < rockerKeys.Length; ++i)
        {
            string key = rockerKeys[i];
            rockers[i] = coach[key];
            telltales[i] = coach["lamp" + key].gameObject;
            rockerLamps[i] = coach["on" + key].gameObject;
            Handle(key, Vector3.back * .022f);
        }
        Handle("ignition", Vector3.back * .019f);
        Handle("radio", Vector3.back * .020f);
        Handle("gear", Vector3.up * (IsAtlas ? .120f : .145f));
        Handle("brake", IsAtlas ? Vector3.back * .116f : Vector3.back * .137f + Vector3.up * .015f);
        Handle("locker",new Vector3(-.118f,.103f,-.089f));
        Handle("beam",new Vector3(-.224f,0,-.015f));
        if (IsAtlas)
        {
            // Keep the column pivot fixed. The common child transform moves
            // the ribbed tip, hit target and jewel outboard together.
            var stalk=coach["beam"];
            stalk.localScale=new Vector3(1.12f,1,1);
            var bezel=Paint("Column / rim",new Color(.77f,.68f,.49f),.58f,.56f);
            beamJewel=Paint("Column / high beam",new Color(.22f,.49f,.82f),.64f);
            Disc("Beam bezel",stalk,new Vector3(-.206f,0,-.0145f),.017f,.003f,bezel,Vector3.right*90);
            Disc("Blue telltale",stalk,new Vector3(-.206f,0,-.016f),.013f,.002f,beamJewel,Vector3.right*90);
        }
        Handle("horn", Vector3.back * .005f);
        if (IsAtlas) {
            BuildChart();
            MountRunningGear();
        }
        TickIslandCab();
    }

    bool gloveOpen,highBeams;
    void CabHorn() => hornPressedUntil = Time.time + .21f;

    void TickIslandCab()
    {
        if(IsAtlas)TickRunningGear();
        float dt = Time.deltaTime;
        float action = 1 - Mathf.Exp(-24 * dt);
        helm.localRotation = Quaternion.Euler(18, 0, -steer * 2.25f);
        coach["horn"].localPosition = Vector3.back * (Time.time < hornPressedUntil ? .034f : .041f);
        dashRPM = Mathf.Lerp(dashRPM, rpm, 1 - Mathf.Exp(-9 * dt));
        coach["kmh"].localRotation = Quaternion.Euler(0, 0, 130 - 260 * Mathf.Clamp01(Mathf.Abs(speed) * 3.6f / 140));
        coach["rpm"].localRotation = Quaternion.Euler(0, 0, 130 - 260 * Mathf.Clamp01(dashRPM / 6000));
        coach["fuel"].localRotation = Quaternion.Euler(0, 0, 100 - 2 * fuel);
        for (int i = 0; i < rockers.Length; i++)
        {
            bool on = i switch { 0 => lights, 1 => wipers, 2 => diff, _ => manual };
            var lever = rockers[i];
            lever.localRotation = Quaternion.Slerp(lever.localRotation, Quaternion.Euler(on ? -18 : 18, 0, 0), action);
            if (telltales[i].activeSelf != on)
            {
                telltales[i].SetActive(on);
                rockerLamps[i].SetActive(on);
            }
        }
        void Move(string key, float pitch, float roll)
        {
            var control = coach[key];
            control.localRotation = Quaternion.Slerp(control.localRotation, Quaternion.Euler(pitch, 0, roll), action);
        }
        Move("locker",gloveOpen?-75:0,0);
        Move("beam",0,highBeams?-9:0);
        if (IsAtlas) beamJewel.SetColor("_EmissiveColor",
            new Color(.06f,.35f,1)*(lights&&highBeams?620:17));
        Move("radio", 0, radio ? -41 : 139);
        Move("ignition", 0, ignition ? -59 : 15);
        Move("brake", handbrake ? 34 : 3, 0);
        Move("gear", manual ? (gear % 2 == 1 ? 15 : -14) : 1, manual ? (1 - (gear - 1) / 2) * 17 : -6);

        // Finish the return stroke on switch-off. The twin pivots use a
        // common crank angle, keeping the parked blades off the sightline.
        if (wipers) bladeMotor = true;
        if (bladeMotor)
        {
            bladeSweep += dt * 5;
            if (bladeSweep >= 2 * Mathf.PI)
            {
                bladeMotor = wipers;
                bladeSweep = wipers ? bladeSweep % (2 * Mathf.PI) : 0;
            }
        }
        var sweep = Quaternion.Euler(0, 0, -89 + 48 * (1 - Mathf.Cos(bladeSweep)));
        coach["blade0"].localRotation = coach["blade1"].localRotation = sweep;
        printedFaces.SetColor("_EmissiveColor", Color.white * (lights ? 178 : 87));
        lacqueredPointers.SetColor("_EmissiveColor", Color.white * (lights ? 315 : 171));
    }
}
