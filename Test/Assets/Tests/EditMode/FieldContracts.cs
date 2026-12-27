using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace PhaseZero.QA
{
    public class FieldContracts
    {
        [Test]
        public void BuildStartsAtLauncherAndIncludesAllTestScenes()
        {
            var names = EditorBuildSettings.scenes.Where(s => s.enabled)
                .Select(s => Path.GetFileNameWithoutExtension(s.path));
            CollectionAssert.AreEqual(new [] { "Launcher", "Geography", "Roads", "Dynamics", "Streaming",
                "Weather", "Cockpit", "Lookout", "Playground" }, names);
        }

        // Bind the actual generator without opening a scene, constructing meshes or duplicating the algorithm.
        static (Func<float,float> x, Func<float,float> y, Func<float,float,float> height)
            Island(int seed, bool erosion, bool corridor)
        {
            var type = typeof(Lab).GetNestedType("Island", BindingFlags.NonPublic | BindingFlags.Public);
            Assert.NotNull(type, "Generator test binding needs updating");
            var instance = Activator.CreateInstance(type, seed, erosion, corridor);
            return ((Func<float,float>)Delegate.CreateDelegate(typeof(Func<float,float>), instance, "X"),
                    (Func<float,float>)Delegate.CreateDelegate(typeof(Func<float,float>), instance, "Y"),
                    (Func<float,float,float>)Delegate.CreateDelegate(typeof(Func<float,float,float>), instance, "Ground"));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void RegionRevisitsRemainStableAndRoadCrossesWater(bool erosion, bool corridor)
        {
            const int seed = 41521;
            var first = Island(seed, erosion, corridor);
            var sample = new List<Vector3>();
            for (int z = -80; z <= 720; z += 5)
                sample.Add(new Vector3(first.x(z), first.y(z), first.height(97, z)));
            var other = Island(seed + 13, erosion, corridor);
            Assert.That(other.y(0), Is.Not.EqualTo(first.y(0)));
            var revisit = Island(seed, erosion, corridor);
            for (int i = sample.Count - 1; i >= 0; i--)
            {
                int z = i * 5 - 80;
                Assert.AreEqual(sample[i], new Vector3(revisit.x(z), revisit.y(z), revisit.height(97, z)), "z=" + z);
                Assert.Less(Mathf.Abs(revisit.y(z + 1) - revisit.y(z)), .15f);
                Assert.Less(Mathf.Abs(revisit.x(z + 1) - revisit.x(z)), .5f);
                Assert.LessOrEqual(revisit.height(revisit.x(z), z), revisit.y(z), "Road buried at z=" + z);
            }
            Assert.Less(revisit.height(revisit.x(116), 116), 0);
            Assert.Greater(revisit.y(116), 0);
        }

        [TestCase("asphalt")]
        [TestCase("gravel")]
        [TestCase("dirt")]
        [TestCase("snow")]
        [TestCase("mud")]
        [TestCase("water")]
        public void AvailableGripDropsButDoesNotVanish(string surface)
        {
            float clean = Lab.Grip(surface, 0, 0, 0);
            float wet = Lab.Grip(surface, 0, .7f, 0);
            float packed = Lab.Grip(surface, 1, 1, 1);
            Assert.That(clean, Is.InRange(.01f, 1f));
            Assert.Less(wet, clean);
            Assert.Greater(packed, 0);
            Assert.LessOrEqual(packed, wet);
            if (surface != "asphalt") Assert.Less(clean, Lab.Grip("asphalt", 0, 0, 0));
        }

        [Test]
        public void ScenarioFilesHaveUnambiguousNamesAndReachableSteps()
        {
            string path = Path.Combine(Application.streamingAssetsPath, "lab.json");
            var plan = JsonUtility.FromJson<Lab.DevPlan>(File.ReadAllText(path));
            Assert.IsNotEmpty(plan.cases);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in plan.cases)
            {
                Assert.IsNotEmpty(c.name);
                Assert.True(seen.Add(c.name), c.name);
                Assert.That(c.hz, Is.InRange(10, 240), c.name);
                Assert.Greater(c.frames, 0, c.name);
                Assert.That(c.inject, Is.InRange(0, c.frames - 1), c.name);
                foreach (var step in c.steps ?? Array.Empty<Lab.DevStep>())
                {
                    Assert.That(step.at, Is.InRange(0, c.frames - 1), c.name);
                    Assert.IsNotEmpty(step.command);
                }
            }
            Assert.True(plan.cases.Any(c => c.inject > 0 && c.expected != "ok"));
            foreach (string preset in new [] {"performance", "cinematic"})
                foreach (string scale in new [] {"native", "upscaled"})
                {
                    var runs = plan.cases.Where(c => c.group == "bench" &&
                        c.setup.Contains("preset " + preset + " " + scale)).ToArray();
                    Assert.True(runs.Any(c => c.variants[3] == 'A'));
                    Assert.True(runs.Any(c => c.variants[3] == 'B'));
                    foreach (var c in runs)
                    {
                        Assert.AreEqual(runs[0].seed, c.seed);
                        Assert.AreEqual(runs[0].speed, c.speed);
                        Assert.AreEqual(runs[0].frames, c.frames);
                        Assert.AreEqual(runs[0].warmup, c.warmup);
                        Assert.AreEqual(runs[0].hz, c.hz);
                        CollectionAssert.AreEqual(runs[0].setup, c.setup);
                    }
                }
        }
    }
}
