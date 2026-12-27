using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace PhaseFour.QA
{
    public class AlderChecks
    {
        [TestCase(711)]
        [TestCase(1823)]
        [TestCase(4819)]
        [TestCase(63817)]
        [TestCase(97531)]
        public void FullPilotResolvesBothTransitionsAndReturnsToTheSameBranch(int seed)
        {
            var map = new Atlas(seed);
            var road = map.roads[4];
            Assert.Greater(road.length, 2490f, "Lookout would clamp to the junction");
            float maximumGrade=0;
            for(int i=210;i<road.length*.5f-100;i+=8)
                maximumGrade=Mathf.Max(maximumGrade,Mathf.Abs(road.At(i+12).y-road.At(i).y)/12);
            Assert.That(maximumGrade,Is.InRange(.056f,.090f),"Alder ascent");
            var changes = new List<string>();
            for (int i = 60; i <= 2490; i += 3)
            {
                Vector3 p = road.At(i);
                var hit = map.Sample(p.x, p.z);
                Assert.AreEqual(4, hit.road, $"Wrong branch at {i} m");
                Assert.AreEqual(i, hit.station, .01f, $"Station at {i} m");
                Assert.Less(hit.height, p.y, $"Terrain breaks through at {i} m");
                var material = road.SurfaceAt(hit.station);
                if (changes.Count == 0 || changes[changes.Count - 1] != material) changes.Add(material);
            }
            CollectionAssert.AreEqual(new[] { "asphalt", "gravel", "dirt" }, changes);
            var cabin = map.marks[0];
            var landing = map.Nearest(cabin.position.x, cabin.position.z);
            Assert.AreEqual(4, landing.road);
            Assert.AreEqual("gravel", road.SurfaceAt(landing.station));
            Assert.That(landing.distance, Is.InRange(14f, 20f));
            Assert.Greater(Vector3.Dot(cabin.forward, (road.At(landing.station) - cabin.position).normalized), .95f);
            Assert.Less(map.Height(map.pool.x, map.pool.z), 0f);
            Assert.Greater(map.lip.y - map.pool.y, 20f);
        }

        [Test]
        public void EveryWalkingDeckHasAtLeastSixDistinctAudibleImports()
        {
            var surfaces = new[] { "asphalt", "gravel", "dirt", "mud", "grass", "leaves",
                "stone", "snow", "timber", "water", "sand" };
            CollectionAssert.AreEquivalent(surfaces, MotorSound.GroundTypes);
            var sounds = Resources.LoadAll<AudioClip>("FieldSteps");
            var names = new HashSet<string>();
            var signatures = new HashSet<ulong>();
            var counts = new Dictionary<string, int>();
            foreach (var surface in surfaces) counts.Add(surface, 0);
            foreach (var clip in sounds)
            {
                string key = clip.name.Split('_')[0];
                Assert.True(counts.ContainsKey(key), clip.name);
                Assert.True(names.Add(clip.name), clip.name);
                Assert.AreEqual(1, clip.channels, clip.name);
                var pcm = new float[clip.samples];
                Assert.True(clip.GetData(pcm, 0), clip.name);
                float peak = 0;
                ulong signature = 14695981039346656037UL;
                foreach (float sample in pcm)
                {
                    peak = Mathf.Max(peak, Mathf.Abs(sample));
                    signature = unchecked((signature ^ (uint)sample.GetHashCode()) * 1099511628211UL);
                }
                Assert.Greater(peak, .001f, clip.name);
                Assert.True(signatures.Add(signature), "Duplicate decoded waveform " + clip.name);
                ++counts[key];
            }
            foreach (string key in surfaces) Assert.GreaterOrEqual(counts[key], 6, key);
        }
    }
}
