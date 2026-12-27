using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Profiling;

public partial class Lab
{
    readonly FrameTiming[] timingDev=new FrameTiming[1];
    readonly double[] devFrames=new double[240];
    readonly List<string> devLogs=new List<string>();
    ProfilerRecorder devAlloc;
    int devRendered=-1,devHead,devCaptured,devCapturing,devRejected;
    double devCPU,devGPU,devRenderCPU,devMain,devPresent;
    ulong devFrameStart;
    void DevTiming()
    {
        FrameTimingManager.CaptureFrameTimings();
        bool valid=FrameTimingManager.GetLatestTimings(1,timingDev)>0;
        devMain=valid?timingDev[0].cpuMainThreadFrameTime:-1;
        devPresent=valid?timingDev[0].cpuMainThreadPresentWaitTime:-1;
        devFrameStart=valid?timingDev[0].frameStartTimestamp:0;
        devCPU=valid && timingDev[0].cpuFrameTime>0 ? timingDev[0].cpuFrameTime : -1;
        devGPU=valid && timingDev[0].gpuFrameTime>0 ? timingDev[0].gpuFrameTime : -1;
        devRenderCPU=valid && timingDev[0].cpuRenderThreadFrameTime>0?timingDev[0].cpuRenderThreadFrameTime:-1;
        devFrames[devHead++%devFrames.Length]=Time.unscaledDeltaTime*1000;
    }

    void DevRender(ScriptableRenderContext ctx,Camera c)
    {
        if(c==cam)devRendered=Time.frameCount;
    }
    void DevLog(string message,string trace,LogType level)
    {
        if(level==LogType.Log || devLogs.Count>=128)return;
        devLogs.Add(level+" "+message);
    }
    public void DevShutdown()
    {
        if(devAlloc.Valid)devAlloc.Dispose();
        RenderPipelineManager.endCameraRendering-=DevRender;
        Application.logMessageReceived-=DevLog;
    }
    [Serializable] public class DevShot
    {
        public string label, path, reason, utc;
        public bool valid;
        public int requestFrame,renderFrame,samples,range;
        public DevState state;
        public string[] warnings;
    }
    public void DevCapture(string label="manual")=>StartCoroutine(DevShoot(label));
    IEnumerator DevShoot(string label)
    {
        SuppressUI=true; devCapturing++;
        int requested=Time.frameCount;
        yield return null;yield return null;
        yield return new WaitForEndOfFrame();
        var shot=new DevShot{label=label,requestFrame=requested,renderFrame=devRendered,state=InspectDev(),
            warnings=devLogs.ToArray(),utc=DateTime.UtcNow.ToString("o")};
        string name=DevSafe(label)+"-"+Time.frameCount+"-"+DateTime.UtcNow.Ticks;
        shot.path=name+".png";
        Texture2D texture=null;
        try {
            if(!cam||!cam.enabled||chunks<1||!car)throw new InvalidDataException("scene not ready");
            texture=ScreenCapture.CaptureScreenshotAsTexture();
            if(!texture || texture.width!=Screen.width || texture.height!=Screen.height)throw new InvalidDataException("wrong size");
            if(devRendered!=Time.frameCount||devRendered<=requested)throw new InvalidDataException("no fresh game camera render");
            int lo=765,hi=0;
            for(int j=0;j<32;j++)for(int i=0;i<48;i++) {
                Color32 c=texture.GetPixel(i*texture.width/48,j*texture.height/32);
                int light=c.r+c.g+c.b;
                lo=Math.Min(lo,light);hi=Math.Max(hi,light);shot.samples++;
            }
            shot.range=hi-lo;
            if(shot.range<3||hi<4)throw new InvalidDataException("empty or black screen");
            byte[] png=texture.EncodeToPNG();
            if(png==null||png.Length<128)throw new InvalidDataException("invalid PNG");
            File.WriteAllBytes(Path.Combine(output,shot.path),png);
            shot.valid=true;devCaptured++;devMessage="Saved "+shot.path;
        } catch(Exception e){ shot.reason=e.Message;devRejected++;devMessage="Capture rejected: "+e.Message; }
        finally {
            if(texture) Destroy(texture);
            devCapturing--;SuppressUI=devCapturing>0||DevBusy;
        }
        File.WriteAllText(Path.Combine(output,name+".json"),JsonUtility.ToJson(shot,true));
        if(devRecord!=null)devRecord.captures.Add(name+".json");
    }
    static string DevSafe(string name)
    {
        string s="";
        foreach(char c in name??"") if((char.IsLetterOrDigit(c)||c=='-')&&s.Length<64)s+=c;
        return s.Length>0?s:"capture";
    }
    void DevVideoFrame(string folder,int index)
    {
        var initial=RenderTexture.active;
        var screen=RenderTexture.GetTemporary(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32);
        var small=RenderTexture.GetTemporary(960,540,0,RenderTextureFormat.ARGB32);
        var pixels=new Texture2D(960,540,TextureFormat.RGB24,false);
        try {
            ScreenCapture.CaptureScreenshotIntoRenderTexture(screen);
            if(SystemInfo.graphicsUVStartsAtTop)Graphics.Blit(screen,small,new Vector2(1,-1),Vector2.up);
              else Graphics.Blit(screen,small);RenderTexture.active=small;
            pixels.ReadPixels(new Rect(0,0,960,540),0,0,false);pixels.Apply();
            File.WriteAllBytes(Path.Combine(folder,index.ToString("D5")+".jpg"),pixels.EncodeToJPG(88));
        } finally {
            RenderTexture.active=initial;RenderTexture.ReleaseTemporary(screen);RenderTexture.ReleaseTemporary(small);Destroy(pixels);
        }
    }

