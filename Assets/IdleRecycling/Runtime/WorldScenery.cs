using System;
using System.Diagnostics;
using JungleDegree.StudioKit.Toon;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The worlds' own scenery (D18, IR.5b), one world in memory at a time (IR.5c): each world's own objects (ground,
    /// backdrop, apron, the revival of its park, its villain and bed, its machine on the line, its layer of sound) are a
    /// prefab in <c>Resources/Worlds</c> with a <see cref="WorldSet"/> on its root. Showing a world loads its prefab under the
    /// lot, destroys the one shown before and lets Unity unload what nothing points at any more (the other worlds' meshes,
    /// textures and sound), then applies the world's light and palette through the scene's appliers. This only happens on a
    /// world change (a park's card covers it) and at boot, never per frame. The line, the crew, the truck and the HUD are the
    /// same in every world; the views drawn in batches switch their looks themselves (<see cref="WorldLooks"/>).
    /// </summary>
    public sealed class WorldScenery : MonoBehaviour
    {
        /// <summary>The folder under Resources the worlds' prefabs are in.</summary>
        public const string Folder = "Worlds";

        [Tooltip("Each world's prefab, by name under Resources/Worlds, in the tuning's order.")]
        [SerializeField] private string[] worlds = Array.Empty<string>();
        [Tooltip("Where a world's objects stand (the lot).")]
        [SerializeField] private Transform parent;
        [SerializeField] private ToonVinylLookApplier lightApplier;
        [SerializeField] private ToonPaletteApplier paletteApplier;

        private int shown = -1;
        private WorldSet set;

        /// <summary>The worlds with their own scenery (a world past the last shows the last's).</summary>
        public int Count => worlds.Length;

        /// <summary>The world shown now (-1 before the first <see cref="Show"/>).</summary>
        public int Shown => shown;

        /// <summary>The objects of the world shown now (null before the first <see cref="Show"/>).</summary>
        public WorldSet Set => set;

        /// <summary>Milliseconds the last change took (load, unload and the light), for the development log.</summary>
        public double LastChangeMs { get; private set; }

        public string Validate()
        {
            if (worlds == null || worlds.Length == 0 || parent == null || lightApplier == null || paletteApplier == null)
            {
                return "the scenery needs its worlds, the lot and the scene's light and palette appliers";
            }

            foreach (string world in worlds)
            {
                if (string.IsNullOrEmpty(world))
                {
                    return "every world's scenery needs its prefab";
                }
            }

            return null;
        }

        /// <summary>The scenery a world uses.</summary>
        public int SceneryOf(int world) => Mathf.Clamp(world, 0, worlds.Length - 1);

        /// <summary>The path of world <paramref name="world"/>'s prefab under Resources.</summary>
        public string PathOf(int world) => Folder + "/" + worlds[SceneryOf(world)];

        /// <summary>
        /// Shows world <paramref name="world"/>'s scenery, loading it and unloading the one shown before; true when it changed.
        /// A prefab that cannot be loaded leaves the world shown as it was (logged).
        /// </summary>
        public bool Show(int world)
        {
            int scenery = SceneryOf(world);
            if (scenery == shown && set != null)
            {
                return false;
            }

            var clock = Stopwatch.StartNew();
            var prefab = Resources.Load<GameObject>(PathOf(scenery));
            WorldSet loaded = prefab != null ? prefab.GetComponent<WorldSet>() : null;
            string problem = loaded == null ? "no world prefab at Resources/" + PathOf(scenery) : loaded.Validate();
            if (problem != null)
            {
                Debug.LogError("[World] " + problem, this);
                return false;
            }

            Unload();
            GameObject made = Instantiate(prefab, parent, false);
            made.name = prefab.name;
            if (!Application.isPlaying)
            {
                made.hideFlags = HideFlags.DontSave; // a capture or a test in the Editor never saves a world into the scene
            }

            set = made.GetComponent<WorldSet>();
            shown = scenery;
            lightApplier.Apply(set.Light);
            paletteApplier.Apply(set.Palette);
            if (Application.isPlaying)
            {
                Resources.UnloadUnusedAssets(); // the world shown before: its meshes, textures and sound leave memory
            }

            LastChangeMs = clock.Elapsed.TotalMilliseconds;
            return true;
        }

        /// <summary>Takes the shown world's objects away (a test, a capture's end); nothing is shown after it.</summary>
        public void Unload()
        {
            if (set != null)
            {
                Object.DestroyImmediate(set.gameObject); // now, so the unload right after finds its assets free
            }

            set = null;
            shown = -1;
        }

        private void OnDestroy()
        {
            if (set != null && !Application.isPlaying)
            {
                Object.DestroyImmediate(set.gameObject);
            }
        }
    }
}
