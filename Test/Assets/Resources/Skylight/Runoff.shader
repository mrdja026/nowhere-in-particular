Shader "Skylight/Runoff" {
 Properties {
   _Grain ("Ripple field",2D)="gray" {}
   _Swell ("Wind waves",2D)="gray" {}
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
   TEXTURE2D(_Swell);
   float4 _WaterCeiling;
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
   // A ray may cross the silhouette of a tree standing far in front of the
   // water. Accept a finite slab of opaque depth, including after refinement.
   float3 reflected(float3 p,float3 ray,float3 sky,float distanceEye,float reach){
       float trust=(1-smoothstep(.60*reach,reach,distanceEye))*smoothstep(.012,.13,ray.y);
       float3 result=sky;
       float4 start=TransformWorldToHClip(p);
       float4 stepClip=TransformWorldToHClip(p+ray)-start;
       float d=.42+.042*distanceEye, previous=0;
       [loop] for(int i=0;i<9 && trust>.005;i++){
           float4 clip=start+stepClip*d;
           float2 uv=clip.xy/max(.01,clip.w)*float2(.5,-.5)+.5;
           if(clip.w<.01||any(uv<.001)||any(uv>.999))break;
           float hit=depthAt(uv);
           if(hit<clip.w){
               if(hit+1.2<min(distanceEye,clip.w))break;
               [unroll] for(int j=0;j<4;j++){
                   float midpoint=.5*(previous+d);
                   float4 trial=start+stepClip*midpoint;
                   float2 probe=trial.xy/max(.01,trial.w)*float2(.5,-.5)+.5;
                   float sampleZ=depthAt(clamp(probe,.001,.999));
                   if(trial.w>sampleZ){d=midpoint;uv=probe;hit=sampleZ;}
                   else previous=midpoint;
               }
               float thickness=.19+.009*distanceEye+.047*d;
               float error=abs(start.w+d*stepClip.w-hit);
               float edge=min(min(uv.x,uv.y),min(1-uv.x,1-uv.y));
               trust*=1-smoothstep(thickness*.28,thickness,error);
               trust*=saturate(edge*13)*smoothstep(.19,1.1,d);
               if(trust>.002)
                   result=lerp(sky,SampleCameraColor(uv,1.23+min(1.2,d*.023)),trust);
               break;
           }
           previous=d;
           d*=1.94;
       }
       return result;
   }
   float4 Frag(Vary v):SV_Target{
       float t=_WeatherWater.x;
       float2 q=v.p.xz-_Catchment.xy;
       float2 route=float2(dot(q,float2(_Catchment.w,-_Catchment.z)),dot(q,_Catchment.zw));
       float lake=1-smoothstep(58,90,length(q));
       float3 view=normalize(_WorldSpaceCameraPos-v.p);
       float exposure=GetCurrentExposureMultiplier();
       float3 lighting=_WaterLight.rgb*exposure;
       float3 haze=_WaterAir.rgb*exposure;
       float dist=rcp(v.pos.w);
       float fog=1-exp(-dist/_WaterAir.a);
       float2 uv=v.pos.xy*_ScreenSize.zw;
       float depth=max(0,depthAt(uv)-dist);
       [branch] if(_Channel>1.5){
           // Separate fast, stretched filaments from broad pulses. The fall
           // accelerates in world space as the square of its travel time.
           // Two soft, curved veils in front of the impact zone. Their
           // silhouette and opacity dissolve independently in world space.
           [branch] if(_Channel>2.5 && route.y<23.9 && v.p.y<11){
               float3 drift=noise3(route*float2(.0012,.0031)+float2(.0006,-.0013)*t);
               float3 spray=noise3(route*.0037+float2(.0008,-.0008)*t+drift.rg*.003);
               float2 spread=float2((route.x+.92)/13.3,v.p.y/6.8);
               float air=1-smoothstep(.08,.99,dot(spread,spread)+.36*(drift.g-.5));
               float opacity=air*smoothstep(0,.85,v.p.y)*(.13+.29*spray.b)*saturate(depth*.55);
               return float4(lerp(lighting*float3(.52,.63,.71),haze,fog),opacity);
           }
           float fall=sqrt(max(.01,37.3-v.p.y));
           float seconds=fall*.452;
           float travel=seconds-t;
           float impact=smoothstep(1.85,2.81,seconds);
           float mist=(_Channel>2.5)?1:0;
           float3 a=noise3(float2(route.x*.0026+route.y*.00047,travel*.012));
           float x=route.x+.54*(a.g-.5)+.14*sin(2.9*travel+route.x)+.05*route.y;
           float3 b=noise3(float2(x*.014,travel*.055));
           float3 c=noise3(float2(x*.027,travel*.146)+b.rg*.003);
           float strength=.39*a.g+.37*b.b+.24*c.r;
           float broken=.35*sin(1.16*x+.18*fall)+.19*sin(2.34*x+.6*a.b)-.15*cos(4.01*x);
           float width=abs(route.x)/(8.4+seconds*1.03);
           float edge=1-smoothstep(.76,1.15,width+.15*(c.g-.5));
           float veil=smoothstep(.13,.79,strength+.41*broken);
           float foam=smoothstep(.08,.92,strength+.17*broken+.16*impact);
           float opacity=edge*lerp(.79,.41,mist)*lerp(veil,sqrt(veil),impact);
           opacity*=smoothstep(.06,1.53,v.p.y);
           opacity*=lerp(1,.59+.37*c.b,impact);
           opacity*=lerp(.29,1,smoothstep(.02,.38,seconds));
           float3 colour=lighting*lerp(float3(.19,.28,.31),float3(.92,.97,1),foam);
           float soft=saturate(depth*2.4);
           return float4(lerp(colour,haze,fog),saturate(opacity*soft));
       }
       bool stream=_Channel>.5;
       float2 flow=stream?route:v.p.xz;
       float wind=saturate(.12+.042*_WeatherWater.y);
       float2 current=stream?float2(0,1.9+_WeatherWater.w):lerp(float2(-.58,.8),_Catchment.zw*.35,lake);
       float2 coord=flow+current*t;
       float3 a=noise3(coord*.0053);
       float3 b=noise3(coord.yx*float2(.034,.018)+a.rb*.0036-current.yx*t*.01);
       float3 c=noise3(coord*.15+b.rg*.003+t*.012);
       // RG carries two components of a periodic wave gradient. Counter-rotate
       // a shorter fetch to break the main wind sea into crossing ripples.
       float3 parcel=noise3(coord*.00046+t*.00017);
       float2 warped=coord+(parcel.rg-.5)*6.3+(a.rb-.5)*.39;
       float4 swell=SAMPLE_TEXTURE2D(_Swell,sampler_Grain,(warped+current*t*(.2+wind))*.016);
       float2 crossWind=mul(float2x2(.55,.835,-.835,.55),coord+(parcel.bg-.5)*3.5);
       float4 chop=SAMPLE_TEXTURE2D(_Swell,sampler_Grain,crossWind*.041-current*t*.018);
       float2 longSlope=(swell.rg-.5)*.18+(chop.rg-.5)*.207;
       float2 slope=(a.rg-.5)*.056+(b.gb-.5)*.105+(c.rb-.5)*.057;
       slope+=longSlope*(.55+wind)*lerp(1,.46,smoothstep(40,285,dist));
       slope*=stream?1.52:lerp(1.13,.49,lake)+.18*wind;
       slope+=_WeatherWater.z*(noise3(coord*.43+t*.19).rb-.5)*.122;
       float path=max(.07,view.y);
       float column=depth*path;
       float shoal=1-smoothstep(.03,.72,column);
       float2 pool=(route-float2(0,31))/float2(12.7,5.3);
       float crash=exp(-dot(pool,pool));
       float surge=saturate(swell.b+.24*(b.r-.5));
       float wake=stream?.27:shoal*lerp(.72,.16,lake)+crash;
       slope+=wake*(c.bg-.5)*.13;
       float3 n=normalize(float3(slope.x,1,slope.y));
       float facing=saturate(dot(view,n));
       float3 ray=reflect(-view,n);
       float2 bent=clamp(uv+slope*.13*saturate(depth)*saturate(7/dist),.002,.998);
       if(depthAt(bent)<dist)bent=uv;
       float3 ground=SampleCameraColor(bent,.31);
       float3 trans=exp(-min(depth,25)*float3(1.21,.73,.63));
       float3 deep=lerp(float3(.013,.065,.093),float3(.026,.092,.086),lake);
       float3 water=lighting*(deep+float3(.03,.102,.077)*shoal)*(.9+.23*a.b);
       float3 body=lerp(water,ground,trans);
       float3 sky=lerp(haze,_WaterCeiling.rgb*exposure,smoothstep(.012,.72,ray.y));
       sky*=lerp(.52,.33,lake)+.055*(a.r-.5);
       float3 refl=reflected(v.relative,ray,sky,dist,lerp(103,165,lake));
       float fresnel=.025+.89*pow(1-facing,4.75);
       float3 colour=lerp(body,refl,fresnel);
       float sun=saturate(dot(ray,_WaterSun.xyz));
       float glint=pow(sun,610)*1.53+pow(sun,43)*.092;
       colour+=_WaterSun.w*glint*float3(1,.85,.63);
       // Contact lace follows actual depth. Offshore crest whitening is tied to
       // the same wave phase as the surface, including at the open horizon.
       float bubbles=.26*a.g+.34*b.r+.4*c.b;
       float foam=smoothstep(.46,.81,bubbles+.24*wake+.16*(surge-.5))*saturate(wake);
       float runup=1-smoothstep(.005,.073+.142*surge,column);
       foam+=runup*lerp(.42,.056,lake)*smoothstep(.24,.61,bubbles);
       foam+=crash*.64*smoothstep(.19,.79,bubbles);
       float whitecap=smoothstep(.78,.97,surge+.26*(chop.b-.5)+.19*(c.b-.5));
       foam+=whitecap*(1-lake)*(.16+.37*wind)*(1-smoothstep(155,450,dist));
       colour=lerp(colour,lighting*.79,saturate(foam));
       float shallows=saturate(depth*max(view.y,.26)*1.9);
       float margin=smoothstep(.001,.082,shallows+.028*(a.g-.5));
       float3 shaded=lerp(ground*float3(.77,.82,.81),colour,
                          max(saturate(foam),smoothstep(.002,.74,shallows)));
       return float4(lerp(shaded,haze,fog),margin);
   }
   ENDHLSL
  }
 }
}
