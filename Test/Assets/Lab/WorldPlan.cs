using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;
using Watch = System.Diagnostics.Stopwatch;

public partial class Lab
{
    // One finite island per 640 m cycle. +/- 320 m dry-land envelope, sea level zero.
    sealed class Island
    {
        public readonly float offset, phase;
        public readonly bool erosion, corridor;
        public readonly float[] path = new float[16];
        public Island(int seed, bool b, bool spline)
        {
            offset = (uint)seed % 8191 * .29f;
            phase = offset % 6.28f;
            erosion = b;
            corridor = spline;
            if(spline)
                for(int j=0;j<16;j++) path[j]=10*Mathf.Sin(.39269908f*j+phase)+6*Mathf.Sin(.78539816f*j-phase)-4*Mathf.Sin(phase);
            else Route();
        }
        // Min-cost DAG path. Penalise excavation, fill and lateral travel. Constrain neighbours by grade in plan.
        void Route()
        {
            float[,] g=new float[17,11];
            int[,] prev=new int[17,11];
            for(int k=0;k<11;k++) g[0,k]=k==5?0:1e6f;
            for(int j=1;j<=16;j++)
            for(int k=0;k<11;k++){
                float x=4*(k-5),z=j*40, delta=Natural(x,z)-Y(z);
                float excavation=Mathf.Abs(delta)+.04f*Mathf.Abs(x);
                g[j,k]=float.PositiveInfinity;
                for(int p=Mathf.Max(k-2,0);p<=Mathf.Min(k+2,10);p++){
                    float f=g[j-1,p]+excavation+.55f*(p-k)*(p-k);
                    if(f<g[j,k]){g[j,k]=f;prev[j,k]=p;}
                }
            }
            int node=5;
            for(int j=16;j>=1;j--){node=prev[j,node];path[j-1]=4*(node-5);}
            // Symmetric kernel removes isolated zigzags without displacing the launch point.
            var a=(float[])path.Clone();
            for(int j=0;j<16;j++)path[j]=.5f*a[j]+.25f*(a[(j+1)%16]+a[(j+15)%16]-a[1]-a[15]);
        }
        public float X(float z)
        {
            float u=Mathf.Repeat(z,640)/40;
            int j=(int)u;u-=j;
            float a=path[(j+15)&15],b=path[j&15],c=path[(j+1)&15],d=path[(j+2)&15];
            return b+.5f*u*(c-a+u*(2*a-5*b+4*c-d+u*(3*(b-c)+d-a)));
        }
        public float Y(float z)=>6+2.6f*Mathf.Sin(z*.009817477f+phase)+.68f*Mathf.Sin(z*.03926991f);
        static float Fade(float start,float end,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,t));
        public float Natural(float x,float z)
        {
            float u=Mathf.Repeat(z,640);
            float n=Mathf.PerlinNoise(x*.011f+offset,z*.011f+41);
            float f=Mathf.PerlinNoise(x*.046f+52,z*.046f+offset);
            float a=Mathf.Abs(x);
            float h=4+12*(n-.4f)+2.7f*(f-.5f)+a*.19f*(.52f+n);
            // Glaciated shoulders that frame the approach to the pass.
            float massif=Fade(118,0,Mathf.Abs(u-271))*Fade(18,122,a)*Fade(253,145,a);
            h+=massif*(58+73*n+9*f);
            if(x>0)h+=Fade(20,42,x)*Fade(105,76,x)*Fade(54,11,Mathf.Abs(u-204))*14;
            // Soft steps break up the silhouette without forcing vertical discontinuities.
            h+=.69f*Mathf.Sin(.74f*h);
            // Western glacial lake and a drowned saddle. The saddle cuts the whole island.
            float lake=Mathf.Sqrt(Mathf.Pow((x+90)/82,2)+Mathf.Pow((Mathf.Repeat(u+268,640)-320)/93,2));
            h=Mathf.Lerp(-7,h,Fade(.76f,1.18f,lake));
            float channel=Mathf.Abs(u-116-7*Mathf.Sin(.055f*x)-9*(f-.5f)-4*Mathf.Cos(.133f*x));
            h=Mathf.Lerp(-4,h,Fade(17,59,channel));
            // Spillway runs through the eastern terraces into the tidal pool.
            float ribbon=Fade(14,6,Mathf.Abs(x-51))*Fade(36,19,Mathf.Abs(u-169));
            float shelf=-2+6*Fade(148,166,u)+13*Fade(166,180,u)+5*Fade(181,192,u);
            h=Mathf.Lerp(h,shelf,ribbon);
            
            // Avoid a periodic seam through land by defining both banks relative to the strait.
            float coast=a/Mathf.Min(314,232+96*n);
            h=Mathf.Lerp(h,-12,Fade(.84f,1,coast));
            if(erosion){
                // Two headwaters converge in a descending trunk which exits to the eastern sea.
                float t=Mathf.Clamp01((x-65)/200);
                float trunk=536+25*Mathf.Sin(t*5+phase);
                float dy=Mathf.Abs(Mathf.Repeat(u-trunk+320,640)-320);
                float distance=Mathf.Abs(dy-Mathf.Max(0,42-95*t));
                float bed=28-37*t;
                h=Mathf.Lerp(h,Mathf.Min(h,bed+.033f*distance*distance),
                    Fade(51,70,x)*Fade(37,3,distance));
            }
            return h;
        }
        public float Ground(float x,float z)
        {
            float u=Mathf.Repeat(z,640), dx=x-X(z), pad=0;
            if(dx>0)pad=16*Mathf.Max(Fade(15,6,Mathf.Abs(u-16)),Fade(19,9,Mathf.Abs(u-368)));
            if(dx>0)pad=Mathf.Max(pad,36*Fade(100,72,Mathf.Abs(u-480)));
            pad=Mathf.Max(pad,3*Fade(51,36,Mathf.Abs(u-276)));
            float flat=Y(z)-.11f-.16f*Fade(4.3f,5.4f,Mathf.Abs(dx));
            float amount=Fade(5.5f+pad,19+pad,Mathf.Abs(dx));
            float deckGap=Fade(39,31,Mathf.Abs(u-116));
            // A bridge excavation may only remove soil from the carriageway.
            float h=Natural(x,z);
            return Mathf.Lerp(Mathf.Lerp(flat,Mathf.Min(h,flat),deckGap),h,amount);
        }
    }
    Island island;
    public float RoadX(float z)=>IsIsland?FernX(z):island.X(z);
    public float RoadY(float z)=>IsIsland?FernY(z):island.Y(z);
    public float TerrainY(float x,float z)=>IsAtlas?atlas.Height(x,z):IsIsland?FernGround(x,z):island.Ground(x,z);
    public bool RoadPresent(float z)
    {
        int i=Mathf.FloorToInt(z/80);
        if(fault || !sectors.TryGetValue(i,out var c) || !c.deck)return false;
        return c.deck.Raycast(new Ray(new Vector3(RoadX(z),RoadY(z)+1,z),Vector3.down),out _,2);
    }
    public Vector3 FindSite(string kind)
    {
        if(IsIsland)return IslandSite(kind);
        float z=kind=="bridge"?116:kind=="tunnel"?276:kind=="station"?368:16;
        z+=640*Mathf.Round(((car?car.position.z:0)-z)/640);
        return new Vector3(RoadX(z),RoadY(z),z);
    }
    public void WorldExperiments(string folder)
    {
        // Compare a full factorial to isolate interaction between the two routing and terrain choices.
        using(var w=new StreamWriter(Path.Combine(folder,"world.csv"))){
            w.WriteLine("seed,geo,road,samples,terrain_ms,route_ctor_ms,managed_bytes,replay_mismatch,terrain_hash,water_cells,strict_outlet_cells,local_sinks,seam_errors,open_sea_edges,grade_max,curvature_max,mean_cut_fill_m,branch_gap_m,bridge_wet,breaks,grid_data_bytes,cohort,min_deck_clearance_m,shoulder_penetrations");
            for(int j=1;j<=20;j++)
            for(int k=0;k<4;k++){
                int s=15889+997*j;
                var watch=Watch.StartNew();
                long mem=GC.GetAllocatedBytesForCurrentThread();
                var r=new Island(s,(k&1)>0,k>=2);
                double route=watch.Elapsed.TotalMilliseconds;
                watch.Restart();
                float[,] h=new float[161,161];
                int water=0,edges=0,hash=17;
                for(int i=0;i<=160;i++)
                for(int q=0;q<=160;q++){
                    float y=h[i,q]=r.Ground((i-80)*4,q*4+116);
                    hash=unchecked(hash*31+Mathf.RoundToInt(100*y));
                    if(y<=0){water++;if(i==0||i==160||q==0||q==160)edges++;}
                }
                double gen=watch.Elapsed.TotalMilliseconds;
                long bytes=GC.GetAllocatedBytesForCurrentThread()-mem;
                if(bytes<=0)bytes=-1;
                string cohort=j<=10?"regression":"holdout";
                var replay=new Island(s,(k&1)>0,k>=2);
                int mismatch=0,sinks=0,outlet=0;
                for(int q=160;q>=0;q--)
                for(int i=160;i>=0;i--){
                    if(h[i,q]!=replay.Ground((i-80)*4,q*4+116))mismatch++;
                    if(h[i,q]<=0||i==0||i==160||q==0||q==160)continue;
                    int x=i,z=q;
                    while(true){
                        int a=x,b=z;
                        for(int p=x-1;p<=x+1;p++)for(int t=z-1;t<=z+1;t++)if(h[p,t]<h[a,b]){a=p;b=t;}
                        if(a==x&&b==z){if(x==i&&z==q)sinks++;break;}
                        x=a;z=b;
                        if(h[x,z]<=0||x==0||x==160||z==0||z==160){outlet++;break;}
                    }
                }
                float grade=0,curve=0,cut=0;
                int errors=0,breaks=0,penetrations=0;
                float clearance=float.PositiveInfinity;
                for(int z=0;z<640;z++){
                    float g=Mathf.Abs(r.Y(z+1)-r.Y(z));
                    grade=Mathf.Max(g,grade);
                    curve=Mathf.Max(curve,Mathf.Abs(r.X(z+1)-2*r.X(z)+r.X(z-1)));
                    cut+=Mathf.Abs(r.Y(z)-r.Natural(r.X(z),z))/640;
                    if(g>.12f||Mathf.Abs(r.X(z+1)-r.X(z))>.4f||r.Ground(r.X(z),z)>r.Y(z))breaks++;
                    for(int edge=-1;edge<=1;edge++){
                        float gapY=r.Y(z)-r.Ground(r.X(z)+edge*4.2f,z);
                        clearance=Mathf.Min(clearance,gapY);
                        if(edge!=0 && gapY<=0)penetrations++;
                    }
                    if(z%80==0)for(int x=-80;x<=80;x+=2)
                        if(Mathf.Abs(r.Ground(x,z-.0001f)-r.Ground(x,z+.0001f))>.04f)errors++;
                }
                float gap=Mathf.Max(Branch(400),Branch(560));
                bool wetBridge=r.Ground(r.X(116),116)<0;
                w.WriteLine(FormattableString.Invariant($"{s},{k&1},{k/2},25921,{gen:F5},{route:F5},{bytes},{mismatch},{hash},{water},{outlet},{sinks},{errors},{edges},{grade:F6},{curve:F6},{cut:F4},{gap},{wetBridge},{breaks},{h.Length*sizeof(float)},{cohort},{clearance:F5},{penetrations}"));
            }
        }
    }
    static float Branch(float z)=>28*Mathf.Pow(Mathf.Sin(Mathf.Clamp01((Mathf.Repeat(z,640)-400)/160)*Mathf.PI),2);
}
