using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using Watch=System.Diagnostics.Stopwatch;
using static UnityEngine.Mathf;

public partial class Lab
{
    const int Span=96, Radius=4, Fine=64, Far=32;
    const int MaxJobs=4;
    readonly Dictionary<int,Tile> nearTiles=new();
    readonly Dictionary<int,Tile> horizonTiles=new();
    readonly Dictionary<int,Task<Tile>> cooking=new();
    readonly List<int> missing=new(),expired=new();
    readonly List<Mesh> regionMeshes=new();
    public int Loads {get;private set;}
    public int Evictions {get;private set;}
    public int Pending=>missing.Count+cooking.Count+(staged==null?0:1);
    public int Rescues {get;private set;}
    bool synchronous,atomicTiles;
    Tile staged;
    int focusKey;
    StreamWriter transitions;
    Material groundPrototype;
    static int Key2(int x,int z)=>x+z*100;
    public static int TileKey(Vector3 p)=>Key2(FloorToInt(p.x/Span),FloorToInt(p.z/Span));
    static int Row2(int k)=>RoundToInt(k*.01f);
    static int Col2(int k)=>k-100*Row2(k);
    static int Range2(int a,int b)=>Max(Abs(Col2(a)-Col2(b)),Abs(Row2(a)-Row2(b)));
    void KeepMesh(Mesh mesh)=>regionMeshes.Add(mesh);

