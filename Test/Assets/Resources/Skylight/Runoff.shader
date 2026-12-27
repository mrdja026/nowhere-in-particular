Shader "Skylight/Runoff" {
 Properties {
   _Grain ("Ripple field",2D)="gray" {}
   _Channel ("Role",Float)=0
 }
 SubShader {
  Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent-66" "RenderType"="Transparent" }
  Pass {
   Name "ForwardOnly"
   Tags { "LightMode"="ForwardOnly" }
   ZWrite Off Cull Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma target 4.5
   #pragma vertex Vert
   #pragma fragment Frag
   #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
   #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
   TEXTURE2D(_Grain);
   SAMPLER(sampler_Grain);
   float4 _Catchment, _WeatherWater, _WaterLight, _WaterAir, _WaterSun;
   float _Channel;
   struct Vary { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 relative:TEXCOORD1; };
   Vary Vert(float3 p:POSITION){
       Vary v;
       v.relative=TransformObjectToWorld(p);
       v.p=GetAbsolutePositionWS(v.relative);
       v.pos=TransformWorldToHClip(v.relative);
       return v;
   }
   float3 noise3(float2 q){return SAMPLE_TEXTURE2D(_Grain,sampler_Grain,q).rgb;}
   float depthAt(float2 uv){return LinearEyeDepth(SampleCameraDepth(uv),_ZBufferParams);}
   // Trace against opaque depth. Fade off-screen rays back to the current sky.
   float3 reflected(float3 p,float3 ray,float3 sky,float distanceEye){
       float3 result=sky;
       float d=.36+.035*distanceEye, previous=0;
       [loop] for(int i=0;i<10;i++){
           float4 clip=TransformWorldToHClip(p+ray*d);
           float2 uv=clip.xy/clip.w*float2(.5,-.5)+.5;
           if(clip.w<.01||any(uv<.001)||any(uv>.999))break;
           float delta=clip.w-depthAt(uv);
           if(delta>0){
               // Refine the first crossing to remove concentric bands from exponential spacing.
               [unroll] for(int j=0;j<5;j++){
                   float midpoint=.5*(previous+d);
                   float4 trial=TransformWorldToHClip(p+ray*midpoint);
                   float2 probe=trial.xy/trial.w*float2(.5,-.5)+.5;
                   if(trial.w>depthAt(clamp(probe,.001,.999))){d=midpoint;uv=probe;}
                   else previous=midpoint;
               }
               float edge=min(min(uv.x,uv.y),min(1-uv.x,1-uv.y));
               result=lerp(sky,SampleCameraColor(clamp(uv,.001,.999),1.65),saturate(edge*11));
               break;
           }
           previous=d;
           d*=1.86;
       }
       return result;
   }
   float4 Frag(Vary v):SV_Target{
       float t=_WeatherWater.x;
       float2 q=v.p.xz-_Catchment.xy;
       float2 route=float2(dot(q,float2(_Catchment.w,-_Catchment.z)),dot(q,_Catchment.zw));
       float lake=1-smoothstep(58,90,length(q));
       float3 view=normalize(_WorldSpaceCameraPos-v.p);
       float3 lighting=_WaterLight.rgb*GetCurrentExposureMultiplier();
       float3 haze=_WaterAir.rgb*GetCurrentExposureMultiplier();
       float dist=rcp(v.pos.w);
       float fog=1-exp(-dist/_WaterAir.a);
       float2 uv=v.pos.xy*_ScreenSize.zw;
       float depth=max(0,depthAt(uv)-dist);
       if(_Channel>1.5){
           // Time-of-flight coordinates keep the water accelerating through the drop.
           float h=sqrt(max(.01,37.3-v.p.y));
           float2 field=float2(route.x*.081+.002*route.y,-.31*h+t*.69);
           float3 a=noise3(field*float2(1,.38));
           float3 b=noise3(field*float2(3.8,1.3)+a.bg*.062+t*.025);
           float g=.45*a.r+.33*b.b+.22*b.r;
           float split=sin(route.x*1.64+.42*h)+.72*sin(route.x*4.02-.19*h+1.5*a.g);
           float opacity=smoothstep(.21,.74,g+.1*a.g+.14*split);
           opacity*=.71+.26*sin(route.x*1.12-h*.16+.7)+.12*a.b;
           float foam=lerp(.16,.96,smoothstep(.21,.82,g+.064*split));
           if(_Channel>2.5){opacity*=smoothstep(.35,.73,b.g);foam*=1.34;}
           return float4(lerp(lighting*float3(.79,.92,.98)*foam,haze,fog),opacity);
       }
       bool stream=_Channel>.5;
       float2 flow=stream?route:v.p.xz;
       float2 current=stream?float2(0,1.9+_WeatherWater.w):lerp(float2(-.58,.8),_Catchment.zw*.35,lake);
       float2 coord=flow+current*t;
       float3 a=noise3(coord*.032);
       float3 b=noise3(coord.yx*float2(.15,.089)+a.rb*.08-current.yx*t*.038);
       float3 c=noise3(coord*.38+b.rg*.029+t*.023);
       float2 slope=((a.rg-.5)*.11+(b.gb-.5)*.16+(c.rb-.5)*.079);
       slope*=stream?1.75:lerp(1.38,.73,lake)+.026*_WeatherWater.y;
       slope+=_WeatherWater.z*(noise3(coord*.73+t*.19).rb-.5)*.12;
       float3 n=normalize(float3(slope.x,1,slope.y));
       float facing=saturate(dot(view,n));
       float3 ray=reflect(-view,n);
       float2 bent=clamp(uv+slope*.095*saturate(depth)*saturate(7/dist),.002,.998);
       if(depthAt(bent)<dist)bent=uv;
       float3 ground=SampleCameraColor(bent,.28);
       float3 trans=exp(-min(depth,25)*float3(1.21,.73,.63));
       float3 body=lerp(lighting*float3(.026,.113,.109),ground,trans);
       float3 refl=reflected(v.relative,ray,haze*lerp(.4,.9,saturate(ray.y)),dist);
       float fresnel=.057+.83*pow(1-facing,4.7);
       float3 colour=lerp(body,refl,fresnel);
       float glint=pow(saturate(dot(ray,_WaterSun.xyz)),410);
       colour+=_WaterSun.w*glint*float3(1,.85,.63);
       float shoal=1-smoothstep(.03,.34,depth*max(.12,view.y));
       float breakers=shoal*lerp(.78,.12,lake)+.9*exp(-dot((route-float2(0,31))/float2(12,5),(route-float2(0,31))/float2(12,5)));
       float eddy=stream?.31:breakers;
       float foam=smoothstep(.51,.87,(a.g+b.r+c.b)*.33+.26*eddy)*saturate(eddy);
       colour=lerp(colour,lighting*.83,foam);
       float shallows=saturate(depth*max(view.y,.26)*1.8);
       float margin=smoothstep(0,.24,shallows+.08*(a.g-.5));
       float3 shaded=lerp(ground*float3(.85,.86,.82),colour,smoothstep(.015,.95,shallows));
       return float4(lerp(shaded,haze,fog),margin);
   }
   ENDHLSL
  }
 }
}
