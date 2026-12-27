#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FellQA
{
    public class FellRuns
    {
        [UnityTest]
        public IEnumerator SnowDoesNotReplaceLoadedVegetationAndDieselSurvivesRestart()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Archipelago.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var lab=Object.FindFirstObjectByType<Lab>();
            Assert.NotNull(lab);
            lab.DevBusy=true;
            foreach(int seed in new[]{711,63817}){
                lab.ResetLab(seed);
                yield return null;
                Assert.True(lab.GetComponent<MotorSound>().HasEngineBed);
                var basin=lab.atlas.roads[6];
                lab.Teleport(basin.At(.5f*basin.length-58));
                // Same budget as RestRegion. A cold 9 by 9 window needs up to
                // three publications per outer tile before the storm begins.
                for(int i=0;i<600 && lab.Pending>0;i++)yield return null;
                for(int i=0;i<20;i++)yield return null;
                Assert.AreEqual(0,lab.Pending);
                Assert.AreEqual(0,lab.ResidentSucculents());
                int count=lab.ResidentJunipers();
                Assert.Greater(count,0);
                foreach(string command in new[]{"weather snow","temp -7","advance 50"})
                    Assert.True(lab.DevCommand(command).ok,command);
                yield return null;
                Assert.AreEqual("snow",lab.weather);
                Assert.AreEqual(count,lab.ResidentJunipers());
                Assert.AreEqual(0,lab.ResidentSucculents());
                var shell=lab.car.Find("Kestrel").GetComponent<MeshRenderer>();
                var enamel=System.Array.Find(shell.sharedMaterials,m=>m.name.StartsWith("Atelier E88539p"));
                Assert.NotNull(enamel);
                Assert.True(enamel.IsKeywordEnabled("_MATERIAL_FEATURE_CLEAR_COAT"));
                Assert.AreEqual(1536,enamel.GetTexture("_MaskMap").width);
                Assert.True(System.Array.Exists(shell.sharedMaterials,m=>m.shader.name=="Fell/Triplex"));
            }
        }
    }
}
#endif
