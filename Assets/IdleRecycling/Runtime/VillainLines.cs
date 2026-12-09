namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// A world's villain in words (D14, D18): what it says in its balloon (short, grumpy and dry, never childish) and how the
    /// HUD names its tantrum and what the tantrum leaves on a machine. Each moment has a few lines, taken in turn by a count
    /// the game keeps (the tantrums so far), so the same moment does not repeat itself back to back. The dump's Montão throws
    /// its junk; the beach's Marolão (IR.5b, made from the Montão: the same frame, its own shape and colours) sends a wave that
    /// soaks a machine; the scrapyard's Ferrugão (IR.5c, the same frame again) rolls big scrap across the field and dents one.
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

        /// <summary>What happened to the machine it hit, before the last letter (o/a): "SOTERRAD", "ENCHARCAD".</summary>
        public string Struck { get; private set; }

        /// <summary>The button that puts the machine back to work at once.</summary>
        public string Fix { get; private set; }

        public static readonly VillainLines Montao = new VillainLines
        {
            Warning = new[]
            {
                "Chega! Isso aqui é MEU lixo!",
                "Quem mandou mexer na minha pilha?",
                "Vou devolver tudo. Com juros.",
                "Robô limpinho me irrita.",
            },
            Missed = new[] { "Errei de propósito.", "Hunf. Robô esperto.", "Pode ficar. Nem queria mesmo." },
            Hit = new[] { "Na mosca!", "Isso é pra aprender.", "Opa. Foi sem querer. Mentira." },
            Mood = new[] { null, "Ei, devagar com a minha coleção!", "Tá bom, tá bom... já entendi." },
            ParkReady = "Pronto. Ganharam. Satisfeitos?",
            Park = "Até que ficou bonito. Não conta pra ninguém.",
            Back = "Achou que eu ia sumir?",
            Coming = "O MONTÃO VAI TER UMA BIRRA!",
            Tantrum = "BIRRA!",
            Struck = "SOTERRAD",
            Fix = "desentupir!",
        };

        public static readonly VillainLines Marolao = new VillainLines
        {
            Warning = new[]
            {
                "Ninguém mexe na MINHA areia!",
                "Lá vem a maré. A minha maré.",
                "Quer praia limpa? Toma onda!",
                "Robô na areia me dá alergia.",
            },
            Missed = new[] { "A onda escorregou. Só isso.", "Hunf. Robô que sabe nadar.", "Fica com isso. É brinde." },
            Hit = new[] { "Encharcou! Bem feito.", "Seca aí, se conseguir.", "Maré alta. Acontece. Comigo." },
            Mood = new[] { null, "Ei! Isso aí é minha coleção de chinelo!", "Tá, tá... a maré virou." },
            ParkReady = "Pronto. Praia limpa. Felizes agora?",
            Park = "Até que dá pra pegar um sol aqui. Não espalha.",
            Back = "Achou que a maré não voltava?",
            Coming = "O MAROLÃO VAI MANDAR UMA ONDA!",
            Tantrum = "ONDA!",
            Struck = "ENCHARCAD",
            Fix = "secar!",
        };

        public static readonly VillainLines Ferrugao = new VillainLines
        {
            Warning = new[]
            {
                "Larga essa lata! É peça de coleção!",
                "Isso aqui não é lixo. É estoque.",
                "Vou rolar umas peças. Sem pressa.",
                "Robô novo, peça velha. Vamos ver quem ganha.",
            },
            Missed = new[] { "Ferrugem no rolamento. Só isso.", "Hunf. Robô que desvia.", "Fica com essa. Já tenho outra igual." },
            Hit = new[] { "Amassou! Bem na lataria.", "Agora tem que desamassar.", "Opa. Escorregou da pilha. Ou não." },
            Mood = new[] { null, "Ei! Esse para-choque era de estimação!", "Tá bom... tá bom... pode levar o metal." },
            ParkReady = "Pronto. Pátio limpo. Contentes?",
            Park = "Até que esse jardim tem estilo. Não espalha.",
            Back = "Achou que eu ia pro ferro-velho? Eu SOU o ferro-velho.",
            Coming = "O FERRUGÃO VAI ROLAR SUCATA!",
            Tantrum = "SUCATA!",
            Struck = "AMASSAD",
            Fix = "desamassar!",
        };

        /// <summary>The villains in the worlds' order (D18).</summary>
        private static readonly VillainLines[] Worlds = { Montao, Marolao, Ferrugao };

        /// <summary>World <paramref name="world"/>'s villain (a world without its own yet has the last one's).</summary>
        public static VillainLines For(int world) => Worlds[world < 0 ? 0 : world < Worlds.Length ? world : Worlds.Length - 1];

        /// <summary>The line of <paramref name="lines"/> for the <paramref name="count"/>-th time (any count, never out of range).</summary>
        public static string Pick(string[] lines, int count) => lines[(int)((uint)count % (uint)lines.Length)];
    }
}
