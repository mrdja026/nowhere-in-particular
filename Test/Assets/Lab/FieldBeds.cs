using System;
using UnityEngine;
using static UnityEngine.Mathf;

// Main thread computes source positions, gains and obstruction. The audio thread
// owns playheads, filters and reflections. All audio buffers are allocated once.
public partial class Lab {
    int gullIndex, openPanels;
    float lastBump,seatFilter,directLevel;
    static readonly string[] bedPanels={"door","passenger","bonnet","boot"};

    void PrepareBeds(MotorSound audio){
        if(audio.acoustics==null)return;
        audio.LoadBeds();
        gullIndex=openPanels=0;
    }

    float FieldPan(Vector3 source){
        var delta=source-cam.transform.position;
        return DotRight(delta)/Max(.9f,delta.magnitude);
    }
    float DotRight(Vector3 delta)=>Vector3.Dot(cam.transform.right,delta);

    bool PlayGull(Vector3 source,float gain){
        var id=MotorSound.FieldId.bird+gullIndex;
        gullIndex=(gullIndex+1)%3;
        return motorSound.fieldBank!=null&&motorSound.fieldBank.Fire(id,.18f*gain,FieldPan(source),1);
    }

    bool PlayBed(string id){
        var bank=motorSound.fieldBank;
        if(bank==null)return false;
        if(id=="door")return true; // Actual leaf state changes are detected in UpdateBeds.
        if(id=="cabinshut"||id=="cabinopen")
            return bank.Fire(id=="cabinshut"?MotorSound.FieldId.cabinshut:MotorSound.FieldId.cabinopen,
                .41f,FieldPan(Latch),1,id=="cabinshut"?.42f:0);
        if(id=="bump"){
            if(Time.time-lastBump<.22f)return true;
            lastBump=Time.time;
        }
        var clip=id switch{
            "blade"=>MotorSound.FieldId.wiper,
            "bump"=>MotorSound.FieldId.bump,
            "brake"=>MotorSound.FieldId.brake,
            "ignition"=>ignition?MotorSound.FieldId.stop:MotorSound.FieldId.start,
            "locker"=>gloveOpen?MotorSound.FieldId.latch:MotorSound.FieldId.locker,
            "horn"=>MotorSound.FieldId.horn,
            "shutter" or "gear" or "down"=>MotorSound.FieldId.Count,
            _=>MotorSound.FieldId.@switch
        };
        if(clip==MotorSound.FieldId.Count)return false;
        bool indoor=id=="lights"&&AtSwitch;
        Vector3 location=indoor?lodgeLantern.position:car.position+car.up;
        if(!indoor&&cabPoints.TryGetValue(id,out var contact))location=contact.position;
        float volume=id switch{"blade"=>.079f,"bump"=>.089f,"horn"=>.29f,"ignition"=>.26f,_=>.22f};
        return bank.Fire(clip,volume*(indoor?1:motorSound.distanceLevel),FieldPan(location)*.77f,id=="blade"?1.29f:1);
    }

