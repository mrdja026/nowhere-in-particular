using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Watch = System.Diagnostics.Stopwatch;

public partial class Lab
{
    public int chunks;
    int generationFrame=-1;
    float generationTime;
    public float chunkMs=>generationFrame==Time.frameCount ? generationTime : 0;
    public string graphInfo="";
    class Sector
    {
        public Transform root;
        public MeshCollider deck;
        public GameObject detailed, silhouette;
        public Material crag;
        public Texture2D relief;
        public int origin;
        public float[] rowCenters=new float[21];
        public float[,] heights=new float[21,profile.Length*2-1];
        // Interpolate the rendered triangles, including road drift within each strip.
        // This avoids both noisy off-grid terrain estimates and physics sync at spawn.
        public float[] fernProfile;
        public float Ground(float x,float z,out float upright)
        {
            var profile=fernProfile??Lab.profile;
            float v=Mathf.Clamp((z-origin)*.25f,0,20);
            int j=Mathf.Min((int)v,19);
            v-=j;
            float dx=x-Mathf.Lerp(rowCenters[j],rowCenters[j+1],v);
            float r=Mathf.Abs(dx);
            int k=1;
            while(k<profile.Length-1 && r>profile[k])k++;
            float step=profile[k]-profile[k-1];
            float t=Mathf.Clamp01((r-profile[k-1])/step);
            int col=profile.Length-1+(dx>=0?k-1:-k);
            if(dx<0)t=1-t;
            float a=heights[j,col], b=heights[j+1,col], d=heights[j+1,col+1], e=heights[j,col+1];
            float gx=v>=t?d-b:e-a, gz=v>=t?b-a:d-e;
            float slope=gx/step, rise=(gz-slope*(rowCenters[j+1]-rowCenters[j]))*.25f;
            upright=1/Mathf.Sqrt(1+slope*slope+rise*rise);
            return a+t*gx+v*gz;
        }
        public readonly List<Mesh> owned=new List<Mesh>();
        public Matrix4x4[] trees, rocks, grass, horizon, bluffs, bank;
        public void Release()
        {
            if(root){root.gameObject.SetActive(false);UnityEngine.Object.Destroy(root.gameObject);}
            if(crag)UnityEngine.Object.Destroy(crag);
            if(relief)UnityEngine.Object.Destroy(relief);
            foreach(var mesh in owned)if(mesh)UnityEngine.Object.Destroy(mesh);
        }
    }
    readonly Dictionary<int,Sector> sectors=new Dictionary<int,Sector>();
    readonly List<int> prune=new List<int>();
    Transform archipelago;
    Mesh pineMesh,rockMesh,farPine;
    Material[] pineMats,rockMats;
    Material asphalt,turf,moss,gravel,stone,whiteLine,yellowLine,water,iron,ice;
    Color asphaltColor=new Color(.26f,.275f,.295f);
    Color turfColor=new Color(.405f,.49f,.262f), mossColor=new Color(.335f,.437f,.26f);
    int sectorIndex=int.MinValue, lastDraw=-1;
    float frost=-1,damp=-1;

