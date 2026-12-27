#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PhaseOne.QA
{
    // UnityTest resumes before LateUpdate. Sample both poses together after camera follow,
    // even while suspension is settling during the first fixed steps.
    [DefaultExecutionOrder(500)]
    public class EyeProbe : MonoBehaviour
    {
        public Lab lab;
        public Vector3 eye;
        void LateUpdate()
        {
            if (lab && lab.car && lab.cam)
                eye = lab.car.InverseTransformPoint(lab.cam.transform.position);
        }
    }

    public class ForestChecks
    {
        Lab lab;

        IEnumerator Open()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/ForestIsland.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            lab = Object.FindFirstObjectByType<Lab>();
            Assert.IsTrue(lab && lab.IsIsland);
            Assert.IsTrue(lab.cockpit && lab.ignition && lab.cam.isActiveAndEnabled);
            Assert.That(lab.fuel, Is.GreaterThan(99.9f));
            lab.DevBusy = true; // Ignore physical keyboard and mouse while replaying.
            Physics.SyncTransforms();
        }

        Lab.DevState Run(string command)
        {
            var reply = lab.DevCommand(command);
            Assert.IsTrue(reply.ok, command + " " + reply.diagnostic);
            return reply.result;
        }

        [UnityTest]
        public IEnumerator SeatLimitsPreservePickingAndTimedGloveContact()
        {
            yield return Open();
            var hands = lab.car.GetComponentInChildren<IslandHands>();
            Assert.IsTrue(hands && hands.left && hands.right && hands.left != hands.right);
            var glove = hands.GetComponentsInChildren<MeshFilter>().Single(g => g.sharedMesh == hands.right);
            var required = new[] { "ignition", "lights", "wipers", "radio", "brake", "lock",
                                    "manual", "gear", "horn", "door" };
            CollectionAssert.IsSubsetOf(required, lab.ControlIds.ToArray());
            var probe = lab.gameObject.AddComponent<EyeProbe>();
            probe.lab = lab;
            var before = lab.SeatEye;
            Assert.IsFalse(lab.DevCommand("seat 70 160 11 65").ok);
            Assert.AreEqual(before, lab.SeatEye);
            float clock = Time.captureDeltaTime;
            try
            {
                Time.captureDeltaTime = .04f;
                foreach (bool near in new[] { true, false })
                {
                    lab.SetMode("drive");
                    Run(near ? "seat 33 154 0 48" : "seat 69 171 27 88");
                    yield return null;
                    var eye = probe.eye;
                    Assert.That(eye.z, Is.EqualTo(near ? -.33f : -.69f).Within(.005f));
                    Assert.That(eye.y, Is.EqualTo(near ? 1.54f : 1.71f).Within(.005f));
                    Assert.That(lab.cam.fieldOfView, Is.EqualTo(near ? 48f : 88f).Within(.01f));
                    foreach (string id in required)
                    {
                        lab.AimIsland(id);
                        var center = new Vector2(Screen.width, Screen.height) * .5f;
                        Assert.AreEqual(id, lab.PickControl(center), "Pointing at " + id);
                    }
                    lab.AimIsland("lights");
                    Vector3 resting = glove.transform.localPosition;
                    int count = lab.ContactCount;
                    bool on = lab.lights;
                    lab.RequestCab(lab.PickControl(lab.ProjectButton("lights")));
                    lab.RequestCab("ignition"); // A second click must not hijack an active reach.
                    Assert.IsTrue(lab.Operating);
                    Assert.AreEqual(on, lab.lights);
                    float excursion = 0;
                    for (int i = 0; i < 35 && lab.Operating; i++)
                    {
                        yield return null;
                        excursion = Mathf.Max(excursion, Vector3.Distance(resting, glove.transform.localPosition));
                    }
                    Assert.IsFalse(lab.Operating);
                    Assert.AreEqual(count + 1, lab.ContactCount);
                    Assert.AreEqual("lights", lab.LastContact);
                    Assert.AreEqual(!on, lab.lights);
                    Assert.IsTrue(lab.ignition);
                    Assert.Greater(excursion, .08f, "Glove never left its grip");
                    Assert.Less(Vector3.Distance(resting, glove.transform.localPosition), .005f);
                }
            }
            finally { Time.captureDeltaTime = clock; }
        }

        [UnityTest]
        public IEnumerator DriveOnWheelsThenCheckRainAndSnowGrip()
        {
            yield return Open();
            Assert.AreEqual(4, lab.car.GetComponentsInChildren<WheelCollider>().Count(c => c.enabled));
            float start = lab.car.position.z;
            lab.AutoTarget = 9;
            lab.AutoDriving = true;
            try
            {
                int rolling = 0;
                for (int tick = 0; tick < 100; tick++)
                {
                    yield return new WaitForFixedUpdate();
                    if (lab.contacts >= 3 && lab.speed > 1) rolling++;
                }
                Assert.Greater(rolling, 25);
                Assert.Greater(lab.car.position.z, start + 3);
                Assert.IsFalse(lab.crashed);
            }
            finally { lab.AutoDriving = false; }
            lab.handbrake = true;
            float dry = lab.traction;
            Run("weather rain");
            Run("rate 30");
            for (int i = 0; i < 150 && lab.wet < .07f; i++) yield return null;
            yield return new WaitForFixedUpdate();
            Assert.Greater(lab.wet, 0);
            Assert.Less(lab.traction, dry);
            Run("weather snow");
            for (int i = 0; i < 150 && lab.snow < .04f; i++) yield return null;
            Assert.Greater(lab.snow, 0);
            float winter = lab.snow;
            Run("weather clear");
            Run("temp 25");
            for (int i = 0; i < 150 && lab.snow >= winter; i++) yield return null;
            Assert.Less(lab.snow, winter);
        }

        [UnityTest]
        public IEnumerator WalkThroughLodgeOpeningButNotWallAndRaiseCamera()
        {
            yield return Open();
            Run("site cabin");
            Run("mode walk");
            Physics.SyncTransforms();
            var hut = lab.IslandSite("hut");
            // Supply fixed steps to the actual movement gate without synthetic input devices.
            var gate = typeof(Lab).GetMethod("WalkClear", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(gate);
            var step = Vector3.right * .08f;
            bool Clear() => (bool)gate.Invoke(lab, new object[] { step });
            lab.player = hut + new Vector3(-2.89f, 1.65f, .77f);
            bool blocked = false;
            for (int i = 0; i < 8; i++)
            {
                if (!Clear()) { blocked = true; break; }
                lab.player += step;
            }
            Assert.IsTrue(blocked, "A solid jamb accepted a capsule");
            lab.player = hut + new Vector3(-5, 1.65f, 0);
            for (int i = 0; i < 58; i++)
            {
                Assert.IsTrue(Clear(), "Doorway blocked at " + (lab.player - hut).ToString("F3"));
                var next = lab.player + step;
                Assert.IsTrue(Physics.Raycast(next + Vector3.up * .16f, Vector3.down, out var floor, 4, 1));
                lab.player = floor.point + Vector3.up * 1.65f;
            }
            Assert.Greater(lab.player.x, hut.x - .5f);
            Run("tool camera");
            Run("focus 38");
            Run("zoom 32");
            yield return null;
            var state = Run("inspect");
            Assert.AreEqual("walk", state.mode);
            Assert.AreEqual("camera", state.tool);
            Assert.AreEqual(38, state.focusMetres);
            Assert.That(state.fov, Is.EqualTo(32).Within(.01f));
            Assert.Less(Vector3.Distance(lab.player, state.camera), .01f);
            Assert.IsFalse(lab.car.GetComponentInChildren<IslandHands>(true).gameObject.activeInHierarchy);
        }
    }
}
#endif