    // All CPU samples use identical absolute coordinates and a fixed diagonal.
    // Midpoints on a shared edge always lie on the coarser triangle edge.
    partial class Tile
    {
        public Transform root;
        public int x,z,key;
        public Vector3 center;
        public float elapsed;
        public long requested;
        public Mesh mesh;
        public Material mat;
        Texture2D image;
        Vector3[] points;
        Vector2[] tex,grain;
        Vector3[] normals;
        Color32[] pigment;
        int size,res;
        static readonly int[] farTris=Indices(Far),nearTris=Indices(Fine);
        static int[] Indices(int n){
            int[] a=new int[n*n*6];
            for(int j=0,k=0;j<n;j++)for(int i=0;i<n;i++){
                int v=j*(n+1)+i;
                a[k++]=v;a[k++]=v+n+1;a[k++]=v+n+2;
                a[k++]=v;a[k++]=v+n+2;a[k++]=v+1;
            }
            return a;
        }
        public float Ground(float px,float pz,out float up){
            float u=Clamp((px-x*Span)*(size/(float)Span),0,size),v=Clamp((pz-z*Span)*(size/(float)Span),0,size);
            int i=Min(size-1,(int)u),j=Min(size-1,(int)v);
            u-=i;v-=j;
            int a=j*(size+1)+i;
            float h=points[a].y,k=points[a+size+2].y;
            float cross=u>v?points[a+1].y:points[a+size+1].y;
            float scale=size/(float)Span;
            up=1/Sqrt(1+scale*scale*((cross-h)*(cross-h)+(k-cross)*(k-cross)));
            return h*(1-Max(u,v))+k*Min(u,v)+cross*Abs(u-v);
        }
        static Color GroundTint(Atlas.Site s,Vector3 p,float up){
            float a=PerlinNoise(p.x*.062f,p.z*.052f);
            float stone=Clamp01((.87f-up)*4.1f+.68f*(a-.5f));
            float strata=PerlinNoise(.092f*p.x+.073f*p.z,.61f*p.y+.029f*p.x+.66f*a);
            float pocket=PerlinNoise(.25f*p.x+.08f*p.y,.28f*p.z-.17f*p.y);
            float moss=SmoothStep(0,1,InverseLerp(.16f,.96f,.49f*a+.41f*pocket+.28f*s.moisture));
            var grass=Color.Lerp(new Color(.245f,.19f,.136f),new Color(.436f,.476f,.22f),moss);
            var rock=Color.Lerp(new Color(.172f,.169f,.163f),new Color(.587f,.578f,.555f),.56f*strata+.44f*a);
            rock*=.91f+.22f*pocket;
            var dune=Color.Lerp(new Color(.62f,.31f,.185f),new Color(.937f,.718f,.443f),a);
            float band=.27f+.19f*Sin(p.y*.63f+.054f*p.x+4*a+1.5f*pocket)+.39f*strata+.21f*pocket;
            var cliff=Color.Lerp(new Color(.388f,.172f,.115f),new Color(.788f,.427f,.244f),band);
            var mix=(grass* (s.forest+s.coast)+Color.Lerp(grass,rock,.64f)*s.alpine+new Color(.83f,.903f,.965f)*s.snow+dune*s.desert);
            mix=Color.Lerp(mix,Color.Lerp(rock,cliff,s.desert),stone);
            float shoulder=SmoothStep(0,1,InverseLerp(5.8f+4.5f*a,3.8f,s.distance+2.03f*(pocket-.5f)));
            float shore=InverseLerp(3,-.25f,p.y+a);
            mix=Color.Lerp(mix,Color.Lerp(new Color(.365f,.295f,.235f),new Color(.45f,.382f,.324f),InverseLerp(6.8f,3.6f,s.distance+1.53f*(pocket-.5f)))*(.79f+pocket*.4f),Max(shore,shoulder)*(1-s.snow));
            mix*=.86f+.27f*a;mix.a=1;
            return mix;
        }
        // Never expose worker scratch through a published tile.
        [ThreadStatic] static Atlas.Site[] sampleBuffer;
        [ThreadStatic] static Color[] colorBuffer;
        public static Tile Make(Atlas map,int key,bool fine,long start=0)
        {
            var timer=Watch.StartNew();
            int x=Col2(key),z=Row2(key),n=fine?Fine:Far,w=n+1;
            int steps=fine?3:1;
            int res=n*steps+1;
            var t=new Tile{x=x,z=z,key=key,size=n,res=res,requested=start,center=new Vector3((x+.5f)*Span,0,(z+.5f)*Span)};
            var pos=t.points=new Vector3[w*w];
            var uv=t.tex=new Vector2[w*w];
            var norm=t.normals=new Vector3[w*w];
            var sites=sampleBuffer??=new Atlas.Site[(Fine+1)*(Fine+1)];
            float delta=Span/(float)n;
            for(int j=0;j<w;j++)for(int i=0;i<w;i++){
                int k=i+w*j;
                float px=x*Span+i*delta,pz=z*Span+j*delta;
                var sample=sites[k]=map.Sample(px,pz);
                pos[k]=new Vector3(px,sample.height,pz);
                uv[k]=new Vector2((i*steps+.5f)/res,(j*steps+.5f)/res);
            }
            if(fine)for(int i=1;i<n;i+=2){
                void Split(int k,int offset)=>pos[k].y=(pos[k-offset].y+pos[k+offset].y)*.5f;
                Split(i,1);Split(i+n*w,1);Split(i*w,w);Split(i*w+n,w);
            }
            var shades=colorBuffer??=new Color[(Fine+1)*(Fine+1)];
            for(int j=0;j<w;j++)for(int i=0;i<w;i++){
                int k=i+w*j;
                var p=pos[k];
                float dx,dz;
                if(i==0||i==n||j==0||j==n){
                    dx=map.Height(p.x-1.5f,p.z)-map.Height(p.x+1.5f,p.z);
                    dz=map.Height(p.x,p.z-1.5f)-map.Height(p.x,p.z+1.5f);
                    norm[k]=new Vector3(dx,3,dz).normalized;
                }else{
                    dx=pos[k-1].y-pos[k+1].y;dz=pos[k-w].y-pos[k+w].y;
                    norm[k]=new Vector3(dx,2*delta,dz).normalized;
                }
                shades[k]=GroundTint(sites[k],p,norm[k].y);
            }
            t.pigment=new Color32[res*res];
            if(fine)t.crust=new Color32[res*res];
            for(int j=0;j<res;j++)for(int i=0;i<res;i++){
                int a=Min(i/steps,n-1),b=Min(j/steps,n-1),k=a+b*w;
                float u=i/(float)steps-a,v=j/(float)steps-b;
                var c=Color.LerpUnclamped(Color.LerpUnclamped(shades[k],shades[k+1],u),Color.LerpUnclamped(shades[k+w],shades[k+w+1],u),v);
                if(fine){
                    float px=x*Span+i*.5f,pz=z*Span+j*.5f;
                    float h=t.Ground(px,pz,out float up);
                    float rough=PerlinNoise(.417f*px+.23f*h,.38f*pz)+.46f*PerlinNoise(1.59f*px,1.753f*pz+.8f*h);
                    if(up<.74f){
                        // A steep face spans several vertical metres per texel.
                        // Sample fractured bedding in height as well as plan.
                        float seam=Repeat(h*.215f+px*.042f-pz*.067f+.61f*rough,1);
                        float cleavage=SmoothStep(.46f,1,InverseLerp(.018f,.34f,seam));
                        c*=Lerp(cleavage*(.90f+.36f*PerlinNoise(px*.38f+h*.26f,pz*.19f)),1,InverseLerp(.18f,.74f,up));
                    }
                    c*=.77f+.32f*rough;
                    // Retain cover in shallow hollows. An upward translation
                    // of a complete snow mesh painted steep cliff faces white.
                    float drift=.30f+.31f*rough+.24f*PerlinNoise(.13f*px,.13f*pz);
                    float adhesion=SmoothStep(0,1,InverseLerp(.60f,.88f,up));
                    t.crust[i+res*j]=new Color32(244,249,255,(byte)(255*Clamp01(adhesion*drift)));
                }
                c.a=1;t.pigment[i+res*j]=c;
            }
            if(fine){t.MapGrain();t.CutFaces(sites);t.Scatter(map);}
            else t.Canopy(map);
            t.elapsed=(float)timer.Elapsed.TotalMilliseconds;
            return t;
        }
        void MapGrain(){
                grain=new Vector2[points.Length];
                for(int i=0;i<grain.Length;i++){
                    var p=points[i];
                    float scarp=Clamp01((.93f-normals[i].y)*3);
                    float warp=.48f*Sin(.29f*p.x+.52f*p.z)+.33f*Sin(.58f*p.y+.21f*p.z);
                    grain[i]=new Vector2(p.x-x*Span+.43f*p.y+warp*scarp,
                        p.z-z*Span+.73f*p.y-.61f*warp*scarp)*.5f;
                }
        }
        public void Prepare(Lab lab,bool detailed){
            root=new GameObject((detailed?"Bank ":"Headland ")+key).transform;
            root.SetParent(lab.archipelago,false);
            mesh=new Mesh{name=root.name,vertices=points,uv=tex,normals=normals,triangles=detailed?nearTris:farTris};
            mesh.RecalculateBounds();mesh.RecalculateTangents();
            image=new Texture2D(res,res,TextureFormat.RGBA32,true,false){wrapMode=TextureWrapMode.Clamp,anisoLevel=4};
            image.SetPixels32(pigment);image.Apply(true,true);
            mat=new Material(lab.groundPrototype);
            mat.SetTexture("_BaseColorMap",image);
            if(detailed){
                // Preserve UV0 for per-tile pigment and snow. Project the 2 m
                // scan obliquely into UV1 so a cutting has vertical detail.
                mesh.uv2=grain;grain=null;
                mat.SetFloat("_UVDetail",1);
                mat.SetFloat("_LinkDetailsWithBase",0);
                mat.SetVector("_UVDetailsMappingMask",new Vector4(0,1,0,0));
                mat.SetTexture("_DetailMap",lab.forestFloor);
                mat.SetFloat("_DetailAlbedoScale",1.54f);
                mat.SetFloat("_DetailNormalScale",.97f);
            }else{
                mat.SetTextureScale("_DetailMap",Vector2.one*(8f*res/(res-1)));
                mat.SetTextureOffset("_DetailMap",-Vector2.one*(4f/(res-1)));
            }
            root.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=root.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;
            if(detailed)root.gameObject.SetActive(false);
            else renderer.shadowCastingMode=ShadowCastingMode.Off;
            pigment=null;normals=null;tex=null;
        }
        public double prepMs;
        Color32[] crust;
        Texture2D driftMask;
        Material driftCover;
        public void DrawSnow(float snow){
            if(snow<.02f || !driftCover)return;
            driftCover.SetFloat("_AlphaCutoff",.899f-.62f*Sqrt(snow));
            Graphics.RenderMesh(new RenderParams(driftCover){
                shadowCastingMode=ShadowCastingMode.Off,receiveShadows=true},
                mesh,0,Matrix4x4.Translate(Vector3.up*.005f));
        }
        public bool supported;
        public void FitSupport(){
            // Cook while this tile is hidden. Keep the live terrain unchanged
            // until the next slice has attached the trunk proxies as well.
            if(supported)return;
            driftMask=new Texture2D(res,res,TextureFormat.RGBA32,true,false){wrapMode=TextureWrapMode.Clamp};
            driftMask.SetPixelData(crust,0);driftMask.Apply(true,true);crust=null;
            driftCover=CoatMaterial("Trapped snow",driftMask,.88f);
            driftCover.SetColor("_BaseColor",new Color(.92f,.95f,1));
            driftCover.SetFloat("_Smoothness",.26f);
            root.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;
            supported=true;
        }
        public void Publish(Lab lab,bool detailed){
            if(!root)Prepare(lab,detailed);
            if(detailed){
                FitSupport();
                HangFaces();
                lab.Grow(this);
                root.gameObject.SetActive(true);
            }
            mesh.UploadMeshData(!detailed);
            pigment=null;normals=null;tex=null;
            if(!detailed)points=null;
        }
        public void Dispose(){
            if(root){root.gameObject.SetActive(false);Destroy(root.gameObject);}
            if(face)Destroy(face);if(exposedRock)Destroy(exposedRock);
            if(driftMask)Destroy(driftMask);if(driftCover)Destroy(driftCover);
            if(support)Destroy(support);Destroy(mesh);Destroy(image);Destroy(mat);
        }
    }

