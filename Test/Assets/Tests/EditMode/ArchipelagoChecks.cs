using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace PhaseTwo.QA
{
    public class ArchipelagoChecks
    {
        [TestCase(711)]
        [TestCase(1823)]
        [TestCase(4819)]
        [TestCase(-16057)]
        [TestCase(936229)]
        public void EveryIslandHasTwoConnectedWaysAcrossAndDeckClearance(int seed)
        {
            var map = new Atlas(seed);
            Assert.AreEqual(8, map.roads.Count);
            var surfaces = new HashSet<string>();
            var biomes = new HashSet<string>();
            for (int i = 0; i < 4; i++)
            {
                var main = map.roads[i];
                var branch = map.roads[i + 4];
                var next = map.roads[(i + 1) % 4];
                Assert.IsTrue(main.Bridge(0) && main.Bridge(main.length));
                Assert.IsFalse(branch.Bridge(0));
                Assert.Less(Vector3.Distance(main.At(main.length), next.At(0)), .001f);
                Assert.Less(Vector3.Angle(main.Forward(main.length), next.Forward(0)), .1f);
                Assert.Less(Vector3.Distance(main.At(Strait.Fork), branch.At(0)), .001f);
                Assert.Less(Vector3.Distance(main.At(main.length - Strait.Fork), branch.At(branch.length)), .001f);
                var crossing = main.At(0);
                Assert.Less(map.Height(crossing.x, crossing.z), 0);
                Assert.Greater(crossing.y, 0);
                Assert.AreEqual(i, branch.island);
            }
            foreach (var road in map.roads)
            {
                surfaces.Add(road.surface);
                float minimumClearance = float.PositiveInfinity, worstGrade = 0;
                Vector3 closest = default;
                for (int j = 1; j < road.points.Length; j++)
                {
                    Vector3 d = road.points[j] - road.points[j - 1];
                    float run = Mathf.Sqrt(d.x * d.x + d.z * d.z);
                    if (run < .001f) Assert.Fail("Repeated station on road " + road.id);
                    worstGrade = Mathf.Max(worstGrade, Mathf.Abs(d.y) / run);
                    if ((j & 1) == 0) continue;
                    Vector3 mid = road.points[j], right = road.Right(road.station[j]);
                    for (int side = -1; side <= 1; side++)
                    {
                        // Five metres of trafficable surface, measured perpendicular to the road.
                        Vector3 p = mid + right * (side * 2.5f);
                        var site = map.Sample(p.x, p.z);
                        if (side == 0) biomes.Add(site.biome);
                        if (p.y - site.height < minimumClearance)
                        {
                            minimumClearance = p.y - site.height;
                            closest = p;
                        }
                    }
                }
                Assert.LessOrEqual(worstGrade, .12f, "Grade of road " + road.id);
                Assert.Greater(minimumClearance, 0, $"Terrain on road {road.id} near {closest:F3}");
            }
            CollectionAssert.AreEquivalent(new[] { "asphalt", "dirt", "track", "gravel" }, surfaces);
            CollectionAssert.AreEquivalent(new[] { "forest", "coast", "desert", "mountain", "snow" }, biomes);
        }

        [Test]
        public void RoadAndTerrainRegenerationIsIndependentOfVisitOrder()
        {
            var map = new Atlas(711);
            var changed = new Atlas(4819);
            float routeDifference = 0, heightDifference = 0;
            var ids = new HashSet<string>();
            var samples = new List<Vector3>();
            foreach (var mark in map.marks)
            {
                Assert.IsTrue(ids.Add(mark.id));
                Assert.IsNotEmpty(mark.name);
                Assert.IsNotEmpty(mark.description);
            }
            foreach (var road in map.roads)
            {
                var other = changed.roads[road.id];
                for (int i = 0; i < 101; i++)
                {
                    Vector3 p = road.At(road.length * i / 100f);
                    routeDifference = Mathf.Max(routeDifference, Vector3.Distance(p, other.At(other.length * i / 100f)));
                    p.x += 39.25f;
                    p.y = map.Height(p.x, p.z);
                    samples.Add(p);
                    heightDifference = Mathf.Max(heightDifference, Mathf.Abs(p.y - changed.Height(p.x, p.z)));
                }
            }
            Assert.Greater(routeDifference, 25, "New layout should move roads beyond their former corridor");
            Assert.Greater(heightDifference, 5, "New geography should alter relief");
            var replay = new Atlas(711);
            for (int i = samples.Count - 1; i >= 0; i--)
            {
                var p = samples[i];
                var site = replay.Sample(p.x, p.z);
                Assert.AreEqual(p.y, site.height);
                Assert.AreEqual(1f, site.coast + site.forest + site.desert + site.snow + site.alpine, .00001f);
            }
            for (int i = replay.roads.Count - 1; i >= 0; i--)
                CollectionAssert.AreEqual(map.roads[i].points, replay.roads[i].points);
            for (int i = 0; i < map.marks.Length; i++)
            {
                Assert.AreEqual(map.marks[i].id, replay.marks[i].id);
                Assert.AreEqual(map.marks[i].position, replay.marks[i].position);
                Assert.AreEqual(map.marks[i].name, replay.marks[i].name);
                Assert.AreNotEqual(map.marks[i].id, changed.marks[i].id);
            }
        }

        [Test]
        public void CumulativeTravelDoesNotDegradeRegionalPositionOrRecovery()
        {
            var map = new Atlas(1823);
            double travelled = 0;
            float maxError = 0;
            // The odometer can grow large. Scene coordinates must stay regional.
            for (int lap = 0; lap < 24; lap++)
            for (int i = 0; i < 4; i++)
            {
                var road = map.roads[i];
                for (float s = 17.125f; s < road.length - 15; s += 69.753f)
                {
                    double global = travelled + s;
                    var p = road.At((float)(global - travelled));
                    var n = map.Nearest(p.x, p.z);
                    var snap = map.roads[n.road].At(n.station);
                    maxError = Mathf.Max(maxError, Vector3.Distance(p, snap));
                }
                travelled += road.length;
            }
            Assert.Greater(travelled, 100000);
            Assert.Less(maxError, .001f, "Nearest road station round trip");
            // Fall back to the full index from well outside the road bucket window.
            var far = map.Nearest(0, 0);
            float best = float.PositiveInfinity;
            foreach (var road in map.roads)
                foreach (var v in road.points) best = Mathf.Min(best, new Vector2(v.x, v.z).magnitude);
            Assert.GreaterOrEqual(far.road, 0);
            Assert.That(far.distance, Is.InRange(best - 2.1f, best + .001f));
        }
    }
}
