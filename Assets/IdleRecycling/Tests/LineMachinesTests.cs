using System.Collections.Generic;
using JungleDegree.IdleRecycling.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>
    /// The living machines (IR.4f, D6 item 2): the pieces move with what the line holds, on the scene as built — the crusher's
    /// rollers turn only with junk in it, the press's plate rests on the block in it and never cuts into it, the funnel coughs
    /// as items leave it, the cleats run along the shown belt — and the bales hop between the table and the truck's bed
    /// keeping what they are worth.
    /// </summary>
    public sealed class LineMachinesTests
    {
        private const float Step = 1f / 30f;

        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        private static (LineFlow flow, LineMachines machines) Scene()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            var game = new SerializedObject(Object.FindAnyObjectByType<LineGame>());
            var flow = (LineFlow)game.FindProperty("flow").objectReferenceValue;
            var machines = (LineMachines)game.FindProperty("machines").objectReferenceValue;
            Assert.IsNull(machines.Validate(), "the machines");
            for (int machine = 0; machine < LineMachines.Count; machine++)
            {
                machines.SetTier(machine, 0);
            }

            machines.Clear();
            flow.Clear();
            return (flow, machines);
        }

        [Test]
        public void ThePiecesMoveWithWhatTheLineHolds()
        {
            (LineFlow flow, LineMachines machines) = Scene();
            Transform plate = machines.transform.Find(StageModels.PressModels[0] + "/" + StageModels.PlateModels[0]);
            Transform screw = machines.transform.Find(StageModels.PressModels[0] + "/" + StageModels.RamModels[0]);
            Vector3 plateAtRest = plate.localPosition;
            Quaternion screwAtRest = screw.localRotation;

            // An empty line: nothing turns, the plate rests up, nothing coughs.
            for (int i = 0; i < 30; i++)
            {
                flow.Run(Step, 3d, 1f);
                machines.Run(Step, flow, 1f);
                Assert.IsFalse(machines.Coughed);
            }

            Assert.AreEqual(0f, machines.RollRate, "rollers still without junk");
            Assert.AreEqual(PlayScene.PlateRest, machines.Plate, 1e-5f, "the plate at rest");

            // Junk in: everything moves in the line's rhythm.
            flow.Feed(12d, 100d);
            int coughs = 0;
            long left = flow.PastFunnel;
            bool turned = false, pressed = false;
            float inCrusherFor = 0f;
            for (int i = 0; i < 30 * 40; i++)
            {
                flow.Run(Step, 3d, 1f);
                machines.Run(Step, flow, 1f);
                coughs += machines.Coughed ? 1 : 0;
                inCrusherFor = flow.InCrusher > 0 ? inCrusherFor + Step : 0f;
                if (inCrusherFor > 0.5f)
                {
                    Assert.Greater(machines.RollRate, 0f, "the rollers turn while there is junk in the crusher");
                    turned = true;
                }

                if (!float.IsNegativeInfinity(flow.PressTop))
                {
                    Assert.GreaterOrEqual(machines.Plate, flow.PressTop + PlayScene.PlateOverBlock - 1e-4f, "the plate never cuts into the block");
                    if (machines.Plate < PlayScene.PlateRest - 0.25f)
                    {
                        pressed = true;
                        Assert.Less(plate.localPosition.y, plateAtRest.y - 0.25f, "the plate's model goes down with the stroke");
                        Assert.AreNotEqual(screwAtRest, screw.localRotation, "the screw turns as it goes down");
                    }
                }
            }

            Assert.IsTrue(turned, "the crusher worked");
            Assert.IsTrue(pressed, "the plate came down onto a block");
            long out_ = flow.PastFunnel - left;
            Assert.Greater(coughs, 0, "the funnel coughed the junk out");
            Assert.LessOrEqual(coughs, out_, "at most a cough an item");

            // Empty again: the rollers run down, the plate goes back up.
            for (int i = 0; i < 30 * 3; i++)
            {
                flow.Run(Step, 3d, 1f);
                machines.Run(Step, flow, 1f);
            }

            Assert.AreEqual(0, flow.Count, "the line emptied");
            Assert.AreEqual(0f, machines.RollRate, "rollers stopped");
            Assert.AreEqual(PlayScene.PlateRest, machines.Plate, 1e-5f, "the plate back up");
            Assert.AreEqual(plateAtRest, plate.localPosition, "its model too");
        }

        [Test]
        public void EveryPressModelsPlateAndRamGoDownWithTheStroke()
        {
            (LineFlow flow, LineMachines machines) = Scene();
            for (int tier = 0; tier < StageModels.PressModels.Length; tier++)
            {
                machines.SetTier(LineMachines.Press, tier);
                flow.Clear();
                machines.Clear();
                Assert.AreEqual(tier, machines.Shown(LineMachines.Press));
                Transform group = machines.transform.Find(StageModels.PressModels[tier]);
                Assert.IsTrue(group.gameObject.activeSelf, StageModels.PressModels[tier]);
                Transform plate = group.Find(StageModels.PlateModels[tier]);
                Transform ram = group.Find(StageModels.RamModels[tier]);
                float plateAtRest = plate.localPosition.y;
                float ramAtRest = ram.localPosition.y;
                float deepest = 0f;
                flow.Feed(12d, 100d);
                for (int i = 0; i < 30 * 40; i++)
                {
                    flow.Run(Step, 3d, 1f);
                    machines.Run(Step, flow, 1f);
                    deepest = Mathf.Max(deepest, plateAtRest - plate.localPosition.y);
                    Assert.AreEqual(plateAtRest - plate.localPosition.y, ramAtRest - ram.localPosition.y, 1e-5f, "the ram rides on the plate");
                }

                Assert.Greater(deepest, 0.25f, StageModels.PressModels[tier] + ": pressed");
            }
        }

        [Test]
        public void TheTruckAndTheBalesChangeWithThePress()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            TruckView truck = Object.FindAnyObjectByType<TruckView>();
            Assert.IsNull(truck.Validate(), "the truck");
            Transform body = truck.transform.Find(PlayScene.TruckBodyName);
            for (int tier = 0; tier < StageModels.TruckModels.Length; tier++)
            {
                Assert.AreEqual(tier > 0, truck.SetTier(tier), "a new truck after the first");
                Assert.AreEqual(tier, truck.Tier);
                for (int i = 0; i < StageModels.TruckModels.Length; i++)
                {
                    Assert.AreEqual(i == tier, body.Find(StageModels.TruckModels[i]).gameObject.activeSelf, StageModels.TruckModels[i]);
                }
            }

            Assert.IsFalse(truck.SetTier(StageModels.TruckModels.Length), "a tier past the last shows the last");
        }

        [Test]
        public void TheCleatsRunAlongTheShownBeltOnly()
        {
            (LineFlow flow, LineMachines machines) = Scene();
            List<LineMachines.Track> tracks = PlayScene.CleatTracks();
            for (int tier = 0; tier < PlayScene.TierK.Length; tier++)
            {
                machines.SetTier(LineMachines.Belt, tier);
                int expected = 0;
                foreach (LineMachines.Track track in tracks)
                {
                    if (track.model == tier)
                    {
                        float length = 0f;
                        for (int i = 1; i < track.points.Length; i++)
                        {
                            length += Vector3.Distance(track.points[i - 1], track.points[i]);
                        }

                        expected += Mathf.FloorToInt(length / track.spacing);
                    }
                }

                machines.Frame(null);
                Assert.That(machines.CleatsDrawn, Is.InRange(expected - 2, expected + 2), "model " + tier);
                Assert.Greater(machines.CleatsDrawn, 10, "model " + tier);
            }

            // They run with the belt: the phase moves on.
            machines.SetTier(LineMachines.Belt, 0);
            Assert.IsTrue(tracks[0].points[0].x > tracks[0].points[1].x, "the straight belt runs towards the crusher (-x)");
            Vector3 start = tracks[1].points[0];
            Assert.AreEqual(new Vector2(PlayScene.CurveStart.x, PlayScene.CurveStart.z), new Vector2(start.x, start.z), "the U's cleats start beside the crusher");
            Vector3 end = tracks[1].points[tracks[1].points.Length - 1];
            Assert.AreEqual(PlayScene.CurveEndHeight + 0.006f, end.y, 1e-4f, "and climb over the press");
        }

        [Test]
        public void TheCrushersRollersAreItsPairsTurningTowardsEachOther()
        {
            for (int tier = 0; tier < PlayScene.TierK.Length; tier++)
            {
                List<(Vector3 pivot, float turn)> rollers = PlayScene.RollerPivots(tier);
                Assert.AreEqual(tier == 3 ? 4 : 2, rollers.Count, "a pair, two on the last model");
                float sum = 0f;
                foreach ((Vector3 pivot, float turn) in rollers)
                {
                    // Positive about +z takes the top towards -x: the roller at +x turns that way, towards the other.
                    Assert.AreEqual(Mathf.Sign(pivot.x), turn);
                    sum += turn;
                }

                Assert.AreEqual(0f, sum, "each pair turns both ways");
            }
        }

        [Test]
        public void TheTableSitsBetweenThePressAndTheTruckAndFillsInLayers()
        {
            Vector3[] slots = PlayScene.TableSlots();
            Assert.AreEqual(8, slots.Length, "two by two by two");
            for (int i = 0; i < 4; i++)
            {
                Assert.Less(slots[i].y, slots[i + 4].y, "the bottom layer first");
                Assert.AreEqual(slots[i].x, slots[i + 4].x, 1e-5f);
                Assert.AreEqual(slots[i].z, slots[i + 4].z, 1e-5f);
            }

            const float Half = 0.4f; // stage_models.py TABLE_HALF
            Vector3 table = PlayScene.TablePlace;
            float pressRight = PlayScene.PressPlace.x + 0.48f * PlayScene.LineScale;
            float truckTail = PlayScene.TruckParked - 1.07f;
            Assert.Greater(table.x - Half, pressRight - 0.05f, "beside the press");
            Assert.Less(table.x + Half, truckTail + 0.05f, "short of the truck's tail");
            Assert.Less(table.z + Half, PlayScene.TruckRow - 0.25f, "behind the truck: never lower than its wheels on the screen");
            Assert.Less(table.z + Half, PlayScene.TruckRamp.z - 0.2f, "behind the end of the line");
            float beltSide = PlayScene.UpperRow + 0.29f * PlayScene.TierK[3] / 1.5f + 0.05f;
            Assert.Greater(table.z - Half, beltSide, "clear of the upper belt's widest model");
        }

        [Test]
        public void TheTruckKeepsUpWithTheLineSoNoBaleVanishes()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            TruckView truck = Object.FindAnyObjectByType<TruckView>();
            Assert.IsNull(truck.Validate(), "the truck");
            truck.Clear();

            // The most bales the line shows: one every 1/ScreenItemsPerSecond seconds, for a few minutes.
            float gap = 1f / PlayScene.ScreenItemsPerSecond, next = 0f, clock = 0f;
            int most = 0;
            double sent = 0d, sold = 0d;
            for (int i = 0; i < 30 * 240; i++)
            {
                clock += Step;
                if (clock >= next)
                {
                    next += gap;
                    truck.Receive(1d, 1);
                    sent += 1d;
                }

                sold += truck.Run(Step);
                most = Mathf.Max(most, truck.Waiting);
            }

            Assert.Less(most, truck.TableSize, "the table never fills: no bale vanishes at the end of the line");
            Assert.Greater(sold, sent * 0.9d, "and they are sold as they come");
        }

        [Test]
        public void BalesHopFromTheTableOneByOneWithTheirShare()
        {
            var root = new GameObject("Truck", typeof(TruckView));
            try
            {
                var body = new GameObject("truck").transform;
                body.SetParent(root.transform, false);
                var truck = root.GetComponent<TruckView>();
                var wiring = new SerializedObject(truck);
                wiring.FindProperty("body").objectReferenceValue = body;
                wiring.FindProperty("bedSlots").arraySize = 3;
                wiring.FindProperty("pileSlots").arraySize = 8;
                wiring.FindProperty("loadSeconds").floatValue = 5f;
                wiring.FindProperty("hopSeconds").floatValue = 0.25f;
                wiring.ApplyModifiedPropertiesWithoutUndo();
                truck.Clear();

                truck.Receive(10d, 1);
                truck.Receive(10d, 1);
                truck.Receive(10d, 1);
                Assert.AreEqual(30d, truck.Run(0.1f), "a full bed drives off");
                for (int i = 0; i < 5; i++)
                {
                    truck.Receive(20d, 1);
                }

                Assert.AreEqual(5, truck.Waiting, "five on the table");
                for (int i = 0; i < 200 && !truck.Parked; i++)
                {
                    truck.Run(0.1f);
                }

                Assert.AreEqual(3, truck.Hopping, "as many hop as the bed takes");
                truck.Run(0.26f);
                Assert.AreEqual(1, truck.OnBed, "one at a time");
                Assert.AreEqual(4, truck.Waiting);
                double sold = 0d;
                for (int i = 0; i < 20; i++)
                {
                    sold += truck.Run(0.26f);
                }

                Assert.AreEqual(60d, sold, 1e-9, "three bales of 20 went with the full bed");
                Assert.AreEqual(2, truck.Waiting, "two wait for the next truck");
                for (int i = 0; i < 400 && sold < 99.9d; i++)
                {
                    sold += truck.Run(0.1f);
                }

                Assert.AreEqual(100d, sold, 1e-9, "and they keep their worth");
                Assert.AreEqual(0, truck.Waiting);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
