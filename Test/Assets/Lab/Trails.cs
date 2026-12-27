using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Lab {
    // Separate from tile meshes. Only live tyre and boot contacts allocate a
    // record. Circular storage per occupied patch bounds stationary churn.
    struct Press {
        public Vector3 at; public Quaternion angle;
        public float born,depth,length,settle,motionTime;
        public int kind;
    }
    sealed class Impressions {
        public readonly Press[] records=new Press[1024];
        public int first,count,version;
        public void Append(Press p){
            version++;records[(first+count)%records.Length]=p;
            if(count==records.Length)first=(first+1)%records.Length;else count++;
        }
    }
    // Deform the visible, soft top layer. Keep the load-bearing collider
    // unchanged and the outside vertex ring fixed at its neighbour's datum.
    partial class Tile {
        Mesh support;
        Vector3[] skin;
        Impressions remembered;
        int lastVersion;
        float atWeather;
        public float rutDepth;
        public void Compact(Impressions patch,float now){
            if(patch==null){
                if(remembered!=null){if(rutDepth>0)mesh.vertices=points;remembered=null;rutDepth=0;}
                return;
            }
            if(patch==remembered&&patch.version==lastVersion&&now-atWeather<4)return;
            remembered=patch;lastVersion=patch.version;atWeather=now;
            float previous=rutDepth;rutDepth=0;
            if(skin!=null)points.CopyTo(skin,0);
            for(int n=0;n<patch.count;n++){
                ref var p=ref patch.records[(patch.first+n)%patch.records.Length];
                if(p.settle<=0)continue;
                if(!support){
                    support=mesh;mesh=Object.Instantiate(support);mesh.MarkDynamic();
                    root.GetComponent<MeshFilter>().sharedMesh=mesh;
                    skin=(Vector3[])points.Clone();
                }
                int i=FloorToInt((p.at.x-x*Span)*size/Span),j=FloorToInt((p.at.z-z*Span)*size/Span);
                float depth=p.settle*Clamp01((900-now+p.born)/240);
                for(int a=Max(1,i);a<=Min(i+1,size-1);a++)
                for(int b=Max(1,j);b<=Min(j+1,size-1);b++){
                    int k=b*(size+1)+a;
                    var diff=points[k]-p.at;
                    float press=depth*Max(0,1-(diff.x*diff.x+diff.z*diff.z)/2.35f);
                    skin[k].y=Min(skin[k].y,points[k].y-press);
                    rutDepth=Max(rutDepth,press);
                }
            }
            if(previous>0||rutDepth>0)mesh.vertices=skin;
        }
        public float Indent(Vector3 p){
            if(rutDepth==0)return 0;
            float u=Clamp((p.x-x*Span)*size/Span,0,size),v=Clamp((p.z-z*Span)*size/Span,0,size);
            int i=Min(size-1,(int)u),j=Min(size-1,(int)v);
            int a=j*(size+1)+i;
            u-=i;v-=j;
            float Drop(int k)=>points[k].y-skin[k].y;
            return Drop(a)*(1-Max(u,v))+Drop(a+size+2)*Min(u,v)+Drop(a+(u>v?1:size+1))*Abs(u-v);
        }
    }
    readonly Dictionary<int,Impressions> trail=new();
    readonly List<int> washed=new();
    readonly Matrix4x4[][] stampBatch=new Matrix4x4[4][];
    readonly int[] stampN=new int[4];
    readonly Vector3[] lastContact=new Vector3[4];
    int bootStamps,wheelStamps;
    public int TrailCount{get;private set;}
    Mesh tread,sole,pond;
    Material mudPrint,snowPrint,poolMat;
    float lastWash;
    int waterTile;
    readonly List<Matrix4x4> ponds=new();
    readonly Matrix4x4[] poolBatch=new Matrix4x4[128];
    static Mesh Relief(bool foot,bool pool){
        var v=new List<Vector3>();var tris=new List<int>();
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
            int i=v.Count;v.Add(a);v.Add(b);v.Add(c);v.Add(d);
            tris.Add(i);tris.Add(i+1);tris.Add(i+2);tris.Add(i);tris.Add(i+2);tris.Add(i+3);
        }
        if(pool){
            Vector3 Rim(float a){
                float r=1+.135f*Cos(5*a)+.095f*Sin(9*a);
                return new Vector3(Cos(a)*r,0,Sin(a)*r);
            }
            for(int i=0;i<40;i++){
                int k=v.Count;v.Add(Vector3.zero);v.Add(Rim((i+1)*PI/20));v.Add(Rim(i*PI/20));
                tris.Add(k);tris.Add(k+1);tris.Add(k+2);
            }
        }else{
            // Cross-section of the depressed bed and two broken pressure lips.
            float[] widths={-.5f,-.405f,-.345f,-.26f,0,.26f,.345f,.405f,.5f};
            float[] raised={0,.58f,.23f,.035f,.025f,.035f,.23f,.58f,0};
            int n=foot?20:24;
            Vector3 At(int j,int i){
                float t=j/(float)n;
                float w=foot?Min(1,Sqrt(Max(0,1-Pow(2*t-1,2)))*1.68f)*(.87f+.11f*Sin(t*10)) : 1;
                float bite=(j+(i>4?8-i:i))%4==0?.18f:0;
                float h=i==1||i==7?raised[i]*(.77f+.36f*Sin(j*7.8f+i)):raised[i]+(i>2&&i<6?bite:0);
                if(i==0||i==8)w*=.96f+.085f*Sin(i*7+j*23);
                if(foot)w*=1-.23f*Exp(-90*(t-.36f)*(t-.36f));
                return new Vector3(widths[i]*w,h,t-.5f);
            }
            for(int j=0;j<n;j++)for(int i=0;i<8;i++){
                if(foot&&j>=6&&j<=7&&i>0&&i<7)continue;
                if(!foot&&(i==0||i==7)&&(j*5+i)%7<2)continue;
                Face(At(j,i),At(j+1,i),At(j+1,i+1),At(j,i+1));
            }
        }
        var m=new Mesh{name=pool?"Rain pool":foot?"Hiker tread":"Tyre furrow"};
        m.SetVertices(v);m.SetTriangles(tris,0);
        var uv=new List<Vector2>(v.Count);
        foreach(var p in v)uv.Add(new Vector2(p.x,p.z*2));
        m.SetUVs(0,uv);m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();return m;
    }
    void ResetTrails(){
        trail.Clear();TrailCount=bootStamps=wheelStamps=0;lastWash=0;
        System.Array.Clear(lastContact,0,4);waterTile=int.MinValue;ponds.Clear();
        if(tread)return;
        tread=Relief(false,false);sole=Relief(true,false);pond=Relief(false,true);
        for(int i=0;i<4;i++)stampBatch[i]=new Matrix4x4[511];
        mudPrint=Paint("Peat compression",new Color(.56f,.49f,.43f),.36f);
        mudPrint.SetTexture("_BaseColorMap",Resources.Load<Texture2D>("Cutbank/gravel_road_diff"));
        snowPrint=Paint("Ice compression",new Color(.425f,.508f,.58f),.42f);
        poolMat=Paint("Rill",new Color(.205f,.287f,.32f),.96f,.32f);
    }
    void Stamp(Vector3 p,Quaternion q,float length,bool foot){
        ref var s=ref basins.state[Catchments.Index(p)];
        float depth=Max(Max(s.powder,s.soil),s.water*.52f);
        if(depth<.045f||p.y<.015f||InBore(p))return;
        if(s.powder<=.15f){
            string media=SoleMaterial(p);
            if(media=="stone"||media=="asphalt"||media=="timber"||media=="water")return;
            if(media=="gravel"){
                if(foot||s.soil<.18f)return;
                depth*=.56f;
            }
        }
        int key=TileKey(p);
        if(!trail.TryGetValue(key,out var patch))trail[key]=patch=new Impressions();
        if(patch.count<patch.records.Length)TrailCount++;
        if(foot)bootStamps++;else wheelStamps++;
        s.drift=Min(1,s.drift+depth*(foot?.018f:.042f));
        float drop=atlas.Nearest(p.x,p.z).distance>4.65f&&Abs(TreadFloor(p)-p.y)<.09f?
            (foot?.016f:.049f)*Max(s.soil,s.powder):0;
        patch.Append(new Press{at=p,motionTime=Time.time,settle=drop,angle=q,born=erosion,depth=depth,length=length,kind=(foot?2:0)+(s.powder>.15f?1:0)});
    }
    void BootContact(Vector3 p,Quaternion q,bool left){
        if(!IsAtlas||mode!="walk")return;
        if(motorSound){
            var patch=basins.state[Catchments.Index(p)];
            motorSound.stepTone=patch.powder>.12f?1:patch.water>.34f?2:0;
            if(motorSound.solo==3)motorSound.stepTrigger++;
            else motorSound.Plant(SoleMaterial(p),left,p,Time.frameCount,Time.time,stepWeight);
        }
        if(!OnTimber(p))Stamp(p,q,.30f,true);
    }
    void FlushPrints(int k){
        if(stampN[k]==0)return;
        var args=new RenderParams((k&1)==1?snowPrint:mudPrint){shadowCastingMode=ShadowCastingMode.Off};
        Graphics.RenderMeshInstanced(args,k>=2?sole:tread,0,stampBatch[k],stampN[k]);stampN[k]=0;
    }
    int contactsOnSoil;
    void TickTrails(){
        if(testSettlement){
            contactsOnSoil=0;
            foreach(var w in axles)if(w.GetGroundHit(out var contact)){
                var at=contact.point;
                if(!trail.TryGetValue(TileKey(at),out var memory))continue;
                for(int j=memory.count-1;j>=0;j--){
                    var q=memory.records[(memory.first+j)%memory.records.Length];
                    if(q.kind<2&&q.depth>.12f&&Time.time-q.motionTime>1&&(at-q.at).sqrMagnitude<.12f){
                        contactsOnSoil++;break;
                    }
                }
            }
        }
        if(erosion-lastWash>1){
            lastWash=erosion;washed.Clear();
            foreach(var pair in trail){
                var q=pair.Value;
                while(q.count>0&&erosion-q.records[q.first].born>=900){
                    q.first=(q.first+1)%q.records.Length;q.count--;q.version++;TrailCount--;
                }
                if(q.count==0)washed.Add(pair.Key);
            }
            foreach(int key in washed)trail.Remove(key);
        }
        if(contacts>0&&Max(Max(wet,snow),mud)>.04f){
            for(int i=2;i<4;i++){
                if(!axles[i].GetGroundHit(out var h))continue;
                var d=h.point-lastContact[i];
                if(d.sqrMagnitude<.22f)continue;
                lastContact[i]=h.point;
                if(d.sqrMagnitude>6.25f)continue;
                Stamp(h.point-d*.5f,Quaternion.LookRotation(Vector3.ProjectOnPlane(d,h.normal),h.normal),d.magnitude+.028f,false);
            }
        }
        Vector3 eye=cam.transform.position;
        int focus=TileKey(eye);
        foreach(var pair in trail){
            if(Range2(focus,pair.Key)>1)continue;
            var q=pair.Value;
            nearTiles.TryGetValue(pair.Key,out var tile);
            for(int j=0;j<q.count;j++){
                ref var t=ref q.records[(q.first+j)%q.records.Length];
                if((eye-t.at).sqrMagnitude>47*47)continue;
                int k=t.kind;
                float powder=basins.state[Catchments.Index(t.at)].powder;
                if((k&1)==0&&powder>.37f)continue;
                float fade=Clamp01((900-erosion+t.born)/240);
                float grit=k>=2?1:.73f+.19f*Sin(t.at.x*3+t.at.z*7)+.12f*Cos(t.at.x*9);
                if((k&1)==0)fade*=1-InverseLerp(.06f,.37f,powder);
                var size=new Vector3((k>=2?.132f:.271f)*fade*(.68f+.32f*grit),(k>=2?.028f:.019f)*grit*t.depth*fade,t.length);
                float drop=t.settle>0&&tile!=null?tile.Indent(t.at):0;
                stampBatch[k][stampN[k]++]=Matrix4x4.TRS(t.at+Vector3.up*(.008f-drop),t.angle,size);
                if(stampN[k]==511)FlushPrints(k);
                // Break small wedges out of the soft outside lip. Keep them
                // with the impression so an eviction preserves the scatter.
                if(k==0&&t.depth>.13f&&grit>.63f&&fade>.12f){
                    int side=(j&1)==0?-1:1;
                    var ridge=t.at+t.angle*new Vector3(side*(size.x*.47f+.026f*grit),.005f-drop,t.length*.17f);
                    stampBatch[k][stampN[k]++]=Matrix4x4.TRS(ridge,t.angle*Quaternion.Euler(0,side*57*grit,0),
                        new Vector3(.083f,.042f,.121f)*grit*fade);
                    if(stampN[k]==511)FlushPrints(k);
                }
            }
        }
        for(int i=0;i<4;i++)FlushPrints(i);
        DrawPools(eye);
    }
    void DrawPools(Vector3 eye){
        if(wet<.42f||snow>.11f||InBore(eye))return;
        int x=FloorToInt(eye.x/12),z=FloorToInt(eye.z/12);
        if(waterTile!=x+z*1024){
            waterTile=x+z*1024;ponds.Clear();
            for(int i=x-4;i<=x+4;i++)for(int j=z-4;j<=z+4;j++){
                float px=i*12+6+4*Sin(i*13+j*29),pz=j*12+6+4*Cos(j*17-i*19);
                var a=atlas.Sample(px,pz);
                float y=a.distance<3?a.gradeY:a.height;
                if(y<.1f||a.pad<5||!Physics.Raycast(new Vector3(px,y+1,pz),Vector3.down,out var hit,2,trackMask)||hit.normal.y<.997f)continue;
                Vector3 slope=Vector3.ProjectOnPlane(Vector3.down,hit.normal);
                var rot=slope.sqrMagnitude>.0001f?Quaternion.LookRotation(slope,hit.normal):Quaternion.Euler(0,(i+j)*117,0);
                ponds.Add(Matrix4x4.TRS(hit.point+Vector3.up*.009f,rot,new Vector3(.53f+.31f*Sin(px),1,1.14f+.54f*Sin(pz))));
            }
        }
        int n=0;
        foreach(var p in ponds){
            Vector3 point=p.GetColumn(3);
            float f=basins.state[Catchments.Index(point)].Pool;
            var grade=atlas.Nearest(point.x,point.z,false);
            if(grade.distance<3.7f)f*=InverseLerp(.9f,3.5f,grade.distance);
            if(f>.01f)poolBatch[n++]=p*Matrix4x4.Scale(new Vector3(f,1,f*(1+flow)));
        }
        if(n>0)Graphics.RenderMeshInstanced(new RenderParams(poolMat){shadowCastingMode=ShadowCastingMode.Off},pond,0,poolBatch,n);
    }
    void TintBank(Tile t){
        if(t.rutDepth>0||trail.Count!=0){
            trail.TryGetValue(t.key,out var stamps);
            t.Compact(stamps,erosion);
        }
        t.DrawSnow(basins.state[Catchments.Index(t.center)].powder);
        if((Time.frameCount+t.key)%13!=0)return;
        var s=basins.state[Catchments.Index(t.center)];
        t.mat.SetColor("_BaseColor",Color.Lerp(Color.white*(1-.31f*s.water),new Color(1.19f,1.17f,1.14f),s.powder));
        t.mat.SetFloat("_Smoothness",.22f+.38f*s.water);
        t.RockWeather(s.water);
    }
}
public partial class MotorSound {
    public volatile int stepTrigger,stepTone;
    int lastStep;float stepClock=9;
    float Footstep(){
        if(lastStep!=stepTrigger){stepClock=0;lastStep=stepTrigger;}
        if(stepClock>.37f)return 0;
        float t=stepClock;stepClock+=1f/hz;
        float heel=Exp(-32*t),toe=t<.078f?0:Exp(-29*(t-.078f));
        float grit=stepTone==1?.42f:stepTone==2?.14f:.22f;
        return (.044f*Sin(490*t-242*t*t)+airy*grit*.45f+.17f*airLow)*(heel+.34f*toe)*Min(1,240*t);
    }
}
