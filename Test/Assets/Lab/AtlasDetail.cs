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
        shelter=house.GetComponentInChildren<Light>();
        lampShade=paints["Mantle"];
        var socket=atlas.marks[0].position+new Vector3(-2.49f,1.45f,.94f);
        Box("Ceramic socket",house,socket,new Vector3(.076f,.21f,.125f),iron,true);
        lodgeLantern=Box("Lamp switch",house,socket+Vector3.left*.05f,new Vector3(.055f,.112f,.059f),yellowLine).transform;
        SetLantern(true);
    }

    void CliffScatter(){
        crags.Clear();
        var side=Vector3.Cross(Vector3.up,atlas.drain);
        // Offset individual blocks across the lip and waterline.
        for(int i=0;i<155;i++){
            float angle=i*2.39996f;
            float u=Sin(angle)*42,v=Cos(angle)*42;
            if(v< -14||Abs(u)<10)continue;
            var p=atlas.pool+side*u+atlas.drain*v;
            float size=1.1f+2.8f*Abs(Sin(i*7.33f));
            p.y=atlas.Height(p.x,p.z)-size*.35f;
            crags.Add(Matrix4x4.TRS(p,Quaternion.Euler(13*Sin(i),i*117,14*Cos(i)),new Vector3(size*1.4f,size,size)));
        }
        for(int j=-1;j<=1;j+=2)
        for(int i=0;i<36;i++){
            float across=10+Abs(Sin(i*16.57f))*12;
            float f=32+19*Repeat(i*.313f,1);
            var p=atlas.pool+side*(across*j)+atlas.drain*f;
            float size=1.8f+2.65f*Abs(Sin(i*8.13f));
            p.y=atlas.Height(p.x,p.z)-size*.3f;
            crags.Add(Matrix4x4.TRS(p,Quaternion.Euler(6,37*i,j*16),new Vector3(size,size*1.18f,size)));
        }
        waterfallRock=crags.ToArray();
    }
    // A continuous cap joins the horseshoe lining to the cut slopes. Edge vertices
    // overlap the banks below grade, without putting a heightfield across the bore.
    void TunnelRock(Atlas.Road r){
        var cut=new Faces(2);
        Vector3 Crest(float s,int col){
            float d=Min(s-r.tunnelStart,r.tunnelEnd-s);
            float u=col*1.6f;
            Vector3 p=r.At(s)+r.Right(s)*u;
            float cover=Clamp01((d-1)/11);
            float scale=PerlinNoise(p.x*.15f,p.z*.13f);
            float ridge=7.15f+cover*(8+9*scale+4*Sin(s*.12f))-.037f*u*u;
            float ground=atlas.Height(p.x,p.z);
            float skirt=SmoothStep(0,1,InverseLerp(5,23,Abs(u)));
            p.y=Lerp(p.y+Max(5,ridge),ground-2,skirt);
            if(Abs(u)>10)p.y=Max(p.y,ground-1.6f);
            return p;
        }
        for(int j=0;j<52;j++){
            float s=Lerp(r.tunnelStart+1,r.tunnelEnd-1,j/52f);
            float t=Lerp(r.tunnelStart+1,r.tunnelEnd-1,(j+1)/52f);
            for(int i=-15;i<15;i++){
                var a=Crest(s,i);var b=Crest(t,i);var c=Crest(t,i+1);var d=Crest(s,i+1);
                cut.Quad(a,b,c,d,a.y>53?1:0);
                if((j==0||j==51)&&Abs(i+.5f)>3){
                    var p=j==0?a:c;var q=j==0?d:b;
                    cut.Quad(p,q,q-Vector3.up*12,p-Vector3.up*12,0);
                }
            }
        }
        var m=cut.Mesh();
        var uv=System.Array.ConvertAll(m.vertices,v=>new Vector2(v.x+.27f*v.y,v.z+.35f*v.y));
        m.uv=uv;m.RecalculateTangents();
        var sector=new Sector{root=archipelago};
        WorldMesh(sector,"Pass rock",m,new[]{stone,ice},true);
        KeepMesh(m);
    }
}
