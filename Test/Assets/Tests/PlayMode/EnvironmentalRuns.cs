#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class EnvironmentalRuns {
    [UnityTest]
    public IEnumerator WorldAndBodyResetTogether(){
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Archipelago.unity",new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;
        var lab=Object.FindFirstObjectByType<Lab>();
        lab.DevBusy=true;
        Assert.False(lab.DevCommand("soil -2 0 0").ok);
        Assert.False(lab.DevCommand("advance NaN").ok);
        foreach(string line in new[]{"temp -9","weather snow","advance 48","coat 0.5 0.55 0.4","mode walk","look 0 86","rare meteor"})
            Assert.True(lab.DevCommand(line).ok,line);
        yield return null;yield return null;
        var state=lab.InspectDev();
        Assert.True(state.walker);
        Assert.Greater((state.leftSole-state.rightSole).magnitude,.1f);
        Assert.Greater(state.vehicleMud,.25f);
        Assert.Greater(state.snow,.55f);
        Assert.AreEqual("meteor",state.rare);
        lab.ResetLab(777013);
        yield return null;yield return null;
        var reset=lab.InspectDev();
        Assert.AreNotEqual(state.journey,reset.journey);
        Assert.False(reset.walker);
        Assert.Zero(reset.trailCount);
        Assert.Zero(reset.vehicleMud);
        Assert.Zero(reset.vehicleSnow);
        Assert.Zero(reset.frost);
        Assert.True(reset.handbrake);
    }
}
#endif
