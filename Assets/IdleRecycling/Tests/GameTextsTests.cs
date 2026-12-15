using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using JungleDegree.IdleRecycling.Editor;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.Texts;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>
    /// IR.8 (D3, T30): the game's texts in English and Portuguese. The files pass the kit's check against the game's font, every
    /// key the code names is in them and every key in them is named by the code (no text left over), the language follows the
    /// phone with English as the fallback, and a line with numbers is written without allocating.
    /// </summary>
    public sealed class GameTextsTests
    {
        // A text key as the code writes it: two or more dotted parts starting with one of the files' groups.
        private static readonly Regex KeyLiteral = new Regex("\"((?:album|painting|piece|hud|upgrade|machine|banner|ad|offline|time|common|card|mission|word|world|toast|worlds|seeds|tab|paint|hat|special|villain|format|menu|home|shop|crew|settings)(?:\\.[a-z0-9_]+)+)\"");

        [Test]
        public void TheFilesPassTheKitsCheckWithTheGamesFont()
        {
            TextAsset[] files = Resources.LoadAll<TextAsset>(GameTexts.Folder);
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(StageFonts.SdfPath);
            Assert.IsNotNull(font, StageFonts.SdfPath);
            List<string> problems = TextTableCheck.Problems(files, GameTexts.Fallback, font, out TextSet set);
            Assert.IsEmpty(problems, string.Join("\n", problems));
            Assert.AreEqual(2, set.LanguageCount, "English and Portuguese (D3)");
            Assert.IsTrue(set.Has("en") && set.Has("pt"));
        }

        [Test]
        public void EveryKeyTheCodeNamesIsInTheFilesAndEveryKeyInTheFilesIsNamed()
        {
            TextSet set = GameTexts.Set;
            var named = new HashSet<string>();
            foreach (string folder in new[] { "Runtime", "Editor", "Economy" })
            {
                foreach (string file in Directory.GetFiles(Path.Combine(Application.dataPath, "IdleRecycling", folder), "*.cs"))
                {
                    foreach (Match match in KeyLiteral.Matches(File.ReadAllText(file)))
                    {
                        named.Add(match.Groups[1].Value);
                    }
                }
            }

            var missing = new List<string>();
            foreach (string key in named)
            {
                if (!set.TryId(key, out _))
                {
                    missing.Add(key);
                }
            }

            var unused = new List<string>();
            for (int id = 0; id < set.Count; id++)
            {
                if (!named.Contains(set.KeyAt(id)))
                {
                    unused.Add(set.KeyAt(id));
                }
            }

            Assert.IsEmpty(missing, "named in the code, not in the files: " + string.Join(", ", missing));
            Assert.IsEmpty(unused, "in the files, never named: " + string.Join(", ", unused));
        }

        [Test]
        public void ThePhonesLanguageIsUsedAndEnglishOtherwise()
        {
            TextSet set = GameTexts.Set;
            Assert.AreEqual("pt", set.Choose("Portuguese"));
            Assert.AreEqual("en", set.Choose("English"));
            Assert.AreEqual("en", set.Choose("Japanese"), "a language the game does not ship falls back to English");
            Assert.AreEqual("en", GameTexts.ReadLanguage(new[] { "app", GameTexts.LanguageArgument, "en" }));
            Assert.IsNull(GameTexts.ReadLanguage(new[] { GameTexts.LanguageArgument, "EN-us" }), "only small letters");
            Assert.IsNull(GameTexts.ReadLanguage(new[] { GameTexts.LanguageArgument }));
        }

        [Test]
        public void ALineWithNumbersIsFilledInEachLanguageWithoutAllocating()
        {
            TextSet set = GameTexts.Set;
            string before = set.Language;
            var line = new HudText();
            try
            {
                set.Use("pt");
                line.Arg(0).Clear().AppendDecimal(2.5d);
                line.Arg(1).Clear().Append(7);
                line.Clear().Format(GameTexts.Get("banner.gold"));
                Assert.AreEqual("LIXO DOURADO! ×2,5 · 7 s", line.ToString());
                set.Use("en");
                line.Arg(0).Clear().AppendDecimal(2.5d);
                line.Clear().Format(GameTexts.Get("banner.gold"));
                Assert.AreEqual("GOLD JUNK! ×2.5 · 7 s", line.ToString());

                long allocated = System.GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 100; i++)
                {
                    line.Arg(0).Clear().Append(i);
                    line.Clear().Format(GameTexts.Get(i % 2 == 0 ? "banner.repair.one" : "banner.repair.other"));
                }

                Assert.AreEqual(0, System.GC.GetAllocatedBytesForCurrentThread() - allocated, "no allocation per line");
            }
            finally
            {
                set.Use(before);
            }
        }

        [Test]
        public void ShortNumbersTakeTheLanguagesDecimalMarkWithoutAllocating()
        {
            TextSet set = GameTexts.Set;
            string before = set.Language;
            var line = new HudText();
            try
            {
                set.Use("pt");
                Assert.AreEqual("1,79K", line.Clear().AppendShort(1790d).ToString(), "1.79K would read 1790 in Portuguese");
                Assert.AreEqual("12,3K", line.Clear().AppendShort(12345d).ToString());
                Assert.AreEqual("1K", line.Clear().AppendShort(1000d).ToString());
                Assert.AreEqual("999", line.Clear().AppendShort(999d).ToString());
                set.Use("en");
                Assert.AreEqual("1.79K", line.Clear().AppendShort(1790d).ToString());
                Assert.AreEqual("12.3K", line.Clear().AppendShort(12345d).ToString());
                Assert.AreEqual("999", line.Clear().AppendShort(999d).ToString());

                set.Use("pt");
                long allocated = System.GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 100; i++)
                {
                    line.Clear().AppendShort(1234.5d * i);
                }

                Assert.AreEqual(0, System.GC.GetAllocatedBytesForCurrentThread() - allocated, "no allocation per number");
            }
            finally
            {
                set.Use(before);
            }
        }
    }
}
