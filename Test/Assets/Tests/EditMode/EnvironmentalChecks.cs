using NUnit.Framework;
using UnityEngine;

public class EnvironmentalChecks {
    [Test]
    public void PhaseChangeAndLoadOrder(){
        var map=new Atlas(49931);
        var basins=new Catchments(map);
        int cell=Catchments.Index(map.pump);
        for(int i=0;i<80;i++)basins.Advance(.5f,1,-7,true,true);
        var cold=basins.state[cell];
        Assert.Greater(cold.powder,.6f);
        Assert.AreEqual(0,cold.water);
        Assert.Less(Lab.Grip("snow",cold.powder,0,0),Lab.Grip("asphalt",0,0,0));
        var fresh=new Catchments(map);
        Assert.Less(fresh.state[cell].powder,cold.powder);
        for(int i=0;i<50;i++)basins.Advance(.5f,.3f,20,true,true);
        Assert.Less(basins.state[cell].powder,.01f);
        Assert.Greater(basins.state[cell].soil,.08f);
        for(int i=0;i<560;i++)basins.Advance(.5f,0,26,true,true);
        Assert.Less(basins.state[cell].soil,.01f);
        Assert.Less(basins.state[cell].water,.01f);
    }
    [Test]
    public void UnloadedDownhillReceiverGetsFlux(){
        var map=new Atlas(-93012);
        var a=new Catchments(map);var b=new Catchments(map);
        for(int k=0;k<30;k++){
            a.Advance(.5f,1,15,true,true);
            b.Advance(.5f,1,15,true,false);
        }
        int downstream=0;
        for(int i=0;i<a.state.Length;i++)if(a.state[i].water>b.state[i].water+.015f)downstream++;
        Assert.Greater(downstream,25);
    }
    [Test]
    public void RareWindowsAndWeatherGates(){
        var ridge=new Atlas.Site{island=1,alpine=.4f,snow=.6f};
        var events=new System.Collections.Generic.HashSet<string>();
        for(int seed=0;seed<100;seed++){
            events.Add(Lab.ForecastEvent(seed,0,23,ridge,.2f,2,80));
            events.Add(Lab.ForecastEvent(seed,0,11,ridge,.2f,2,80));
            events.Add(Lab.ForecastEvent(seed,0,17,ridge,.2f,2,7));
            events.Add(Lab.ForecastEvent(seed,0,14,ridge,.2f,8,90));
            Assert.AreEqual("none",Lab.ForecastEvent(seed,0,23,ridge,.97f,18,2));
        }
        CollectionAssert.AreEquivalent(new[]{"none","aurora","meteor","lenticular","rainbow","halo"},events);
    }
}