    public void ReleaseWorld()
    {
        if(IsAtlas)CloseRegion();
        foreach(var c in sectors.Values)c.Release();
        sectors.Clear();
        if(farPine)Destroy(farPine);
        if(fernSpray){Destroy(fernSpray);fernSpray=null;}
        if(archipelago){archipelago.gameObject.SetActive(false);Destroy(archipelago.gameObject);}
    }
    public void BuildWorld()
    {
        ReleaseWorld();
        archipelago=new GameObject("Skerry • test archipelago").transform;
        island=new Island(seed,geoB,roadB);
        graphInfo=(geoB?"Y catchment":"Heightfield")+" / "+(roadB?"spline":"cost graph")+" / 640 m main + 160 m loop / "+(streamB?"instanced":"merged");
        asphalt=Paint("Granite tar",asphaltColor,.16f);
        asphalt.SetTexture("_BaseColorMap",Grain('r'));
        turf=Paint("Meadow",turfColor);
        moss=Paint("Moss",mossColor);
        gravel=Paint("Shale",new Color(.51f,.462f,.384f));
        stone=Paint("Gneiss",new Color(.35f,.387f,.398f));
        whiteLine=Paint("Shell",new Color(.85f,.842f,.7f));
        yellowLine=Paint("Ochre",new Color(.92f,.67f,.185f));
        iron=Paint("Iron",new Color(.292f,.315f,.33f),.37f,.45f);
        water=Paint("Glacial",new Color(.067f,.426f,.448f),.84f,.1f);
        ice=Paint("Snowcap",new Color(.86f,.877f,.9f));
        sectorIndex=int.MinValue;
        frost=damp=-1;
        farPine=HorizonPine();
        gravel.SetTexture("_BaseColorMap",Grain('r'));
        stone.SetTexture("_BaseColorMap",Grain('r'));
        turf.SetTexture("_BaseColorMap",Grain('f'));
        moss.SetTexture("_BaseColorMap",Grain('f'));
        if(IsIsland)PrepareIslandLand();
        if(!pineMesh)WorldModel("pine",out pineMesh,out pineMats);
        if(!rockMesh)WorldModel("rock",out rockMesh,out rockMats);
        if(IsAtlas){BuildRegion();return;}
        Stream(car?car.position:Vector3.zero);
    }
    void WorldModel(string id,out Mesh mesh,out Material[] mats)
    {
        GameObject g=Model(id,archipelago);
        mesh=g.GetComponent<MeshFilter>().sharedMesh;
        mats=g.GetComponent<MeshRenderer>().sharedMaterials;
        foreach(var m in mats)m.enableInstancing=true;
        g.SetActive(false);Destroy(g);
    }
    void DrawGrove(Mesh mesh,Material[] mats,Matrix4x4[] poses)
    {
        if(poses==null||poses.Length==0)return;
        for(int j=0;j<mesh.subMeshCount;j++){
            var rp=new RenderParams(mats[j]){shadowCastingMode=ShadowCastingMode.On,receiveShadows=true};
            Graphics.RenderMeshInstanced(rp,mesh,j,poses);
        }
    }
    public void Stream(Vector3 position)
    {
        if(IsAtlas){StreamRegion(position);return;}
        int index=Mathf.FloorToInt(position.z/80);
        if(IsIsland){
            if(sectorIndex==int.MinValue)for(int i=-3;i<=10;i++)ForceChunk(i,true);
            sectorIndex=index;
        }else if(index!=sectorIndex){
            sectorIndex=index;
            prune.Clear();
            foreach(var k in sectors.Keys)if(Mathf.Abs(k-index)>5)prune.Add(k);
            foreach(int k in prune)ForceChunk(k,false);
            for(int k=index-5;k<=index+5;k++)if(!sectors.ContainsKey(k))ForceChunk(k,true);
        }
        if(lastDraw!=Time.frameCount){
            foreach(var item in sectors){
                var c=item.Value;
                float distance=Mathf.Abs(position.z-(item.Key*80+40));
                bool fine=distance<222*Mathf.Clamp(QualitySettings.lodBias,.6f,1.55f);
                if(IsIsland){DrawFernSector(c,distance);continue;}
                if(streamB){
                    DrawGrove(fine?pineMesh:farPine,pineMats,c.trees);
                    if(fine)DrawGrove(rockMesh,rockMats,c.rocks);
                }else if(c.detailed && c.detailed.activeSelf!=fine){
                    c.detailed.SetActive(fine);
                    c.silhouette.SetActive(!fine);
                }
            }
            lastDraw=Time.frameCount;
        }
        if(Mathf.Abs(snow-frost)>.005f||Mathf.Abs(wet-damp)>.005f){
            frost=snow;damp=wet;
            gravel.SetColor("_BaseColor",Color.Lerp(new Color(.51f,.462f,.384f),new Color(.8f,.85f,.88f),snow));
            asphalt.SetColor("_BaseColor",Color.Lerp(asphaltColor*(1-.26f*wet),new Color(.78f,.82f,.865f),snow));
            asphalt.SetFloat("_Smoothness",Mathf.Lerp(.17f,.73f,wet));
            turf.SetColor("_BaseColor",Color.Lerp(turfColor,new Color(.84f,.87f,.94f),snow));
            moss.SetColor("_BaseColor",Color.Lerp(mossColor,new Color(.78f,.83f,.90f),snow));
        }
    }
    public void ForceChunk(int i,bool load)
    {
        if(IsAtlas){ForceRegionTile(i,load);return;}
        if(sectors.TryGetValue(i,out var old)){
            if(load)return;
            old.Release();sectors.Remove(i);
        }
        if(load){
            var sw=Watch.StartNew();
            var c=new Sector{root=new GameObject("Strip "+i).transform};
            c.root.SetParent(archipelago,false);
            sectors.Add(i,c);
            if(IsIsland){
                FernRelief(c,i*80);
                if(i>=0&&i<8)Civil(c,i*80);
                FernDetail(c,i);
                if(vegetation)FernForest(c,i);
            }else{
                Relief(c,i*80);
                Civil(c,i*80);
                if(vegetation)Forest(c,i);
            }
            if(generationFrame!=Time.frameCount){generationTime=0;generationFrame=Time.frameCount;}
            c.heights=null;
            c.rowCenters=null;
            generationTime+=(float)sw.Elapsed.TotalMilliseconds;
        }
        chunks=sectors.Count;
    }
    static GameObject WorldMesh(Sector c,string label,Mesh m,Material[] mats,bool solid)
    {
        var g=new GameObject(label);
        g.transform.SetParent(c.root,false);
        g.AddComponent<MeshFilter>().sharedMesh=m;
        g.AddComponent<MeshRenderer>().sharedMaterials=mats;
        if(solid)g.AddComponent<MeshCollider>().sharedMesh=m;
        c.owned.Add(m);
        return g;
    }

