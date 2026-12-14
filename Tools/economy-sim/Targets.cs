using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace JungleDegree.IdleRecycling.EconomySim
{
    /// <summary>
    /// The economy targets of docs/economia.md section 3 (decision T5), checked against the scenarios of
    /// <see cref="Program.Scenarios"/>: 0 = active efficient, 1 = with ads, 2 = active casual, 3 = casual with ads,
    /// 4 = sessions, 5 = sessions with ads, 6 = active casual that covers at every tantrum (D4), 7 and 8 = reads the gains (D12), without and with cover, 9 = the store build of IR.5a (the Lixão only, D18), 10 = the casual who plays the hooks (D19, world 1 only).
    /// </summary>
    public static class Targets
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        public static int Check(List<SimulationResult> results, TextWriter log)
        {
            int missed = 0;
            SimulationResult efficient = results[0];
            SimulationResult efficientAds = results[1];
            SimulationResult casual = results[2];
            SimulationResult casualAds = results[3];
            SimulationResult sessions = results[4];
            SimulationResult sessionsAds = results[5];
            SimulationResult covering = results[6];
            SimulationResult reader = results[7];
            SimulationResult readerCovering = results[8];
            SimulationResult lixaoOnly = results[9];
            SimulationResult hooks = results[10];

            foreach (SimulationResult result in results)
            {
                missed += Expect(log, result.Scenario.Name + " finishes " + result.Scenario.Worlds + " worlds", !result.TimedOut && result.Worlds.Count == result.Scenario.Worlds);
            }

            if (missed > 0)
            {
                return missed;
            }

            // D18: each world from scratch, the casual player (buys the cheapest upgrades every 20 s) the reference: the Lixão
            // ~15 min, the Praia ~45 min, the Ferro-velho ~2 h of play; the efficient one is the fastest a player can go.
            missed += Range(log, "world 1, casual (min)", Visit(casual, 0), 10d, 18d);
            missed += Range(log, "world 2, casual (min of the world)", Visit(casual, 1), 35d, 60d);
            missed += Range(log, "world 3, casual (min of the world)", Visit(casual, 2), 90d, 150d);
            missed += Range(log, "world 1, efficient (min)", Visit(efficient, 0), 6d, 18d);
            missed += Range(log, "world 3, efficient (min of the world)", Visit(efficient, 2), 60d, 150d);
            // The cycle (D18): the Lixão comes back harder (longer than its first visit), never a wall.
            missed += Range(log, "Lixão's second visit over its first, casual (×)", Visit(casual, 3) / Visit(casual, 0), 1d, 4d);
            missed += Range(log, "Lixão's second visit, store build of IR.5a, casual (min)", Visit(lixaoOnly, 1), 10d, 60d);
            // D18: "o recomeço é sentido como ganho na hora": the new world starts faster than the one before started.
            for (int visit = 1; visit <= TargetWorlds; visit++)
            {
                missed += Range(log, "levels in the first 3 min, visit " + (visit + 1) + " over visit " + visit + ", casual (×)",
                    StartRatio(casual, visit), FasterStartMin, 1e6d);
            }

            missed += Range(log, "levels in the first 3 min, Lixão's second visit over its first, store build (×)",
                StartRatio(lixaoOnly, 1), FasterStartMin, 1e6d);
            missed += Range(log, "ads save on world 3, casual (%)", Saving(casual, casualAds, 2), 10d, 40d);
            missed += Range(log, "ads save on world 3, efficient (%)", Saving(efficient, efficientAds, 2), 5d, 40d);
            // D13: hiding is felt (gold junk for hiding; repairs and a buried machine for not), but not hiding never walls the world.
            missed += Range(log, "covering at every tantrum saves on world 1, casual (%)", Saving(casual, covering, 0), CoverSavesMin, CoverSavesMax);
            missed += Range(log, "covering at every tantrum saves on world 1, reads the gains (%)", Saving(reader, readerCovering, 0), CoverSavesMin, CoverSavesMax);
            // D12: with every button's "+X/s" in sight, the crusher (the only one raising the value) must not take the purchases.
            missed += Range(log, "crusher's share of the levels bought, reads the gains (%)", CrusherShare(reader), 0d, CrusherShareMax);
            missed += Range(log, "world 1, reads the gains (min)", Visit(reader, 0), 6d, 18d);
            missed += Range(log, "world 3, reads the gains (min of the world)", Visit(reader, 2), 60d, 150d);
            missed += Range(log, "first upgrade affordable (s)", casual.FirstAffordableSeconds, 0d, 10d);
            missed += Range(log, "first model change, casual (min)", casual.FirstModelChangeSeconds / 60d, 0d, 6d);
            missed += Range(log, "first Bibopzi bought, casual (min)", casual.FirstHelperSeconds / 60d, 0d, 12d);
            missed += Range(log, "longest wait on world 1, casual (s)", casual.LongestWaitFirstWorld, 0d, 60d);
            missed += Range(log, "longest wait on world 2, casual (s)", casual.LongestWaitOfVisit[1], 0d, 360d);
            // A 2-hour world from scratch meets one longer wall near its end (machines between models 50 and 100); the
            // Ímã of IR.5c is its own upgrade there.
            missed += Range(log, "longest wait on world 3, casual (s)", casual.LongestWaitOfVisit[2], 0d, 420d);
            missed += Range(log, "world 1 in the first session (h of clock)", Hours(sessions, 0), 0d, 0.3d);
            missed += Range(log, "world 3 in sessions (h of clock)", Hours(sessions, 2), 18d, 72d);
            missed += Range(log, "world 3 in sessions with ads (h of clock)", Hours(sessionsAds, 2), 12d, 60d);
            missed += Range(log, "offline return worth (min of play), median", MedianOnlineMinutes(sessions), 20d, 45d);
            missed += Range(log, "offline return worth (cheapest upgrades), median", MedianCheapest(sessions), 2d, 1e6d);
            // D19: the first 10 minutes of a new player who plays the hooks: something every 30–60 s, a new model before minute 3,
            // an area clean before minute 4, and the first tantrum only after a win.
            missed += Range(log, "longest gap between milestones in the first 10 min, hooks (s)", hooks.LongestMilestoneGap, 0d, 60d);
            missed += Range(log, "first model change, hooks (min)", hooks.FirstModelChangeSeconds / 60d, 0d, 3d);
            missed += Range(log, "first area clean, hooks (min)", hooks.FirstAreaSeconds / 60d, 0d, 4d);
            missed += Expect(log, "first tantrum after the first win, hooks", hooks.FirstTantrumSeconds > Math.Min(Positive(hooks.FirstAreaSeconds), Positive(hooks.FirstModelChangeSeconds)));
            missed += Range(log, "missions paid on world 1, hooks", hooks.Missions, 6d, 1e6d);
            missed += Range(log, "finds tapped on world 1, hooks", hooks.FindsTapped, 5d, 1e6d);
            // IR.5b: the Praia's washer is bought (a machine that matters), and the worlds' menu (D19): replaying pays less than the
            // first visit, and a record band pays once.
            missed += Range(log, "washer levels bought on world 2, casual", casual.MachineBoughtOfVisit[1], 20d, 1e6d);
            missed += Range(log, "washer levels bought on world 2, reads the gains", reader.MachineBoughtOfVisit[1], 20d, 1e6d);
            // IR.5c: the Ferro-velho's magnet is bought too, and it eases the wall of levels 50-100 (T23): world 3's longest wait
            // is held to 7 min (it was relaxed to 8 min without it).
            missed += Range(log, "magnet levels bought on world 3, casual", casual.MachineBoughtOfVisit[2], 20d, 1e6d);
            missed += Range(log, "magnet levels bought on world 3, reads the gains", reader.MachineBoughtOfVisit[2], 20d, 1e6d);
            // D22: the press is bought on the three worlds, by the reference player and by who reads the gains.
            missed += Range(log, "press levels bought on worlds 1-3, casual", casual.BoughtByUpgrade[(int)JungleDegree.IdleRecycling.Economy.LineUpgrade.Press], 60d, 1e6d);
            missed += Range(log, "press levels bought on worlds 1-3, reads the gains", reader.BoughtByUpgrade[(int)JungleDegree.IdleRecycling.Economy.LineUpgrade.Press], 60d, 1e6d);
            missed += Range(log, "seeds of the Lixão played again over its first visit (×)", ReplayShare(), 0.01d, 0.99d);
            missed += Range(log, "record bonus of the Lixão's first visit, casual (seeds)", casual.Worlds[0].RecordBonus, 1d, 1e6d);
            missed += Range(log, "record bonus of the same band again (seeds)", RecordAgain(), 0d, 0d);
            return missed;
        }

        // The Lixão cleaned once, then played again from the menu (D19): what its park pays over the first.
        private static double ReplayShare()
        {
            var loop = new JungleDegree.IdleRecycling.Economy.WorldLoop(new JungleDegree.IdleRecycling.Economy.LineTuning());
            double first = loop.ParkSeeds;
            loop.Finish(3);
            loop.TryChoose(0, 3);
            return loop.ParkSeeds / first;
        }

        // Two visits of the Lixão in the same time: the second pays no band (once per band).
        private static double RecordAgain()
        {
            var loop = new JungleDegree.IdleRecycling.Economy.WorldLoop(new JungleDegree.IdleRecycling.Economy.LineTuning());
            loop.AddPlaySeconds(600d);
            loop.Finish(3);
            loop.TryChoose(0, 3);
            loop.AddPlaySeconds(600d);
            return loop.RecordBonus;
        }

        /// <summary>D18: the levels a new world's first 3 minutes buy, at least this many times the previous world's.</summary>
        public const double FasterStartMin = 1.15d;

        private const int TargetWorlds = Simulation.TargetWorlds;

        private static double Visit(SimulationResult result, int visit) => result.Worlds[visit].VisitSeconds / 60d;

        private static double StartRatio(SimulationResult result, int visit)
        {
            return (double)result.Worlds[visit].LevelsAtStart / Math.Max(1, result.Worlds[visit - 1].LevelsAtStart);
        }

        /// <summary>"Proteger vale a pena" (D13): covering at every tantrum makes terrain 1 this much faster, in %.</summary>
        public const double CoverSavesMin = 15d;
        public const double CoverSavesMax = 45d;

        /// <summary>Most of the levels bought the crusher may take for the player who reads the gains (D12), in %.</summary>
        public const double CrusherShareMax = 55d;

        /// <summary>The crusher's levels as a share of all the levels bought on the terrains the targets cover, in %.</summary>
        public static double CrusherShare(SimulationResult result)
        {
            int all = 0;
            foreach (int levels in result.BoughtByUpgrade)
            {
                all += levels;
            }

            return all > 0 ? 100d * result.BoughtByUpgrade[(int)JungleDegree.IdleRecycling.Economy.LineUpgrade.Crusher] / all : 0d;
        }



        private static double Positive(double seconds) => seconds < 0d ? double.PositiveInfinity : seconds;

        private static double Hours(SimulationResult result, int visit) => result.Worlds[visit].WallSeconds / 3600d;

        private static double Saving(SimulationResult without, SimulationResult with, int visit)
        {
            return 100d * (1d - with.Worlds[visit].VisitSeconds / without.Worlds[visit].VisitSeconds);
        }

        private static double MedianOnlineMinutes(SimulationResult result)
        {
            var values = new List<double>();
            foreach (OfflineReturn back in result.Returns.FindAll(r => r.Visit < Simulation.TargetWorlds))
            {
                values.Add(back.OnlineMinutesWorth);
            }

            return Median(values);
        }

        private static double MedianCheapest(SimulationResult result)
        {
            var values = new List<double>();
            foreach (OfflineReturn back in result.Returns.FindAll(r => r.Visit < Simulation.TargetWorlds))
            {
                values.Add(back.CheapestUpgradesWorth);
            }

            return Median(values);
        }

        private static double Median(List<double> values)
        {
            if (values.Count == 0)
            {
                return double.NaN;
            }

            values.Sort();
            return values[values.Count / 2];
        }

        private static int Range(TextWriter log, string name, double value, double min, double max)
        {
            bool ok = value >= min && value <= max;
            log.WriteLine(string.Format(Invariant, "{0} {1}: {2:0.0} (alvo {3:0.##}–{4:0.##})", ok ? "ok  " : "MISS", name, value, min, max));
            return ok ? 0 : 1;
        }

        private static int Expect(TextWriter log, string name, bool ok)
        {
            log.WriteLine((ok ? "ok   " : "MISS ") + name);
            return ok ? 0 : 1;
        }
    }
}
