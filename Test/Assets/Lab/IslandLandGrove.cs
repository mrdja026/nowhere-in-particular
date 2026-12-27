using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

public partial class Lab
{
    static Mesh fernFir,fernFar,fernStone,fernTuft;
    static Material[] fernNeedles,fernMeadow,fernBasalt;
    Material fernWater,fernFoam,fernFalls;
    static Mesh GroveMesh(string id)
    {
        using var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Grove"+id).bytes));
        int nv=r.ReadInt32(),nf=r.ReadInt32(),nm=r.ReadInt32();
        var p=new Vector3[nv];var normal=new Vector3[nv];var tex=new Vector2[nv];
        Vector3 Three()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        for(int j=0;j<nv;j++){
            p[j]=Three();normal[j]=Three();tex[j]=new Vector2(r.ReadSingle(),r.ReadSingle());
        }
        var sub=new List<int>[nm];for(int j=0;j<nm;j++)sub[j]=new List<int>();
        for(int i=0;i<nf;i++){
            int a=r.ReadInt32(),b=r.ReadInt32(),c=r.ReadInt32();var s=sub[r.ReadInt32()];
            s.Add(a);s.Add(b);s.Add(c);
        }
        var m=new Mesh{name=id,vertices=p,normals=normal,uv=tex,subMeshCount=nm};
        for(int j=0;j<nm;j++)m.SetTriangles(sub[j],j,false);
        m.RecalculateBounds();m.RecalculateTangents();m.UploadMeshData(true);return m;
    }
    static void FernMap(Material m,string texture,float scale=1)
    {
        m.SetTexture("_BaseColorMap",Resources.Load<Texture2D>("Grove"+texture));
        m.SetTextureScale("_BaseColorMap",Vector2.one*scale);
    }
    static Material Leaf(string id,float cutoff)
    {
        var m=new Material(Resources.Load<Material>("GroveLeaf")){name=id,enableInstancing=true};
        FernMap(m,id);
        m.SetFloat("_Smoothness",.147f);
        m.SetFloat("_AlphaCutoff",cutoff);
        m.SetFloat("_AlphaCutoffShadow",cutoff);
        return m;
    }
    void PrepareIslandLand()
    {
        archipelago.name="Hearth • tidal forest island";
        graphInfo="Hearth / 640 m coast road / 160 m gravel loop / 14 resident strips";
        // Use slice-specific palette keys to avoid contaminating lab presets.
        asphalt=Paint("Hearth tar",asphaltColor,.24f);
        gravel=Paint("Hearth grit",new Color(.61f,.573f,.48f),.15f);
        stone=Paint("Hearth schist",new Color(.49f,.494f,.473f),.21f);
        turf=Paint("Hearth knoll",turfColor,.19f);
        moss=Paint("Hearth lichen",mossColor,.2f);
        FernMap(asphalt,"Shingle",.37f);FernMap(gravel,"Shingle",.66f);
        FernMap(turf,"Schist",1.3f);FernMap(moss,"Schist",1.3f);
        FernMap(stone,"Schist",.68f);
        fernWater=Paint("Hearth glacial",new Color(.094f,.466f,.506f),.58f,.036f);
        fernFoam=Paint("Tidal lace",new Color(.78f,.89f,.826f),.53f);
        fernFalls=Paint("Bridal veil",new Color(.78f,.96f,1),.64f);
        FernMap(fernWater,"Current");FernMap(fernFoam,"Spume");FernMap(fernFalls,"Spume");
        if(!fernFir){
            fernFir=GroveMesh("Fir");fernFar=GroveMesh("FirFar");
            fernStone=GroveMesh("Basalt");fernTuft=GroveMesh("Tuft");
        }
        if(fernNeedles==null||!fernNeedles[0]){
            var bark=Paint("Cedar cambium",new Color(.39f,.251f,.146f));
            FernMap(bark,"Schist",1.4f);
            fernNeedles=new[]{bark,Leaf("Bough",.183f)};
            fernMeadow=new[]{Leaf("Heath",.34f)};
            fernBasalt=new[]{Paint("Tideworn basalt",new Color(.54f,.492f,.436f),.33f)};
            FernMap(fernBasalt[0],"Schist",.31f);
        }
        lastFirSnow=-5;
    }
    static void FirBatch(Mesh mesh,Material[] palette,Matrix4x4[] frames,bool shade=true)
    {
        if(frames==null||frames.Length==0)return;
        for(int j=0;j<palette.Length;j++){
            var opts=new RenderParams(palette[j]){
                shadowCastingMode=shade?ShadowCastingMode.On:ShadowCastingMode.Off,
                receiveShadows=true
            };
            Graphics.RenderMeshInstanced(opts,mesh,j,frames);
        }
    }
    void DrawFernSector(Sector c,float distance)
    {
        FirBatch(fernStone,fernBasalt,c.bluffs);
        FirBatch(fernStone,fernBasalt,c.bank);
        if(!vegetation)return;
        // Permanent density bands follow topography. No sector-wide
        // replacement as the camera drives past a visibility threshold.
        FirBatch(fernFir,fernNeedles,c.trees);
        FirBatch(fernFar,fernNeedles,c.horizon,false);
        FirBatch(fernStone,fernBasalt,c.rocks);
        if(distance<274)FirBatch(fernTuft,fernMeadow,c.grass,false);
    }

