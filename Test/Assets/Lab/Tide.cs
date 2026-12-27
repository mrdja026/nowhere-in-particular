using System;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Lab
{
    Material tideWhite,upperRiver,tideGlass;
    Mesh waveCrest;
    float tideClock;
    readonly Matrix4x4[] laceInstances=new Matrix4x4[1023],waveInstances=new Matrix4x4[1023];
    int laceCount,waveCount,patchIndex;
    public int WaterContacts {get;private set;}
    public float WaterDetailMs {get;private set;}
    public bool TideDetail=true;

    void TideMaterials(){
        tideClock=0;patchIndex=0;wakeIndex=0;footfall=0;WaterContacts=0;
        PrepareRunoff();
        Array.Clear(wakes,0,wakes.Length);
        lastTread=Vector3.positiveInfinity;
        for(int k=0;k<shore.Length;k++)shore[k]=new TidePatch();
        tideWhite=Paint("Silver spindrift",new Color(.79f,.89f,.92f),.44f);
        tideWhite.SetColor("_EmissiveColor",new Color(127,172,192));
        FernMap(tideWhite,"Spume",.89f);
        upperRiver=Paint("Melt stream",new Color(.173f,.451f,.524f),.67f,.072f);
        FernMap(upperRiver,"Current",1.21f);
        tideGlass=Paint("Blue shallows",new Color(.195f,.546f,.586f),.61f,.068f);
        FernMap(tideGlass,"Current",.36f);
        // One shallow, tapering crest. Positive Z points into the open water.
        var band=new Faces(1);
        Vector3 Rib(int j,float spread){
            float u=j/8f;
            float width=.017f+.983f*Sin(u*PI);
            float lift=width*(spread==0?1:.041f);
            return new Vector3(u-.5f,lift,width*(spread+.36f)+.048f*Sin(11*u));
        }
        for(int j=0;j<8;j++){
            var l=Rib(j,0);var r=Rib(j+1,0);
            band.Quad(Rib(j,-.72f),l,r,Rib(j+1,-.72f),0);
            band.Quad(l,Rib(j,.28f),Rib(j+1,.28f),r,0);
        }
        waveCrest=band.Mesh();
        waveCrest.RecalculateTangents();
        KeepMesh(waveCrest);
    }

    struct Edge{
        public Vector3 point,wetSide;
        public Quaternion facing;
        public float length,phase;
        public bool foam;
    }
    sealed class TidePatch{
        public int key=int.MinValue;
        public Vector3 center;
        public int count;
        public readonly Edge[] edge=new Edge[180];
        readonly float[] corners=new float[17*17];
        void Cut(Tile owner,Vector3 a,Vector3 b,Vector3 c){
            if(count==edge.Length||(a.y>=0)==(b.y>=0)&&(a.y>=0)==(c.y>=0))return;
            if((a.y>=0)==(b.y>=0))(a,c)=(c,a);
            else if((a.y>=0)==(c.y>=0))(a,b)=(b,a);
            var l=Vector3.Lerp(a,b,InverseLerp(a.y,b.y,0));
            var r=Vector3.Lerp(a,c,InverseLerp(a.y,c.y,0));
            var d=r-l;
            float length=d.magnitude;
            if(length<.44f)return;
            var side=Vector3.Cross(d,Vector3.up)/length;
            if((Vector3.Dot(side,a-l)>0)==(a.y>0))side=-side;
            var mid=(l+r)*.5f;mid.y=.045f;
            // Intersections sampled every six metres are shifted toward water
            // when a rough bank sits above the interpolated shoreline.
            if(owner.Ground(mid.x,mid.z,out _)>.1f)mid+=side*1.08f;
            edge[count++]=new Edge{point=mid,wetSide=side,facing=Quaternion.LookRotation(side),
                length=length,phase=mid.x*.32f+mid.z*.27f,foam=true};
        }
        public void Trace(Tile t){
            count=0;key=t.key;center=t.center;
            float x0=t.x*Span,z0=t.z*Span;
            for(int j=0;j<=16;j++)for(int i=0;i<=16;i++)
                corners[i+17*j]=t.Ground(x0+6*i,z0+6*j,out _);
            for(int j=0;j<16;j++)for(int i=0;i<16;i++){
                int k=i+17*j;
                float x=x0+6*i,z=z0+6*j;
                var a=new Vector3(x,corners[k],z);var b=new Vector3(x,corners[k+17],z+6);
                var c=new Vector3(x+6,corners[k+18],z+6);var d=new Vector3(x+6,corners[k+1],z);
                Cut(t,a,b,c);Cut(t,c,d,a);
                if(count==edge.Length||a.y>-.28f)continue;
                float phase=x*.913f+z*.726f;
                if(Sin(phase*4.38f)<.58f)continue;
                edge[count++]=new Edge{
                    point=new Vector3(x+1.7f*Cos(phase*7),.023f,z+2.43f*Sin(phase*3)),
                    wetSide=Vector3.forward,facing=Quaternion.Euler(0,16+7*Sin(phase),0),
                    length=2.38f+1.33f*Sin(phase),phase=phase
                };
            }
        }
    }
    readonly TidePatch[] shore=new TidePatch[25];
    void Ribbon(Vector3 p,Quaternion q,float span,float width,float lift,bool foam){
        if(span<=.03f||width<=.001f)return;
        var m=Matrix4x4.TRS(p,q,new Vector3(span,lift,width));
        if(foam){if(laceCount<laceInstances.Length)laceInstances[laceCount++]=m;}
        else if(waveCount<waveInstances.Length)waveInstances[waveCount++]=m;
    }
    void Shoreline(Vector3 eye,float t){
        // One bounded patch per frame, rebuilt only for new resident tile identities.
        int n=(patchIndex++%25+12)%25;
        int x=FloorToInt(eye.x/Span)+n%5-2,z=FloorToInt(eye.z/Span)+n/5-2;
        if(nearTiles.TryGetValue(Key2(x,z),out var tile)){
            var patch=shore[(((x%5)+5)%5)+5*(((z%5)+5)%5)];
            if(patch.key!=tile.key)patch.Trace(tile);
        }
        bool inland=(eye-atlas.pool).sqrMagnitude<165*165;
        float swell=inland?.34f:Clamp(.83f+wind*.039f,.7f,1.64f);
        foreach(var patch in shore){
            if(patch.count==0||!nearTiles.ContainsKey(patch.key))continue;
            var delta=patch.center-eye;
            if(delta.x*delta.x+delta.z*delta.z>256*256)continue;
            for(int i=0;i<patch.count;i++){
                ref var e=ref patch.edge[i];
                float dist=(e.point-eye).sqrMagnitude;
                float fade=1-InverseLerp(115*115,190*190,dist);
                if(fade<=0)continue;
                if(e.foam){
                    // Refraction shader follows the actual triangle intersections. Keep
                    // only isolated wind-driven offshore breakers in this mode.
                    if(clearWater&&(inland||Sin(e.phase*5)<.36f))continue;
                    float q=.57f+.43f*Sin(1.38f*t+e.phase);
                    float w=(.33f+q*.68f)*swell*fade;
                    if(!clearWater)Ribbon(e.point+e.wetSide*(.64f*w),e.facing,e.length*(.74f+.25f*q),w,.12f*w,true);
                    float u=Repeat(.19f*t+.036f*e.phase,1);
                    float intensity=Sin(u*PI)*(.54f+.43f*Sin(e.phase*1.75f))*swell;
                    if(intensity>.15f)
                        Ribbon(e.point+e.wetSide*(.6f+5.7f*(1-u)*swell),e.facing,
                             e.length*fade*(.45f+intensity),.55f*intensity,.23f*intensity,true);
                }else{
                    if(clearWater&&inland)continue;
                    float g=.62f+.38f*Sin(t*1.38f+e.phase);
                    float amplitude=swell*fade*g;
                    Ribbon(e.point+e.wetSide*Sin(t*.61f+e.phase),e.facing,e.length*g,.24f*amplitude,.15f*amplitude,
                        !inland&&amplitude>.8f&&Cos(e.phase*3)>.51f);
                }
            }
        }
    }

    struct Wake{
        public Vector3 point;
        public float time,size;
    }
    readonly Wake[] wakes=new Wake[24];
    Vector3 lastTread;
    int wakeIndex,footfall;
    void Splash(Vector3 p,float size){
        p.y=.063f;
        wakes[wakeIndex++%wakes.Length]=new Wake{point=p,time=tideClock,size=size};
        WaterContacts++;
    }
    float TreadFloor(Vector3 p)=>nearTiles.TryGetValue(TileKey(p),out var t)?t.Ground(p.x,p.z,out _):1;
    void Wakes(){
        if(WalkerVisible&&footfall!=WalkerSteps){
            footfall=WalkerSteps;
            var foot=LeftBoot.y<RightBoot.y?LeftBoot:RightBoot;
            if(foot.y<.095f&&foot.y>-.53f&&TreadFloor(foot)<.01f)Splash(foot,.39f);
        }
        var p=car.position;
        if(p.y<.35f&&p.y> -1.3f&&contacts>0&&Abs(speed)>.57f&&(p-lastTread).sqrMagnitude>.31f){
            lastTread=p;
            for(int j=-1;j<=1;j+=2){
                var tread=car.TransformPoint(.85f*j,0,speed>0?1.38f:-1.38f);
                if(tread.y<.17f&&TreadFloor(tread)<-.015f)Splash(tread,.76f+Min(12,Abs(speed))*.044f);
            }
        }
        foreach(var w in wakes){
            if(w.size<=0)continue;
            float age=Clamp01((tideClock-w.time)/1.39f);
            if(age>=1)continue;
            float r=w.size*(.31f+1.55f*Sqrt(age));
            for(int j=0;j<7;j++){
                var q=Quaternion.Euler(0,j*(360f/7)+w.time*16,0);
                var centre=w.point+q*Vector3.forward*r;
                Ribbon(centre,q,.8f*r,.19f*w.size*(1-age),.22f*w.size*(1-age)*(1-age),age<.33f);
            }
        }
    }
    void TickTide(float dt){
        long begin=System.Diagnostics.Stopwatch.GetTimestamp();
        tideClock+=dt;
        var eye=cam.transform.position;
        bool lake=(eye-atlas.pool).sqrMagnitude<250*250;
        DrawRunoff(lake);
        if(lake){
            float rate=.59f+precip*.29f+Min(.2f,flow);
            upperRiver.SetTextureOffset("_BaseColorMap",new Vector2(0,tideClock*.24f));
            tideWhite.SetTextureOffset("_BaseColorMap",new Vector2(0,tideClock*rate));
        }
        if(TideDetail&&(lake||atlas.Land(eye.x,eye.z)<254)){
            waveCount=laceCount=0;
            Wakes();
            Shoreline(eye,tideClock);
            if(lake){
                var side=Vector3.Cross(Vector3.up,atlas.drain);
                var facing=Quaternion.LookRotation(-atlas.drain);
                for(int i=0;i<137;i++){
                    float u=Repeat(i*.377f+tideClock*(.21f+.003f*(i%13)),1);
                    float spread=Sin(u*PI);
                    var p=atlas.pool+atlas.drain*(33-u*14+1.16f*Sin(i*.75f))+
                          side*(Sin(i*1.757f)*(9+6*u))+Vector3.up*.067f;
                    if(clearWater){
                        p+=side*(.78f*Sin(i*.62f+u*4));
                        Ribbon(p,Quaternion.Euler(0,45*Sin(i*1.6f),0)*facing,.24f+1.16f*spread,
                            (.08f+.41f*spread)*(1-u),.23f*(1-u)*(1-u),u<.62f);
                    }else Ribbon(p,facing,(.93f+2.71f*spread),(.14f+.57f*spread)*(1-u),.48f*(1-u)*(1-u),u<.53f);
                }
            }
            var args=new UnityEngine.RenderParams(fernFoam){shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off};
            if(laceCount>0)Graphics.RenderMeshInstanced(args,waveCrest,0,laceInstances,laceCount);
            args=new UnityEngine.RenderParams(tideGlass){shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off};
            if(waveCount>0)Graphics.RenderMeshInstanced(args,waveCrest,0,waveInstances,waveCount);
        }
        WaterDetailMs=(float)(1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-begin)/System.Diagnostics.Stopwatch.Frequency);
    }

    void BuildCoast(){
        var sector=new Sector{root=archipelago};
        TideMaterials();
        var sea=new Faces(1);
        // A continuous sheet covers the far clip beyond the outermost shore.
        // Warped coordinates break parallel stripes without displacing the road or waterline.
        for(int z=-50;z<50;z++)for(int x=-50;x<50;x++){
            var p=new Vector3(x*108,0,z*108);
            var f=Vector3.forward*108;
            var r=Vector3.right*108;
            sea.Quad(p,p+f,p+f+r,p+r,0);
        }
        var waterSheet=sea.Mesh();
        waterSheet.uv=Array.ConvertAll(waterSheet.vertices,p=>new Vector2(.026f*p.x+.008f*p.z+.64f*Sin(p.z*.026f),
             .064f*p.z-.019f*p.x+.86f*Cos(p.x*.019f+p.z*.008f)));
        waterSheet.RecalculateTangents();
        WorldMesh(sector,"Tide",waterSheet,new[]{clearWater?runoff[0]:fernWater},false).GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var curtain=new Faces(3);
        var side=Vector3.Cross(Vector3.up,atlas.drain);
        Vector3 Channel(float u,float v,float h)=>atlas.pool+atlas.drain*v+side*u+Vector3.up*h;
        // A shallow stream flows out of the upper ravine. Terrain blends across
        // the last few metres of the source. Reuse the lower edge at the crest.
        Vector3 Rill(float x,float v){
            float across=x*Atlas.StreamWidth(v)/8.46f+Atlas.StreamBend(v);
            float y=37.12f+2.32f*v+.23f*v*Sin(12*v)+.066f*Sin(x*4+v*9);
            return Channel(across,51+27*v+.53f*(1-v)*Sin(x*1.51f),y);
        }
        for(int i=-18;i<18;i++){
            float x=i*.47f;
            for(int j=0;j<28;j++){
                float v=j/28f,w=(j+1)/28f;
                var a=Rill(x,v);var b=Rill(x,w);
                var c=Rill(x+.47f,w);var d=Rill(x+.47f,v);
                curtain.Quad(a,b,c,d,2);
                if(!clearWater&&Sin(i*5.52f+j*.4f)+Cos(i+2.7f*v)>1.27f){
                    var lift=Vector3.up*.085f;
                    curtain.Quad(a+lift,b+lift,Vector3.Lerp(b,c,.22f)+lift,Vector3.Lerp(a,d,.35f)+lift,1);
                }
            }
        }
        // Break up the crest with two fissures and unequal fans. The leading
        // white strands travel farther and the plunging water widens as it falls.
        Vector3 Drop(float x,float u,float lip){
            var p=Rill(x,0);
            float drift=Sin(x*.8f+.8f*u)*1.31f+Sin(2.63f*x+u*7)*.33f;
            float v=(18.65f+lip+drift)*u+1.7f*Sin(u*PI);
            float across=u*(.29f*x+.74f*Sin(x*.67f+u*3)+.13f*Sin(4.1f*x+u*19));
            if(clearWater){
                v+=u*(1.1f*Sin(x*1.87f)+.5f*Sin(x*4.2f));
                across+=u*(1.6f*Sin(x*.53f)+.21f*Sin(x*3.1f+u*17));
            }
            return p-atlas.drain*v+side*across-Vector3.up*(38.1f*u*u);
        }
        for(int i=-18;i<18;i++){
            if(!clearWater&&(i==-11||i==6||i==7))continue;
            float x=i*.47f;
            for(int j=0;j<33;j++){
                float v=j/33f,w=(j+1)/33f;
                var a=Drop(x,w,0);var b=Drop(x,v,0);
                var c=Drop(x+.47f,v,0);var d=Drop(x+.47f,w,0);
                bool thin=clearWater&&(i==-11||i==-10||i==6||i==7||i==14||i==-16||i==-5);
                curtain.Quad(a,b,c,d,thin?1:0);
                float streak=.27f+.22f*Sin(i*1.7f+v*15);
                if(Sin(i*4.1f+v*6)+Cos(i*.59f+v*4)>.16f)
                    curtain.Quad(Drop(x,w,.56f),Drop(x,v,.56f),Drop(x+streak,v,.56f),Drop(x+streak,w,.56f),1);
            }
        }
        // Broken, scalloped turbulence downstream of the plunge.
        for(int i=0;i<(clearWater?0:330);i++){
            float x=11*Sin(i*2.39996f);
            float z=31+Sin(x*.92f)+3*Cos(i*3.72f);
            var p=Channel(x,z,.065f+.59f*Pow(Abs(Cos(i*1.93f)),3));
            var q=p+side*(.25f+1.1f*Abs(Sin(i)));
            var crest=atlas.drain*(.7f+.5f*Sin(i*3.5f))+Vector3.up*.18f;
            curtain.Quad(p,Vector3.Lerp(p,q,.3f)+crest,q+crest*.74f,q,1);
        }
        var falls=curtain.Mesh();
        falls.uv=Array.ConvertAll(falls.vertices,p=>{
            var d=p-atlas.pool;
            float f=Vector3.Dot(d,atlas.drain);
            return new Vector2(.21f*Vector3.Dot(d,side)+.066f*Sin(.76f*p.y+.33f*f),.076f*p.y+.037f*f);
        });
        falls.RecalculateTangents();
        WorldMesh(sector,"Veil",falls,clearWater?new[]{runoff[2],runoff[3],runoff[1]}:new[]{fernFalls,tideWhite,upperRiver},false)
             .GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        regionMeshes.AddRange(sector.owned);
        // Rotate the existing furnished lodge about its footprint. The local door faces west.
        var p0=atlas.marks[0];
        var house=Knob(archipelago,Vector3.zero,"Silver Inlet");
        FernHut(new Sector{root=house});
        FinishLodge(house);
        house.rotation=Quaternion.FromToRotation(Vector3.left,p0.forward);
        house.position=p0.position-house.rotation*p0.position;
        var gas=Knob(archipelago,Vector3.zero,"Petrol");
        WorldLandmark("station",atlas.pump,gas);
        gas.rotation=Quaternion.FromToRotation(Vector3.left,atlas.roads[0].Right(290));
        gas.position=atlas.pump-gas.rotation*atlas.pump;
        for(int i=1;i<4;i++){
            var site=atlas.marks[i];
            var stand=Knob(archipelago,site.position,site.name);
            stand.rotation=Quaternion.LookRotation(site.forward);
            PlaceMonument(i,stand);
        }
    }
}
