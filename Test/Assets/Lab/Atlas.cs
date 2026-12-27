using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Immutable after construction. World metres are relative to one regional origin.
// The graph, spatial index and scalar fields can be read from worker threads.
public sealed class Atlas
{
    public static float StreamBend(float v)=>v*(2.8f*Sin(v*6)-3.1f);
    public static float StreamWidth(float v)=>8.46f*(1-.44f*v+.09f*Sin(v*11));
    public const string Version="fell.41";
    public readonly int seed;
    readonly float shift;
    public readonly Vector3[] centres={
        new(-1400,0,-1400),new(-1400,0,1400),new(1400,0,1400),new(1400,0,-1400)};
    public readonly List<Road> roads=new();
    public readonly Mark[] marks=new Mark[4];
    public readonly Vector3 pump, pool, lip, drain;
    public readonly string[] names={"Silver Inlet","Rime Sound","Red Basin","Cape Dory"};
    public sealed class Road
    {
        public int id,island;
        public bool branch;
        public Vector3[] points;
        public float[] station;
        public float length,tunnelStart,tunnelEnd;
        public string surface;
        public string SurfaceAt(float s)=>id==4 ? (s<160 ? "asphalt" : s>length*.5f+190 ? "dirt" : "gravel") : surface;
        public bool Bridge(float s)=>!branch && Min(s,length-s)<=235;
        public bool Tunnel(float s)=>tunnelStart>=0 && s>=tunnelStart && s<=tunnelEnd;
        public Vector3 At(float s){
            if(s<=0)return points[0];
            if(s>=length)return points[points.Length-1];
            int i=Array.BinarySearch(station,s);
            if(i>=0)return points[i];
            i=~i;
            return Vector3.Lerp(points[i-1],points[i],InverseLerp(station[i-1],station[i],s));
        }
        public Vector3 Forward(float s)=>(At(s+2)-At(s-2)).normalized;
        public Vector3 Right(float s)=>Vector3.Cross(Vector3.up,Forward(s)).normalized;
    }
    public sealed class Mark { public string id,name,description; public Vector3 position,forward; }
    public struct Site
    {
        public int island,road;
        public float moisture,coast,forest,alpine,snow,desert,distance,pad,station,gradeY,height,inland;
        public string biome=>snow>.45f?"snow":coast>.5f?"coast":desert>.4f?"desert":alpine>.43f?"mountain":"forest";
    }

    public Atlas(int seed,bool alternative=false)
    {
        this.seed=seed;
        shift=(seed&65535)*.0317f+17;
        Strait.Layout(this,alternative);
        SlopeSurvey();
        string[] title={"Silver","Whistler","Copper","Kelp","Sable","Windward","Drift","Lantern","Amber","Cairn"};
        string[] feature={" Lodge"," Observatory"," Well"," Light"};
        string[] note={"A timber lodge beside the falls of Silver Inlet.",
            "A survey platform above the snow gullies of Rime Sound.",
            "A wind pump draws water from the sandstone basin.",
            "A striped tower watches the reefs off Cape Dory."};
        for(int i=0;i<4;i++){
            var r=roads[4+i];float s=r.length*.5f;
            var right=r.Right(s);
            if(i==3)right=-right;
            marks[i]=new Mark{id=Version+"/"+seed+"/M"+i,name=title[(int)(((uint)seed+3u*(uint)i)%10)]+feature[i],
                description=note[i],position=r.At(s)+right*(i==0?17:24)-Vector3.up*.19f,forward=-right};
        }
        var a=roads[4];float mid=a.length*.5f;
        drain=-a.Right(mid);pool=a.At(mid)+drain*61;pool.y=0;
        lip=pool+drain*51+Vector3.up*37;
        pump=roads[0].At(290)-roads[0].Right(290)*20-Vector3.up*.19f;
    }

