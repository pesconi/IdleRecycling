using System;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>The light a painting of a clean park is made in (IR.15b): the same park at three times of the day.</summary>
    public enum PaintingLight
    {
        Morning = 0,
        Dusk = 1,
        Night = 2,
    }

    /// <summary>One painting of the album: the world's clean park in one light, drawn from a fixed seed.</summary>
    public readonly struct PaintingId : IEquatable<PaintingId>
    {
        public PaintingId(int world, PaintingLight light, int seed)
        {
            World = world;
            Light = light;
            Seed = seed;
        }

        /// <summary>The world (the order of <see cref="WorldLoop"/>'s worlds: dump, beach, scrapyard).</summary>
        public int World { get; }

        public PaintingLight Light { get; }

        /// <summary>The seed the painting is made from (the same seed gives the same picture).</summary>
        public int Seed { get; }

        public bool Equals(PaintingId other) => World == other.World && Light == other.Light && Seed == other.Seed;

        public override bool Equals(object obj) => obj is PaintingId other && Equals(other);

        public override int GetHashCode() => (World * 31 + (int)Light) * 31 + Seed;
    }

    /// <summary>
    /// The album's paintings as data (IR.15b): 3 worlds in 3 lights, each cut in <see cref="PiecesPerPainting"/> pieces
    /// that the player earns by cleaning layers (the layers a piece takes are in <see cref="LineTuning.PaintingLayersPerPiece"/>).
    /// Pure, no Unity types: the Editor tool that renders the images and the loader that shows them read the same list,
    /// in <see cref="Index"/> order (world first, then light).
    /// </summary>
    public static class PaintingCatalog
    {
        /// <summary>Pieces every painting is cut in.</summary>
        public const int PiecesPerPainting = 8;

        public const int Worlds = 3;
        public const int Lights = 3;
        public const int Count = Worlds * Lights;

        // The folder under Resources the images are loaded from, and the world part of each file's name.
        public const string Folder = "Paintings";
        private static readonly string[] WorldFiles = { "Lixao", "Praia", "FerroVelho" };
        private static readonly string[] LightFiles = { "Morning", "Dusk", "Night" };
        // The names, in Index order: each key is in both languages' files.
        private static readonly string[] NameKeys =
        {
            "painting.dump.morning", "painting.dump.dusk", "painting.dump.night",
            "painting.beach.morning", "painting.beach.dusk", "painting.beach.night",
            "painting.scrapyard.morning", "painting.scrapyard.dusk", "painting.scrapyard.night",
        };

        // One fixed seed per painting: nothing random is left in the render.
        private const int SeedBase = 1500;

        /// <summary>The place of a painting in the list (world first, then light); -1 for a world or light that does not exist.</summary>
        public static int Index(int world, PaintingLight light)
        {
            if (world < 0 || world >= Worlds || (int)light < 0 || (int)light >= Lights)
            {
                return -1;
            }

            return world * Lights + (int)light;
        }

        /// <summary>The painting at <paramref name="index"/>; an index outside the list throws.</summary>
        public static PaintingId At(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            int world = index / Lights;
            var light = (PaintingLight)(index % Lights);
            return new PaintingId(world, light, SeedBase + index);
        }

        /// <summary>The text key of the painting's name (Portuguese and English are in the texts' files).</summary>
        public static string NameKey(PaintingId id) => NameKeys[Index(id.World, id.Light)];

        /// <summary>The file's name (no folder, no extension) the image is written and loaded under.</summary>
        public static string FileName(PaintingId id) => "Painting_" + WorldFiles[id.World] + "_" + LightFiles[(int)id.Light];

        /// <summary>The name <c>Resources.Load</c> takes for the painting (full size).</summary>
        public static string Resource(PaintingId id) => Folder + "/" + FileName(id);

        /// <summary>The name of the painting's half-size image (T53): the album's thumbnails and, on the lower steps of the quality, every use.</summary>
        public static string SmallResource(PaintingId id) => Folder + "/" + FileName(id) + SmallSuffix;

        /// <summary>The image to load for the painting: the half-size one when <paramref name="small"/> (the device's quality step asks for it).</summary>
        public static string Resource(PaintingId id, bool small) => small ? SmallResource(id) : Resource(id);

        /// <summary>The end of a half-size image's file name (T53).</summary>
        public const string SmallSuffix = "_Small";

        /// <summary>The whole image's size in pixels (the small one is half of it): the background covers the view from its shape.</summary>
        public const int PixelWidth = 768;
        public const int PixelHeight = 1152;

        /// <summary>The painting shown for a world while nothing of the album is earned: its morning.</summary>
        public static PaintingId Cover(int world) => At(Index(world, PaintingLight.Morning));
    }
}
