using System;
using System.IO;
using UnityEngine;

public partial class MotorSound
{
    // The engine, not the field reverb, owns the recording transport. It feeds
    // the existing cabin, distance and tunnel processing before the road mix.
    volatile DieselBed engineBed;
    public bool HasEngineBed => engineBed != null;

    public void PrepareEngineBed()
    {
        var clip = Resources.Load<TextAsset>("Engine41/Clatter");
        if (!clip) throw new FileNotFoundException("Missing Engine41/Clatter");
        try
        {
            engineBed = new DieselBed(clip.bytes, hz);
            Debug.Log("Engine41 loaded idle, pull and lift at 48000 Hz");
        }
        finally { Resources.UnloadAsset(clip); }
    }

    public float BlendEngine(float motor, float rpm, float throttle)
    {
        var bank = engineBed;
        return bank == null || solo == 3 ? motor : bank.Mix(motor, rpm, throttle);
    }

    sealed class DieselBed
    {
        readonly short[] idle, pull, lift;
        readonly float sourceRate, fade;
        double rest, rise, fall;
        float enabled, loadSmooth, previousLoad, mechanicalLow, subBand;
        public DieselBed(byte[] bytes, int deviceRate)
        {
            using var stream = new BinaryReader(new MemoryStream(bytes));
            if (deviceRate <= 0 || stream.ReadInt32() != 0x31313445)
                throw new InvalidDataException("Invalid Engine41 header");
            int i = stream.ReadInt32(), p = stream.ReadInt32(), l = stream.ReadInt32();
            if (Math.Min(i,Math.Min(p,l)) < 48000 || (i+(long)p+l)*2+16 != bytes.Length)
                throw new InvalidDataException("Invalid Engine41 loop lengths");
            sourceRate = 48000f/deviceRate;
            fade = 1f/deviceRate;
            idle = Read(bytes,16,i);
            pull = Read(bytes,16+2*i,p);
            lift = Read(bytes,16+2*(i+p),l);
        }

        static short[] Read(byte[] source, int offset, int frames)
        {
            var data = new short[frames+1];
            Buffer.BlockCopy(source,offset,data,0,frames*2);
            data[frames] = data[0];
            return data;
        }

        static float ReadLoop(short[] pcm, ref double cursor, float step)
        {
            int index = (int)cursor;
            float value = pcm[index]+(pcm[index+1]-pcm[index])*(float)(cursor-index);
            cursor += step;
            if (cursor >= pcm.Length-1) cursor -= pcm.Length-1;
            return value/32768f;
        }

        public float Mix(float motor, float rpm, float throttle)
        {
            // Input speed follows Soundings' filtered tachometer. Phase remains
            // continuous across gear changes, lift-off, idle and stop.
            float runs = Math.Clamp((rpm-890f)/680f,0f,1f);
            runs *= runs*(3f-2f*runs);
            enabled += 43f*fade*(Math.Clamp(rpm/745f,0f,1f)-enabled);
            loadSmooth += 28f*fade*(Math.Clamp(throttle,0f,1f)-loadSmooth);
            previousLoad += 6f*fade*(loadSmooth-previousLoad);
            float tip = Math.Max(0f,loadSmooth-previousLoad);
            float release = Math.Max(0f,previousLoad-loadSmooth);
            float step = Math.Clamp(rpm/1800f,.47f,2.93f)*sourceRate;
            float chug = ReadLoop(idle,ref rest,Math.Clamp(rpm/850f,.71f,1.78f)*sourceRate);
            float power = ReadLoop(pull,ref rise,step);
            float coast = ReadLoop(lift,ref fall,step);
            float driven = power*(.076f+.236f*loadSmooth+.064f*tip);
            driven += coast*(.188f-.153f*loadSmooth+.077f*release);
            // Soften the high mechanical rasp in the pull and lift layers.
            mechanicalLow += Math.Min(1f,.24f*sourceRate)*(driven-mechanicalLow);
            subBand += Math.Min(1f,.024f*sourceRate)*(driven-subBand);
            driven=.68f*driven+.32f*mechanicalLow-.41f*subBand*(1-loadSmooth);
            float mix = chug*(.193f-.168f*runs)+driven*runs;
            return .55f*motor+enabled*mix;
        }
    }
}

