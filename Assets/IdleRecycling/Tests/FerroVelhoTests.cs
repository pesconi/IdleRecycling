using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>
    /// IR.5c: the Ferro-velho's magnet (sold only there: each level pays more per item, and from its lift level on it pulls
    /// the metal out ahead of the line, which eases the wall), its rolling tantrum and its villain's own lines.
    /// </summary>
    public sealed class FerroVelhoTests
    {
        private readonly LineTuning tuning = new LineTuning();

        private static LineSession Clean(LineSession session)
        {
            session.Deliver(session.Terrain.Goal);
            Assert.IsTrue(session.IsParkReady);
            return session;
        }

        private LineSession AtTheFerroVelho()
        {
            var session = new LineSession(tuning);
            Clean(session).FinishWorld(tuning.WorldCount);
            Clean(session).FinishWorld(tuning.WorldCount);
            Assert.AreEqual(2, session.Loop.World, "the Ferro-velho after the Praia");
            return session;
        }

        [Test]
        public void TheMagnetIsSoldOnlyOnTheFerroVelho()
        {
            Assert.IsTrue(tuning.IsValid(out string problem), problem);
            Assert.AreEqual(WorldMachineKind.Magnet, tuning.WorldMachineOf(2));
            Assert.AreEqual(TantrumKind.Roll, tuning.TantrumOf(2), "its villain rolls scrap across the lot");
            LineSession session = AtTheFerroVelho();
            Assert.AreEqual(WorldMachineKind.Magnet, session.Run.Machine);
            Assert.IsTrue(session.Sells(LineUpgrade.WorldMachine));
            Assert.AreEqual(0, session.Level(LineUpgrade.WorldMachine), "the Praia's washer does not carry over");
        }

        [Test]
        public void EachMagnetLevelPaysMoreAndFromItsLiftLevelTheLineRunsFaster()
        {
            Assert.AreEqual(1d, LineModel.MachineLift(tuning, WorldMachineKind.Magnet, tuning.MagnetLiftFrom), 1e-12, "no lift before");
            Assert.Greater(LineModel.MachineLift(tuning, WorldMachineKind.Magnet, tuning.MagnetLiftFrom + 1), 1d, "a lift after");
            Assert.AreEqual(1d, LineModel.MachineLift(tuning, WorldMachineKind.Washer, 100), 1e-12, "the washer never lifts the line");
            Assert.Greater(LineModel.MachineValue(tuning, WorldMachineKind.Magnet, 2), LineModel.MachineValue(tuning, WorldMachineKind.Magnet, 1));

            LineSession session = AtTheFerroVelho();
            session.Economy.Earn(LineTuning.MoneyCurrency, 1e15d);
            LineRates before = session.Rates;
            Assert.IsTrue(session.TryBuy(LineUpgrade.WorldMachine));
            Assert.Greater(session.Rates.ValuePerItem, before.ValuePerItem, "metal pulled out sells for more");
            Assert.AreEqual(before.HopperRate, session.Rates.HopperRate, 1e-9, "no lift at the first level");

            while (session.Level(LineUpgrade.WorldMachine) <= tuning.MagnetLiftFrom && session.TryBuy(LineUpgrade.WorldMachine))
            {
            }

            Assert.Greater(session.Level(LineUpgrade.WorldMachine), tuning.MagnetLiftFrom);
            LineRates lifted = session.Rates;
            Assert.Greater(lifted.HopperRate, before.HopperRate, "the funnel takes more without the metal");
            Assert.Greater(lifted.BeltRate, before.BeltRate);
            Assert.Greater(lifted.CrusherRate, before.CrusherRate);
        }

        [Test]
        public void TheFerroVelhoComesBackWholeFromTheSave()
        {
            LineSession session = AtTheFerroVelho();
            session.Economy.Earn(LineTuning.MoneyCurrency, 1e9d);
            Assert.IsTrue(session.TryBuy(LineUpgrade.WorldMachine));
            session.Deliver(1234d);
            string text = session.Save(7L);
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(text, out _));
            Assert.AreEqual(2, loaded.Loop.World);
            Assert.AreEqual(WorldMachineKind.Magnet, loaded.Run.Machine);
            Assert.AreEqual(1, loaded.Level(LineUpgrade.WorldMachine));
            Assert.AreEqual(session.Terrain.Progress, loaded.Terrain.Progress, 1e-9);
            Assert.AreEqual(text, loaded.Save(7L));
        }

        // The OPPO's save before IR.5c (2026-12-09): the Praia in cycle 2, the washer at level 26.
        private const string PhoneSave =
            "IR3:W3;1;2;98;98;0;0;4;0;1;2;0;100.73356321919709;10;0;0;0;0;0;0;0;0;0;0;3;3;0;0;0;0;0;0;0;0/I1|639324058939707010|0|5022|291232277.24010426|27;27;27;3;26";

        [Test]
        public void ThePhonesSaveLoadsAsItWas()
        {
            var session = new LineSession(tuning);
            Assert.IsTrue(session.TryLoad(PhoneSave, out long savedAt), "the save on the phone loads");
            Assert.AreEqual(639324058939707010L, savedAt);
            Assert.AreEqual(1, session.Loop.World, "still on the Praia");
            Assert.AreEqual(WorldMachineKind.Washer, session.Run.Machine);
            Assert.AreEqual(26, session.Level(LineUpgrade.WorldMachine), "the washer's level kept");
            Assert.AreEqual(27, session.Level(LineUpgrade.Hopper));
            Assert.AreEqual(3, session.Level(LineUpgrade.Helpers));
            Assert.AreEqual(5022d, session.Terrain.Progress, 1e-6);
            Assert.AreEqual(291232277.24010426d, session.Money, 1e-3);
            Assert.AreEqual(PhoneSave + ";0~P1:-1:000000000000000000", session.Save(savedAt),
                "written back the same, with the press (D22) appended at 0 and the empty album (IR.15c)");
        }

        [Test]
        public void TheFerrugaoHasHisOwnLines()
        {
            VillainLines lines = VillainLines.For(2);
            Assert.AreSame(VillainLines.Ferrugao, lines);
            Assert.AreNotSame(VillainLines.Montao, lines);
            Assert.AreNotSame(VillainLines.Marolao, lines);
            Assert.IsNotEmpty(lines.Warning);
            Assert.IsNotEmpty(lines.Missed);
            Assert.IsNotEmpty(lines.Hit);
            Assert.AreEqual(VillainLines.Montao.Mood.Length, lines.Mood.Length, "a line per mood");
            Assert.AreEqual(3, lines.Buried.Length, "a line per machine it can dent");
            foreach (string line in new[] { lines.ParkReady, lines.Park, lines.Back, lines.Coming, lines.Tantrum, lines.Fix })
            {
                Assert.IsFalse(string.IsNullOrEmpty(GameTexts.Get(line)));
            }

            StringAssert.Contains("FERRUGÃO", GameTexts.Set.Get(GameTexts.Set.Id(lines.Coming), "pt"));
        }
    }
}