    // Independent faces keep the strata legible in silhouette. Edges share identical analytic samples.
    sealed class Faces
    {
        List<Vector3> points=new List<Vector3>();
        List<int>[] indices;
        public int Count=>points.Count;
        public Faces(int count)
        {
            indices=new List<int>[count];
            for(int i=0;i<count;i++)indices[i]=new List<int>();
        }
        public void Tri(Vector3 a,Vector3 b,Vector3 d,int mat)
        {
            var idx=indices[mat];
            idx.Add(points.Count);points.Add(a);
            idx.Add(points.Count);points.Add(b);
            idx.Add(points.Count);points.Add(d);
        }
        public void Quad(Vector3 a,Vector3 b,Vector3 d,Vector3 e,int mat)
        {
            Tri(a,b,d,mat);Tri(d,e,a,mat);
        }
        public Mesh Mesh()
        {
            Mesh m=new Mesh();
            m.SetVertices(points);
            var uv=new Vector2[points.Count];
            for(int j=0;j<points.Count;j++)uv[j]=new Vector2(points[j].x*.72f,points[j].z*.72f);
            m.uv=uv;
            m.subMeshCount=indices.Length;
            for(int j=0;j<indices.Length;j++)m.SetTriangles(indices[j],j,false);
            m.RecalculateNormals();m.RecalculateBounds();return m;
        }
    }
    static readonly float[] profile={0,4.2f,5.5f,7,9,12,15,18,22,26,30,36,42,48,56,65,76,90,105,124,150,182,215,260,310,370,455,528,620,720,820,960};
    void Relief(Sector c,int start)
    {
        Faces faces=new Faces(5);
        Vector3[] prev=new Vector3[profile.Length*2-1],row=new Vector3[prev.Length];
        for(int j=0;j<=20;j++){
            float z=start+4*j;
            float center=c.rowCenters[j]=RoadX(z);
            for(int k=0;k<row.Length;k++){
                int u=k-profile.Length+1;
                float dx=profile[Mathf.Abs(u)]*Mathf.Sign(u);
                float x=center+dx;
                float y=Mathf.Abs(x)>318 ? -12 : TerrainY(x,z);
                if(Mathf.Abs(dx)>370){
                    float ridge=Mathf.PerlinNoise(x*.003f+island.offset,z*.003f+8);
                    y+=Mathf.InverseLerp(370,600,Mathf.Abs(dx))*(52+248*ridge)
                        *(1-.21f*Mathf.Abs(Mathf.Sin(x*.013f+z*.009f)));
                }
                c.heights[j,k]=y;
                row[k]=new Vector3(x,y,z);
                if(j==0||k==0)continue;
                Vector3 a=prev[k-1],b=row[k-1],d=row[k],e=prev[k];
                float grade=Mathf.Max(Mathf.Abs(y-b.y)/Mathf.Max(.1f,d.x-b.x),Mathf.Abs(y-e.y)*.25f);
                float mid=(a.y+b.y+d.y+e.y)*.25f;
                int mat=y>109+18*Mathf.Sin(x*.05f+z*.06f)?4:
                    mid<1.1f||Mathf.Abs((d.x+b.x)*.5f-RoadX(z))<5.4f?2:
                    mid>58||grade>1.14f?3:
                    Mathf.PerlinNoise(x*.063f,z*.063f)>.52f?1:0;
                faces.Quad(a,b,d,e,mat);
            }
            var tmp=row;row=prev;prev=tmp;
        }
        c.origin=start;
        WorldMesh(c,"Island",faces.Mesh(),new[]{turf,moss,gravel,stone,ice},true);
        Ripples(c,start);
        Box("Inlet",c.root,new Vector3(0,-.1f,start+40),new Vector3(2000,.2f,80),water);
    }

