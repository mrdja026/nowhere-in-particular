using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

public partial class Lab {
    VisualEnvironment lightAir;
    VolumetricClouds weatherBank;
    CloudLayer cirrus;
    HDAdditionalLightData keyData;
    ScreenSpaceReflection specularSky;
    bool layerControl,originalAir;
    float shelterEv;
    int lastWind=int.MinValue;

    void PrepareSkylight(VolumeProfile profile,VisualEnvironment air,HDAdditionalLightData key){
        if(!IsAtlas)return;
        string test=Arg("-skylight");
        originalAir=test=="original";
        if(originalAir)return;
        layerControl=test=="layer";
        keyData=key;
        lightAir=air;
        lightAir.windOrientation.Override(74);
        var shadow=profile.Add<HDShadowSettings>();
        shadow.maxShadowDistance.Override(265);
        shadow.cascadeShadowSplitCount.Override(4);
        var contact=profile.Add<ScreenSpaceAmbientOcclusion>();
        contact.intensity.Override(1.64f);
        contact.radius.Override(.85f);
        contact.directLightingStrength.Override(.31f);
        contact.ghostingReduction.Override(.74f);
        specularSky=profile.Add<ScreenSpaceReflection>();
        specularSky.reflectSky.Override(true);
        specularSky.depthBufferThickness.Override(.055f);
        weatherBank=profile.Add<VolumetricClouds>();
        weatherBank.numPrimarySteps.Override(44);
        weatherBank.numLightSteps.Override(5);
        weatherBank.bottomAltitude.Override(1050);
        weatherBank.altitudeRange.Override(1720);
        weatherBank.shadowDistance.Override(1800);
        weatherBank.temporalAccumulationFactor.Override(.91f);
        cirrus=profile.Add<CloudLayer>();
        cirrus.layerA.distortionMode.Override(CloudDistortionMode.Procedural);
        cirrus.layerA.altitude.Override(1300);
        cirrus.layerA.lighting.Override(true);
        cirrus.shadowSize.Override(1500);
        cirrus.shadowMultiplier.Override(.46f);
        atelierFog.depthExtent.Override(138);
        atelierFog.anisotropy.Override(.24f);
        atelierFog.albedo.Override(new Color(.83f,.88f,.94f));
        atelierFog.baseHeight.Override(5);
        atelierFog.maximumHeight.Override(171);
        Debug.Log("Skylight "+(layerControl?"layer":"automatic")+" / "+GraphicsSettings.currentRenderPipeline);
    }

    // Decouple small eye adaptation from the ambient probe, which updates much less often.
    void EyeAdaptation(){
        if(!lightAir)return;
        float target=0;
        if(mode=="walk"){
            var lodge=atlas.marks[0];
            var p=player-lodge.position;
            float side=Abs(Vector3.Dot(p,Vector3.Cross(Vector3.up,lodge.forward)));
            float depth=Abs(Vector3.Dot(p,lodge.forward));
            if(p.y>0&&p.y<3.2f)target=.64f*InverseLerp(3.3f,1.9f,depth)*InverseLerp(3.8f,3,side);
        }
        if(localSite.road>=0&&localSite.distance<6&&mode!="free"){
            var road=atlas.roads[localSite.road];
            if(road.Tunnel(localSite.station)){
                float d=Min(localSite.station-road.tunnelStart,road.tunnelEnd-localSite.station);
                target=Max(target,.8f*InverseLerp(0,13,d));
            }
        }
        shelterEv=MoveTowards(shelterEv,target,Time.deltaTime*(target>shelterEv?.83f:1.6f));
        atelierExposure.compensation.Override(shelterEv);
        int breeze=rate==0?0:RoundToInt(13+3.6f*wind);
        if(lastWind!=breeze){lastWind=breeze;lightAir.windSpeed.Override(breeze);}
    }

    void Skylight(float h,float day,float high,float weatherMix){
        if(!lightAir)return;
        bool volume=cinematic&&!layerControl;
        weatherBank.enable.Override(volume);
        weatherBank.shadows.Override(volume&&shadows);
        float cover=SmoothStep(0,1,InverseLerp(.1f,.97f,weatherMix));
        weatherBank.shadowOpacity.Override(Lerp(.58f,.27f,cover));
        weatherBank.shapeFactor.Override(Lerp(.90f,.48f,cover));
        weatherBank.densityMultiplier.Override(Lerp(.38f,.31f,cover));
        weatherBank.erosionFactor.Override(Lerp(.85f,.61f,cover));
        lightAir.cloudType.Override(volume?0:(int)CloudType.CloudLayer);
        cirrus.layerA.castShadows.Override(!volume&&shadows);
        cirrus.opacity.Override(Lerp(.62f,.96f,cover));
        cirrus.layerA.exposure.Override(Lerp(-.7f,.5f,cover));
        specularSky.enabled.Override(cinematic);

        // Keep the authored vehicle lights and flares in the same exposure range.
        float sun=Sin((h-6)*PI/12);
        atelierSun.transform.rotation=Quaternion.Euler(8+Abs(sun)*47,48+(h-16)*10,0);
        atelierSun.color=Color.Lerp(new Color(.57f,.71f,.94f),
            Color.Lerp(Color.Lerp(new Color(1,.68f,.4f),new Color(1,.96f,.89f),high),new Color(.87f,.92f,1),cover),day);
        atelierSun.intensity=Lerp(305,Lerp(2570,4740,high),day)*Lerp(1,.136f,cover);
        keyData.shadowDimmer=Lerp(1,.48f,cover);
        keyData.angularDiameter=Lerp(.63f,3.6f,cover);
        atelierExposure.fixedExposure.Override(9.31f-artExposure-(1-day)*2.89f-cover*1.27f-.61f*(1-high)*day);
        atelierGrade.contrast.Override(2);
        atelierGrade.saturation.Override(-7);
        atelierVignette.intensity.Override(.115f);
        Color horizon=Color.Lerp(new Color(1.26f,.66f,.41f),new Color(.92f,1.12f,1.33f),high);
        horizon=Color.Lerp(horizon,new Color(1.34f,1.06f,.84f),Max(0,regionAir)*.54f);
        Color zenith=Color.Lerp(new Color(.15f,.235f,.41f),new Color(.121f,.33f,.67f),high);
        atelierSky.exposure.Override(Lerp(6.98f,10.26f,day)+cover*.32f);
        atelierSky.bottom.Override(new Color(.106f,.092f,.073f));
        atelierSky.top.Override(Color.Lerp(new Color(.021f,.042f,.1f),Color.Lerp(zenith,new Color(.27f,.33f,.41f),cover),day));
        atelierSky.middle.Override(Color.Lerp(new Color(.105f,.173f,.28f),Color.Lerp(horizon,new Color(.62f,.71f,.79f),cover),day));
        atelierSky.gradientDiffusion.Override(2.34f);
        atelierFog.enableVolumetricFog.Override(cinematic);
        atelierFog.meanFreePath.Override(Lerp(685+regionAir*82,weather=="fog"?57:174,weather=="fog"?Clamp01(skyCover*1.2f):weatherMix));
    }
}
