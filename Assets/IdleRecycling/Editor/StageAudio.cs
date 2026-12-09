using System;
using JungleDegree.StudioKit.Core;
using JungleDegree.StudioKit.Editor;
using UnityEditor;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The game's sounds (IR.4) as the kit's audio theme: the clips written by <c>Tools/audio/line_sounds.py</c> (by
    /// synthesis, registered in docs/licencas.md), imported with the kit's release settings (<see cref="AudioClipImport"/>),
    /// mapped to the kit's roles (a sale, a tap, the fanfare; the dump's groove as the run music and the park's loop as the
    /// menu music) and to the game's extra sounds (<see cref="LineAudio.Extras"/>).
    /// </summary>
    public static class StageAudio
    {
        public const string Folder = "Assets/IdleRecycling/Audio";
        public const string LicencesPath = "docs/licencas.md";
        public const string HowToMake = "py -3.13 -I Tools/audio/line_sounds.py Assets/IdleRecycling/Audio";

        public const string Sold = "Sold";
        public const string Click = "Click";
        public const string Fanfare = "Fanfare";
        public const string Reward = "Reward";
        public const string DumpMusic = "DumpGroove";
        public const string ParkMusic = "ParkLoop";

        /// <summary>The worlds' layers over the groove (IR.5b, IR.5c), per world in the tuning's order (none on the dump): each
        /// world's prefab holds its own (WorldSet), so only the shown world's is loaded.</summary>
        public const string BeachLayer = "BeachBed";
        public const string ScrapLayer = "ScrapBed";
        public static readonly string[] WorldLayers = { null, BeachLayer, ScrapLayer };

        /// <summary>Every clip of the game, effects then music.</summary>
        public static readonly string[] Clips =
        {
            Sold, Click, Fanfare, LineAudio.Buy, LineAudio.NewModel, LineAudio.NewHelper, LineAudio.Grumble, LineAudio.Refused,
            LineAudio.Tantrum, LineAudio.Throw, LineAudio.Bonk, LineAudio.Bloom, LineAudio.Tide, LineAudio.Wave, LineAudio.Gurgle,
            LineAudio.ScrapRumble, LineAudio.ScrapRoll, LineAudio.ScrapGrumble, LineAudio.DigOut, LineAudio.ShakeDry, LineAudio.HammerOut, Reward,
            DumpMusic, ParkMusic, BeachLayer, ScrapLayer,
        };

        public static bool IsMusic(string clip) => clip == DumpMusic || clip == ParkMusic || clip == BeachLayer || clip == ScrapLayer;

        /// <summary>World <paramref name="world"/>'s layer over the groove (null: none), for its prefab.</summary>
        public static UnityEngine.AudioClip WorldLayer(int world) =>
            world < WorldLayers.Length && WorldLayers[world] != null ? Load(WorldLayers[world]) : null;

        /// <summary>Null when every clip is there, imported for release and registered; otherwise what is wrong.</summary>
        public static string Problem()
        {
            return AudioClipImport.TryValidate(Folder, Clips, IsMusic, LicencesPath, HowToMake, out string error) ? null : error;
        }

        /// <summary>Fills the theme of <paramref name="audio"/>: roles, extra sounds and the two loops.</summary>
        public static void Configure(LineAudio audio)
        {
            var serialized = new SerializedObject(audio);
            SerializedProperty theme = serialized.FindProperty("theme");
            theme.FindPropertyRelative("enabled").boolValue = true;
            theme.FindPropertyRelative("menuMusic").objectReferenceValue = Load(ParkMusic);
            theme.FindPropertyRelative("runMusic").objectReferenceValue = Load(DumpMusic);
            theme.FindPropertyRelative("musicVolume").floatValue = 0.4f;
            theme.FindPropertyRelative("voiceLimit").intValue = 6;

            (GameSound role, string clip, float volume, float interval)[] roles =
            {
                (GameSound.Coin, Sold, 0.55f, 0.12f),
                (GameSound.ButtonClick, Click, 0.7f, 0.05f),
                (GameSound.Victory, Fanfare, 0.9f, 0.5f),
                // The kit's theme wants a clip for every role; the line never plays these, so they take the nearest sound.
                (GameSound.GateGood, LineAudio.Buy, 0.8f, 0.05f),
                (GameSound.GateBad, LineAudio.Refused, 0.6f, 0.15f),
                (GameSound.UnitLoss, LineAudio.Refused, 0.6f, 0.15f),
                (GameSound.Finish, Fanfare, 0.9f, 0.5f),
                (GameSound.Defeat, LineAudio.Grumble, 0.85f, 1f),
                (GameSound.ButtonBack, Click, 0.7f, 0.05f),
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
                (LineAudio.NewModel, 0.9f, 0.3f, true),
                (LineAudio.NewHelper, 0.85f, 0.3f, true),
                (LineAudio.Grumble, 0.85f, 1f, false),
                (LineAudio.Refused, 0.6f, 0.15f, false),
                (LineAudio.Tantrum, 0.85f, 2f, false),
                (LineAudio.Throw, 0.8f, 1f, true),
                (LineAudio.Bonk, 0.75f, 0.08f, true),
                (LineAudio.Bloom, 0.8f, 0.5f, false),
                (LineAudio.Tide, 0.85f, 2f, false),
                (LineAudio.Wave, 0.85f, 1f, true),
                (LineAudio.Gurgle, 0.85f, 1f, false),
                (LineAudio.ScrapRumble, 0.85f, 2f, false),
                (LineAudio.ScrapRoll, 0.85f, 1f, true),
                (LineAudio.ScrapGrumble, 0.85f, 1f, false),
                (LineAudio.DigOut, 0.8f, 0.3f, true),
                (LineAudio.ShakeDry, 0.8f, 0.3f, true),
                (LineAudio.HammerOut, 0.8f, 0.3f, true),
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

            UnityEngine.AudioSource source = audio.GetComponent<UnityEngine.AudioSource>();
            if (source == null)
            {
                source = audio.gameObject.AddComponent<UnityEngine.AudioSource>();
            }

            source.playOnAwake = false;
            source.loop = true;
            source.clip = null; // the layer comes with the world shown (WorldSet)
            source.spatialBlend = 0f;
            serialized.FindProperty("layer").objectReferenceValue = source;
            serialized.FindProperty("layerVolume").floatValue = 0.5f;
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
            return AudioClipImport.Load($"{Folder}/{clip}.wav", IsMusic(clip), HowToMake)
                ?? throw new InvalidOperationException(clip + " did not import");
        }
    }
}
