using System.Collections.Generic;
using JungleDegree.IdleRecycling.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>
    /// The lot coming back to life (IR.4b, D6 item 3), on the scene as built: the ground is the dump's earth at the start and
    /// the park's grass at the end, area by area from each middle out; the park's pieces come with their areas and the pond
    /// only with the park; the dump's stumps and fence go; every area brings something back; nothing stands on the line.
    /// </summary>
    public sealed class TerrainRevivalTests
    {
        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        private static TerrainRevival Scene()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            var game = new SerializedObject(Object.FindAnyObjectByType<LineGame>());
            var scenery = (WorldScenery)game.FindProperty("scenery").objectReferenceValue;
            Assert.IsTrue(scenery.Show(0), "the Lixão's prefab loads"); // IR.5c: a world is a prefab, loaded on demand
            TerrainRevival revival = scenery.Set.Revival;
            Assert.IsNotNull(revival, "the game holds the revival");
            Assert.IsNull(revival.Validate(), "the revival");
            return revival;
        }

        [Test]
        public void TheGrassSpreadsFromTheMiddleAndThePiecesPopIn()
        {
            Assert.AreEqual(0f, TerrainRevival.Green(0f, 0f));
            Assert.AreEqual(1f, TerrainRevival.Green(1f, 1f), 1e-5f, "the rim is green when the area is clean");
            Assert.Greater(TerrainRevival.Green(0.3f, 0f), TerrainRevival.Green(0.3f, 0.5f), "the middle first");
            for (float s = 0f; s < 1f; s += 0.05f)
            {
                Assert.LessOrEqual(TerrainRevival.Green(s, 0.4f), TerrainRevival.Green(s + 0.05f, 0.4f) + 1e-6f, "only grows");
            }

            Assert.AreEqual(0f, TerrainRevival.Pop(0f));
            Assert.AreEqual(1f, TerrainRevival.Pop(1f), 1e-5f);
            Assert.Greater(TerrainRevival.Pop(0.7f), 1.1f, "a little jump past its size");
        }

        [Test]
        public void AnAreasPartyIsTwoSmallButterfliesThatLandOnItsCleanGrass()
        {
            // D15: a quiet party, two small butterflies that settle on the area (its flower beds), not a show over the dump.
            Assert.AreEqual(2, TerrainRevival.ButterfliesPerParty);
            Assert.LessOrEqual(PlayScene.Areas.Length * TerrainRevival.ButterfliesPerParty, TerrainRevival.MaxFlights, "every party at once fits the pool");
            Vector3[] perches = LotRevival.Perches(LotRevival.Blooms());
            TerrainRevival revival = Scene();
            for (int area = 0; area < PlayScene.Areas.Length; area++)
            {
                revival.Celebrate(area);
                for (int k = 0; k < TerrainRevival.ButterfliesPerParty; k++)
                {
                    Vector3 perch = perches[area * TerrainRevival.ButterfliesPerParty + k];
                    (int owner, float _) = LotRevival.Place(perch);
                    Assert.AreEqual(area, owner, "area " + area + " perch " + k + " is on its own grass");
                    Assert.Less(perch.z, -PlayScene.FieldEdge, "off the line");
                    Assert.IsFalse(LotRevival.InSmallPond(perch, 0f), "not on the water");
                    int slot = area * TerrainRevival.ButterfliesPerParty + k;
                    (Vector3 landed, float _, float size, float _) = revival.Flight(slot, TerrainRevival.FlySeconds + 1f);
                    Assert.Less(Vector3.Distance(landed, perch), 1e-4f, "it lands on its perch");
                    Assert.AreEqual(1f, size, 1e-4f, "resting at its size");
                    Assert.Less(landed.y, 0.3f, "down on the flowers");
                    (Vector3 high, float _, float _, float _) = revival.Flight(slot, TerrainRevival.FlySeconds * 0.5f);
                    Assert.Greater(high.y, 0.4f, "a short hop up first");
                    (Vector3 _, float _, float gone, float _) = revival.Flight(slot, TerrainRevival.FlightSeconds);
                    Assert.AreEqual(0f, gone, 1e-4f, "and fades out");
                }
            }

            Assert.AreEqual(PlayScene.Areas.Length * TerrainRevival.ButterfliesPerParty, revival.Flying);
            revival.Advance(TerrainRevival.FlightSeconds + 1f);
            Assert.AreEqual(0, revival.Flying, "all gone after the rest");
        }

        [Test]
        public void TheLotIsTheDumpAtTheStartAndTheParkAtTheEnd()
        {
            TerrainRevival revival = Scene();
            try
            {
                LotRevival.Ground ground = LotRevival.BuildGround();
                Vector3[] vertices = ground.Mesh.vertices;
                Object.DestroyImmediate(ground.Mesh);
                revival.SetCleaned(0f, false, false);
                CollectionAssert.AreEqual(ground.Dirty, revival.Ground.sharedMesh.colors32, "all earth at the start");
                for (int i = 0; i < revival.BloomCount; i++)
                {
                    Assert.AreEqual(revival.BloomAt(i).leaves ? 1f : 0f, revival.Size(i), "only the dump's props at the start");
                }

                revival.SetCleaned(1f, false, false);
                Color32[] colors = revival.Ground.sharedMesh.colors32;
                int waiting = 0;
                for (int i = 0; i < colors.Length; i++)
                {
                    float mask = TerrainRevival.ParkMask(vertices[i], PlayScene.VillainPosition, LotRevival.ParkReach, LotRevival.EdgeNoise);
                    if (mask <= 0f)
                    {
                        Assert.AreEqual(ground.Clean[i], colors[i], "clean: the park's grass");
                    }
                    else if (mask >= 1f)
                    {
                        Assert.AreEqual(ground.Dirty[i], colors[i], "where the villain still stands, earth");
                        waiting++;
                    }
                }

                Assert.Greater(waiting, 0, "the villain's place waits for the park");
                for (int i = 0; i < revival.BloomCount; i++)
                {
                    TerrainRevival.Bloom bloom = revival.BloomAt(i);
                    float expected = bloom.leaves ? 0f : bloom.area == TerrainRevival.ParkArea ? 0f : 1f;
                    Assert.AreEqual(expected, revival.Size(i), 1e-5f, "clean: the park's pieces, the dump's gone, the pond waits");
                }

                revival.SetCleaned(1f, true, false);
                CollectionAssert.AreEqual(ground.Clean, revival.Ground.sharedMesh.colors32, "the park: all grass");
                for (int i = 0; i < revival.BloomCount; i++)
                {
                    Assert.AreEqual(revival.BloomAt(i).leaves ? 0f : 1f, revival.Size(i), 1e-5f, "the park: every piece, the pond too");
                }

                revival.SetCleaned(0f, false, false);
                CollectionAssert.AreEqual(ground.Dirty, revival.Ground.sharedMesh.colors32, "a new terrain starts as the dump");
            }
            finally
            {
                revival.Release();
            }
        }

        [Test]
        public void AreasCleanOneAfterAnotherAndPiecesPopWhenTheGrassReachesThem()
        {
            TerrainRevival revival = Scene();
            try
            {
                int areas = PlayScene.Areas.Length;
                // Halfway through the first area: grass round its middle, earth past its patch's reach so far.
                revival.SetCleaned(0.5f / areas, false, true);
                LotRevival.Ground ground = LotRevival.BuildGround();
                Vector3[] vertices = ground.Mesh.vertices;
                Object.DestroyImmediate(ground.Mesh);
                Color32[] colors = revival.Ground.sharedMesh.colors32;
                int green = 0;
                for (int i = 0; i < colors.Length; i++)
                {
                    float order = LotRevival.Order(vertices[i], 0);
                    if (order < 0.3f)
                    {
                        Assert.AreEqual(ground.Clean[i], colors[i], "the first area's middle is grass");
                        green++;
                    }
                    else if (TerrainRevival.Start(order) >= 0.5f)
                    {
                        Assert.AreEqual(ground.Dirty[i], colors[i], "past the patch, earth");
                    }
                }

                Assert.Greater(green, 0);
                int popping = 0;
                for (int i = 0; i < revival.BloomCount; i++)
                {
                    TerrainRevival.Bloom bloom = revival.BloomAt(i);
                    if (bloom.area == 0 && !bloom.leaves && TerrainRevival.Start(bloom.order) < 0.5f)
                    {
                        Assert.AreEqual(0f, revival.Size(i), "animated: it starts to pop from nothing");
                        popping++;
                    }
                }

                Assert.Greater(popping, 0, "something comes as the first area is cleaned");
            }
            finally
            {
                revival.Release();
            }
        }

        [Test]
        public void EveryAreaBringsBackTreesBushesOrBenchesAndNothingStandsOnTheLine()
        {
            List<TerrainRevival.Bloom> blooms = LotRevival.Blooms();
            var big = new int[PlayScene.Areas.Length];
            var small = new int[PlayScene.Areas.Length];
            bool pond = false;
            foreach (TerrainRevival.Bloom bloom in blooms)
            {
                string model = LotRevival.Looks[bloom.look].model;
                if (!bloom.leaves)
                {
                    Assert.Less(bloom.position.z, PlayScene.FieldEdge, model + " stands on the field, behind the line");
                }

                pond |= model == "park_pond" && bloom.area == TerrainRevival.ParkArea;
                if (bloom.area < 0 || bloom.leaves)
                {
                    continue;
                }

                bool large = model.StartsWith("park_tree") || model.StartsWith("park_bush") || model == "park_bench" || model == "park_lamp";
                (large ? big : small)[bloom.area]++;
            }

            Assert.IsTrue(pond, "the pond comes with the park, where the villain stood");
            for (int area = 0; area < big.Length; area++)
            {
                Assert.GreaterOrEqual(big[area], 1, "area " + area + " brings back something big");
                // The small pond (D11) fills most of its area: there it stands for the tufts, next to a flower bed.
                int least = area == LotRevival.SmallPondArea ? 2 : 4;
                Assert.GreaterOrEqual(small[area], least, "area " + area + " brings back grass and flowers (" + small[area] + ")");
            }

            CollectionAssert.AreEqual(Positions(blooms), Positions(LotRevival.Blooms()), "the same lot on every build");
        }

        [Test]
        public void TreesAndLampsKeepOutOfTheBibopzisWalksAndNoWalkCrossesTheSmallPond()
        {
            var walks = new List<(Vector3 from, Vector3 to)>();
            foreach (TerrainAreas.Area area in PlayScene.Areas)
            {
                foreach (Vector3 drop in PlayScene.DropSpots)
                {
                    walks.Add((area.center, drop));
                }
            }

            foreach (Vector3 drop in PlayScene.DropSpots)
            {
                foreach (Vector3 heap in PlayScene.HeapSpots)
                {
                    walks.Add((drop, heap));
                }
            }

            foreach (TerrainRevival.Bloom bloom in LotRevival.Blooms())
            {
                string model = LotRevival.Looks[bloom.look].model;
                if (!model.StartsWith("park_tree") && model != "park_lamp")
                {
                    continue;
                }

                foreach ((Vector3 from, Vector3 to) in walks)
                {
                    Assert.GreaterOrEqual(FromWalk(bloom.position, from, to), LotRevival.WalkClearance, model + " hides a Bibopzi at work");
                }
            }

            // Once the small pond is there, no Bibopzi walks through it: the later areas' junk (anywhere in the area) and the heap.
            Vector3 pond = LotRevival.SmallPondPlace;
            Vector2 half = LotRevival.SmallPondHalfSize;
            var later = new List<(Vector3 from, Vector3 to)>();
            for (int area = LotRevival.SmallPondArea + 1; area < PlayScene.Areas.Length; area++)
            {
                TerrainAreas.Area at = PlayScene.Areas[area];
                for (int k = 0; k < 16; k++)
                {
                    float angle = k * Mathf.PI / 8f;
                    Vector3 junk = at.center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * at.radius;
                    foreach (Vector3 drop in PlayScene.DropSpots)
                    {
                        later.Add((junk, drop));
                    }
                }
            }

            foreach (Vector3 drop in PlayScene.DropSpots)
            {
                foreach (Vector3 heap in PlayScene.HeapSpots)
                {
                    later.Add((drop, heap));
                }
            }

            foreach ((Vector3 from, Vector3 to) in later)
            {
                for (int step = 0; step <= 40; step++)
                {
                    Vector3 at = Vector3.Lerp(from, to, step / 40f) - pond;
                    float inside = new Vector2(at.x / half.x, at.z / half.y).magnitude;
                    Assert.Greater(inside, 1f, "a Bibopzi would walk through the small pond");
                }
            }
        }

        private static float FromWalk(Vector3 point, Vector3 from, Vector3 to)
        {
            Vector3 way = to - from;
            way.y = 0f;
            Vector3 off = point - from;
            off.y = 0f;
            float t = Mathf.Clamp01(Vector3.Dot(off, way) / Mathf.Max(1e-6f, way.sqrMagnitude));
            Vector3 nearest = way * t - off;
            return new Vector2(nearest.x, nearest.z).magnitude;
        }

        private static List<Vector3> Positions(List<TerrainRevival.Bloom> blooms)
        {
            var list = new List<Vector3>();
            foreach (TerrainRevival.Bloom bloom in blooms)
            {
                list.Add(bloom.position);
            }

            return list;
        }
    }
}
