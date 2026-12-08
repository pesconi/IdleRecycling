namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// What the villain says in its balloon (D14): short, grumpy and dry, never childish. Each moment has a few lines, taken in
    /// turn by a count the game keeps (the tantrums so far), so the same moment does not repeat itself back to back.
    /// </summary>
    public static class MontaoLines
    {
        /// <summary>The tantrum's warning.</summary>
        public static readonly string[] Warning =
        {
            "Chega! Isso aqui é MEU lixo!",
            "Quem mandou mexer na minha pilha?",
            "Vou devolver tudo. Com juros.",
            "Robô limpinho me irrita.",
        };

        /// <summary>The Bibopzis took cover: the junk it threw turned gold.</summary>
        public static readonly string[] Missed =
        {
            "Errei de propósito.",
            "Hunf. Robô esperto.",
            "Pode ficar. Nem queria mesmo.",
        };

        /// <summary>It hit: a Bibopzi went to the workshop and a machine is buried.</summary>
        public static readonly string[] Hit =
        {
            "Na mosca!",
            "Isso é pra aprender.",
            "Opa. Foi sem querer. Mentira.",
        };

        /// <summary>Its mood dropped: worried, then defeated.</summary>
        public static readonly string[] Mood = { null, "Ei, devagar com a minha coleção!", "Tá bom, tá bom... já entendi." };

        public const string ParkReady = "Pronto. Ganharam. Satisfeitos?";
        public const string Park = "Até que ficou bonito. Não conta pra ninguém.";
        public const string Back = "Achou que eu ia sumir?";

        /// <summary>The line of <paramref name="lines"/> for the <paramref name="count"/>-th time (any count, never out of range).</summary>
        public static string Pick(string[] lines, int count) => lines[(int)((uint)count % (uint)lines.Length)];
    }
}
