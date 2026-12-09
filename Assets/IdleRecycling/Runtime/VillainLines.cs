namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// A world's villain in words (D14, D18): what it says in its balloon (short, grumpy and dry, never childish) and how the
    /// HUD names its tantrum and what the tantrum leaves on a machine. Each moment has a few lines, taken in turn by a count
    /// the game keeps (the tantrums so far), so the same moment does not repeat itself back to back. The dump's Montão throws
    /// its junk; the beach's Marolão (IR.5b, made from the Montão: the same frame, its own shape and colours) sends a wave that
    /// soaks a machine; the scrapyard's Ferrugão (IR.5c, the same frame again) rolls big scrap across the field and dents one.
    /// Every line is a text key (<see cref="GameTexts"/>, D3): <c>villain.&lt;name&gt;.&lt;moment&gt;</c> in the language files.
    /// </summary>
    public sealed class VillainLines
    {
        /// <summary>The tantrum's warning.</summary>
        public string[] Warning { get; private set; }

        /// <summary>The Bibopzis took cover: the junk turned gold.</summary>
        public string[] Missed { get; private set; }

        /// <summary>It hit: a Bibopzi went to the workshop and a machine is out.</summary>
        public string[] Hit { get; private set; }

        /// <summary>Its mood dropped: worried, then defeated (the first, calm, says nothing).</summary>
        public string[] Mood { get; private set; }

        public string ParkReady { get; private set; }
        public string Park { get; private set; }
        public string Back { get; private set; }

        /// <summary>The HUD's banner while it warns, and while the tantrum is on.</summary>
        public string Coming { get; private set; }
        public string Tantrum { get; private set; }

        /// <summary>What the banner says of the machine it hit, per machine (the funnel, the belt, the crusher).</summary>
        public string[] Buried { get; private set; }

        /// <summary>The button that puts the machine back to work at once.</summary>
        public string Fix { get; private set; }

        public static readonly VillainLines Montao = new VillainLines
        {
            Warning = new[] { "villain.montao.warning.0", "villain.montao.warning.1", "villain.montao.warning.2", "villain.montao.warning.3" },
            Missed = new[] { "villain.montao.missed.0", "villain.montao.missed.1", "villain.montao.missed.2" },
            Hit = new[] { "villain.montao.hit.0", "villain.montao.hit.1", "villain.montao.hit.2" },
            Mood = new[] { null, "villain.montao.mood.1", "villain.montao.mood.2" },
            ParkReady = "villain.montao.park_ready",
            Park = "villain.montao.park",
            Back = "villain.montao.back",
            Coming = "villain.montao.coming",
            Tantrum = "villain.montao.tantrum",
            Buried = new[] { "villain.montao.buried.0", "villain.montao.buried.1", "villain.montao.buried.2" },
            Fix = "villain.montao.fix",
        };

        public static readonly VillainLines Marolao = new VillainLines
        {
            Warning = new[] { "villain.marolao.warning.0", "villain.marolao.warning.1", "villain.marolao.warning.2", "villain.marolao.warning.3" },
            Missed = new[] { "villain.marolao.missed.0", "villain.marolao.missed.1", "villain.marolao.missed.2" },
            Hit = new[] { "villain.marolao.hit.0", "villain.marolao.hit.1", "villain.marolao.hit.2" },
            Mood = new[] { null, "villain.marolao.mood.1", "villain.marolao.mood.2" },
            ParkReady = "villain.marolao.park_ready",
            Park = "villain.marolao.park",
            Back = "villain.marolao.back",
            Coming = "villain.marolao.coming",
            Tantrum = "villain.marolao.tantrum",
            Buried = new[] { "villain.marolao.buried.0", "villain.marolao.buried.1", "villain.marolao.buried.2" },
            Fix = "villain.marolao.fix",
        };

        public static readonly VillainLines Ferrugao = new VillainLines
        {
            Warning = new[] { "villain.ferrugao.warning.0", "villain.ferrugao.warning.1", "villain.ferrugao.warning.2", "villain.ferrugao.warning.3" },
            Missed = new[] { "villain.ferrugao.missed.0", "villain.ferrugao.missed.1", "villain.ferrugao.missed.2" },
            Hit = new[] { "villain.ferrugao.hit.0", "villain.ferrugao.hit.1", "villain.ferrugao.hit.2" },
            Mood = new[] { null, "villain.ferrugao.mood.1", "villain.ferrugao.mood.2" },
            ParkReady = "villain.ferrugao.park_ready",
            Park = "villain.ferrugao.park",
            Back = "villain.ferrugao.back",
            Coming = "villain.ferrugao.coming",
            Tantrum = "villain.ferrugao.tantrum",
            Buried = new[] { "villain.ferrugao.buried.0", "villain.ferrugao.buried.1", "villain.ferrugao.buried.2" },
            Fix = "villain.ferrugao.fix",
        };

        /// <summary>The villains in the worlds' order (D18).</summary>
        private static readonly VillainLines[] Worlds = { Montao, Marolao, Ferrugao };

        /// <summary>World <paramref name="world"/>'s villain (a world without its own yet has the last one's).</summary>
        public static VillainLines For(int world) => Worlds[world < 0 ? 0 : world < Worlds.Length ? world : Worlds.Length - 1];

        /// <summary>The line's key in <paramref name="lines"/> for the <paramref name="count"/>-th time (any count, never out of range).</summary>
        public static string Pick(string[] lines, int count) => lines[(int)((uint)count % (uint)lines.Length)];
    }
}
