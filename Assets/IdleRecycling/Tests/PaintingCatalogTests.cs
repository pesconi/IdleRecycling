using System.Collections.Generic;
using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The album's paintings as data (IR.15b): 3 worlds in 3 lights, 8 pieces each, the layers a piece takes per world.</summary>
    public sealed class PaintingCatalogTests
    {
        [Test]
        public void NineDistinctPaintingsInOrderWorldThenLight()
        {
            Assert.AreEqual(9, PaintingCatalog.Count);
            var seeds = new HashSet<int>();
            var files = new HashSet<string>();
            var keys = new HashSet<string>();
            for (int index = 0; index < PaintingCatalog.Count; index++)
            {
                PaintingId id = PaintingCatalog.At(index);
                Assert.AreEqual(index, PaintingCatalog.Index(id.World, id.Light), "the index and the (world, light) agree");
                Assert.AreEqual(index / 3, id.World);
                Assert.AreEqual(index % 3, (int)id.Light);
                Assert.IsTrue(seeds.Add(id.Seed), "a seed of its own");
                Assert.IsTrue(files.Add(PaintingCatalog.Resource(id)), "a file of its own");
                Assert.IsTrue(keys.Add(PaintingCatalog.NameKey(id)), "a name of its own");
                Assert.AreEqual(id, PaintingCatalog.At(index), "the same painting every time");
            }
        }

        [Test]
        public void ThePathsAreUnderTheResourcesFolderWithoutExtension()
        {
            Assert.AreEqual("Paintings/Painting_Lixao_Morning", PaintingCatalog.Resource(PaintingCatalog.At(0)));
            Assert.AreEqual("Paintings/Painting_Praia_Dusk", PaintingCatalog.Resource(PaintingCatalog.At(4)));
            Assert.AreEqual("Paintings/Painting_FerroVelho_Night", PaintingCatalog.Resource(PaintingCatalog.At(8)));
            Assert.AreEqual(PaintingCatalog.At(3), PaintingCatalog.Cover(1), "the cover of a world is its morning");
        }

        [Test]
        public void TheHalfSizeImageHasItsOwnPathAndTheQualityPicksBetweenThem()
        {
            PaintingId id = PaintingCatalog.At(4);
            Assert.AreEqual("Paintings/Painting_Praia_Dusk_Small", PaintingCatalog.SmallResource(id));
            Assert.AreEqual(PaintingCatalog.Resource(id), PaintingCatalog.Resource(id, false));
            Assert.AreEqual(PaintingCatalog.SmallResource(id), PaintingCatalog.Resource(id, true));
            var names = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < PaintingCatalog.Count; i++)
            {
                Assert.IsTrue(names.Add(PaintingCatalog.Resource(PaintingCatalog.At(i))));
                Assert.IsTrue(names.Add(PaintingCatalog.SmallResource(PaintingCatalog.At(i))), "a file of its own");
            }
        }

        [Test]
        public void IndexesOutsideTheListAreRefused()
        {
            Assert.AreEqual(-1, PaintingCatalog.Index(-1, PaintingLight.Morning));
            Assert.AreEqual(-1, PaintingCatalog.Index(3, PaintingLight.Morning));
            Assert.AreEqual(-1, PaintingCatalog.Index(0, (PaintingLight)3));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => PaintingCatalog.At(-1));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => PaintingCatalog.At(PaintingCatalog.Count));
        }

        [Test]
        public void EveryPaintingHasItsNameInBothLanguages()
        {
            var set = GameTexts.Load();
            foreach (string language in new[] { "pt", "en" })
            {
                Assert.IsTrue(set.Use(language), language);
                for (int index = 0; index < PaintingCatalog.Count; index++)
                {
                    string key = PaintingCatalog.NameKey(PaintingCatalog.At(index));
                    Assert.IsTrue(set.TryId(key, out int id), key);
                    Assert.IsNotEmpty(set.Get(id), key + " in " + language);
                }
            }
        }

        [Test]
        public void ThePiecesTakeTheLayersOfTheWorldAndTheTuningSaysSo()
        {
            var tuning = new LineTuning();
            Assert.AreEqual(1, tuning.PaintingLayersPerPiece(0));
            Assert.AreEqual(2, tuning.PaintingLayersPerPiece(1));
            Assert.AreEqual(3, tuning.PaintingLayersPerPiece(2));
            for (int world = 0; world < PaintingCatalog.Worlds; world++)
            {
                Assert.AreEqual(tuning.WorldLayers(world), PaintingCatalog.PiecesPerPainting * tuning.PaintingLayersPerPiece(world),
                    "the pieces of a painting are the layers of the world");
            }

            Assert.IsTrue(tuning.IsValid(out string problem), problem);
        }
    }
}
