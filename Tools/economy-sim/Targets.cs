using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace JungleDegree.IdleRecycling.EconomySim
{
    /// <summary>
    /// The economy targets of docs/economia.md section 2 (decision T5), checked against the scenarios of
    /// <see cref="Program.Scenarios"/>: 0 = active efficient, 1 = with ads, 2 = active casual, 3 = casual with ads,
    /// 4 = sessions, 5 = sessions with ads, 6 = active casual that sends the Bibopzis to cover at every tantrum (D4).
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

            foreach (SimulationResult result in results)
            {
                missed += Expect(log, result.Scenario.Name + " finishes " + result.Scenario.Terrains + " terrains", !result.TimedOut && result.Terrains.Count == result.Scenario.Terrains);
            }

            if (missed > 0)
            {
                return missed;
            }

            // The casual player (buys the cheapest upgrades every 20 s) is the reference; the efficient one is the
            // fastest a player can go and only has a floor.
            missed += Range(log, "terrain 1, casual (min)", Minutes(casual, 0), 10d, 15d);
            missed += Range(log, "terrain 2, casual (min)", Minutes(casual, 1), 20d, 40d);
            missed += Range(log, "terrain 3, casual (min)", Minutes(casual, 2), 60d, 120d);
            missed += Range(log, "terrain 1, efficient (min)", Minutes(efficient, 0), 6d, 15d);
            missed += Range(log, "terrain 3, efficient (min)", Minutes(efficient, 2), 40d, 120d);
            missed += Range(log, "ads save on terrain 3, casual (%)", Saving(casual, casualAds, 2), 10d, 35d);
            missed += Range(log, "ads save on terrain 3, efficient (%)", Saving(efficient, efficientAds, 2), 5d, 35d);
            // D13: hiding is felt (gold junk for hiding; repairs and a buried machine for not), but not hiding never walls the terrain.
            missed += Range(log, "covering at every tantrum saves on terrain 1, casual (%)", Saving(casual, covering, 0), CoverSavesMin, CoverSavesMax);
            missed += Range(log, "covering at every tantrum saves on terrain 1, reads the gains (%)", Saving(reader, readerCovering, 0), CoverSavesMin, CoverSavesMax);
            // D12: with every button's "+X/s" in sight, the crusher (the only one raising the value) must not take the purchases.
            missed += Range(log, "crusher's share of the levels bought, reads the gains (%)", CrusherShare(reader), 0d, CrusherShareMax);
            missed += Range(log, "terrain 1, reads the gains (min)", Minutes(reader, 0), 6d, 15d);
            missed += Range(log, "terrain 3, reads the gains (min)", Minutes(reader, 2), 40d, 120d);
            missed += Range(log, "first upgrade affordable (s)", casual.FirstAffordableSeconds, 0d, 10d);
            missed += Range(log, "first model change, casual (min)", casual.FirstModelChangeSeconds / 60d, 0d, 6d);
            missed += Range(log, "first Bibopzi bought, casual (min)", casual.FirstHelperSeconds / 60d, 0d, 12d);
            missed += Range(log, "longest wait on terrain 1, casual (s)", casual.LongestWaitFirstTerrain, 0d, 60d);
            missed += Range(log, "longest wait up to terrain 3, casual (s)", casual.LongestWait, 0d, 360d);
            missed += Range(log, "terrain 1 in the first session (h of clock)", Hours(sessions, 0), 0d, 0.25d);
            missed += Range(log, "terrain 3 in sessions (h of clock)", Hours(sessions, 2), 12d, 48d);
            missed += Range(log, "terrain 3 in sessions with ads (h of clock)", Hours(sessionsAds, 2), 8d, 40d);
            missed += Range(log, "offline return worth (min of play), median", MedianOnlineMinutes(sessions), 20d, 45d);
            missed += Range(log, "offline return worth (cheapest upgrades), median", MedianCheapest(sessions), 2d, 1e6d);
            return missed;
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

        private static double Minutes(SimulationResult result, int terrain) => result.Terrains[terrain].ActiveSeconds / 60d;

        private static double Hours(SimulationResult result, int terrain) => result.Terrains[terrain].WallSeconds / 3600d;

        private static double Saving(SimulationResult without, SimulationResult with, int terrain)
        {
            return 100d * (1d - with.Terrains[terrain].ActiveSeconds / without.Terrains[terrain].ActiveSeconds);
        }

        private static double MedianOnlineMinutes(SimulationResult result)
        {
            var values = new List<double>();
            foreach (OfflineReturn back in result.Returns.FindAll(r => r.Terrain < Simulation.TargetTerrains))
            {
                values.Add(back.OnlineMinutesWorth);
            }

            return Median(values);
        }

        private static double MedianCheapest(SimulationResult result)
        {
            var values = new List<double>();
            foreach (OfflineReturn back in result.Returns.FindAll(r => r.Terrain < Simulation.TargetTerrains))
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
