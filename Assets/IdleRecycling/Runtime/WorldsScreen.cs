using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The worlds' menu and gallery (D19 item 2, D23): a postcard per world, its park's picture once cleaned, how many times it
    /// was cleaned, its record in active play time and the seeds a park of it pays played again; the worlds past the open ones
    /// closed. While the visit is fresh (nothing played yet), each world that can be played shows "jogar".
    /// </summary>
    public sealed class WorldsScreen : MenuScreen
    {
        /// <summary>The worlds as the player reads them (D18; text keys), in the tuning's order.</summary>
        public static readonly string[] WorldNames = { "world.dump", "world.beach", "world.scrapyard" };

        /// <summary>The Resources folder of the gallery's pictures.</summary>
        public const string PostcardFolder = "Postcards";

        [Serializable]
        public struct Postcard
        {
            public Image picture;
            public TMP_Text caption;
            [Tooltip("Plays this world, while the visit is fresh.")]
            public Button play;
            [Tooltip("The shut plate of a world that is not open yet: a lock and \"soon\".")]
            public GameObject locked;
            [Tooltip("The park's picture under Resources (empty: a world without its art).")]
            public string resource;
        }

        [SerializeField] private Postcard[] postcards = Array.Empty<Postcard>();
        [Tooltip("A postcard of a world not cleaned yet: its picture darkened by this.")]
        [SerializeField] private Color unseenTint = new Color(0.22f, 0.2f, 0.26f, 1f);
        [Tooltip("A world without its art yet: its frame filled with this (a covered postcard), never an empty hole.")]
        [SerializeField] private Color closedFill = new Color(0.82f, 0.76f, 0.7f, 1f);

        private readonly HudText[] texts = { new HudText(160), new HudText(160), new HudText(160) };

        public override string Validate()
        {
            if (postcards == null || postcards.Length != WorldNames.Length)
            {
                return "the worlds' menu needs a postcard per world";
            }

            foreach (Postcard postcard in postcards)
            {
                if (postcard.picture == null || postcard.caption == null || postcard.play == null)
                {
                    return "a postcard is missing a piece";
                }
            }

            return null;
        }

        protected override void Listen()
        {
            for (int i = 0; i < postcards.Length; i++)
            {
                int world = i;
                postcards[i].play.onClick.AddListener(() => Menu.RaiseWorld(world));
            }
        }

        public override void Refresh()
        {
            WorldLoop loop = Menu.Session.Loop;
            int openWorlds = Menu.OpenWorlds;
            bool choosing = Menu.Session.CanChooseWorld;
            for (int i = 0; i < postcards.Length; i++)
            {
                Postcard postcard = postcards[i];
                bool open = i < Math.Min(openWorlds, loop.WorldCount);
                int parks = i < loop.WorldCount ? loop.Parks(i) : 0;
                bool here = open && i == loop.World;
                postcard.picture.sprite = Menu.Picture(postcard.resource);
                postcard.picture.color = postcard.picture.sprite == null ? closedFill : parks > 0 ? Color.white : unseenTint;
                HudText text = texts[i].Clear().Append(GameTexts.Get(WorldNames[i]));
                if (here)
                {
                    text.Append("  <size=70%>").Append(GameTexts.Get("worlds.here")).Append("</size>");
                }

                text.Append("\n<size=70%>");
                if (!open)
                {
                    text.Append(GameTexts.Get("worlds.closed"));
                }
                else if (parks > 0)
                {
                    text.Arg(0).Clear().Append(parks);
                    double record = loop.Record(i); // 0: cleaned before the clock existed, so there is no record to name
                    if (record > 0d)
                    {
                        text.Arg(1).Clear().AppendTime(record);
                        text.Format(GameTexts.Get(parks == 1 ? "worlds.cleaned.one" : "worlds.cleaned.other"));
                    }
                    else
                    {
                        text.Format(GameTexts.Get(parks == 1 ? "worlds.cleaned.no_record.one" : "worlds.cleaned.no_record.other"));
                    }

                    int cycle = loop.CycleOf(i);
                    bool replay = !(i == loop.FrontierWorld && cycle == loop.FrontierCycle);
                    text.Arg(0).Clear().Append(Menu.SeedTag);
                    text.Arg(1).Clear().AppendShort(Math.Floor(loop.VisitSeeds(i, Math.Max(0, cycle), replay)));
                    text.Append('\n').Format(GameTexts.Get("worlds.again"));
                }
                else
                {
                    text.Append(GameTexts.Get("worlds.not_yet"));
                }

                text.Append("</size>").WriteTo(postcard.caption);
                postcard.play.gameObject.SetActive(choosing && open && !here && loop.CanPlay(i, openWorlds));
                if (postcard.locked != null)
                {
                    postcard.locked.SetActive(!open);
                }
            }
        }

        public override void ReleasePictures()
        {
            foreach (Postcard postcard in postcards)
            {
                postcard.picture.sprite = null;
            }
        }
    }
}
