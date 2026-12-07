using JungleDegree.IdleRecycling.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The play of the U line (IR.4d, D5): the trip's walks, the throw into the funnel, the truck's cycle, the path.</summary>
    public sealed class LinePlayTests
    {
        [Test]
        public void TheCarryTakesLongerThanTheWalkOverTheSameGround()
        {
            const float Ratio = 1.6f;
            Assert.AreEqual(CrewMove.Walk, CrewTrip.Stage(0.01f, 0.07f, 0.08f, out _, Ratio));
            float walking = 1f - 0.07f - 0.08f;
            float walk = walking / (1f + Ratio);
            Assert.AreEqual(CrewMove.Walk, CrewTrip.Stage(walk - 0.001f, 0.07f, 0.08f, out _, Ratio));
            Assert.AreEqual(CrewMove.Pick, CrewTrip.Stage(walk + 0.001f, 0.07f, 0.08f, out _, Ratio));
            Assert.AreEqual(CrewMove.Carry, CrewTrip.Stage(walk + 0.07f + 0.001f, 0.07f, 0.08f, out float along, Ratio));
            Assert.AreEqual(0f, along, 0.01f);
            Assert.AreEqual(CrewMove.Drop, CrewTrip.Stage(0.95f, 0.07f, 0.08f, out _, Ratio));
            // The carry is Ratio times the walk out.
            Assert.AreEqual(Ratio * walk, walking - walk, 1e-5f);
        }

        [Test]
        public void AThrownLoadArcsFromTheHandsIntoTheMouth()
        {
            var hands = new Vector3(0f, 1f, 0f);
            var mouth = new Vector3(1f, 1.3f, 0f);
            Assert.IsTrue(CrewTrip.Thrown(hands, mouth, 0f, 0.6f, out Vector3 held));
            Assert.AreEqual(hands, held, "held up during the swing");
            float middle = (CrewTrip.ThrowLeaves + CrewTrip.ThrowLands) * 0.5f;
            Assert.IsTrue(CrewTrip.Thrown(hands, mouth, middle, 0.6f, out Vector3 top));
            Assert.AreEqual(1.15f + 0.6f, top.y, 1e-4f, "the arc's top is the height over the straight line");
            Assert.IsFalse(CrewTrip.Thrown(hands, mouth, CrewTrip.ThrowLands, 0.6f, out Vector3 landed), "landed: nothing to draw");
            Assert.AreEqual(mouth, landed);
        }

        [Test]
        public void TheTruckSellsItsLoadWhenItDrivesOffAndComesBack()
        {
            var root = new GameObject("Truck", typeof(TruckView));
            try
            {
                var body = new GameObject("truck").transform;
                body.SetParent(root.transform, false);
                var truck = root.GetComponent<TruckView>();
                var wiring = new SerializedObject(truck);
                wiring.FindProperty("body").objectReferenceValue = body;
                SetPoints(wiring.FindProperty("bedSlots"), new Vector3[2]);
                SetPoints(wiring.FindProperty("pileSlots"), new Vector3[3]);
                wiring.FindProperty("loadSeconds").floatValue = 5f;
                wiring.FindProperty("hopSeconds").floatValue = 0.3f;
                wiring.ApplyModifiedPropertiesWithoutUndo();
                truck.Clear();

                Assert.AreEqual(0d, truck.Run(30f), "an empty truck waits");
                Assert.IsTrue(truck.Parked);
                truck.Receive(40d, 1);
                Assert.AreEqual(0d, truck.Run(1f), "loading");
                truck.Receive(60d, 1);
                Assert.AreEqual(100d, truck.Run(0.1f), "a full bed drives off with what it carries");
                Assert.IsFalse(truck.Parked);

                truck.Receive(25d, 1);
                Assert.AreEqual(1, truck.Waiting, "bales wait on the table while it is away");
                double sold = 0d;
                for (int i = 0; i < 200 && !truck.Parked; i++)
                {
                    sold += truck.Run(0.1f);
                }

                Assert.IsTrue(truck.Parked, "back at the line");
                Assert.AreEqual(0d, sold);
                Assert.AreEqual(1, truck.Hopping, "the table's bale hops up first");
                Assert.AreEqual(0d, truck.Run(0.31f));
                Assert.AreEqual(1, truck.OnBed, "on the bed");
                Assert.AreEqual(0, truck.Waiting);
                Assert.AreEqual(25d, truck.Run(5.1f), "and is sold with this truck");
                truck.Receive(double.NaN, 1);
                truck.Receive(-1d, 1);
                Assert.AreEqual(0, truck.Waiting, "nothing taken from bad input");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ThePathRunsLeftToRightOnTopAndBackBelowToTheTruck()
        {
            var path = PlayScene.Path;
            Vector3 mouth = path[0].segment.Start;
            Assert.AreEqual(PlayScene.MachinePlaces[0].position.x, mouth.x, 1e-4f, "it starts in the funnel's mouth");
            Assert.AreEqual(PlayScene.UpperRow, mouth.z, 1e-4f);
            Vector3 end = path[path.Length - 1].segment.End;
            Assert.AreEqual(PlayScene.TruckRamp, end, "it ends at the truck");
            Assert.Greater(end.z, mouth.z + 1f, "the lower row is below the upper one");
            float furthest = float.MinValue;
            foreach ((var segment, int machine) in path)
            {
                Assert.LessOrEqual(machine, 2);
                furthest = Mathf.Max(furthest, PlayScene.ScreenRight * segment.End.x);
                Assert.Greater(segment.End.z, PlayScene.FieldEdge, "the line keeps off the field");
            }

            Assert.AreEqual(PlayScene.ScreenRight * PlayScene.CurveStart.x + PlayScene.CurveIn + PlayScene.CurveRadius, furthest, 1e-3f,
                "the U's far side, on the screen's right");
        }

        [Test]
        public void EachAreasTripMatchesItsDistanceAtTheCastsPace()
        {
            // IR.4e (T17): the economy's trip per area is the walk there and back at the cast's pace, from where the loads
            // are thrown in; the areas are cleaned nearest first, so the trips only grow.
            var tuning = new JungleDegree.IdleRecycling.Economy.LineTuning();
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ProjectSetup.ScenePath, UnityEditor.SceneManagement.OpenSceneMode.Single);
            float size = new SerializedObject(Object.FindAnyObjectByType<HelperCrew>()).FindProperty("figureSize").floatValue;
            Assert.AreEqual(PlayScene.Areas.Length, tuning.TripAreaCount, "one trip per area");
            Vector3 drop = Vector3.zero;
            foreach (Vector3 spot in PlayScene.DropSpots)
            {
                drop += spot / PlayScene.DropSpots.Length;
            }

            for (int area = 0; area < PlayScene.Areas.Length; area++)
            {
                float metres = Vector3.Distance(drop, PlayScene.Areas[area].center);
                Assert.AreEqual(CrewTrip.TripSeconds(metres, size), (float)tuning.TripSecondsOfArea(area), 0.3f, "area " + area);
                if (area > 0)
                {
                    Assert.Greater(tuning.TripSecondsOfArea(area), tuning.TripSecondsOfArea(area - 1), "nearest first");
                }
            }
        }

        [Test]
        public void TheTantrumAndTheJunkStayOnTheField()
        {
            foreach (Vector3 spot in PlayScene.LandingSpots)
            {
                Assert.Less(spot.z, PlayScene.FieldEdge, "D5: the tantrum reaches the field only");
            }

            foreach (TerrainAreas.Piece piece in PlayScene.Junk())
            {
                Assert.Less(piece.position.z, PlayScene.FieldEdge, "junk lies on the field");
            }
        }

        private static void SetPoints(SerializedProperty list, Vector3[] points)
        {
            list.arraySize = points.Length;
            for (int i = 0; i < points.Length; i++)
            {
                list.GetArrayElementAtIndex(i).vector3Value = points[i];
            }
        }
    }
}
