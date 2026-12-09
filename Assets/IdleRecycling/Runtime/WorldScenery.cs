using System;
using JungleDegree.StudioKit.Toon;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The worlds' own scenery (D18, IR.5b): per world, the objects that are only its own (the ground and its top, the far
    /// backdrop, the apron, the revival of its park, its villain and the villain's bed), its light and its palette. The line,
    /// the crew, the truck and the HUD are the same in every world; the views drawn in batches switch their looks
    /// themselves (<see cref="WorldLooks"/>). Showing a world turns the others' objects off and applies its light and
    /// palette through the scene's appliers, once, on a change only.
    /// </summary>
    public sealed class WorldScenery : MonoBehaviour
    {
        [Serializable]
        public struct World
        {
            [Tooltip("Everything only this world has: on while it is shown.")]
            public GameObject root;
            public MontaoView villain;
            public TerrainRevival revival;
            public ToonVinylLook light;
            public ToonPalette palette;
        }

        [SerializeField] private World[] worlds = Array.Empty<World>();
        [SerializeField] private ToonVinylLookApplier lightApplier;
        [SerializeField] private ToonPaletteApplier paletteApplier;

        private int shown = -1;

        /// <summary>The worlds with their own scenery (a world past the last shows the last's).</summary>
        public int Count => worlds.Length;

        /// <summary>The world shown now (-1 before the first <see cref="Show"/>).</summary>
        public int Shown => shown;

        public string Validate()
        {
            if (worlds == null || worlds.Length == 0 || lightApplier == null || paletteApplier == null)
            {
                return "the scenery needs its worlds and the scene's light and palette appliers";
            }

            foreach (World world in worlds)
            {
                if (world.root == null || world.villain == null || world.revival == null || world.light == null || world.palette == null)
                {
                    return "every world's scenery needs its objects, villain, revival, light and palette";
                }

                string problem = world.villain.Validate() ?? world.revival.Validate() ?? world.light.Validate() ?? world.palette.Validate();
                if (problem != null)
                {
                    return problem;
                }
            }

            return null;
        }

        /// <summary>The scenery a world uses.</summary>
        public int SceneryOf(int world) => Mathf.Clamp(world, 0, worlds.Length - 1);

        public MontaoView VillainOf(int world) => worlds[SceneryOf(world)].villain;

        public TerrainRevival RevivalOf(int world) => worlds[SceneryOf(world)].revival;

        /// <summary>Shows world <paramref name="world"/>'s scenery; true when it changed.</summary>
        public bool Show(int world)
        {
            int scenery = SceneryOf(world);
            if (scenery == shown)
            {
                return false;
            }

            shown = scenery;
            for (int i = 0; i < worlds.Length; i++)
            {
                if (i != scenery)
                {
                    worlds[i].root.SetActive(false);
                }
            }

            worlds[scenery].root.SetActive(true);
            lightApplier.Apply(worlds[scenery].light);
            paletteApplier.Apply(worlds[scenery].palette);
            return true;
        }
    }
}
