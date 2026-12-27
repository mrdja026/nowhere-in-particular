#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PhaseTwo.QA
{
    public class ArchipelagoRuns
    {
        Lab lab;

        IEnumerator Open()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/Archipelago.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            lab = Object.FindFirstObjectByType<Lab>();
            Assert.IsTrue(lab && lab.IsAtlas && lab.IsIsland && lab.cockpit);
            Assert.AreEqual(4, lab.car.GetComponentsInChildren<WheelCollider>().Count(w => w.enabled));
            lab.DevBusy = true;
            lab.handbrake = true;
            Physics.SyncTransforms();
        }

        Lab.DevState Run(string command)
        {
            var r = lab.DevCommand(command);
            Assert.IsTrue(r.ok, command + " " + r.diagnostic);
            return r.result;
        }

        [UnityTest]
        public IEnumerator CollisionDeckSpansAllIslandsEvenBeyondTerrainWindow()
        {
            yield return Open();
            Assert.That(lab.chunks, Is.InRange(1, 100));
            foreach (var road in lab.atlas.roads)
            {
                for (float s = .37f; s < road.length; s += 7.65f)
                {
                    var tangent = road.Right(s);
                    for (int side = -1; side <= 1; side++)
                    {
                        var pos = road.At(s) + tangent * (side * 2.5f);
                        if (!Physics.Raycast(pos + Vector3.up * 1.2f, Vector3.down, out var hit, 1.28f, 1)
                            || Mathf.Abs(hit.point.y - pos.y) > .075f || hit.normal.y < .97f)
                            Assert.Fail($"Deck R{road.id} at {s:F2}, offset {side * 2.5f}, point {pos:F3}, hit {hit.point:F3}");
                        if (Physics.Raycast(pos + Vector3.up * .12f, Vector3.up, 3.88f, 1))
                            Assert.Fail($"Overhead obstacle R{road.id} at {s:F2}, point {pos:F3}");
                    }
                }
            }
            var site = Run("route 5 728");
            Assert.AreEqual(5, site.road);
            Run("roll");
            Assert.Less(lab.car.up.y, -.8f);
            Run("recover");
            Assert.Greater(lab.car.up.y, .8f);
            for (int i = 0; i < 20; i++) yield return new WaitForFixedUpdate();
            Assert.GreaterOrEqual(lab.contacts, 3);
            Assert.AreEqual(0, lab.Rescues);
            Assert.IsFalse(lab.DevCommand("route 8 90").ok);
            Assert.IsFalse(lab.DevCommand("route 5 "+(Mathf.CeilToInt(lab.atlas.roads[5].length)+1)).ok);
            Assert.IsFalse(lab.DevCommand("tile 123 23 load").ok);
        }

        [UnityTest]
        public IEnumerator CalibratedGpsUsesPhysicalControlsAtThreeSeatAndWheelPositions()
        {
            yield return Open();
            CollectionAssert.IsSubsetOf(new[] { "scale", "north", "places", "locker", "beam", "gear", "brake",
                "door", "lights", "radio", "wipers", "ignition", "manual", "lock", "horn" }, lab.ControlIds.ToArray());
            var origin = new Vector2(160, 100);
            foreach (var road in lab.atlas.roads)
            {
                var p = road.At(road.length * .5f);
                var overview = origin + new Vector2(p.x, p.z) / 32;
                Assert.Less(Vector2.Distance(overview, lab.ChartPixel(p)), .01f);
            }
            float saved = Time.captureDeltaTime;
            try
            {
                Time.captureDeltaTime = .04f;
                Run("gps map");
                yield return new WaitForSeconds(.6f);
                Assert.IsTrue(lab.ChartFocus);
                Assert.Less(lab.cam.fieldOfView, lab.seatFov * .75f, "Map inspection did not zoom");
                Run("gps drive");
                var steer = typeof(Lab).GetField("steer", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(steer);
                var presets = new[] { "seat 33 154 0 48", "seat 52 164 11 65", "seat 69 171 27 88" };
                var keys = new[] { "scale", "north", "places" };
                for (int i = 0; i < presets.Length; i++)
                {
                    Run(presets[i]);
                    steer.SetValue(lab, (i - 1) * 22f);
                    yield return null;
                    foreach (var id in lab.ControlIds)
                    {
                        lab.AimIsland(id);
                        Assert.AreEqual(id, lab.PickControl(lab.ProjectButton(id)), id + " " + presets[i]);
                    }
                    var key = keys[i];
                    lab.AimIsland(key);
                    int count = lab.ContactCount;
                    lab.RequestCab(key);
                    Assert.AreEqual(count, lab.ContactCount);
                    Assert.IsTrue(lab.Operating);
                    for (int j = 0; j < 36 && lab.Operating; j++) yield return null;
                    Assert.IsFalse(lab.Operating);
                    Assert.AreEqual(count + 1, lab.ContactCount);
                    Assert.AreEqual(key, lab.LastContact);
                }
                StringAssert.Contains("heading", lab.ChartInfo());
                Assert.Less(Vector2.Distance(lab.ChartPixel(lab.car.position), origin), .5f);
                var offset = lab.ChartPixel(lab.car.position + lab.car.forward * 60) - origin;
                Assert.Less(Mathf.Abs(offset.x), .5f);
                Assert.That(offset.y, Is.EqualTo(10f).Within(.5f));
            }
            finally { Time.captureDeltaTime = saved; }
        }

        [UnityTest]
        public IEnumerator OnlyAnUnobstructedLookRevealsAPlaceAndTheNextJourneyClearsIt()
        {
            yield return Open();
            var before = Run("inspect");
            foreach (var m in lab.atlas.marks) StringAssert.DoesNotContain(m.name, before.gps);
            Assert.IsFalse(lab.discovered.Any(x => x));
            Run("site cabin");
            var mark = lab.atlas.marks[0];
            var eye = mark.position + mark.forward * 17 + Vector3.up * 1.65f;
            var target = mark.position + Vector3.up * 3;
            Run("mode free");
            lab.cam.transform.position = eye;
            lab.cam.transform.LookAt(target);
            yield return new WaitForSeconds(.65f);
            Assert.IsFalse(lab.discovered[0], "Free camera revealed a place");
            var screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                screen.transform.position = Vector3.Lerp(eye, target, .25f);
                screen.transform.localScale = Vector3.one * 2;
                Physics.SyncTransforms();
                Run("mode walk");
                lab.player = eye;
                var yaw = typeof(Lab).GetField("yaw", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(yaw);
                yaw.SetValue(lab, Quaternion.LookRotation(target - eye).eulerAngles.y);
                yield return new WaitForSeconds(.65f);
                Assert.IsFalse(lab.discovered[0], "Solid obstruction revealed a place");
                screen.SetActive(false);
                Physics.SyncTransforms();
                yield return null;
                Assert.IsFalse(lab.discovered[0], "One frame revealed a place");
                yield return new WaitForSeconds(.8f);
                Assert.IsTrue(lab.discovered[0], "Visible lodge remained hidden");
            }
            finally { Object.Destroy(screen); }

            StringAssert.Contains(mark.name, Run("inspect").gps);
            int loads = lab.Loads, evictions = lab.Evictions;
            int key = Lab.TileKey(eye);
            foreach (int island in new[] { 2, 1, 3, 2 })
            {
                Run("island " + island);
                yield return null;
                Assert.That(lab.chunks, Is.InRange(1, 100));
                Assert.LessOrEqual(lab.Pending, 100);
            }
            Assert.IsNull(GameObject.Find("Bank " + key), "Old local terrain still present");
            Assert.Greater(lab.Evictions, evictions);
            Assert.Greater(lab.Loads, loads);
            Run("site cabin");
            yield return null;
            Assert.IsNotNull(GameObject.Find("Bank " + key));
            Assert.AreEqual(before.journey, lab.InspectDev().journey);
            StringAssert.Contains(mark.name, lab.ChartInfo());
            Run("fuel 7");
            Run("damage 29");
            Run("weather rain");
            var fresh = Run("regenerate");
            Assert.AreEqual(before.seed, fresh.seed);
            Assert.AreNotEqual(before.journey, fresh.journey);
            Assert.IsFalse(lab.discovered.Any(x => x));
            StringAssert.DoesNotContain(mark.name, fresh.gps);
            Assert.AreEqual(mark.position, lab.atlas.marks[0].position);
            Assert.AreEqual(100, fresh.fuel);
            Assert.AreEqual(0, fresh.damage);
            Assert.AreEqual("clear", fresh.weather);
        }
    }
}
#endif
