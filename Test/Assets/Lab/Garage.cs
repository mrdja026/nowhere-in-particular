using System.Collections;
using System.IO;
using UnityEngine;

public partial class Lab
{
    IEnumerator Garage()
    {
        var r=atlas.roads[4];float s=r.length*.5f-58;
        SetMode("drive");Teleport(r.At(s));handbrake=true;cockpit=true;
        FitWeather("day");yield return RestRegion();
        SetCoat(0,0,0);yield return Settle(90);
        yield return Plate("wheel");
        study=true;yield return new WaitForSeconds(.55f);yield return Plate("fascia");
        study=false;cockpit=false;yield return Plate("chase");
        var shell=car.Find("Kestrel");
        Verify(shell && shell.GetComponent<MeshFilter>().sharedMesh.vertexCount>10000,"pressed shell present");
        Verify(porterTab && porterTab.parent==car,"tied load present");
        Verify(Arg("-nipCab")=="stock"||artisanFittings.Count==13,"instrument fittings present");
        bool plain=Arg("-finish")=="plain";
        Verify(plain||wetEnamel.IsKeywordEnabled("_MATERIAL_FEATURE_CLEAR_COAT")&&
            wetEnamel.GetTexture("_MaskMap")==rub&&rub.width==1536,"automotive material maps");
        Verify(plain || roadside && roadside.texture && roadside.texture.width==128,"parked environment probe");
        using(var log=new StreamWriter(Path.Combine(output,"vehicle.tsv"))){
            log.WriteLine("object\tvertices\tindices\tsubmeshes\tmaterials");
            foreach(var f in car.GetComponentsInChildren<MeshFilter>()){
                var m=f.sharedMesh;if(!m)continue;
                long ids=0;for(int i=0;i<m.subMeshCount;i++)ids+=m.GetIndexCount(i);
                log.WriteLine($"{f.name}\t{m.vertexCount}\t{ids}\t{m.subMeshCount}\t{f.GetComponent<MeshRenderer>()?.sharedMaterials.Length}");
            }
        }
        IEnumerator Take(string name,Vector3 eye,Vector3 at,float fov){
            FrameCar(eye,fov);cam.transform.LookAt(car.TransformPoint(at));
            yield return Plate(name);
        }
        Vector3 aim=new(0,1.21f,0),nose=new(-3.86f,1.55f,5.59f),aft=new(3.75f,1.42f,-5.18f);
        yield return Take("nose",nose,aim,30);
        yield return Take("tail",aft,aim,31);
        yield return Take("profile",new(-5.32f,1.26f,1.08f),aim,34);
        yield return Take("frontaxle",new(-2.31f,.59f,2.41f),new(-.76f,.65f,1.34f),39);
        yield return Take("rack",new(1.9f,3.21f,-3.38f),new(0,2.16f,-.68f),34);
        yield return Take("detail",new(-1.8f,1.47f,-1.16f),new(-.84f,1.19f,-.51f),42);
        foreach(var p in leaves.Values)p.open=true;
        yield return new WaitForSeconds(.84f);
        foreach(var p in leaves)Verify(p.Value.swing>.98f,"hinge "+p.Key);
        yield return Take("open",new(-3.74f,2.88f,4.42f),aim,43);
        yield return Take("boot",new(-2.9f,2.05f,-5.1f),new(0,1.12f,-1.73f),38);
        yield return Take("step",new(-2.1f,1.59f,-1.24f),new(-.08f,1.17f,.1f),53);
        foreach(var p in leaves.Values)p.open=false;
        yield return new WaitForSeconds(.84f);
        foreach(string sky in new[]{"low","rain","night","snow"}){
            FitWeather(sky);
            SetCoat(sky=="rain"?.45f:0,sky=="snow"?.68f:0,sky=="snow"?.41f:0);
            yield return new WaitForSeconds(.62f);
            yield return Take(sky,nose,aim,30);
            yield return Take(sky+"-rear",aft,aim,31);
        }
        SetMode("drive");cockpit=true;rate=1;
    }
}
