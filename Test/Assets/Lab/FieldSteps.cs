using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Same world-space sole point as the compression stamp, even when the eye is on the other surface.
public partial class Lab {
    float stepWeight=1, walkMps=1.42f;
    bool OnTimber(Vector3 at){
        var lodge=atlas.marks[0];
        Vector3 delta=at-lodge.position;
        float d=Vector3.Dot(delta,lodge.forward);
        float w=Abs(Vector3.Dot(delta,Vector3.Cross(Vector3.up,lodge.forward)));
        return Abs(delta.y)<.45f && ((w<3.55f&&Abs(d)<2.56f)||(w<2&&d>=2.56f&&d<3.61f));
    }
    public string SoleMaterial(Vector3 at){
        if(OnTimber(at))return "timber";
        if(at.y<.035f&&TreadFloor(at)<.01f)return "water";
        var site=atlas.Sample(at.x,at.z);
        var patch=basins.state[Catchments.Index(at)];
        bool cover=InBore(at);
        if(!cover&&patch.powder>.115f)return "snow";
        if(site.road>=0){
            var road=atlas.roads[site.road];
            // The feathered road triangles extend a variable distance past
            // the nominal wheel lane. Follow the actual support at each sole.
            float edge=RoadHalfWidth(road,site.station);
            bool aggregate=site.distance<edge;
            if(!aggregate && site.distance<edge+3.4f && road.branch &&
                Physics.Raycast(at+Vector3.up*.33f,Vector3.down,out var support,.62f,trackMask))
                aggregate=support.collider.name.StartsWith("Causeway "+site.road+" ",StringComparison.Ordinal);
            if(aggregate){
                string top=road.SurfaceAt(site.station);
                if(top=="dirt"&&(patch.soil>.26f||patch.water>.42f))return "mud";
                return top=="track"?"stone":top;
            }
        }
        if(site.coast>.6f&&at.y<4||site.desert>.45f)return "sand";
        if(patch.soil>.21f||patch.water>.34f)return "mud";
        if(site.alpine>.45f||site.snow>.4f)return "stone";
        if(site.distance<6||site.pad<7)return "dirt";
        return site.forest>.58f&&PerlinNoise(at.x*.125f,at.z*.125f)>.52f?"leaves":"grass";
    }
}

