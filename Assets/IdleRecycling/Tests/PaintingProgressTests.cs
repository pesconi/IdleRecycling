using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The pieces of the album's paintings and their save (IR.15c).</summary>
    public sealed class PaintingProgressTests
    {
        [Test]
        public void PiecesComeFromLayersDividedByTheLayersAPieceTakes()
        {
            Assert.AreEqual(0, PaintingProgress.PiecesFor(0, 1));
            Assert.AreEqual(3, PaintingProgress.PiecesFor(3, 1));
            Assert.AreEqual(1, PaintingProgress.PiecesFor(2, 2));
            Assert.AreEqual(1, PaintingProgress.PiecesFor(3, 2), "half a piece is not a piece");
            Assert.AreEqual(8, PaintingProgress.PiecesFor(24, 3));
            Assert.AreEqual(8, PaintingProgress.PiecesFor(99, 1), "never more than the painting has");
            Assert.AreEqual(0, PaintingProgress.PiecesFor(5, 0), "a bad divisor gives nothing");
        }

        [Test]
        public void TheVisitIsTheLightAndThePastTheThirdHasNone()
        {
            Assert.AreEqual(PaintingCatalog.Index(1, PaintingLight.Morning), PaintingProgress.IndexOf(1, 0));
            Assert.AreEqual(PaintingCatalog.Index(1, PaintingLight.Dusk), PaintingProgress.IndexOf(1, 1));
            Assert.AreEqual(PaintingCatalog.Index(1, PaintingLight.Night), PaintingProgress.IndexOf(1, 2));
            Assert.AreEqual(-1, PaintingProgress.IndexOf(1, 3));
            Assert.AreEqual(-1, PaintingProgress.IndexOf(1, -1));
            Assert.AreEqual(-1, PaintingProgress.IndexOf(7, 0), "a world that is not in the album");
        }

        [Test]
        public void ObservingSetsOnlyNewPiecesAndNeverTakesOneBack()
        {
            var progress = new PaintingProgress();
            Assert.AreEqual(3, progress.Observe(0, 0, 3, 1));
            Assert.AreEqual(3, progress.Count(0));
            Assert.AreEqual(3, progress.Earned);
            Assert.AreEqual(0, progress.LastIndex);
            Assert.AreEqual(3, progress.LastCount);
            Assert.AreEqual(0, progress.Observe(0, 0, 3, 1), "the same layers give nothing new");
            Assert.AreEqual(0, progress.Observe(0, 0, 1, 1), "fewer layers (a replay) take nothing away");
            Assert.AreEqual(3, progress.Count(0));
            Assert.AreEqual(5, progress.Observe(0, 0, 8, 1));
            Assert.IsTrue(progress.IsComplete(0));
            Assert.AreEqual(1, progress.CompleteCount);
        }

        [Test]
        public void EachWorldAndVisitFillsItsOwnPainting()
        {
            var progress = new PaintingProgress();
            progress.Observe(1, 0, 4, 2); // Praia, morning: 2 layers a piece
            progress.Observe(1, 1, 2, 2); // the same world on its second visit: the dusk
            progress.Observe(0, 2, 5, 1); // Lixão on its third visit: the night
            Assert.AreEqual(2, progress.Count(PaintingCatalog.Index(1, PaintingLight.Morning)));
            Assert.AreEqual(1, progress.Count(PaintingCatalog.Index(1, PaintingLight.Dusk)));
            Assert.AreEqual(5, progress.Count(PaintingCatalog.Index(0, PaintingLight.Night)));
            Assert.AreEqual(0, progress.Observe(0, 3, 8, 1), "the fourth visit earns nothing (T52)");
        }

        [Test]
        public void ThePiecesFillTheGridInAnOrderThatCoversEverySlotOnce()
        {
            var seen = new bool[PaintingCatalog.PiecesPerPainting];
            for (int piece = 0; piece < PaintingCatalog.PiecesPerPainting; piece++)
            {
                int slot = PaintingProgress.SlotOf(piece);
                Assert.IsTrue(slot >= 0 && slot < seen.Length && !seen[slot]);
                seen[slot] = true;
            }
        }

        [Test]
        public void OnlyACompletePaintingCanBeTheBackground()
        {
            var progress = new PaintingProgress();
            progress.Observe(0, 0, 7, 1);
            Assert.IsFalse(progress.TryChoose(0), "7 of 8 is not a painting yet");
            progress.Observe(0, 0, 8, 1);
            Assert.IsTrue(progress.TryChoose(0));
            Assert.AreEqual(0, progress.Chosen);
            Assert.IsFalse(progress.TryChoose(99));
            Assert.IsTrue(progress.TryChoose(-1), "back to the cover");
            Assert.AreEqual(-1, progress.Chosen);
        }

        [Test]
        public void TheSaveRoundTrips()
        {
            var progress = new PaintingProgress();
            progress.Observe(0, 0, 8, 1);
            progress.Observe(2, 1, 6, 3);
            progress.TryChoose(0);
            string text = progress.Write();
            Assert.LessOrEqual(text.Length, PaintingProgress.MaxTextLength);
            var loaded = new PaintingProgress();
            loaded.TryRead(text);
            Assert.AreEqual(text, loaded.Write());
            Assert.AreEqual(8, loaded.Count(0));
            Assert.AreEqual(2, loaded.Count(PaintingCatalog.Index(2, PaintingLight.Dusk)));
            Assert.AreEqual(0, loaded.Chosen);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("P2:-1:000000000000000000")]
        [TestCase("P1:x:zz")]
        [TestCase("P1:-1")]
        [TestCase("P1:-1:00:00:00")]
        [TestCase("P1:5:000000000000000000")] // a background that is not complete
        [TestCase("P1:99999999999999999999:0000000000000000ff")]
        [TestCase("P1:-1:ffffffffffffffffffffffffffffffffffffffffffffffffffff")] // too long
        public void DamagedTextsBecomeDefaultsWithoutThrowing(string text)
        {
            var progress = new PaintingProgress();
            progress.Observe(0, 0, 8, 1);
            Assert.DoesNotThrow(() => progress.TryRead(text));
            Assert.AreEqual(-1, progress.Chosen);
            if (text == "P1:99999999999999999999:0000000000000000ff")
            {
                Assert.AreEqual(8, progress.Count(8), "the good bytes stay, the bad field becomes its default");
            }
            else if (text == "P1:-1:00:00:00" || text == null || text == "")
            {
                Assert.AreEqual(0, progress.CompleteCount);
            }
        }

        [Test]
        public void TheSessionEarnsPiecesAsLayersAreCleanedAndSavesThem()
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            int layers = tuning.WorldLayers(0);
            int perPiece = tuning.PaintingLayersPerPiece(0);
            double perLayer = session.Terrain.Goal / layers;
            session.Deliver(perLayer * perPiece - 1d);
            Assert.AreEqual(0, session.Paintings.Count(0), "one item short of the first piece");
            session.Deliver(2d);
            Assert.AreEqual(1, session.Paintings.Count(0));
            Assert.AreEqual(1, session.Paintings.Earned);
            string text = session.Save(1L);
            Assert.IsTrue(text.Contains("~P1:"));
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(text, out _));
            Assert.AreEqual(1, loaded.Paintings.Count(0));
        }

        [Test]
        public void ASaveWithoutPiecesLoadsAndGetsThePiecesItsLayersGive()
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            session.Deliver(session.Terrain.Goal * 0.5d);
            string text = session.Save(1L);
            string withoutPieces = text.Substring(0, text.IndexOf('~'));
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(withoutPieces, out _));
            Assert.AreEqual(session.Paintings.Count(0), loaded.Paintings.Count(0));
        }

        [TestCase("~P1:%%%:!!")] // malformed
        [TestCase("~P1:0:00ff")] // truncated hex
        [TestCase("~P1:0")] // truncated fields
        [TestCase("~P1:")] // empty part
        [TestCase("~")] // separator only
        [TestCase("~P1:-1:zz00000000000000zz")] // invalid hex
        [TestCase("~P1:99:000000000000000000")] // background out of range
        [TestCase("~P1:-7:000000000000000000")] // background below the range
        [TestCase("~P2:-1:000000000000000000")] // unknown version
        [TestCase("~P1:0:000000000000000000")] // background that is not a complete painting
        public void ADamagedPiecesPartFallsBackToAnEmptyAlbumAndKeepsTheLine(string damagedPart)
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            session.Deliver(session.Terrain.Goal * 0.01d);
            string text = session.Save(7L);
            string line = text.Substring(0, text.IndexOf('~'));
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(line + damagedPart, out long savedAt), "the line is fine, so the save loads");
            Assert.AreEqual(7L, savedAt);
            Assert.AreEqual(-1, loaded.Paintings.Chosen);
            Assert.AreEqual(0, loaded.Paintings.CompleteCount);
            var reference = new LineSession(tuning);
            Assert.IsTrue(reference.TryLoad(line, out _));
            Assert.AreEqual(reference.Save(7L), loaded.Save(7L), "every other field is as in a save without the part");
        }

        [Test]
        public void AnOversizedPiecesPartAlsoFallsBackToAnEmptyAlbum()
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            string line = session.Save(1L);
            line = line.Substring(0, line.IndexOf('~'));
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(line + "~P1:-1:" + new string('f', 100), out _));
            Assert.AreEqual(0, loaded.Paintings.CompleteCount);
            Assert.IsFalse(new LineSession(tuning).TryLoad(line + "~" + new string('f', 50000), out _), "far beyond any save: refused");
        }

        [Test]
        public void ADamagedLinePartStillRefusesTheSave()
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            string text = session.Save(1L);
            string damaged = "garbage" + text.Substring(text.IndexOf('~'));
            Assert.IsFalse(new LineSession(tuning).TryLoad(damaged, out _));
        }

        [Test]
        public void AGoodPiecesPartStillRoundTripsInTheSession()
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            session.Paintings.TrySet(0, 8);
            Assert.IsTrue(session.Paintings.TryChoose(0));
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(session.Save(1L), out _));
            Assert.AreEqual(0, loaded.Paintings.Chosen);
            Assert.IsTrue(loaded.Paintings.IsComplete(0));
        }
        [Test]
        public void FinishingAWorldKeepsItsPiecesAndTheNextVisitStartsTheNextLight()
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            session.Deliver(session.Terrain.Goal);
            Assert.IsTrue(session.IsParkReady);
            Assert.IsTrue(session.Paintings.IsComplete(PaintingCatalog.Index(0, PaintingLight.Morning)), "the whole pile clean is the whole painting");
            session.FinishWorld(1); // only the Lixão is open: back to it, second visit
            Assert.AreEqual(1, session.Loop.Cycle);
            session.Deliver(session.Terrain.Goal);
            Assert.IsTrue(session.Paintings.IsComplete(PaintingCatalog.Index(0, PaintingLight.Dusk)));
            Assert.AreEqual(2, session.Paintings.CompleteCount);
        }
    }
}
