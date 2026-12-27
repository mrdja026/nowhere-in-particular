using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab
{
    // CC0 source channels by Amal Kumar. HDRP uses red for detail contrast,
    // green and alpha for the tangent normal and blue for smoothness.
    static Texture2D outcrops;
    static Texture2D CliffDetail(){
        if(outcrops)return outcrops;
        Color32[] Load(string channel){
            var tex=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
            if(!ImageConversion.LoadImage(tex,Resources.Load<TextAsset>("Bank"+channel).bytes))
                throw new System.IO.InvalidDataException(channel);
            var pixels=tex.GetPixels32();Destroy(tex);return pixels;
        }
        var d=Load("Diffuse");var n=Load("nor_gl");var r=Load("Rough");
        double mean=0;
        for(int i=0;i<d.Length;i++)mean+=d[i].g;
        float centre=(float)(mean/d.Length);
        for(int i=0;i<d.Length;i++){
            byte contrast=(byte)Clamp(127+(d[i].g-centre)*1.48f,0,255);
            d[i]=new Color32(contrast,n[i].g,(byte)(255-r[i].r),n[i].r);
        }
        outcrops=new Texture2D(1024,1024,TextureFormat.RGBA32,true,true){name="Slate fines",anisoLevel=8};
        outcrops.SetPixels32(d);outcrops.Apply(true,true);
        return outcrops;
    }

    readonly System.Collections.Generic.List<Matrix4x4> crags=new();
    Matrix4x4[] waterfallRock;
    Transform lodgeLantern;
    bool lanternOn;
    Light shelter;
    Material lampShade;
    bool AtSwitch=>mode=="walk"&&tool=="none"&&lodgeLantern&&
        (player-lodgeLantern.position).sqrMagnitude<7&&
        Vector3.Dot(cam.transform.forward,(lodgeLantern.position-player).normalized)>.92f;
    void SetLantern(bool on){
        lanternOn=on;shelter.enabled=on;
        lampShade.SetColor("_EmissiveColor",on?new Color(2740,1510,613):Color.black);
        lodgeLantern.localRotation=Quaternion.Euler(on?24:-24,0,0);
    }
    void FinishLodge(Transform house){
        FitLodge(house);
        shelter=house.GetComponentInChildren<Light>();
        lampShade=paints["Mantle"];
        var socket=atlas.marks[0].position+new Vector3(-2.30f,1.45f,.94f);
        Box("Ceramic socket",house,socket,new Vector3(.076f,.21f,.125f),iron,true);
        lodgeLantern=Box("Lamp switch",house,socket+Vector3.right*.05f,new Vector3(.055f,.112f,.059f),yellowLine).transform;
        SetLantern(true);
    }

    void CliffScatter(){
        crags.Clear();
        var side=Vector3.Cross(Vector3.up,atlas.drain);
        // Offset individual blocks across the lip and waterline.
        var rng=new System.Random(seed^873721);
        float R()=> (float)rng.NextDouble();
        for(int i=0;i<95;i++){
            float a=R()*PI*2,dist=37+R()*9;
            float u=Sin(a)*dist,v=Cos(a)*dist;
            if(v>31||v< -14||Abs(u)<13)continue;
            var p=atlas.pool+side*u+atlas.drain*v;
            float size=.47f+2.9f*R();
            p.y=atlas.Height(p.x,p.z)-size*.42f;
            if(p.y>1.6f)continue;
            crags.Add(Matrix4x4.TRS(p,Quaternion.Euler(16*R(),360*R(),19*R()),new Vector3(size*1.4f,size,size)));
        }
        for(int j=-1;j<=1;j+=2)
        for(int i=0;i<25;i++){
            float across=12+R()*18;
            float f=i%3==0?26+6*R():40+8*R();
            var p=atlas.pool+side*(across*j)+atlas.drain*f;
            float size=1.2f+2.8f*R();
            p.y=atlas.Height(p.x,p.z)-size*.56f;
            if(p.y>1.6f&&p.y<35)continue;
            p+=atlas.drain*size*.82f;
            p.y=Min(p.y,atlas.Height(p.x,p.z)-size*.56f);
            if(p.y>0)p.y-=size*.44f;
            crags.Add(Matrix4x4.TRS(p,Quaternion.Euler(-12+R()*24,R()*360,-18+R()*36),new Vector3(size*1.6f,size,size*1.3f)));
        }
        for(int i=0;i<40;i++){
            float v=R()*.94f;
            float u=Atlas.StreamBend(v)+(i%2==0?-1:1)*(Atlas.StreamWidth(v)-.7f+1.6f*R());
            if(i<7){v=.79f+.05f*R();u=Atlas.StreamBend(v)+1.78f*(i-3);}
            var p=atlas.pool+side*u+atlas.drain*(51+27*v);
            float size=i<7?2.3f+2*R():.5f+1.38f*R();
            p.y=Min(37+v*2.3f,atlas.Height(p.x,p.z))-.43f*size;
            crags.Add(Matrix4x4.TRS(p,Quaternion.Euler(R()*18,R()*360,-11+R()*22),new Vector3(size*1.4f,size,size)));
        }
        waterfallRock=crags.ToArray();
    }
    // A continuous cap joins the horseshoe lining to the cut slopes. Edge vertices
    // overlap the banks below grade, without putting a heightfield across the bore.
    Material capRock;
    void TunnelRock(Atlas.Road r){
        var cut=new Faces(2);
        Vector3 Crest(float s,int col){
            float d=Min(s-r.tunnelStart,r.tunnelEnd-s);
            float u=col*1.6f;
            Vector3 p=r.At(s)+r.Right(s)*u;
            float cover=SmoothStep(0,1,Clamp01((d-1)/19));
            float scale=PerlinNoise(p.x*.15f,p.z*.13f);
            float seam=PerlinNoise(.06f*s,19f)*5;
            float ridge=7.1f+cover*(7+4*scale+seam+1.6f*Sin(s*.14f)+.42f*u)-.008f*u*u;
            // Let one flank meet the natural cliff above the cut.
            ridge+=cover*SmoothStep(0,1,InverseLerp(2,26,u))*(9+7*scale);
            if(Abs(u)>6)ridge+=Min(1,(Abs(u)-6)/8)*(scale-.5f)*6;
            float ground=atlas.Height(p.x,p.z);
            float skirt=SmoothStep(0,1,InverseLerp(8,40,Abs(u)));
            float baseY=p.y;
            p.y=Lerp(baseY+Max(5,ridge),ground-2,skirt);
            if(Abs(u)>6)p.y=Lerp(p.y,ground-2,(1-cover)*InverseLerp(6,18,Abs(u)));
            if(Abs(u)>10)p.y=Max(p.y,ground-1.6f);
            return p;
        }
        for(int j=0;j<52;j++){
            float s=Lerp(r.tunnelStart+1,r.tunnelEnd-1,j/52f);
            float t=Lerp(r.tunnelStart+1,r.tunnelEnd-1,(j+1)/52f);
            for(int i=-25;i<25;i++){
                var a=Crest(s,i);var b=Crest(t,i);var c=Crest(t,i+1);var d=Crest(s,i+1);
                cut.Quad(a,b,c,d,a.y>53?1:0);
                if((j==0||j==51)&&Abs(i+.5f)>3){
                    var p=j==0?a:c;var q=j==0?d:b;
                    cut.Quad(p,q,q-Vector3.up*12,p-Vector3.up*12,0);
                }
            }
        }
        var m=cut.Mesh();
        var normals=m.normals;var points=m.vertices;
        var shared=new System.Collections.Generic.Dictionary<Vector3,Vector3>();
        for(int k=0;k<points.Length;k++){
            shared.TryGetValue(points[k],out var n);shared[points[k]]=n+normals[k];
        }
        for(int k=0;k<points.Length;k++)normals[k]=shared[points[k]].normalized;
        m.normals=normals;
        var uv=System.Array.ConvertAll(points,v=>new Vector2(v.x+.27f*v.y,v.z+.35f*v.y)*.08333f);
        m.uv=uv;m.RecalculateTangents();
        var sector=new Sector{root=archipelago};
        var slate=capRock=new Material(Resources.Load<Material>("BankLayer"));
        slate.EnableKeyword("_DETAIL_MAP");
        slate.SetTexture("_DetailMap",CliffDetail());
        slate.SetFloat("_DetailAlbedoScale",.9f);
        slate.SetFloat("_DetailNormalScale",.96f);
        slate.SetFloat("_Smoothness",.2f);
        slate.SetColor("_BaseColor",new Color(.33f,.345f,.37f));
        WorldMesh(sector,"Pass rock",m,new[]{slate,slate},true);
        KeepMesh(m);
    }
}
