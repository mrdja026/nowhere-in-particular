using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PhaseZero.QA
{
    public class FieldRuns
    {
        Lab lab;
        IEnumerator Open(int index)
        {
            yield return SceneManager.LoadSceneAsync(index, LoadSceneMode.Single);
            yield return null;
            Assert.AreEqual(index, SceneManager.GetActiveScene().buildIndex);
            lab = Object.FindFirstObjectByType<Lab>();
            Assert.IsNotNull(lab);
            Assert.AreEqual(index, lab.scene);
            Assert.IsNotNull(lab.car);
            Assert.IsTrue(lab.cam.isActiveAndEnabled);
            Assert.Greater(lab.chunks, 0);
            Assert.IsTrue(lab.RoadPresent(16.25f), "Missing deck in " + SceneManager.GetActiveScene().name);
        }
        Lab.DevState Run(string command)
        {
            var response = lab.DevCommand(command);
            Assert.True(response.ok, command + " " + response.diagnostic);
            Assert.NotNull(response.result);
            return response.result;
        }

        [UnityTest]
        public IEnumerator LauncherSevenTrialsAndPlaygroundInitialize()
        {
            for (int i = 0; i <= 8; i++)
            {
                yield return Open(i);
                if (i == 0) continue;
                Assert.AreEqual(i, Run("inspect").scene);
                Assert.IsTrue(lab.catalogue.commands.Any(c => c.name == "capture"));
                if (i == 5) Assert.AreEqual("snow", lab.weather);
                if (i == 6) Assert.IsTrue(lab.cockpit);
                if (i == 7) Assert.IsTrue(lab.cinematic);
            }
        }

        [UnityTest]
        public IEnumerator InvalidCommandsPreserveStateAndValidCommandsRoundTrip()
        {
            yield return Open(8);
            Run("fuel 37");
            var initial = Run("inspect");
            foreach (string bad in new [] { "fuel -1", "fuel 101", "fuel NaN", "fuel Infinity",
                "fuel", "fuel 2 3", "camera 1 2 3 4 5 121", "seed 2147483648", "weather rock", "unknown" })
            {
                var response = lab.DevCommand(bad);
                Assert.False(response.ok, bad);
                Assert.IsNotEmpty(response.diagnostic, bad);
                Assert.AreEqual(initial.fuel, response.result.fuel);
                Assert.AreEqual(initial.seed, response.result.seed);
                Assert.AreEqual(initial.weather, response.result.weather);
                Assert.AreEqual(initial.mode, response.result.mode);
            }
            Run("seed 17022");
            float road = lab.RoadX(84.25f), elevation = lab.TerrainY(-107.5f, 216.5f);
            yield return null;
            Run("regenerate");
            Assert.AreEqual(road, lab.RoadX(84.25f));
            Assert.AreEqual(elevation, lab.TerrainY(-107.5f, 216.5f));
            Run("rate 0");
            Run("time 19");
            Run("weather snow");
            Run("camera 3 15 8 14 22 49");
            yield return null;
            var data = JsonUtility.FromJson<Lab.DevState>(JsonUtility.ToJson(Run("inspect")));
            Assert.AreEqual("free", data.mode);
            Assert.AreEqual(new Vector3(3,15,8), data.camera);
            Assert.AreEqual(49, data.fov);
            Assert.AreEqual(17022, data.seed);
            Assert.AreEqual(19, data.hour);
            Assert.AreEqual("snow", data.weather);
            Assert.IsNotEmpty(data.biome);
            Assert.IsNotEmpty(data.build);
            Assert.IsTrue(File.Exists(Path.Combine(lab.output, "catalogue.json")));
        }

        [UnityTest]
        public IEnumerator CockpitWeatherAndDriverToolsRespond()
        {
            yield return Open(6);
            Assert.IsTrue(Run("interact lights").lights);
            Assert.IsTrue(Run("interact radio").radio);
            Assert.IsTrue(Run("interact wipers").wipers);
            Assert.IsTrue(Run("interact handbrake").handbrake);
            Assert.IsFalse(Run("interact ignition").ignition);
            Assert.AreEqual("walk", Run("interact door").mode);
            Run("damage 60");
            Run("tool wrench");
            Assert.Less(Run("interact wrench").damage, 60);
            Run("fuel 26");
            Run("tool can");
            Assert.Greater(Run("interact can").fuel, 26);
            Run("weather snow");
            Run("rate 30");
            for (int i=0; i<30 && lab.snow<=0; i++) yield return null;
            Assert.Greater(lab.snow, 0);
            float accumulated = lab.snow;
            Run("weather clear");
            Run("temp 27");
            for (int i=0; i<30 && lab.snow>=accumulated; i++) yield return null;
            Assert.Less(lab.snow, accumulated);
        }

        [UnityTest]
        public IEnumerator ARealDeckCanBeEvictedReloadedAndDrivenOn()
        {
            yield return Open(8);
            const float probe = 113.25f;
            Assert.IsTrue(lab.RoadPresent(probe));
            Run("chunk 1 unload");
            Assert.IsFalse(lab.RoadPresent(probe));
            Run("chunk 1 load");
            Physics.SyncTransforms();
            Assert.IsTrue(lab.RoadPresent(probe));
            Run("road 113.25");
            Run("roll");
            Assert.Less(lab.car.up.y, -.8f);
            var restored = Run("recover");
            Assert.Greater(lab.car.up.y, .8f);
            Assert.That(restored.car.x, Is.EqualTo(lab.RoadX(restored.car.z)).Within(.15f));
            lab.AutoDriving = true;
            lab.AutoTarget = 9;
            try
            {
                bool contact = false;
                for(int tick = 0; tick < 100; tick++)
                {
                    yield return new WaitForFixedUpdate();
                    contact |= lab.contacts >= 2;
                }
                Assert.IsTrue(contact, "Wheels never acquired the deck");
                Assert.Greater(lab.speed, 1);
                Assert.Greater(lab.car.position.z, restored.car.z + 1);
                Assert.Greater(lab.car.position.y, lab.RoadY(lab.car.position.z) - .4f);
                Assert.IsFalse(lab.crashed);
            }
            finally { lab.AutoDriving = false; }
        }
    }
}
