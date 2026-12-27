Shader "Rime/Weather optics" {
 SubShader {
  Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent-75" "RenderType"="Transparent" }
  Pass {
   Name "ForwardOnly"
   Tags { "LightMode"="ForwardOnly" }
   Cull Off ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma target 4.5
   #pragma vertex Vert
   #pragma fragment Frag
   #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
   #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
   float4 _SunRay, _SkyTime;
   struct Vary {float4 pos:SV_POSITION; float3 dir:TEXCOORD0;};
   Vary Vert(float3 p:POSITION){
     Vary v; v.pos=TransformObjectToHClip(p); v.dir=p; return v;
   }
   float hash(float2 p){float3 x=frac(p.xyx*.1031); x+=dot(x,x.yzx+33.33);return frac((x.x+x.y)*x.z);}
   float grain(float2 p){
     float2 f=frac(p),i=floor(p); f=f*f*(3-2*f);
     return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
   }
   float glow(float x){return exp2(-x*x);}
   float4 Frag(Vary v):SV_Target{
     float3 d=normalize(v.dir);
     if(d.y<0)return 0;
     float t=_SkyTime.x, eventId=_SkyTime.y,night=_SkyTime.z;
     float3 light=0; float alpha=0;
     float2 q=d.xz/(.2+d.y);
     float2 uv=float2(atan2(d.x,d.z),asin(d.y));
     float veil=smoothstep(.005,.18,d.y);
     if(night>.001){
       float2 s=q*72;
       float k=hash(floor(s));
       float r=length(frac(s)-.5);
       light+=night*veil*smoothstep(.956,1,k)*glow(r*13)*float3(.52,.69,.96);
     }
     if(eventId==1){
       float x=uv.x;
       [unroll] for(int i=0;i<3;i++){
         float a=x+i*2.75+.047*t;
         float y=.31+i*.121+.103*sin(a*4.15)+.061*sin(a*8.5+.062*t)+.035*sin(a*15.7+.11*t);
         float h=uv.y-y;
         float u=x+.08*h*sin(a*3.15)+i*6.4;
         float rays=.27+.56*grain(float2(78*u,t*.14))+.27*grain(float2(290*u,t*.18));
         float band=smoothstep(-.042,.037,h)*exp(-max(0,h)*9);
         float3 colour=lerp(float3(.028,.64,.32),float3(.33,.13,.73),smoothstep(.016,.24,h));
         light+=colour*band*rays*(.49+.44*sin(x*4.2+i+t*.15))*smoothstep(-.5,.72,d.z);
       }
     }else if(eventId==2){
       float2 p=uv-float2(.12,.69);
       [unroll] for(int j=0;j<9;j++){
         float a=j*2.399+hash(float2(j,1));
         float2 n=float2(cos(a),sin(a));
         float u=frac((.26+.12*hash(float2(1,j)))*t+.137*j);
         float l=dot(p,n)-(.12+.81*u);
         float w=abs(dot(p,float2(-n.y,n.x)));
         float streak=glow(w*840)*glow(l*12)*(1-smoothstep(0,.005,l));
         light+=float3(1,.86,.7)*(streak+.22*glow(w*130)*glow(l*23))*sin(u*3.14159)*2.1;
       }
     }else if(eventId==3||eventId==5){
       float angle=degrees(acos(clamp(dot(d,_SunRay.xyz),-1,1)));
       float c=eventId==3?angle-41:22-angle;
       float3 spectrum=float3(glow((c-.88)*1.3),glow(c*1.4),glow((c+.88)*1.29));
       light+=spectrum*(eventId==3?.135:.075)+glow(c*.29)*.038;
       if(eventId==3)light+=.022*glow((angle-51)*.56);else light+=float3(1.35,1.08,.69)*(.36*glow(angle*.072)+2*glow(angle*1.4));
     }else if(eventId==4){
       [unroll] for(int k=0;k<4;k++){
         float2 p=uv-float2(.04+.038*k,.305+.063*k-.004*k*k);
         float y=p.y+.009*sin(6*p.x+t*.07)+.29*p.x*p.x+.012*grain(uv*29+t*.012);
         float r=length(float2(p.x/(.62-.092*k),y/(.076-.009*k)));
         float g=grain(uv*float2(8,23)+k+.022*t)+.31*grain(uv*float2(39,112));
         float w=(1-smoothstep(.76,1.05,r+.16*g))*(.68+.29*g);
         float3 cloud=lerp(float3(.18,.21,.32),float3(1.36,1.05,.72),smoothstep(-.036,.033,y+.029*g));
         light=lerp(light,cloud,w);alpha=lerp(alpha,1,w);
       }
     }
     return float4(light*veil,alpha*veil);
   }
   ENDHLSL
  }
 }
}
