#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PhaseFour.QA
{
    public class AlderRuns
    {
        Lab lab;

        Lab.DevState Run(string line)
        {
            var response = lab.DevCommand(line);
            Assert.True(response.ok, line + " " + response.diagnostic);
            return response.result;
        }

        IEnumerator LoadWorld()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Archipelago.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            lab = Object.FindFirstObjectByType<Lab>();
            Assert.NotNull(lab);
            lab.DevBusy = true;
        }

        [UnityTest]
        public IEnumerator MaterialAtTheSoleChangesWithLocalWeatherAndDecksDoNotRepeat()
        {
            yield return LoadWorld();
            Assert.True(Run("alder dirt").scans);
            var sound = lab.GetComponent<MotorSound>();
            Assert.NotNull(sound);
            Assert.GreaterOrEqual(lab.InspectDev().bedClips, 30);
            Assert.AreEqual(1, Run("mix boots").mixMode);
            Assert.AreEqual(.25f, Run("pace 0.25").walkSpeed);
            foreach (string command in new[] { "pace NaN", "pace 0.24", "pace 2.41", "mix unknown" })
                Assert.False(lab.DevCommand(command).ok, command);
            Assert.AreEqual(.25f, lab.InspectDev().walkSpeed);
            var road = lab.atlas.roads[4];
            Vector3 point = road.At(.5f * road.length + 240);
            Run("soil 0 0 0");
            Assert.AreEqual("dirt", lab.SoleMaterial(point));
            Run("soil 0 0.6 0.6");
            Assert.AreEqual("mud", lab.SoleMaterial(point));
            Run("soil 0.8 0.6 0.6");
            Assert.AreEqual("snow", lab.SoleMaterial(point));
            Run("soil 0 0 0");
            Assert.AreEqual("dirt", lab.SoleMaterial(point));

            // Check selection across shuffle boundaries independently of editor audio output.
            foreach (var ground in MotorSound.GroundTypes)
            {
                int count = sound.CountTakes(ground);
                Assert.GreaterOrEqual(count, 6, ground);
                string previous = null;
                for (int cycle = 0; cycle < 2; ++cycle)
                {
                    var names = new HashSet<string>();
                    for (int i = 0; i < count; ++i)
                    {
                        sound.Plant(ground, (i & 1) == 0, point, Time.frameCount, Time.time, 0f);
                        StringAssert.StartsWith(ground + "_", sound.LastClip);
                        Assert.AreNotEqual(previous, sound.LastClip);
                        Assert.True(names.Add(sound.LastClip), sound.LastClip);
                        previous = sound.LastClip;
                    }
                    yield return null;
                }
            }
            Assert.AreEqual(0, Run("mix all").mixMode);
        }

        [UnityTest]
        public IEnumerator SupportingRoadSurvivesEvictionAndClosedLodgeBlocksPassage()
        {
            yield return LoadWorld();
            var road = lab.atlas.roads[4];
            Vector3 p = road.At(road.length * .5f - 25);
            var lodge = lab.atlas.marks[0];
            var porch = lodge.position + lodge.forward * 3;
            for (int visit = 0; visit < 2; ++visit)
            {
                Run("alder lodge");
                yield return null;
                Assert.True(Physics.Raycast(p + Vector3.up, Vector3.down, out var hit, 1.15f, 1));
                var deck = hit.collider.GetComponent<MeshRenderer>();
                Assert.NotNull(deck);
                Assert.True(deck.enabled && deck.gameObject.activeInHierarchy);
                Assert.True(System.Array.Exists(deck.sharedMaterials,
                    m => m && m.HasProperty("_BaseColorMap0") && m.HasProperty("_BaseColorMap2")
                        && m.GetTexture("_BaseColorMap0") && m.GetTexture("_BaseColorMap2")),
                    "No layered road material at the probe");
                Assert.AreEqual("gravel", lab.SoleMaterial(hit.point));
                Assert.AreEqual("timber", lab.SoleMaterial(porch));
                Assert.AreNotEqual("timber", lab.SoleMaterial(porch + lodge.forward));
                Assert.AreEqual("timber", lab.SoleMaterial(lodge.position));
                if (visit == 0)
                {
                    int evictions = lab.Evictions;
                    Run("island 2");
                    yield return null;
                    Assert.Greater(lab.Evictions, evictions);
                    Assert.IsNull(GameObject.Find("Bank " + Lab.TileKey(p)));
                }
            }

            Assert.False(lab.DevCommand("lodge closed").ok);
            Run("mode walk");
            lab.player = lodge.position + Vector3.up * 1.65f + lodge.forward * 1.4f;
            var start = lodge.position + Vector3.up * 1.25f + lodge.forward * 1.8f;
            bool Blocked()
            {
                Physics.SyncTransforms();
                return Physics.SphereCast(start, .2f, lodge.forward, out _, 1.5f, 1);
            }
            Assert.False(Blocked(), "Initial aperture");
            Assert.True(Run("lodge closed").doorClosed);
            yield return new WaitForSeconds(.9f);
            Assert.True(Blocked(), "Closed door did not stop a walker");
            Assert.False(Run("lodge open").doorClosed);
            yield return new WaitForSeconds(.9f);
            Assert.False(Blocked(), "Reopened door still blocks passage");
        }
    }
}
#endif