    void UpdateBeds(){
        var a=motorSound;
        var b=a.fieldBank;
        if(b==null)return;
        var ear=cam.transform;
        var here=ear.position;
        var listener=a.acoustics;
        for(int i=0;i<bedPanels.Length;i++){
            var leaf=leaves[bedPanels[i]];
            int mask=1<<i;
            if(leaf.open==((openPanels&mask)!=0))continue;
            openPanels^=mask;
            if(a.solo==0||a.solo==2)
                b.Fire(leaf.open?MotorSound.FieldId.door:MotorSound.FieldId.shut,.37f*a.distanceLevel,
                    FieldPan(leaf.pivot.position),1,leaf.open?0:.49f);
        }
        var lodge=atlas.marks[0];
        var rel=here-lodge.position;
        float depth=Vector3.Dot(rel,lodge.forward);
        float side=Vector3.Dot(rel,Vector3.Cross(Vector3.up,lodge.forward));
        bool inside=Abs(depth)<2.55f&&Abs(side)<3.55f&&rel.y>0&&rel.y<3.18f;
        bool truck=mode=="drive"&&cockpit;
        float closed=truck?((openPanels&3)==0?1:.27f):0;
        float house=inside?Lerp(1,.60f,InverseLerp(0,98,-hingeAngle)):0;
        seatFilter=MoveTowards(seatFilter,closed,Time.deltaTime*3.4f);
        directLevel=MoveTowards(directLevel,a.distanceLevel,Time.deltaTime*2.5f);
        closed=seatFilter;
        float shelter=Max(closed,house);
        float tunnel=listener.bore;
        float outside=(1-.79f*shelter)*(1-.93f*tunnel);
        float airFilter=Lerp(.88f,.085f,shelter);
        float drive=Clamp01(a.air/22);
        float storm=listener.storm;
        float wood=listener.trees;
        float daylight=InverseLerp(5,7,hour)*InverseLerp(20.5f,18,hour);
        float pan=DotRight(new Vector3(.8f,0,.6f));
        b.Set(MotorSound.FieldId.wind,(.038f+.062f*Clamp01(wind/12)+.025f*wood)*outside,
            pan*.33f,.93f+.09f*wood,airFilter);
        float chorus=SmoothStep(.13f,1,InverseLerp(.29f,.71f,PerlinNoise(Time.time*.105f,seed*.49f)));
        b.Set(MotorSound.FieldId.forest,.080f*chorus*wood*outside*daylight*(1-.71f*Clamp01(skyCover))*(1-.87f*storm)*(1-.98f*drive),
            -.51f*pan,1,airFilter);
        b.Set(MotorSound.FieldId.rain,.207f*outside*storm,pan*.21f,1,airFilter);
        b.Set(MotorSound.FieldId.glass,.107f*storm*(1-tunnel)*(truck?1:0),-.18f,1,.81f);
        b.Set(MotorSound.FieldId.roof,.147f*storm*(1-tunnel)*(truck?1:inside?.53f:0),.23f,1,.59f);
        b.Set(MotorSound.FieldId.room,inside?.039f+.011f*Clamp01(wind/9):0,-.21f,1,.4f);

        // The upper channel, impact zone and bank are distinct acoustic positions.
        var drop=atlas.pool+atlas.drain*36+Vector3.up*9;
        var upper=atlas.lip+atlas.drain*12;
        var pool=atlas.pool;
        var near=(upper-here).sqrMagnitude<(pool-here).sqrMagnitude?upper:pool;
        var view=(drop-here).normalized;
        float back=Clamp01(-Vector3.Dot(view,ear.forward));
        float proximity=InverseLerp(189,16,Vector3.Distance(drop,here));
        float fallLevel=(.17f+.09f*listener.runoff)*proximity*outside*(1-.28f*back);
        b.Set(MotorSound.FieldId.falls,fallLevel,FieldPan(drop)*.87f,1,
            airFilter*(1-.75f*back)*(.51f+.49f*proximity));
        float water=Max(listener.lake*.59f,InverseLerp(58,3,Vector3.Distance(upper,here)));
        b.Set(MotorSound.FieldId.stream,.175f*water*outside,FieldPan(near)*.75f,.97f,airFilter);
        float shore=0;
        if(listener.surf>.001f){
            var direction=new Vector3(atlas.Land(here.x-3,here.z)-atlas.Land(here.x+3,here.z),0,
                                     atlas.Land(here.x,here.z-3)-atlas.Land(here.x,here.z+3));
            shore=.55f*DotRight(direction.normalized);
        }
        b.Set(MotorSound.FieldId.surf,(.101f*listener.surf+.089f*listener.breakers)*outside,shore,1,airFilter);

        // Idle, exhaust under load, and engine-front clatter on lift. Original
        // combustion DSP supplies the pitch range outside the two recorded bands.
        float power=InverseLerp(0,775,a.rev)*directLevel*(1-.57f*house);
        float running=InverseLerp(905,1730,a.rev);
        float pitch=Clamp(a.rev/2000,.65f,1.95f);
        float motorFilter=Lerp(.69f,.095f,shelter);
        float block=FieldPan(car.position+car.forward*1.35f+car.up)*.76f;
        float rolling=listener.rolling*drive*directLevel*(1-.69f*house)*(1-.63f*listener.packed);
        float loose=Max(listener.loose,listener.ruts*.71f);
        if(a.HasEngineBed)power*=.46f;
        b.Set(MotorSound.FieldId.idle,.175f*power*(1-running),block,Clamp(a.rev/815,.89f,1.65f),motorFilter);
        b.Set(MotorSound.FieldId.load,(.103f+.198f*a.load)*power*running,block,pitch,motorFilter);
        b.Set(MotorSound.FieldId.coast,(.082f+.072f*(1-a.load))*power*running,block,pitch,.68f*motorFilter);
        b.Set(MotorSound.FieldId.tyres,.211f*rolling*(1-.59f*loose),block*.54f,.66f+.58f*drive,motorFilter);
        b.Set(MotorSound.FieldId.gravel,.174f*rolling*loose,block*.7f,.72f+.6f*drive,motorFilter*.68f);
        b.early=inside?.22f:truck?.11f:.037f;
        b.late=tunnel>.5f?.42f:inside?.13f:.019f+.056f*wood+.044f*listener.deck;
    }
}

public partial class MotorSound {
    internal enum FieldId {
        wind,forest,rain,glass,roof,falls,stream,surf,room,idle,load,coast,tyres,gravel,
        door,shut,@switch,bump,wiper,bird,bird2,bird3,cabinopen,cabinshut,start,stop,brake,horn,locker,latch,Count
    }
    internal volatile FieldBank fieldBank;
    public int BedCount=>fieldBank?.count??0;
    public void LoadBeds(){
        var bank=new FieldBank(hz);
        foreach(var clip in Resources.LoadAll<AudioClip>("FieldBeds")){
            if(Enum.TryParse(clip.name,out FieldId id)&&id!=FieldId.Count&&clip.channels==1)
                bank.Load(id,clip);
            Resources.UnloadAsset(clip);
        }
        fieldBank=bank;
        Debug.Log($"FieldBeds loaded {bank.count}/{(int)FieldId.Count} clips, {bank.bytes} PCM bytes");
        if(bank.count!=(int)FieldId.Count)Debug.LogWarning("Incomplete field recordings");
    }
    void MixBeds(ref float l,ref float r)=>fieldBank?.Render(ref l,ref r);

