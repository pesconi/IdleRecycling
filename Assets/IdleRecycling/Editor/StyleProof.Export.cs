using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    public static partial class StyleProof
    {
        /// <summary>What the real home panel takes from the style B proof (IR.26): its colours and its painted sprites, by name.</summary>
        internal sealed class HomeKit
        {
            public Palette Colors;
            public Color TitleTop, TitleBottom, ParkTop, ParkBottom;
            public readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        }

        /// <summary>The look B skin, painted once per Editor session; <see cref="HomeArt"/> bakes the sprites into the project.</summary>
        internal static HomeKit ExportHomeKit()
        {
            Skin skin = Skin.Of(Look.B);
            var kit = new HomeKit
            {
                Colors = skin.Colors,
                TitleTop = skin.TitleTop,
                TitleBottom = skin.TitleBottom,
                ParkTop = skin.ParkTop,
                ParkBottom = skin.ParkBottom,
            };
            foreach (FieldInfo field in typeof(Skin).GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                if (field.FieldType == typeof(Sprite) && field.GetValue(skin) is Sprite sprite)
                {
                    kit.Sprites[field.Name] = sprite;
                }
            }

            return kit;
        }
    }
}