    struct Segment
    {
        public Vector3 a,delta;
        public float inv,station,len;
        public int road;
        public void Consider(float x,float z,ref Site hit)
        {
            float dx=x-a.x,dz=z-a.z;
            float t=Clamp01((dx*delta.x+dz*delta.z)*inv);
            dx-=t*delta.x;dz-=t*delta.z;
            float q=dx*dx+dz*dz;
            if(q>=hit.distance)return;
            hit.distance=q;hit.station=station+len*t;hit.road=road;hit.gradeY=a.y+delta.y*t;
        }
    }
    readonly Dictionary<int,List<Segment>> buckets=new();
    readonly List<Segment> all=new();
    const float Cell=24;
    static int Key(int x,int z)=>x+z*4096;
    public void Add(int island,bool branch,Vector3[] points,string surface,float tunnelStart=-1,float tunnelEnd=-1){
        var r=new Road{id=roads.Count,island=island,branch=branch,points=points,surface=surface,
            tunnelStart=tunnelStart,tunnelEnd=tunnelEnd,station=new float[points.Length]};
        roads.Add(r);
        for(int k=1;k<points.Length;k++){
            var a=points[k-1];var d=points[k]-a;
            var seg=new Segment{a=a,delta=d,inv=1/Max(1e-9f,d.x*d.x+d.z*d.z),len=d.magnitude,station=r.length,road=r.id};
            all.Add(seg);r.station[k]=r.length+=seg.len;
            var c=a+d*.5f;
            int x=FloorToInt(c.x/Cell),z=FloorToInt(c.z/Cell);
            for(int i=x-2;i<=x+2;i++)for(int j=z-2;j<=z+2;j++){
                int h=Key(i,j);
                if(!buckets.TryGetValue(h,out var list))buckets.Add(h,list=new List<Segment>());
                list.Add(seg);
            }
        }
    }
    public Site Nearest(float x,float z,bool exact=true)
    {
        Site hit=new Site{distance=float.PositiveInfinity,road=-1};
        if(buckets.TryGetValue(Key(FloorToInt(x/Cell),FloorToInt(z/Cell)),out var list))
            for(int i=0;i<list.Count;i++)list[i].Consider(x,z,ref hit);
        if(exact&&hit.distance>44*44)
            for(int i=0;i<all.Count;i++)all[i].Consider(x,z,ref hit);
        hit.distance=Sqrt(hit.distance);
        return hit;
    }
    static float Fade(float a,float b,float v){float t=Clamp01((v-a)/(b-a));return t*t*(3-2*t);}
    static float Dist(Vector3 p,float x,float z)=>Sqrt((p.x-x)*(p.x-x)+(p.z-z)*(p.z-z));
    float Noise(float x,float z,float scale)=>PerlinNoise(x*scale+shift,z*scale+273.15f);
    public float Land(float x,float z){
        float u=Abs(x)-1400,v=Abs(z)-1400;
        float land=1260-Sqrt(u*u+v*v)+182*(Noise(x,z,.0025f)-.5f)+38*(Noise(x,z,.021f)-.5f);
        if(x>0&&z<0){
            var light=marks[3];
            var delta=new Vector3(x,0,z)-light.position;
            float along=Vector3.Dot(delta,light.forward);
            float across=Abs(delta.x*light.forward.z-delta.z*light.forward.x);
            // A rocky neck projects into two bays on the seaward side of the pass.
            float neck=29*Fade(62,13,across)+14*(Noise(x,z,.035f)-.5f);
            land=Min(land,along+neck+16+.0016f*across*across);
        }
        return land;
    }
    // Precompute the lowest slope envelope on a 12 m lattice. An exact
    // centreline search is still used at the road and for recovery.
    const int Grid=481;
    readonly float[] limits=new float[Grid*Grid];
    void SlopeSurvey(){
        Array.Fill(limits,230f);
        foreach(var r in roads)for(int i=0;i<r.points.Length;i+=4){
            var p=r.points[i];
            int x=RoundToInt(p.x/12)+240,z=RoundToInt(p.z/12)+240;
            for(int j=Max(0,z-13);j<=Min(Grid-1,z+13);j++)
            for(int k=Max(0,x-13);k<=Min(Grid-1,x+13);k++){
                float u=(k-240)*12-p.x,v=(j-240)*12-p.z;
                float d=Sqrt(u*u+v*v);
                limits[j*Grid+k]=Min(limits[j*Grid+k],p.y+d*(.62f+.006f*d));
            }
        }
    }
    float Ceiling(float x,float z){
        float u=Clamp(x/12+240,0,479),v=Clamp(z/12+240,0,479);
        int k=(int)u+(int)v*Grid;
        u-=(int)u;v-=(int)v;
        return Lerp(Lerp(limits[k],limits[k+1],u),Lerp(limits[k+Grid],limits[k+Grid+1],u),v);
    }
    public float Height(float x,float z)=>Sample(x,z).height;
    public Site Sample(float x,float z)
    {
        Site p=Nearest(x,z,false);
        int i=p.island=x<0?(z<0?0:1):(z<0?3:2);
        float land=p.inland=Land(x,z);
        float n=Noise(x,z,.008f),f=Noise(x,z,.028f),g=Noise(x,z,.083f);
        // Deform broad ridgelines along a common strike. Smaller drainage folds
        // expose benches in the sides without repeating a point on every cell.
        float spine=Noise(x+46*n,z+34*f,.0021f);
        float ridge=1-Abs(spine-.47f)*1.62f;
        float high=Fade(45,365,land+70*(f-.5f));
        float h=4+13*n+4*f+1.6f*g+high*(i==1?164:i==0?108:i==2?78:57)*(ridge*ridge*.75f+.47f*n)*(.78f+.52f*Noise(x,z,.0014f));
        float fold=Noise(x+51*spine+9*f,z*.59f+37*n,.013f);
        float incision=Fade(.128f,.014f,Abs(fold-.51f))*Fade(.31f,.75f,n);
        h+=high*((f-.5f)*7+(g-.5f)*3+13*(fold-.5f)-14*incision)+2*(g-.5f);
        float stratum=h/9+x*.006f-z*.003f+f*.25f;
        h+=high*(Fade(.32f,.69f,Repeat(stratum,1))-Repeat(stratum,1))*3.8f;
        if(i==2)h=Lerp(h,Floor(h/13)*13+13*Fade(.25f,.82f,Repeat(h/13,1)),.68f);
        h=Lerp(-10,h,Fade(-35,57,land+17*(g-.5f)));
        float ceiling=Ceiling(x,z);
        h=Min(h,ceiling+(.36f*f+.35f*n-.39f)*Max(0,ceiling-9)+g*3);
        // A wide, graded bench around the deck eases into exposed cut and fill slopes.
        if(p.distance<45){
            var road=roads[p.road];
            float s=p.station;
            float seat=road.branch?0:Min(s,road.length-s);
            float bridge=road.branch?0:Fade(244,217,seat);
            float shoulder=road.Tunnel(s)?10:8;
            float bench=p.gradeY-.17f-.026f*Max(0,p.distance-4);
            float grade=Lerp(bench,Min(bench,h-1),bridge);
            // Keep the wheel envelope and departures clear. A shallow swale on
            // the cut side drains to an irregular toe. The fill side runs out.
            float toe=Fade(6,8.6f,p.distance)*Fade(12,8.6f,p.distance);
            float cut=Fade(0,16,h-grade)*(1-bridge);
            float away=road.branch?Fade(40,80,Min(s,road.length-s)):Fade(350,445,seat);
            float blend=Fade(shoulder+away*(5*f-2),shoulder+29+8*n,p.distance);
            h=Lerp(grade-toe*cut*away*(.18f+.29f*f),h,blend);
        }
        float r=Dist(marks[i].position,x,z);
        p.pad=r;
        // Split the sudden rise behind the lodge into a drainage apron,
        // tilted outcrops and a broader upper slope. Preserve the pad, the
        // carriageway, the shore opposite and the local water table.
        if(i==0 && r<165){
            var mark=marks[0];
            float dx=x-mark.position.x,dz=z-mark.position.z;
            float inland=-dx*mark.forward.x-dz*mark.forward.z;
            float strike=dz*mark.forward.x-dx*mark.forward.z;
            float folded=Noise(x+7*g,z+5*f,.046f)-.5f;
            float foot=r+4*(f-.5f)+6*folded;
            float ramp=Max(0,foot-13);
            float ledge=Repeat(.089f*ramp+.036f*strike+.71f*folded,1);
            float toe=mark.position.y+.52f*ramp+.0028f*ramp*ramp;
            toe+=(Fade(.19f,.76f,ledge)-ledge)*6.4f+10*folded+3.7f*(g-.5f);
            float side=Fade(1,16,inland)*Fade(165,88,r)*Fade(10,21,p.distance);
            h=Lerp(h,Min(h,toe),side);
        }
        h=Lerp(h,marks[i].position.y,Fade(42,14,r));
        if(i==0){
            float station=Dist(pump,x,z);
            h=Lerp(h,pump.y,Fade(22,11,station));
            p.pad=Min(p.pad,station);
            float lake=Dist(pool,x,z);
            float along=(x-pool.x)*drain.x+(z-pool.z)*drain.z;
            float across=Abs((x-pool.x)*drain.z-(z-pool.z)*drain.x);
            float ravine=Min(lake-24,Dist(lip,x,z)-6);
            p.pad=Min(p.pad,Min(ravine,across+Max(0,Abs(along-30)-24)));
            float blend=Fade(67,37,lake+7*(f-.5f)+3*(g-.5f));
            h=Lerp(h,-4,blend);
            float ledge=Fade(26,45,along+5*(g-.5f))*Fade(98,64,along)*Fade(47,22,across);
            h=Lerp(h,38+6*g,ledge);
            // Shingle beach on the road bank, opposite the waterfall.
            float shore=Fade(-12,-29,along)*Fade(42,24,across)*Fade(32,40,lake)*Fade(59,49,lake)*Fade(5,11,p.distance);
            h=Lerp(h,(lake-44)*.135f-.15f+.18f*(g-.5f),shore);
            // Keep a shoulder above the road bank before the shingle descends.
            if(p.road==4&&along<0&&across<22){
                float terrace=Fade(21,11,across)*Fade(16.5f,10,p.distance);
                h=Lerp(h,p.gradeY-.19f-.026f*Max(0,p.distance-4),terrace);
                p.pad=Min(p.pad,across+Max(0,p.distance-12));
            }
            if(along>18 && along<90 && across<25){
                float v=Clamp01((along-51)/27);
                float signed=(x-pool.x)*drain.z-(z-pool.z)*drain.x;
                float edge=Abs(signed-StreamBend(v))-StreamWidth(v);
                float bank=Fade(-2.8f,1.4f,edge+2*(f-.5f));
                float spring=Fade(72,77,along+2*(g-.5f));
                float bed=-3+(38.8f+2.32f*v)*Fade(36,51,along)+3.8f*spring;
                float channel=bed+bank*(3.7f+1.5f*g)*Fade(31,48,along);
                h=Lerp(h,channel,Fade(10,2,edge)*Fade(18,32,along)*Fade(89,78,along));
            }
        }
        p.height=h;
        float exposed=land+40*(n-.5f);
        p.moisture=Clamp01((i==2?.09f:i==0?.82f:.46f)+.4f*(n-.5f)+.24f*Fade(125,0,land));
        p.coast=i==3?.67f+.33f*Fade(120,0,land):Fade(178,42,exposed);
        if(i==0)p.coast*=1-Fade(247,284,Min(p.station,roads[0].length-p.station))*Fade(130,55,p.distance);
        float rest=1-p.coast;
        float elevation=h+15*(f-.5f)+9*(n-.5f);
        // A dry plateau can still be cold. Reserve the high snow belt
        // first and let the exposed basin fade out below it.
        p.snow=rest*Fade(i==1?30:94,i==1?60:135,elevation);rest-=p.snow;
        p.desert=i==2?rest*Fade(.54f,.24f,p.moisture)*Fade(94,65,elevation):0;rest-=p.desert;
        p.alpine=rest*Fade(i==1?9:37,i==1?23:78,elevation);rest-=p.alpine;
        p.forest=Max(0,rest);
        return p;
    }
}
