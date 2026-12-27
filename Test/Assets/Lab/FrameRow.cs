using System;
using System.Globalization;
using System.IO;

public partial class Lab
{
    // Avoid boxing the 48 telemetry fields on every frame. Keep the original
    // invariant CSV precision and record every interval including long frames.
    sealed class FrameRow
    {
        readonly char[] buffer=new char[2048];
        int end;
        static readonly CultureInfo Invariant=CultureInfo.InvariantCulture;
        Span<char> Space(){
            if(end!=0)buffer[end++]=',';
            return buffer.AsSpan(end);
        }
        void Advance(bool ok,int length){
            if(!ok)throw new InvalidDataException("Frame trace overflow");
            end+=length;
        }
        public void Put(long v)=>Advance(v.TryFormat(Space(),out int n,default,Invariant),n);
        public void Put(ulong v)=>Advance(v.TryFormat(Space(),out int n,default,Invariant),n);
        public void Put(float v,string fmt)=>Advance(v.TryFormat(Space(),out int n,fmt,Invariant),n);
        public void Put(double v,string fmt)=>Advance(v.TryFormat(Space(),out int n,fmt,Invariant),n);
        public void Put(bool? v)=>Put(v.HasValue?v.Value?"True":"False":"");
        public void Put(string v){
            v.AsSpan().CopyTo(Space());
            end+=v?.Length??0;
        }
        public void Write(StreamWriter log){
            log.WriteLine(buffer,0,end);
            end=0;
        }
    }
}