    struct DevFrame
    {
        public int frame,chunks,contacts,gc;
        public double ms,cpu,gpu,render,alloc,memory,chunk,physics,env;
        public float x,y,z,speed,rpm,grip,travel;
        public string Csv()=>FormattableString.Invariant($"{frame},{ms:F5},{cpu:F5},{gpu:F5},{render:F5},{alloc},{gc},{memory:F3},{chunk:F4},{chunks},{physics:F4},{env:F4},{x:F4},{y:F4},{z:F4},{speed:F4},{rpm:F2},{grip:F4},{travel:F5},{contacts}");
    }
    DevFrame DevSample()
    {
        Vector3 p=car.position;
        return new DevFrame{
            frame=Time.frameCount,ms=Time.unscaledDeltaTime*1000,cpu=devCPU,gpu=devGPU,render=devRenderCPU,
            alloc=devAlloc.Valid && devAlloc.Count>0 ? devAlloc.LastValue:-1,gc=GC.CollectionCount(0),
            memory=Profiler.GetTotalAllocatedMemoryLong()/1048576.0,chunk=chunkMs,chunks=chunks,physics=physicsMs,env=envMs,
            x=p.x,y=p.y,z=p.z,speed=speed,rpm=rpm,grip=traction,travel=travel,contacts=contacts
        };
    }
    [Serializable] public class DevMetrics
    {
        public int samples,hitches,gcCollections,streamStalls,cpuSamples,gpuSamples;
        public double seconds,fps,median,p95,p99,onePercentLow,maxMemoryMiB,maxChunkMs,cpuAvgMs=-1,gpuAvgMs=-1;
        public string trace;
    }
    static double DevPct(double[] sorted,double p)=>sorted[Math.Max(0,(int)Math.Ceiling(sorted.Length*p)-1)];
    static DevMetrics DevStats(double[] ms)
    {
        var m=new DevMetrics{samples=ms.Length};
        if(ms.Length==0)return m;
        Array.Sort(ms);
        double slow=0;
        int n=Math.Max(1,(int)Math.Ceiling(.01*ms.Length));
        for(int i=0;i<ms.Length;i++){
            if(ms[i]>1000.0/60)m.hitches++;
            m.seconds+=ms[i]*.001;
            if(i>=ms.Length-n)slow+=ms[i];
        }
        m.median=DevPct(ms,.5);m.p95=DevPct(ms,.95);m.p99=DevPct(ms,.99);
        m.onePercentLow=1000*n/Math.Max(.001,slow);m.fps=ms.Length/Math.Max(.001,m.seconds);
        return m;
    }
    DevMetrics DevTrace(string name,List<DevFrame> rows)
    {
        DevMetrics m=DevStats(rows.ConvertAll(f=>f.ms).ToArray());
        m.trace=name+".csv";
        double cpuSum=0,gpuSum=0;
        using(var w=new StreamWriter(Path.Combine(output,m.trace))) {
            w.WriteLine("frame,frame_ms,cpu_ms,gpu_ms,render_thread_ms,gc_bytes,gc0_count,unity_MiB,chunk_ms,chunks,physics_ms,env_ms,x,y,z,speed_mps,rpm,grip,travel_m,contacts");
            foreach(DevFrame f in rows) {
                w.WriteLine(f.Csv());m.maxMemoryMiB=Math.Max(m.maxMemoryMiB,f.memory);
                m.maxChunkMs=Math.Max(m.maxChunkMs,f.chunk);
                if(f.chunk>1000.0/60)m.streamStalls++;
                if(f.cpu>0){cpuSum+=f.cpu;m.cpuSamples++;}
                if(f.gpu>0){gpuSum+=f.gpu;m.gpuSamples++;}
            }
        }
        if(m.cpuSamples>0)m.cpuAvgMs=cpuSum/m.cpuSamples;
        if(m.gpuSamples>0)m.gpuAvgMs=gpuSum/m.gpuSamples;
        if(rows.Count>0)m.gcCollections=rows[rows.Count-1].gc-rows[0].gc;
        return m;
    }
    string DevProfileText()
    {
        var frames=new double[Math.Min(devHead,devFrames.Length)];
        Array.Copy(devFrames,frames,frames.Length);
        var m=DevStats(frames);
        return $"{m.samples} frames    {m.fps:F1} FPS    Low 1% {m.onePercentLow:F1}    Hitches {m.hitches}    Median/P95/P99 {m.median:F2}/{m.p95:F2}/{m.p99:F2} ms\n"+
          $"CPU {devCPU:F2}    Render {devRenderCPU:F2}    GPU {devGPU:F2}    Physics {physicsMs:F2}    Env {envMs:F2}    Chunk {chunkMs:F2} ms\n"+
          $"Unity {Profiler.GetTotalAllocatedMemoryLong()/1048576.0:F1} MiB    VRAM unavailable    GC bytes {(devAlloc.Valid&&devAlloc.Count>0?devAlloc.LastValue:-1)}    GC0 {GC.CollectionCount(0)}    -1 unavailable";
    }
}