    void FernForest(Sector c,int i)
    {
        var rng=new System.Random(unchecked(seed*31991+i*9187));
        float Roll()=>(float)rng.NextDouble();
        var canopy=new List<Matrix4x4>();var far=new List<Matrix4x4>();
        var grass=new List<Matrix4x4>();var rocks=new List<Matrix4x4>();
        var hut=IslandSite("hut");
        var occupied=new HashSet<Vector2Int>();
        // First grow the guard trees and rocks. A second wider pass
        // fills contours at altitude, then heath tufts shade the verge.
        for(int j=0;j<1430;j++){
            bool meadow=j>=630,rock=!meadow&&j%6==0;
            float z=(i+Roll())*80;
            float dx;
            if(meadow){
                if(i<0||i>7)break;
                dx=(j%2==0?-1:1)*(4.98f+7*Roll()*Roll());
                if(z>410&&z<550&&j%4<=1)dx+=Branch(z);
            }else dx=(j%2==0?-1:1)*(6.5f+(j<187?Roll()*43:43+Roll()*165));
            float x=RoadX(z)+dx;
            if((Mathf.Abs(z)<10||Mathf.Abs(z-640)<10)&&Mathf.Abs(dx)<11)continue;
            if(z>350&&z<385&&dx>0&&dx<22)continue;
            if(Mathf.Abs(z-hut.z)<7&&Mathf.Abs(x-hut.x)<9)continue;
            if(z>401&&z<561&&Mathf.Abs(dx-Branch(z))<(meadow?4.65f:7))continue;
            // Protect both the shared waterfall bed and the view cone
            // from the gravel turnout, across all seeded road alignments.
            if(z>505&&z<579&&Mathf.Abs(x-93)<24)continue;
            if(z>480&&z<552&&dx>19&&x<117&&!meadow&&!rock)continue;
            if(z>488&&z<503&&dx>27&&dx<41)continue;
            if(z>236&&z<316&&Mathf.Abs(dx)<13)continue;
            if(z>450&&z<480&&dx>22&&x<83&&!meadow&&!rock)continue;
            float y=c.Ground(x,z,out float upright);
            if(meadow){
                if(grass.Count>=497||y<.34f||upright<.72f||Mathf.Abs(dx)<4.96f)continue;
                if(z>77&&z<156)continue;
                float hue=Mathf.PerlinNoise(x*.24f,z*.16f);
                var bush=new Vector3(.77f+.8f*Roll(),.42f+1.32f*hue,.7f+Roll());
                grass.Add(Matrix4x4.TRS(new Vector3(x,y,z),Quaternion.Euler(0,Roll()*180,Roll()*12-6),bush));
                continue;
            }
            if(y< -2||y>101||upright<.55f)continue;
            if(y<1.1f)rock=true;
            if(rock&&y>11)continue;
            if(!rock&&(y>93||Mathf.PerlinNoise(x*.048f+island.offset,z*.058f)<.31f))continue;
            if(!occupied.Add(new Vector2Int(Mathf.RoundToInt(x*.33f),Mathf.RoundToInt(z*.33f))))continue;
            float size=rock?Mathf.Lerp(.38f,Mathf.Abs(dx)>20?2.52f:1.12f,Roll()):.47f+.97f*Roll();
            float height=rock?size*(.57f+.43f*Roll()):size*(.77f+.65f*Roll());
            var pos=new Vector3(x,y-size*(rock?.29f:.17f),z);
            var rot=Quaternion.Euler(rock?Roll()*18:0,Roll()*360,rock?Roll()*23:Roll()*6-3);
            var pose=Matrix4x4.TRS(pos,rot,new Vector3(size,height,size));
            bool close=Mathf.Abs(dx)<41||Mathf.Abs(z-510)<64&&dx<125&&dx>0;
            if(rock)rocks.Add(pose);
            else (close?canopy:far).Add(pose);
            if(close&&Mathf.Abs(dx)<38){
                var col=c.root.gameObject.AddComponent<CapsuleCollider>();
                col.center=pos+Vector3.up*(rock?.52f:2.33f)*height;
                col.radius=(rock?.93f:.206f)*size;
                col.height=(rock?1.23f:5)*height;
            }
        }
        c.trees=canopy.ToArray();c.horizon=far.ToArray();
        c.rocks=rocks.ToArray();c.grass=grass.ToArray();
    }
    float lastFirSnow=-5;
    void TickIslandLand()
    {
        if(IsAtlas)TickTide(Time.deltaTime*rate);
        float t=IsAtlas?tideClock:Time.time;
        FernSpray(t);
        fernFalls.SetTextureOffset("_BaseColorMap",new Vector2(.023f*t,1.12f*t));
        fernWater.SetTextureOffset("_BaseColorMap",new Vector2(-.022f*t,.034f*t));
        fernFoam.SetTextureOffset("_BaseColorMap",new Vector2(.04f*t,.16f*t));
        if(Mathf.Abs(lastFirSnow-snow)<.02f)return;
        lastFirSnow=snow;
        foreach(var c in sectors.Values)if(c.crag)c.crag.SetColor("_BaseColor",Color.Lerp(Color.white,new Color(1.85f,1.91f,2.32f),snow));
        var winter=new Color(2.19f,1.84f,2.08f,1);
        fernNeedles[1].SetColor("_BaseColor",Color.Lerp(Color.white,winter,snow));
        fernMeadow[0].SetColor("_BaseColor",Color.Lerp(Color.white,winter,snow));
        fernBasalt[0].SetColor("_BaseColor",Color.Lerp(new Color(.54f,.492f,.436f),Color.white,snow*.76f));
    }
}
