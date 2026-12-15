using System;
using JungleDegree.StudioKit.Core;
using JungleDegree.StudioKit.Editor;
using UnityEditor;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The game's sounds (IR.4) as the kit's audio theme: the clips written by <c>Tools/audio/line_sounds.py</c> (by
    /// synthesis, registered in docs/licencas.md), imported with the kit's release settings (<see cref="AudioClipImport"/>),
    /// mapped to the kit's roles (a sale, a tap, the fanfare) and to the game's extra sounds (<see cref="LineAudio.Extras"/>).
    /// </summary>
    public static class StageAudio
    {
        public const string Folder = "Assets/IdleRecycling/Audio";
        public const string LicencesPath = "docs/licencas.md";
        public const string HowToMake = "py -3.13 -I Tools/audio/line_sounds.py Assets/IdleRecycling/Audio (the synthesized effects), then Tools/audio/effects_pack.py (the Kenney ones, IR.16d)";

        public const string Sold = "Sold";
        public const string Click = "Click";
        public const string Fanfare = "Fanfare";
        public const string Reward = "Reward";

        /// <summary>
        /// The music (IR.16c, D31): the Stable Audio tracks cut into loops by <c>Tools/audio/music_pack.py</c>. One per world,
        /// in the tuning's order, each held by that world's prefab (WorldSet), so only the shown world's is loaded; and the
        /// home panel's, which plays under the panel and on the park's card (LineAudio).
        /// </summary>
        public const string HomeMusic = "MusicHome";
        public static readonly string[] WorldMusic = { "MusicDump", "MusicBeach", "MusicScrap" };

        /// <summary>How loud each track plays, as data (the files carry about -20 LUFS with 3 dB of headroom): the worlds' in
        /// the tuning's order, then the home panel's. Tuned by ear against the effects.</summary>
        public const float WorldMusicVolume = 0.5f;
        public const float HomeMusicVolume = 0.5f;
        public const float MusicFadeSeconds = 1.2f;

        /// <summary>Every clip of the game, effects then music.</summary>
        public static readonly string[] Clips =
        {
            Sold, Click, Fanfare, LineAudio.Buy, LineAudio.NewModel, LineAudio.NewHelper, LineAudio.Grumble, LineAudio.Refused,
            LineAudio.Tantrum, LineAudio.Throw, LineAudio.Bonk, LineAudio.Bloom, LineAudio.Tide, LineAudio.Wave, LineAudio.Gurgle,
            LineAudio.ScrapRumble, LineAudio.ScrapRoll, LineAudio.ScrapGrumble, LineAudio.DigOut, LineAudio.ShakeDry, LineAudio.HammerOut, Reward,
            WorldMusic[0], WorldMusic[1], WorldMusic[2], HomeMusic,
        };

        public static bool IsMusic(string clip) => clip == HomeMusic || Array.IndexOf(WorldMusic, clip) >= 0;

        /// <summary>The ten effects from Kenney's CC0 packs (IR.16d, D32/D33), cut and levelled by <c>Tools/audio/effects_pack.py</c>
        /// from <c>effects_kenney.json</c>; their file level is calibrated, so the import must not renormalize them.</summary>
        public static readonly string[] KenneyEffects =
        {
            LineAudio.Bonk, LineAudio.Refused, LineAudio.DigOut, LineAudio.HammerOut, LineAudio.Throw,
            Click, LineAudio.Buy, LineAudio.NewHelper, LineAudio.NewModel, LineAudio.Bloom,
        };

        private static bool KeepsFileLevel(string clip) => IsMusic(clip) || Array.IndexOf(KenneyEffects, clip) >= 0;

        /// <summary>World <paramref name="world"/>'s music, for its prefab.</summary>
        public static UnityEngine.AudioClip MusicOf(int world) => Load(WorldMusic[world]);

        /// <summary>Null when every clip is there, imported for release and registered; otherwise what is wrong.</summary>
        public static string Problem()
        {
            return AudioClipImport.TryValidate(Folder, Clips, IsMusic, LicencesPath, HowToMake, out string error) ? null : error;
        }

        /// <summary>Fills the theme of <paramref name="audio"/>: roles and extra sounds, and the music's two sources and home track.</summary>
        public static void Configure(LineAudio audio)
        {
            var serialized = new SerializedObject(audio);
            SerializedProperty theme = serialized.FindProperty("theme");
            theme.FindPropertyRelative("enabled").boolValue = true;
            // The kit's theme demands a track for each phase and plays it on its one source; the line's music is LineAudio's own
            // (crossfades by world and panel), so the kit's source gets the home clip, which is resident anyway, at volume 0.
            UnityEngine.AudioClip kitClip = Load(HomeMusic);
            theme.FindPropertyRelative("menuMusic").objectReferenceValue = kitClip;
            theme.FindPropertyRelative("runMusic").objectReferenceValue = kitClip;
            theme.FindPropertyRelative("musicVolume").floatValue = 0f;
            theme.FindPropertyRelative("voiceLimit").intValue = 6;

            (GameSound role, string clip, float volume, float interval)[] roles =
            {
                (GameSound.Coin, Sold, 0.55f, 0.12f),
                (GameSound.ButtonClick, Click, 1f, 0.05f),
                (GameSound.Victory, Fanfare, 0.9f, 0.5f),
                // The kit's theme wants a clip for every role; the line never plays these, so they take the nearest sound.
                (GameSound.GateGood, LineAudio.Buy, 0.8f, 0.05f),
                (GameSound.GateBad, LineAudio.Refused, 1f, 0.15f),
                (GameSound.UnitLoss, LineAudio.Refused, 1f, 0.15f),
                (GameSound.Finish, Fanfare, 0.9f, 0.5f),
                (GameSound.Defeat, LineAudio.Grumble, 0.85f, 1f),
                (GameSound.ButtonBack, Click, 1f, 0.05f),
                (GameSound.AdReward, Reward, 0.85f, 0.3f),
            };
            SerializedProperty sounds = theme.FindPropertyRelative("sounds");
            sounds.arraySize = roles.Length;
            for (int i = 0; i < roles.Length; i++)
            {
                SerializedProperty entry = sounds.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("sound").enumValueIndex = (int)roles[i].role;
                entry.FindPropertyRelative("clip").objectReferenceValue = Load(roles[i].clip);
                entry.FindPropertyRelative("volume").floatValue = roles[i].volume;
                entry.FindPropertyRelative("pitchVariation").floatValue = 0.04f;
                entry.FindPropertyRelative("minimumInterval").floatValue = roles[i].interval;
            }

            (string id, float volume, float interval, bool vibrate)[] extras =
            {
                (LineAudio.Buy, 0.8f, 0.05f, true),
                (LineAudio.NewModel, 0.91f, 0.3f, true),
                (LineAudio.NewHelper, 1f, 0.3f, true),
                (LineAudio.Grumble, 0.85f, 1f, false),
                (LineAudio.Refused, 1f, 0.15f, false),
                (LineAudio.Tantrum, 0.85f, 2f, false),
                (LineAudio.Throw, 1f, 1f, true),
                (LineAudio.Bonk, 1f, 0.08f, true),
                (LineAudio.Bloom, 1f, 0.5f, false),
                (LineAudio.Tide, 0.85f, 2f, false),
                (LineAudio.Wave, 0.85f, 1f, true),
                (LineAudio.Gurgle, 0.85f, 1f, false),
                (LineAudio.ScrapRumble, 0.85f, 2f, false),
                (LineAudio.ScrapRoll, 0.85f, 1f, true),
                (LineAudio.ScrapGrumble, 0.85f, 1f, false),
                (LineAudio.DigOut, 0.85f, 0.3f, true),
                (LineAudio.ShakeDry, 0.8f, 0.3f, true),
                (LineAudio.HammerOut, 1f, 0.3f, true),
            };
            SerializedProperty extraSounds = theme.FindPropertyRelative("extraSounds");
            extraSounds.arraySize = extras.Length;
            for (int i = 0; i < extras.Length; i++)
            {
                SerializedProperty entry = extraSounds.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("id").stringValue = extras[i].id;
                entry.FindPropertyRelative("clip").objectReferenceValue = Load(extras[i].id);
                entry.FindPropertyRelative("volume").floatValue = extras[i].volume;
                entry.FindPropertyRelative("pitchVariation").floatValue = 0.03f;
                entry.FindPropertyRelative("minimumInterval").floatValue = extras[i].interval;
                entry.FindPropertyRelative("vibrate").boolValue = extras[i].vibrate;
                entry.FindPropertyRelative("vibrationMilliseconds").intValue = 25;
                entry.FindPropertyRelative("vibrationAmplitude").intValue = 120;
            }

            // Two sources so one track fades out under the next one's fade-in; each holds a clip only while it plays it.
            UnityEngine.AudioSource[] sources = audio.GetComponents<UnityEngine.AudioSource>();
            SerializedProperty music = serialized.FindProperty("music");
            music.arraySize = 2;
            for (int i = 0; i < 2; i++)
            {
                UnityEngine.AudioSource source = i < sources.Length ? sources[i] : audio.gameObject.AddComponent<UnityEngine.AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.clip = null; // the clip comes with the world shown (WorldSet) or the home panel
                source.volume = 0f;
                source.spatialBlend = 0f;
                music.GetArrayElementAtIndex(i).objectReferenceValue = source;
            }

            serialized.FindProperty("homeMusic").objectReferenceValue = Load(HomeMusic);
            serialized.FindProperty("homeVolume").floatValue = HomeMusicVolume;
            serialized.FindProperty("fadeSeconds").floatValue = MusicFadeSeconds;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            string problem = Problem();
            if (problem != null)
            {
                throw new InvalidOperationException("sounds: " + problem);
            }

            if (!audio.Theme.TryValidate(out string error))
            {
                throw new InvalidOperationException("audio theme: " + error);
            }
        }

        private static UnityEngine.AudioClip Load(string clip)
        {
            string path = $"{Folder}/{clip}.wav";
            UnityEngine.AudioClip loaded = AudioClipImport.Load(path, IsMusic(clip), HowToMake)
                ?? throw new InvalidOperationException(clip + " did not import");
            if (KeepsFileLevel(clip))
            {
                KeepLevel(path);
            }

            return loaded;
        }

        // Unity's import normalizes a mono clip to its peak; the music's and the Kenney effects' level is the file's and the data's (music_pack.py, effects_pack.py), so it stays as made.
        private static void KeepLevel(string path)
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            var serialized = new SerializedObject(importer);
            SerializedProperty normalize = serialized.FindProperty("m_Normalize") ?? serialized.FindProperty("normalize");
            if (normalize == null)
            {
                throw new InvalidOperationException($"audio import: {path} has no normalize property.");
            }

            if (normalize.boolValue)
            {
                normalize.boolValue = false;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                importer.SaveAndReimport();
            }
        }
    }
}