    static Mesh HorizonPine()
    {
        var f=new Faces(3);
        for(int j=0;j<4;j++){
            float y=j==0?-.8f:1.4f+(j-1)*2.49f;
            float h=j==0?6:4.55f;
            float width=j==0?.25f:2.74f-.49f*j;
            Vector3 Tip=new Vector3(0,y+h,0);
            Vector3 Ring(int k)=>Quaternion.Euler(0,k*60+17*j,0)*new Vector3(0,y,width);
            for(int k=0;k<6;k++)f.Tri(Ring(k),Ring(k+1),Tip,j==0?0:j==3||k%3==0?2:1);
        }
        return f.Mesh();
    }
    void MergeGrove(Sector c,Transform group,Mesh mesh,Material[] mats,Matrix4x4[] poses)
    {
        if(poses.Length==0)return;
        for(int j=0;j<mesh.subMeshCount;j++){
            CombineInstance[] items=new CombineInstance[poses.Length];
            for(int k=0;k<poses.Length;k++)items[k]=new CombineInstance{mesh=mesh,subMeshIndex=j,transform=poses[k]};
            var m=new Mesh{indexFormat=IndexFormat.UInt32};
            m.CombineMeshes(items,true,true);m.UploadMeshData(true);
            WorldMesh(c,"Grove",m,new[]{mats[j]},false).transform.SetParent(group,false);
        }
    }
    void Forest(Sector c,int i)
    {
        var rng=new System.Random(unchecked(seed*32719+103*i));
        List<Matrix4x4> pines=new List<Matrix4x4>(),rocks=new List<Matrix4x4>();
        float Roll()=>(float)rng.NextDouble();
        for(int j=0;j<346;j++){
            bool rock=j%7==0;
            float z=(i+Roll())*80,u=Mathf.Repeat(z,640);
            float dx=(j%2==0?1:-1)*((rock?6:7)+Mathf.Pow(Roll(),1.35f)*127);
            if(dx>0&&((u<26&&dx<22)||(Mathf.Abs(u-368)<16&&dx<24)||(u>=390&&u<=570&&dx<36)))continue;
            if(u>235&&u<317&&Mathf.Abs(dx)<10)continue;
            float x=RoadX(z)+dx,y=c.Ground(x,z,out float upright);
            float size=.44f+.87f*Roll();
            if(y>=-1.9f&&y<1.55f)rock=true;
            if(y<(rock?-1.9f:1)||y>56||(!rock&&upright<.66f))continue;
            if(x>41&&u<194&&u>143&&x<61)continue;
            if(!rock&&Mathf.PerlinNoise(x*.05f+island.offset,z*.05f)<.31f)continue;
            float angle=Roll()*360;
            var scale=new Vector3(size,size*(.78f+Roll()*.54f),size);
            var p=new Vector3(x,y-.6f*size,z);
            var q=Quaternion.Euler(rock?Roll()*30:0,angle,rock?Roll()*25:Roll()*7-3.5f);
            (rock?rocks:pines).Add(Matrix4x4.TRS(p,q,scale));
            if(Mathf.Abs(dx)<13){
                var col=c.root.gameObject.AddComponent<CapsuleCollider>();
                col.center=p+Vector3.up*(rock?.82f:2.4f)*size;col.radius=(rock?1.28f:.17f)*size;col.height=(rock?2:5)*size;
            }
        }
        c.trees=pines.ToArray();c.rocks=rocks.ToArray();
        if(!streamB){
            c.detailed=new GameObject("Understory");
            c.silhouette=new GameObject("Skyline");
            c.detailed.transform.SetParent(c.root,false);
            c.silhouette.transform.SetParent(c.root,false);
            c.silhouette.SetActive(false);
            MergeGrove(c,c.detailed.transform,pineMesh,pineMats,c.trees);
            MergeGrove(c,c.detailed.transform,rockMesh,rockMats,c.rocks);
            MergeGrove(c,c.silhouette.transform,farPine,pineMats,c.trees);
        }
    }
}
