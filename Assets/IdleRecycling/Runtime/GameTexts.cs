using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Texts;
using JungleDegree.StudioKit.UI;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// Every text the player reads (D3, T29, T30): one file per language in <c>Resources/Texts</c> (the kit's
    /// <see cref="TextTable"/> format; <c>en</c> is the fallback and the reference), loaded once into the kit's
    /// <see cref="TextSet"/>. The language is the phone's (<see cref="TextBinding.DeviceChoice"/>, English when the game does
    /// not ship it); a development build also takes <see cref="LanguageArgument"/> (<c>-e unity "-irLanguage en"</c>) to check
    /// a language on the device. Code reads a text by its key (<see cref="Get"/>): a dictionary lookup that allocates nothing;
    /// every key the code names is checked against the files by the EditMode tests.
    /// </summary>
    public static class GameTexts
    {
        public const string Folder = "Texts";
        public const string Fallback = TextSet.DefaultFallback;
        public const string LanguageArgument = "-irLanguage";

        private static TextSet set;

        /// <summary>The game's texts, loaded on first use in the phone's language.</summary>
        public static TextSet Set
        {
            get
            {
                if (set == null)
                {
                    set = Load();
                    set.Use(StartLanguage(set));
                }

                return set;
            }
        }

        /// <summary>The text of <paramref name="key"/> in the language in use (a key missing from the files throws).</summary>
        public static string Get(string key) => Set.Get(Set.Id(key));

        /// <summary>The text of <paramref name="key"/>, or null for a null key (the "none" entries of the name lists).</summary>
        public static string GetOrNull(string key) => key == null ? null : Get(key);

        /// <summary>Switches every text to <paramref name="language"/> (false when the game does not ship it).</summary>
        public static bool Use(string language) => Set.Use(language);

        /// <summary>Reads the language files; a broken file stops the game here, never halfway through a screen.</summary>
        public static TextSet Load()
        {
            TextAsset[] files = Resources.LoadAll<TextAsset>(Folder);
            var texts = new string[files.Length];
            var names = new string[files.Length];
            for (int i = 0; i < files.Length; i++)
            {
                texts[i] = files[i].text;
                names[i] = files[i].name;
            }

            var problems = new List<string>();
            if (!TextSet.TryCreate(texts, names, Fallback, problems, out TextSet loaded))
            {
                throw new InvalidOperationException("texts: " + string.Join("; ", problems));
            }

            return loaded;
        }

        private static string StartLanguage(TextSet texts)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            string asked = ReadLanguage(Environment.GetCommandLineArgs());
            if (asked != null && texts.Has(asked))
            {
                return asked;
            }
#endif
            return TextBinding.DeviceChoice(texts);
        }

        /// <summary>The language after <see cref="LanguageArgument"/> (two or three small letters), or null.</summary>
        public static string ReadLanguage(string[] arguments)
        {
            for (int i = 0; arguments != null && i + 1 < arguments.Length; i++)
            {
                if (arguments[i] != LanguageArgument)
                {
                    continue;
                }

                string code = arguments[i + 1];
                bool valid = code.Length is 2 or 3;
                for (int c = 0; c < code.Length && valid; c++)
                {
                    valid = code[c] >= 'a' && code[c] <= 'z';
                }

                return valid ? code : null;
            }

            return null;
        }
    }
}
