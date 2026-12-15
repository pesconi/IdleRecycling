using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;
using JungleDegree.IdleRecycling.Editor;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The pile of junk in layers (D26 C, IR.13): the layers divide the same cleaning, and the heap has enough to clean.</summary>
    public sealed class PileLayersTests
    {
        [Test]
        public void TheLayersDivideTheCleaningEqually()
        {
            Assert.AreEqual(0, PileLayers.Index(0d, 8));
            Assert.AreEqual(0, PileLayers.Index(0.124d, 8));
            Assert.AreEqual(1, PileLayers.Index(0.125d, 8));
            Assert.AreEqual(7, PileLayers.Index(1d, 8), "the last layer holds the end");
            Assert.AreEqual(0.5d, PileLayers.Within(0.0625d, 8), 1e-9);
            Assert.AreEqual(50, PileLayers.Percent(0.0625d, 8));
            Assert.AreEqual(0, PileLayers.Done(0.1d, 8));
            Assert.AreEqual(3, PileLayers.Done(0.4d, 8));
            Assert.AreEqual(8, PileLayers.Done(1d, 8));
            Assert.AreEqual(100, PileLayers.Percent(1d, 8));
        }

        [Test]
        public void BadFractionsAreClamped()
        {
            Assert.AreEqual(0, PileLayers.Index(double.NaN, 8));
            Assert.AreEqual(0, PileLayers.Index(-1d, 8));
            Assert.AreEqual(7, PileLayers.Index(5d, 8));
            Assert.AreEqual(0d, PileLayers.Within(-1d, 8), 1e-9);
        }

        [Test]
        public void EveryWorldHasItsLayersAndTheHeapHasPiecesForThem()
        {
            var tuning = new LineTuning();
            for (int world = 0; world < tuning.WorldCount; world++)
            {
                int layers = tuning.WorldLayers(world);
                Assert.That(layers, Is.InRange(1, PileLayers.MostLayers));
                Assert.GreaterOrEqual(PlayScene.PilePieces / layers, 30, "each layer takes a visible handful of pieces off");
            }

            var junk = PlayScene.Junk();
            Assert.AreEqual(PlayScene.PilePieces, junk.Count);
            float last = 0f;
            foreach (TerrainAreas.Piece piece in junk)
            {
                Assert.That(piece.rank, Is.InRange(0f, 1f));
                Assert.GreaterOrEqual(piece.rank, last, "the pieces come in the order they leave");
                last = piece.rank;
            }
        }
    }
}
