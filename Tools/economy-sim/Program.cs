using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling.EconomySim
{
    /// <summary>
    /// Plays the default <see cref="LineTuning"/> in fixed scenarios, prints a summary, writes the curve to
    /// docs/economia/*.csv and checks the targets of docs/economia.md (decision T5). Arguments: "check" only checks
    /// (no file written); the optional "--out &lt;folder&gt;" changes where the CSV files go. Exit code = targets missed.
    /// </summary>
    public static class Program
    {
        private const double Minute = 60d;
        private const double Hour = 3600d;
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        public static int Main(string[] args)
        {
            bool checkOnly = false;
            string outFolder = Path.Combine("docs", "economia");
            var tuning = new LineTuning();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "check")
                {
                    checkOnly = true;
                }
                else if (args[i] == "--out" && i + 1 < args.Length)
                {
                    outFolder = args[++i];
                }
                else if (args[i] == "--set" && i + 1 < args.Length)
                {
                    // Trying a number without editing the game: --set field=value (a LineTuning field name).
                    if (!TrySet(tuning, args[++i]))
                    {
                        Console.Error.WriteLine("Unknown tuning field or value: " + args[i]);
                        return 2;
                    }

                    checkOnly = true; // a trial never overwrites the documented curve
                }
                else
                {
                    Console.Error.WriteLine("Unknown argument: " + args[i]);
                    return 2;
                }
            }

            if (!tuning.IsValid(out string problem))
            {
                Console.Error.WriteLine("FAIL tuning: " + problem);
                return 1;
            }

            Scenario[] scenarios = Scenarios();
            var results = new List<SimulationResult>();
            foreach (Scenario scenario in scenarios)
            {
                results.Add(Simulation.Run(tuning, scenario));
            }

            PrintSummary(results);
            if (!checkOnly)
            {
                Directory.CreateDirectory(outFolder);
                WriteUpgrades(tuning, Path.Combine(outFolder, "melhorias.csv"));
                WriteWorlds(results, Path.Combine(outFolder, "mundos.csv"));
                WriteSeedShop(tuning, Path.Combine(outFolder, "loja-de-sementes.csv"));
                WriteReturns(results, Path.Combine(outFolder, "offline.csv"));
                WriteTimeline(results[2], Path.Combine(outFolder, "linha-do-tempo.csv"));
                Console.WriteLine("Wrote " + outFolder);
            }

            int missed = Targets.Check(results, Console.Out);
            Console.WriteLine(missed == 0 ? "PASS economy targets" : "FAIL economy targets: " + missed + " missed");
            return missed;
        }

        /// <summary>The scenarios, in the order the targets refer to them.</summary>
        public static Scenario[] Scenarios()
        {
            return new[]
            {
                new Scenario { Name = "ativo-eficiente", Policy = BuyPolicy.Efficient },
                new Scenario { Name = "ativo-eficiente-anuncio", Policy = BuyPolicy.Efficient, AdEverySeconds = 5d * Minute },
                new Scenario { Name = "ativo-casual", Policy = BuyPolicy.Casual },
                new Scenario { Name = "ativo-casual-anuncio", Policy = BuyPolicy.Casual, AdEverySeconds = 5d * Minute },
                new Scenario
                {
                    Name = "sessoes-casual", Policy = BuyPolicy.Casual,
                    FirstSessionSeconds = 15d * Minute, SessionSeconds = 10d * Minute, AwaySeconds = 3d * Hour,
                },
                new Scenario
                {
                    Name = "sessoes-casual-anuncio", Policy = BuyPolicy.Casual, AdEverySeconds = 5d * Minute,
                    FirstSessionSeconds = 15d * Minute, SessionSeconds = 10d * Minute, AwaySeconds = 3d * Hour, OfflineAd = true,
                },
                new Scenario { Name = "ativo-casual-protege", Policy = BuyPolicy.Casual, Covers = true },
                new Scenario { Name = "ativo-le-ganho", Policy = BuyPolicy.BestGain },
                new Scenario { Name = "ativo-le-ganho-protege", Policy = BuyPolicy.BestGain, Covers = true },
                // The store build while the other worlds have no art (IR.5a): the Lixão again and again, on the cycle.
                new Scenario { Name = "so-lixao-casual", Policy = BuyPolicy.Casual, OpenWorlds = 1, Worlds = 3 },
                // D19: the casual who also plays the hooks (covers, knocks junk aside, taps the finds when it looks): the first minutes' pacing.
                new Scenario { Name = "ativo-casual-ganchos", Policy = BuyPolicy.Casual, Covers = true, Deflects = true, TapsFinds = true, Worlds = 1 },
            };
        }

        private static void PrintSummary(List<SimulationResult> results)
        {
            foreach (SimulationResult result in results)
            {
                var line = new StringBuilder();
                line.Append(result.Scenario.Name.PadRight(24));
                foreach (WorldMark mark in result.Worlds)
                {
                    line.Append(string.Format(Invariant, " | M{0}c{1} {2,6:0.0} min ({3,6:0.0} acum.), {4,6:0.0} h relogio, +{5:0} sementes, {6} niveis em 3 min", mark.World, mark.Cycle,
                        mark.VisitSeconds / Minute, mark.ActiveSeconds / Minute, mark.WallSeconds / Hour, mark.Seeds, mark.LevelsAtStart));
                }

                line.Append(string.Format(Invariant,
                    " | compras {0}, 1a {1:0}s, modelo novo {2:0.0} min, 1o robo {3:0.0} min, espera max M1 {4:0}s, geral {5:0}s, anuncios {6}{7}",
                    result.Purchases, result.FirstPurchaseSeconds, result.FirstModelChangeSeconds / Minute,
                    result.FirstHelperSeconds / Minute, result.LongestWaitFirstWorld, result.LongestWait, result.AdsWatched,
                    result.TimedOut ? " | ESGOTOU O TEMPO" : string.Empty));
                line.Append(string.Format(Invariant,
                    " | niveis M1-M3 F/E/T/B/L/P {0}/{1}/{2}/{3}/{9}/{10} (triturador {4:0}%) | dourado {5:0}s, conserto {6:0} robo-s, soterrada {7:0}s, desentupiu {8} ({11:0.0} s cada, {12:0} de bonus)",
                    result.BoughtByUpgrade[0], result.BoughtByUpgrade[1], result.BoughtByUpgrade[2], result.BoughtByUpgrade[3],
                    Targets.CrusherShare(result), result.GoldSeconds, result.RepairHelperSeconds, result.BuriedSeconds, result.DugOut, result.BoughtByUpgrade[4], result.BoughtByUpgrade[5],
                    result.DugOutSeconds / Math.Max(1, result.DugOut), result.RepairMoney));
                Console.WriteLine(line.ToString());
            }
        }

        private static void WriteUpgrades(LineTuning tuning, string path)
        {
            UpgradeDefinition[] upgrades = tuning.CreateUpgrades();
            var csv = new StringBuilder("melhoria,nivel,custo_do_proximo,custo_acumulado,modelo,itens_por_s,valor_por_item_terreno1\n");
            for (int u = 0; u < upgrades.Length; u++)
            {
                UpgradeDefinition upgrade = upgrades[u];
                int last = upgrade.HasLevelCap ? upgrade.MaxLevel : 120;
                for (int level = 0; level <= last; level++)
                {
                    double next = level < last || !upgrade.HasLevelCap ? upgrade.CostOfNext(level) : double.NaN;
                    double total = upgrade.CostOfLevels(0, level);
                    string rate;
                    string value = string.Empty;
                    int tier = 0;
                    switch ((LineUpgrade)u)
                    {
                        case LineUpgrade.Press:
                            tier = LineModel.Tier(tuning, level);
                            rate = string.Empty; // the press never limits the line: only the value
                            value = Number(LineModel.PressValue(tuning, level));
                            break;
                        case LineUpgrade.Helpers:
                            rate = CrewText(tuning, level);
                            break;
                        default:
                            tier = LineModel.Tier(tuning, level);
                            rate = Number(LineModel.MachineRate(tuning, upgrade, level));
                            if ((LineUpgrade)u == LineUpgrade.Crusher)
                            {
                                value = Number(LineModel.ItemValue(tuning, level, 1d));
                            }

                            break;
                    }

                    csv.Append(string.Join(",", DisplayName((LineUpgrade)u), level.ToString(Invariant),
                        double.IsNaN(next) ? "max" : Number(next), Number(total), tier.ToString(Invariant), rate, value));
                    csv.Append('\n');
                }
            }

            Write(path, csv);
        }

        private static void WriteWorlds(List<SimulationResult> results, string path)
        {
            var csv = new StringBuilder(
                "cenario,mundo,ciclo,minutos_no_mundo,minutos_ativos_acumulados,horas_de_relogio,funil,esteira,triturador,prensa,bibopzis,"
                + "dinheiro_por_s,itens_por_s,sementes_ganhas,sementes_acumuladas,niveis_nos_3_primeiros_min,loja_bibopzi_extra,loja_multiplicador\n");
            foreach (SimulationResult result in results)
            {
                foreach (WorldMark mark in result.Worlds)
                {
                    csv.Append(string.Join(",", result.Scenario.Name, mark.World.ToString(Invariant), mark.Cycle.ToString(Invariant),
                        Number(mark.VisitSeconds / Minute), Number(mark.ActiveSeconds / Minute), Number(mark.WallSeconds / Hour),
                        mark.Hopper.ToString(Invariant), mark.Belt.ToString(Invariant), mark.Crusher.ToString(Invariant), mark.Press.ToString(Invariant),
                        mark.Helpers.ToString(Invariant), Number(mark.MoneyPerSecond), Number(mark.ItemsPerSecond), Number(mark.Seeds),
                        Number(mark.SeedsEarned), mark.LevelsAtStart.ToString(Invariant), mark.ExtraHelpers.ToString(Invariant),
                        mark.Multiplier.ToString(Invariant)));
                    csv.Append('\n');
                }
            }

            Write(path, csv);
        }

        private static void WriteSeedShop(LineTuning tuning, string path)
        {
            UpgradeDefinition[] items = tuning.CreateSeedShop();
            string[] names = SeedItemNames(tuning);
            var csv = new StringBuilder("item,nivel,custo_do_proximo_em_sementes,custo_acumulado,efeito\n");
            for (int i = 0; i < items.Length; i++)
            {
                int last = items[i].HasLevelCap ? items[i].MaxLevel : 12;
                for (int level = 0; level <= last; level++)
                {
                    double next = level < last || !items[i].HasLevelCap ? items[i].CostOfNext(level) : double.NaN;
                    csv.Append(string.Join(",", names[i], level.ToString(Invariant), double.IsNaN(next) ? "max" : Number(next),
                        Number(items[i].CostOfLevels(0, level)), Number(items[i].EffectAt(level))));
                    csv.Append('\n');
                }
            }

            csv.Append("\nmundo,ciclo,meta_itens,valor_do_item_x,sementes_do_parque\n");
            for (int cycle = 0; cycle < 3; cycle++)
            {
                for (int world = 0; world < tuning.WorldCount; world++)
                {
                    csv.Append(string.Join(",", (world + 1).ToString(Invariant), cycle.ToString(Invariant), Number(tuning.WorldGoal(world, cycle)),
                        Number(tuning.WorldValue(world, cycle)), Number(tuning.WorldSeeds(world, cycle))));
                    csv.Append('\n');
                }
            }

            Write(path, csv);
        }

        private static void WriteReturns(List<SimulationResult> results, string path)
        {
            var csv = new StringBuilder(
                "cenario,retorno,visita,segundos_creditados,dinheiro,melhorias_mais_baratas,minutos_de_jogo_equivalentes\n");
            foreach (SimulationResult result in results)
            {
                foreach (OfflineReturn back in result.Returns)
                {
                    csv.Append(string.Join(",", result.Scenario.Name, back.Session.ToString(Invariant),
                        (back.Visit + 1).ToString(Invariant), Number(back.CreditedSeconds), Number(back.Money),
                        Number(back.CheapestUpgradesWorth), Number(back.OnlineMinutesWorth)));
                    csv.Append('\n');
                }
            }

            Write(path, csv);
        }

        private static void WriteTimeline(SimulationResult result, string path)
        {
            var csv = new StringBuilder(
                "minuto,mundo,ciclo,limpo_pct,dinheiro,dinheiro_por_s,itens_por_s,maquinas_aguentam,bibopzis_trazem,funil,esteira,triturador,prensa,bibopzis,sementes_ganhas\n");
            foreach (TimelineSample sample in result.Timeline)
            {
                csv.Append(string.Join(",", Number(sample.ActiveSeconds / Minute), sample.World.ToString(Invariant), sample.Cycle.ToString(Invariant),
                    Number(sample.ProgressFraction * 100d), Number(sample.Money), Number(sample.MoneyPerSecond),
                    Number(sample.ItemsPerSecond), Number(sample.Capacity), Number(sample.Supply), sample.Hopper.ToString(Invariant), sample.Belt.ToString(Invariant),
                    sample.Crusher.ToString(Invariant), sample.Press.ToString(Invariant), sample.Helpers.ToString(Invariant), Number(sample.Seeds)));
                csv.Append('\n');
            }

            Write(path, csv);
        }

        // The crew a level of Bibopzis gives (D19): up to 8 on the lot, then the backpack and the shoes.
        private static string CrewText(LineTuning tuning, int level)
        {
            LineModel.CrewShape(tuning, level, WorldRun.Plain, out int members, out int backpack, out int shoes, out double crew);
            return members.ToString(Invariant) + " bibopzis" + (backpack + shoes > 0 ? " mochila " + backpack.ToString(Invariant) + " tenis " + shoes.ToString(Invariant) : string.Empty)
                + " forca " + Number(crew);
        }

        private static string[] SeedItemNames(LineTuning tuning)
        {
            var names = new string[tuning.SeedShopCount];
            names[(int)SeedItem.ExtraHelper] = "Bibopzi extra";
            names[(int)SeedItem.Multiplier] = "Multiplicador";
            names[(int)SeedItem.Hat] = "Chapeu";
            names[(int)SeedItem.Runner] = "Bibopzi Corredor";
            names[(int)SeedItem.Carrier] = "Bibopzi Carregador";
            names[(int)SeedItem.Tough] = "Bibopzi Resistente";
            for (int i = 0; i < tuning.PaintCount; i++)
            {
                names[(int)SeedItem.FirstPaint + i] = "Pintura " + (i + 1).ToString(Invariant);
            }

            return names;
        }

        /// <summary>The name the player sees (the docs and the CSV files are in Portuguese, like the studio documents).</summary>
        private static string DisplayName(LineUpgrade upgrade)
        {
            switch (upgrade)
            {
                case LineUpgrade.Hopper: return "Funil";
                case LineUpgrade.Belt: return "Esteira";
                case LineUpgrade.Crusher: return "Triturador";
                case LineUpgrade.Press: return "Prensa";
                case LineUpgrade.WorldMachine: return "Lavadora (Praia)";
                default: return "Bibopzis";
            }
        }

        private static bool TrySet(LineTuning tuning, string assignment)
        {
            int equals = assignment.IndexOf('=');
            FieldInfo field = equals > 0
                ? typeof(LineTuning).GetField(assignment.Substring(0, equals), BindingFlags.NonPublic | BindingFlags.Instance)
                : null;
            if (field == null)
            {
                return false;
            }

            string text = assignment.Substring(equals + 1);
            if (field.FieldType == typeof(double) && double.TryParse(text, NumberStyles.Float, Invariant, out double number))
            {
                field.SetValue(tuning, number);
                return true;
            }

            if (field.FieldType == typeof(int) && int.TryParse(text, NumberStyles.Integer, Invariant, out int whole))
            {
                field.SetValue(tuning, whole);
                return true;
            }

            if (field.FieldType == typeof(int[]))
            {
                string[] parts = text.Split(';');
                var levels = new int[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                {
                    if (!int.TryParse(parts[i], NumberStyles.Integer, Invariant, out levels[i]))
                    {
                        return false;
                    }
                }

                field.SetValue(tuning, levels);
                return true;
            }

            if (field.FieldType == typeof(double[]))
            {
                string[] parts = text.Split(';');
                var values = new double[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                {
                    if (!double.TryParse(parts[i], NumberStyles.Float, Invariant, out values[i]) || !double.IsFinite(values[i]))
                    {
                        return false;
                    }
                }

                field.SetValue(tuning, values);
                return true;
            }

            return false;
        }

        private static void Write(string path, StringBuilder csv)
        {
            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(false));
        }

        /// <summary>Four significant digits, invariant culture, no exponent below 1e15.</summary>
        public static string Number(double value)
        {
            if (Math.Abs(value) >= 1e15d)
            {
                return value.ToString("0.000e0", Invariant);
            }

            double magnitude = value == 0d ? 0d : Math.Floor(Math.Log10(Math.Abs(value)));
            int decimals = (int)Math.Max(0d, Math.Min(4d, 3d - magnitude));
            return Math.Round(value, decimals).ToString("0." + new string('#', Math.Max(1, decimals)), Invariant);
        }
    }
}