    void StartTiles(){
        groundPrototype=new Material(Resources.Load<Material>("BankLayer"));
        groundPrototype.EnableKeyword("_DETAIL_MAP");
        groundPrototype.SetTexture("_DetailMap",CliffDetail());
        groundPrototype.SetFloat("_DetailAlbedoScale",.79f);
        groundPrototype.SetFloat("_DetailNormalScale",.77f);
        groundPrototype.SetFloat("_DetailSmoothnessScale",.24f);
        groundPrototype.SetFloat("_Smoothness",.22f);
        synchronous=Arg("-nipSync")=="1";atomicTiles=Arg("-nipAtomic")=="1";
        focusKey=int.MinValue;
        Loads=Evictions=Rescues=0;
        if(Arg("-nipTrial")!=null){
            transitions=new StreamWriter(Path.Combine(output,"tiles.csv"),true);
            transitions.WriteLine("frame,time,seed,event,key,ms,worker,latency,live,jobs,pending");
        }
        var keys=new List<int>();
        for(int z=-30;z<30;z++)for(int x=-30;x<30;x++){
            if(atlas.Land((x+.5f)*Span,(z+.5f)*Span)>-230)keys.Add(Key2(x,z));
        }
        var far=new Tile[keys.Count];
        Parallel.For(0,keys.Count,new ParallelOptions{MaxDegreeOfParallelism=8},k=>far[k]=Tile.Make(atlas,keys[k],false));
        foreach(var t in far){t.Publish(this,false);horizonTiles.Add(t.key,t);}
    }
    void CloseRegion(){
        staged?.Dispose();staged=null;
        snowDecks.Clear();
        ChartClose();
        if(capRock)Destroy(capRock);
        if(groundPrototype)Destroy(groundPrototype);
        foreach(var t in nearTiles.Values)t.Dispose();
        foreach(var t in horizonTiles.Values)t.Dispose();
        foreach(var mesh in regionMeshes)Destroy(mesh);
        transitions?.Dispose();transitions=null;
        regionMeshes.Clear();nearTiles.Clear();horizonTiles.Clear();missing.Clear();cooking.Clear();
    }
    void Evict(int key){
        if(!nearTiles.TryGetValue(key,out var t))return;
        nearTiles.Remove(key);
        t.Dispose();Evictions++;
        if(horizonTiles.TryGetValue(key,out var baseTile))baseTile.root.gameObject.SetActive(true);
        transitions?.WriteLine(FormattableString.Invariant($"{Time.frameCount},{Time.realtimeSinceStartup:F3},{seed},evict,{key},0,0,0,{nearTiles.Count},{cooking.Count},{missing.Count}"));
    }
    void Publish(Tile t){
        if(nearTiles.ContainsKey(t.key))return;
        var timer=Watch.StartNew();
        t.Publish(this,true);
        if(horizonTiles.TryGetValue(t.key,out var baseTile))baseTile.root.gameObject.SetActive(false);
        nearTiles.Add(t.key,t);Loads++;chunks=nearTiles.Count;
        double latency=1000.0*(Watch.GetTimestamp()-t.requested)/Watch.Frequency;
        transitions?.WriteLine(FormattableString.Invariant($"{Time.frameCount},{Time.realtimeSinceStartup:F3},{seed},load,{t.key},{timer.Elapsed.TotalMilliseconds+t.prepMs:F4},{t.elapsed:F4},{latency:F4},{chunks},{cooking.Count},{missing.Count}"));
    }
    void FocusTiles(Vector3 pos,bool force=false){
        int key=TileKey(pos);
        if(key==focusKey&&!force)return;
        focusKey=key;
        if(staged!=null){if(Range2(key,staged.key)<=Radius)Publish(staged);else staged.Dispose();staged=null;}
        expired.Clear();missing.Clear();
        int anchor=car?TileKey(car.position):key;
        foreach(var k in nearTiles.Keys)
            if(Range2(key,k)>Radius&&(mode=="drive"||Range2(anchor,k)>1))expired.Add(k);
        foreach(var k in expired)Evict(k);
        int x=Col2(key),z=Row2(key);
        for(int i=x-Radius;i<=x+Radius;i++)for(int j=z-Radius;j<=z+Radius;j++){
            int k=Key2(i,j);
            if(!nearTiles.ContainsKey(k)&&!cooking.ContainsKey(k)&&horizonTiles.ContainsKey(k))missing.Add(k);
        }
        var ahead=pos+(body?Vector3.ClampMagnitude(body.linearVelocity*3,80):Vector3.zero);
        float Cost(int k){
            var d=horizonTiles[k].center-ahead;
            return d.x*d.x+d.z*d.z;
        }
        missing.Sort((a,b)=>Cost(b).CompareTo(Cost(a)));
    }
    void PrimeTiles(Vector3 pos){
        FocusTiles(pos,true);
        var keys=new List<int>();
        foreach(int k in missing)if(Range2(focusKey,k)<=1)keys.Add(k);
        var data=new Tile[keys.Count];
        var map=atlas;
        Parallel.For(0,keys.Count,j=>data[j]=Tile.Make(map,keys[j],true,Watch.GetTimestamp()));
        foreach(var t in data){Publish(t);missing.Remove(t.key);}
        foreach(var pair in cooking)
            if(Range2(focusKey,pair.Key)<=1)Publish(pair.Value.GetAwaiter().GetResult());
    }
    void ForceRegionTile(int k,bool load){
        if(!horizonTiles.ContainsKey(k)||Range2(focusKey,k)>Radius||Range2(focusKey,k)<=1)throw new ArgumentException("Select an outer tile inside the current window");
        Evict(k);
        if(load)Publish(Tile.Make(atlas,k,true,Watch.GetTimestamp()));
        FocusTiles(car.position,true);
    }
    void StreamRegion(Vector3 pos){
        long start=Watch.GetTimestamp();
        FocusTiles(pos);
        int done=int.MinValue;
        if(staged!=null && !staged.supported && Range2(focusKey,staged.key)>1){
            var timer=Watch.StartNew();
            staged.FitSupport();
            staged.prepMs+=timer.Elapsed.TotalMilliseconds;
        }else if(staged!=null){
            Publish(staged);staged=null;
        }else foreach(var kv in cooking){
            if(!kv.Value.IsCompleted)continue;
            done=kv.Key;
            if(Range2(focusKey,done)<=Radius&&!nearTiles.ContainsKey(done)){
                var tile=kv.Value.GetAwaiter().GetResult();
                if(atomicTiles||Range2(focusKey,done)<=1)Publish(tile);
                else{
                    var timer=Watch.StartNew();
                    tile.Prepare(this,true);
                    tile.prepMs=timer.Elapsed.TotalMilliseconds;
                    staged=tile;
                }
            }
            break;
        }
        if(done!=int.MinValue)cooking.Remove(done);
        while(cooking.Count<MaxJobs&&missing.Count>0){
            int k=missing[missing.Count-1];missing.RemoveAt(missing.Count-1);
            var map=atlas;
            long tick=Watch.GetTimestamp();
            if(synchronous){Publish(Tile.Make(map,k,true,tick));break;}
            cooking.Add(k,Task.Run(()=>Tile.Make(map,k,true,tick)));
        }
        chunks=nearTiles.Count;
        generationFrame=Time.frameCount;
        generationTime=(float)((Watch.GetTimestamp()-start)*1000.0/Watch.Frequency);
        if(lastDraw==Time.frameCount)return;
        lastDraw=Time.frameCount;
        UpdateRoadWeather();
        if(vegetation)GeometryUtility.CalculateFrustumPlanes(cam,viewPlanes);
        if(vegetation&&canopyEnabled)Skyline(pos);
        if((pos-atlas.pool).sqrMagnitude<420*420)FirBatch(fernStone,fernBasalt,waterfallRock);
        foreach(var t in nearTiles.Values){
            var delta=pos-t.center;
            TintBank(t);
            if(vegetation){
                float distance=Sqrt(delta.x*delta.x+delta.z*delta.z);
                if(InSight(t,distance))DrawBotany(t,distance);
            }
        }
        if(mantle[0]){
            foreach(var d in snowDecks){
                if((pos-d.center).sqrMagnitude<380*380)DrawMantle(d.mesh,d.slot,d.center,false);
            }
        }
        if(Abs(snow-frost)>.01f||Abs(wet-damp)>.01f){
            frost=snow;damp=wet;
            asphalt.SetColor("_BaseColor",Color.Lerp(asphaltColor*(1-.26f*wet),new Color(.78f,.82f,.865f),snow));
            asphalt.SetFloat("_Smoothness",Lerp(.17f,.73f,wet));
        }
    }
    readonly Plane[] viewPlanes=new Plane[6];
    bool InSight(Tile t,float distance){
        // Mirror/probe far bounds plus tile diagonal, sway and shadow range.
        if(distance<350 || !cam)return true;
        Bounds b=t.mesh.bounds;
        b.Expand(new Vector3(45,96,45));
        return GeometryUtility.TestPlanesAABB(viewPlanes,b);
    }
    bool canopyEnabled=true;
    readonly Matrix4x4[] skylineBatch=new Matrix4x4[511];
    void Skyline(Vector3 eye){
        int x=Col2(focusKey),z=Row2(focusKey),count=0;
        void Flush(){
            if(count==0)return;
            for(int i=0;i<fernNeedles.Length;i++)
                Graphics.RenderMeshInstanced(new RenderParams(fernNeedles[i]){shadowCastingMode=ShadowCastingMode.Off},fernFar,i,skylineBatch,count);
            count=0;
        }
        for(int j=z-8;j<=z+8;j++)for(int i=x-8;i<=x+8;i++){
            if(!horizonTiles.TryGetValue(Key2(i,j),out var tile)||tile.skyline==null)continue;
            Vector3 d=tile.center-eye;
            float dist=Sqrt(d.x*d.x+d.z*d.z);
            if(dist>=790||!InSight(tile,dist))continue;
            float sink=SmoothStep(0,28,InverseLerp(618,790,dist));
            foreach(var tree in tile.skyline){
                skylineBatch[count]=tree;skylineBatch[count].m13-=sink;
                if(++count==511)Flush();
            }
        }
        Flush();
    }
    void RegionOverlay(){
        int n=0;
        foreach(var t in nearTiles.Values){
            var p=t.center;p.y=t.Ground(p.x,p.z,out _)+.4f;
            drops[n++]=Matrix4x4.TRS(p,Quaternion.identity,new Vector3(.45f,3,.45f));
        }
        if(n>0)Graphics.RenderMeshInstanced(new RenderParams(Paint("Resident",Color.cyan)),bead,0,drops,n);
    }
}
