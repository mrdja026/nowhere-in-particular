Shader "Fell/Triplex"
{
 Properties { _Transmission("Transmission",Range(0,1)) = .94 }
 SubShader
 {
  Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent+4" "RenderType"="Transparent" }
  Pass
  {
   Name "ForwardOnly"
   Tags { "LightMode"="ForwardOnly" }
   ZWrite Off Cull Back ZTest LEqual Blend One OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma target 4.5
   #pragma vertex Vert
   #pragma fragment Frag
   #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
   #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
   TEXTURECUBE(_WindowView);
   SAMPLER(sampler_WindowView);
   float4 _WindowSky, _WindowTop, _WindowSun;
   float _Transmission;
   struct Surface { float4 pos:SV_POSITION; float3 view:TEXCOORD0; float3 n:TEXCOORD1; float3 local:TEXCOORD2; };
   Surface Vert(float3 p:POSITION,float3 n:NORMAL){
       Surface v;
       float3 w=TransformObjectToWorld(p);
       v.pos=TransformWorldToHClip(w);
       v.n=TransformObjectToWorldNormal(n);
       v.view=GetWorldSpaceNormalizeViewDir(w);
       v.local=p;
       return v;
   }
   float4 Frag(Surface i):SV_Target{
       float3 view=normalize(i.view);
       float3 normal=normalize(i.n);
       float grazing=1-saturate(dot(normal,view));
       float3 dir=reflect(-view,normal);
       float3 sky=lerp(_WindowSky.rgb,_WindowTop.rgb,saturate(dir.y));
       float3 env=sky*lerp(.048,.84,smoothstep(-.21,.44,dir.y));
       if(_WindowSky.w>.5)
           env=lerp(env,SAMPLE_TEXTURECUBE_LOD(_WindowView,sampler_WindowView,dir,0).rgb,.82);
       float3 light=min(env,sky*3.5)+sky*pow(saturate(dot(dir,_WindowSun.xyz)),560)*_WindowSun.w;
       // The instrument lens shares the stock, but sits behind the screen.
       float instrument=abs(i.local.x)<.72 && abs(i.local.z-.247)<.04;
       float outside=_WindowTop.w*(1-instrument);
       float reflection=lerp(.006,.107+.38*pow(grazing,3.5),outside);
       float density=(1-_Transmission)*lerp(.44,1,outside);
       float3 colour=reflection*light+sky*float3(.024,.054,.063)*density;
       return float4(colour*GetCurrentExposureMultiplier(),saturate(density+reflection));
   }
   ENDHLSL
  }
 }
}