// Main thread chooses a variant. A bounded single-producer queue passes the immutable
// samples to the mixer. Each overlapping tail owns a voice. No Unity API in the callback.
public partial class MotorSound {
    public volatile int solo,callbackChannels;
    public volatile float audioMs,peakAudioMs;
    long samples;
    public static readonly string[] GroundTypes={"asphalt","gravel","dirt","grass","leaves","stone","mud","snow","timber","water","sand"};
    sealed class Take {
        public string name;
        public float[] pcm;
        public float stride;
    }
    sealed class Deck {
        public readonly List<Take> clips=new();
        int next; Take previous;
        public Take Pick(System.Random random){
            if(next==0){
                for(int i=clips.Count-1;i>0;i--){
                    int j=random.Next(i+1);
                    (clips[i],clips[j])=(clips[j],clips[i]);
                }
                if(clips.Count>1&&clips[0]==previous)
                    (clips[0],clips[1])=(clips[1],clips[0]);
            }
            var clip=clips[next];previous=clip;
            next=(next+1)%clips.Count;
            return clip;
        }
    }
    sealed class PlantEvent {
        public int frame;
        public long at;
        public volatile int onset=-1;
        public bool left;
        public Vector3 pos;
        public string ground,status;
        public Take take;
        public float weight,time;
    }
    struct StepVoice {
        public Take take;
        public float play,gl,gr;
    }
    readonly Dictionary<string,Deck> library=new();
    readonly List<PlantEvent> contactsLog=new();
    System.Random takes;
    readonly PlantEvent[] queue=new PlantEvent[32];
    readonly StepVoice[] playingSteps=new StepVoice[6];
    volatile int written,readHead;
    int voiceIndex;
    public bool RecordingFault;
    public int StepCount=>contactsLog.Count;
    public string LastClip {get;private set;}
    public int CountTakes(string id)=>library.TryGetValue(id,out var deck)?deck.clips.Count:0;
    public void PrepareSteps(int seed){
        takes=new System.Random(seed);
        foreach(var id in GroundTypes)library[id]=new Deck();
        AudioClip[] clips=Resources.LoadAll<AudioClip>("FieldSteps");
        Array.Sort(clips,(a,b)=>String.CompareOrdinal(a.name,b.name));
        foreach(var clip in clips){
            string key=clip.name.Split('_')[0];
            if(!library.TryGetValue(key,out var deck)||clip.channels!=1)continue;
            float[] pcm=new float[clip.samples];
            if(!clip.GetData(pcm,0))continue;
            deck.clips.Add(new Take{name=clip.name,pcm=pcm,stride=(float)clip.frequency/hz});
        }
        foreach(var id in GroundTypes)if(CountTakes(id)<6)Debug.LogWarning("Incomplete field library "+id+" "+CountTakes(id));
    }
    public void Plant(string id,bool left,Vector3 p,int frame,float sim,float weight){
        var e=new PlantEvent{frame=frame,left=left,pos=p,ground=id,time=sim,weight=weight,
            at=System.Threading.Interlocked.Read(ref samples)};
        if(tap!=null)contactsLog.Add(e);
        if(CountTakes(id)==0){e.status="missing";LastClip="missing "+id;return;}
        e.take=library[RecordingFault&&id=="gravel"?"timber":id].Pick(takes);
        LastClip=e.take.name;
        if(written-readHead>=queue.Length){e.status="dropped";return;}
        queue[written%queue.Length]=e;written++;
    }
    void MixSteps(ref float l,ref float r){
        if(readHead!=written){
            PlantEvent e=queue[readHead%queue.Length];readHead++;
            ref StepVoice v=ref playingSteps[voiceIndex++%playingSteps.Length];
            v.take=e.take;v.play=0;
            float scale=e.weight*.76f;
            v.gl=(e.left?1:.79f)*scale;v.gr=(e.left?.79f:1)*scale;
            e.onset=(int)samples;
        }
        for(int i=0;i<playingSteps.Length;i++){
            ref StepVoice v=ref playingSteps[i];
            if(v.take==null)continue;
            float[] data=v.take.pcm;
            int k=(int)v.play;
            if(k>=data.Length-1){v.take=null;continue;}
            float y=data[k]+(data[k+1]-data[k])*(v.play-k);
            v.play+=v.take.stride;
            if(solo!=2){l+=y*v.gl;r+=y*v.gr;}
        }
    }
    public bool StepsHealthy(int from){
        if(from>=contactsLog.Count)return false;
        for(int i=from;i<contactsLog.Count;i++){
            var e=contactsLog[i];
            if(e.onset<0||e.status!=null||e.onset-e.at>hz*.042||!e.take.name.StartsWith(e.ground+"_")||
               i>from&&(contactsLog[i-1].take==e.take||contactsLog[i-1].frame==e.frame))return false;
        }
        return true;
    }
    void SaveContacts(string folder){
        if(takes==null)return;
        using var log=new StreamWriter(Path.Combine(folder,"contacts.csv"));
        log.WriteLine("frame,sim,foot,surface,clip,plantSec,onsetSec,latencyMs,weight,x,y,z,status");
        PlantEvent last=null;
        foreach(var e in contactsLog){
            int onset=e.onset;
            double latency=(onset-e.at)*1000.0/hz;
            string status=e.status??(onset<0?"unheard":!e.take.name.StartsWith(e.ground+"_")?"wrong":
                last!=null&&(last.take==e.take||last.frame==e.frame)?"duplicate":latency>42?"late":"ok");
            log.WriteLine(FormattableString.Invariant($"{e.frame},{e.time:F4},{(e.left?"L":"R")},{e.ground},{e.take?.name},{(double)e.at/hz:F6},{(double)onset/hz:F6},{latency:F3},{e.weight:F3},{e.pos.x:F3},{e.pos.y:F3},{e.pos.z:F3},{status}"));
            last=e;
        }
        using var meta=new StreamWriter(Path.Combine(folder,"audio.txt"));
        meta.WriteLine($"rate {hz} channels {callbackChannels} callbackPeakMs {peakAudioMs}");
        foreach(var bank in library)meta.WriteLine(bank.Key+" "+bank.Value.clips.Count);
    }
}