    internal sealed class FieldBank {
        internal int count,bytes;
        internal volatile float early,late;
        readonly int hz;
        readonly float[] scratch=new float[8192];
        readonly float[] echoes;
        int head;
        float closeSend,farSend,wall;
        readonly int closeL,closeR,farL,farR;
        readonly Track[] tracks=new Track[(int)FieldId.Count];
        sealed class Track {
            internal short[] pcm;
            internal float step;
            internal volatile float gainL,gainR,pitch,filter;
            internal volatile int trigger,delay;
            internal int seen;
            internal double at;
            internal float l,r,speed,cut,state,other;
        }
        internal FieldBank(int sampleRate){
            hz=Max(1,sampleRate);
            echoes=new float[hz/10+1];
            closeL=(int)(hz*.0103f);closeR=(int)(hz*.0161f);
            farL=(int)(hz*.0413f);farR=(int)(hz*.0731f);
        }
        internal void Load(FieldId id,AudioClip clip){
            var track=new Track{step=(float)clip.frequency/hz,pcm=new short[clip.samples]};
            for(int i=0;i<clip.samples;i+=scratch.Length){
                if(!clip.GetData(scratch,i)){Debug.LogWarning($"Unreadable field clip {id}");return;}
                int end=Min(scratch.Length,clip.samples-i);
                for(int k=0;k<end;k++)track.pcm[i+k]=(short)Clamp(scratch[k]*32767,-32767,32767);
            }
            track.at=clip.samples;
            tracks[(int)id]=track;
            bytes+=2*clip.samples;
            count++;
        }
        internal void Set(FieldId id,float volume,float pan,float ratio,float filter){
            var t=tracks[(int)id];
            if(t==null)return;
            pan=Clamp(pan,-.95f,.95f);
            t.gainL=volume*Sqrt(1-pan)/32768;
            t.gainR=volume*Sqrt(1+pan)/32768;
            t.pitch=ratio*t.step;
            t.filter=filter;
        }
        internal bool Fire(FieldId id,float level,float pan,float ratio,float delay=0){
            var t=tracks[(int)id];
            if(t==null)return false;
            Set(id,level,pan,ratio,.94f);
            t.delay=(int)(delay*hz);
            t.trigger++;
            return true;
        }
        float Tap(int offset){
            int i=head-offset;
            return echoes[i<0?i+echoes.Length:i];
        }
        internal void Render(ref float l,ref float r){
            float mixL=0,mixR=0;
            for(int i=0;i<tracks.Length;i++){
                var t=tracks[i];
                if(t==null)continue;
                int n=t.pcm.Length;
                if(i<(int)FieldId.door){
                    if(t.at>=n)t.at-=n;
                    if(t.gainL==0&&t.l<1e-10f&&t.r<1e-10f){t.at+=t.pitch;continue;}
                    t.l+=.00017f*(t.gainL-t.l);t.r+=.00017f*(t.gainR-t.r);
                    t.speed=t.speed==0?t.pitch:t.speed+.00068f*(t.pitch-t.speed);
                    t.cut+=.00021f*(t.filter-t.cut);
                }else{
                    int pending=t.trigger;
                    if(t.seen!=pending){
                        t.seen=pending;t.at=-t.delay;t.l=t.gainL;t.r=t.gainR;
                        t.speed=t.pitch;t.cut=t.filter;t.state=0;
                    }
                    if(t.at>=n)continue;
                    if(t.at<0){t.at++;continue;}
                }
                int k=(int)t.at;
                float y=t.pcm[k];
                y+=(t.pcm[k+1<n?k+1:0]-y)*(float)(t.at-k);
                t.at+=t.speed;
                t.state+=t.cut*(y-t.state);
                // Distinct stretches of one recording for the other tyre and
                // diffuse canopy. The motor stays centred under the bonnet.
                if(i==(int)FieldId.tyres||i==(int)FieldId.gravel||i==(int)FieldId.wind||i==(int)FieldId.rain){
                    int j=k+n*7/19;if(j>=n)j-=n;
                    float next=t.pcm[j]+(t.pcm[j+1<n?j+1:0]-t.pcm[j])*(float)(t.at-t.speed-k);
                    t.other+=t.cut*(next-t.other);
                    mixL+=t.l*(.963f*t.state+.269f*t.other);
                    mixR+=t.r*(.963f*t.other+.269f*t.state);
                }else {mixL+=t.l*t.state;mixR+=t.r*t.state;}
            }
            closeSend+=.00031f*(early-closeSend);
            farSend+=.00031f*(late-farSend);
            float a=Tap(farL),b=Tap(farR);
            wall+=.28f*((mixL+mixR)*.5f+(a+b)*farSend*.52f-wall);
            echoes[head]=wall;
            l+=mixL+Tap(closeL)*closeSend+a*farSend;
            r+=mixR+Tap(closeR)*closeSend+b*farSend;
            if(++head==echoes.Length)head=0;
        }
    }
}
