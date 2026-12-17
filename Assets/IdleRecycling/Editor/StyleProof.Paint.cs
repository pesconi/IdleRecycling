using System;
using System.Collections.Generic;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// IR.25: the sprites of the style proof, painted by code (no file enters the game): 9-slice buttons, plates and chips with
    /// gradient, rim light, gloss, darker base and ink outline, soft shadows, and one family of icons (same ink, same light).
    /// The light comes from the top-left everywhere (P16). Distances are in texture pixels at the 1080-wide canvas, so a
    /// sprite is shown 1:1 (a sliced image only stretches its flat middle).
    /// </summary>
    public static partial class StyleProof
    {
        /// <summary>The parameters of one look of a plate (button, chip, panel).</summary>
        public readonly struct Plate
        {
            public Plate(Color top, Color mid, Color bottom, Color baseColor, float baseShare, Color ink, float outline, float radius,
                float gloss, bool crescent, float rim, float grain, bool corrugate)
            {
                Top = top;
                Mid = mid;
                Bottom = bottom;
                Base = baseColor;
                BaseShare = baseShare;
                Ink = ink;
                Outline = outline;
                Radius = radius;
                Gloss = gloss;
                Crescent = crescent;
                Rim = rim;
                Grain = grain;
                Corrugate = corrugate;
            }

            public Color Top { get; }
            public Color Mid { get; }
            public Color Bottom { get; }
            public Color Base { get; }
            public float BaseShare { get; }
            public Color Ink { get; }
            public float Outline { get; }
            public float Radius { get; }
            public float Gloss { get; }
            public bool Crescent { get; }
            public float Rim { get; }
            public float Grain { get; }
            public bool Corrugate { get; }

            /// <summary>The same plate with another corner radius (pills and small seals).</summary>
            public Plate WithRadius(float radius) => new Plate(Top, Mid, Bottom, Base, BaseShare, Ink, Outline, radius, Gloss, Crescent, Rim, Grain, Corrugate);
        }

        private static float Smooth(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        private static float Cover(float distance) => Mathf.Clamp01(0.5f - distance);

        private static float RoundBox(float x, float y, float cx, float cy, float halfWidth, float halfHeight, float radius)
        {
            float qx = Mathf.Abs(x - cx) - (halfWidth - radius);
            float qy = Mathf.Abs(y - cy) - (halfHeight - radius);
            float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
            return outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
        }

        private static Color Over(Color under, Color over)
        {
            float alpha = over.a + under.a * (1f - over.a);
            if (alpha <= 0f)
            {
                return Color.clear;
            }

            Color mixed = (over * over.a + under * under.a * (1f - over.a)) / alpha;
            mixed.a = alpha;
            return mixed;
        }

        private static float Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFu) / 65535f;
            }
        }

        private static Sprite MakeSprite(Texture2D texture, Vector4 border)
        {
            texture.hideFlags = HideFlags.HideAndDontSave;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.Apply(false, false);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }

        /// <summary>
        /// A plate of <paramref name="height"/> pixels: ink outline, a face that is lighter at the top, a rim light on the sides
        /// that face the light, a gloss band, and a darker base step at the bottom. 9-slice borders keep the corners.
        /// </summary>
        public static Sprite PlateSprite(Plate look, int height, int stretch = 24)
        {
            look = look.WithRadius(Mathf.Min(look.Radius, height / 2f - 1f)); // borders that overlap (2 radii > height) fold the 9-slice at its middle (IR.32)
            int radius = Mathf.CeilToInt(look.Radius);
            int width = radius * 2 + stretch;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color[width * height];
            float halfWidth = width / 2f;
            float halfHeight = height / 2f;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pixels[y * width + x] = PlatePixel(look, x + 0.5f, y + 0.5f, width, height, halfWidth, halfHeight);
                }
            }

            texture.SetPixels(pixels);
            return MakeSprite(texture, new Vector4(radius, radius, radius, radius));
        }

        private static Color PlatePixel(Plate look, float x, float y, int width, int height, float cx, float cy)
        {
            float distance = RoundBox(x, y, cx, cy, width / 2f, height / 2f, look.Radius);
            float outer = Cover(distance);
            if (outer <= 0f)
            {
                return Color.clear;
            }

            float face = Cover(distance + look.Outline);
            float depth = 1f - y / height; // 0 at the top, 1 at the bottom
            Color ink = look.Ink;
            Color color;
            float baseStart = 1f - look.BaseShare;
            if (depth > baseStart)
            {
                color = Color.Lerp(look.Base * 1f, look.Base * 0.86f, Smooth(baseStart, 1f, depth));
                color.a = 1f;
            }
            else
            {
                float t = depth / baseStart;
                color = t < 0.5f ? Color.Lerp(look.Top, look.Mid, t * 2f) : Color.Lerp(look.Mid, look.Bottom, (t - 0.5f) * 2f);
            }

            // the lip between the face and the base: a thin light line over a thin dark one
            float lip = Mathf.Abs(depth * height - baseStart * height);
            if (look.BaseShare > 0f)
            {
                if (depth <= baseStart && lip < 2.5f)
                {
                    color = Color.Lerp(color, Color.white, 0.35f * (1f - lip / 2.5f));
                }
            }

            // the normal of the silhouette, for the rim light (light from the top-left)
            float dx = RoundBox(x + 1f, y, cx, cy, width / 2f, height / 2f, look.Radius) - RoundBox(x - 1f, y, cx, cy, width / 2f, height / 2f, look.Radius);
            float dy = RoundBox(x, y + 1f, cx, cy, width / 2f, height / 2f, look.Radius) - RoundBox(x, y - 1f, cx, cy, width / 2f, height / 2f, look.Radius);
            Vector2 normal = new Vector2(dx, dy).normalized;
            float toLight = Mathf.Max(0f, Vector2.Dot(normal, new Vector2(-0.45f, 0.89f)));
            float away = Mathf.Max(0f, Vector2.Dot(normal, new Vector2(0.3f, -0.95f)));
            float inside = -distance - look.Outline; // 0 at the face's edge, growing inwards
            if (inside >= 0f && look.Rim > 0f)
            {
                float band = 1f - Smooth(0f, 7f, inside);
                color = Color.Lerp(color, Color.white, look.Rim * band * toLight);
                color = Color.Lerp(color, look.Ink, 0.30f * band * away * (depth > baseStart ? 0.5f : 1f));
            }

            // the gloss: a soft sheen on the upper half; the richer look closes it into a crescent with a clean lower edge
            if (look.Gloss > 0f && depth < baseStart)
            {
                float inset = look.Outline + 5f;
                float glossHeight = height * (look.Crescent ? 0.40f : 0.50f);
                float glossShape = RoundBox(x, y, cx, height - inset - glossHeight / 2f, width / 2f - inset - 3f, glossHeight / 2f, Mathf.Min(look.Radius - 8f, glossHeight / 2f));
                float within = look.Crescent ? Cover(glossShape) : Smooth(0f, 1f, 1f - Mathf.Clamp01(glossShape / 14f)) * Cover(glossShape + 6f);
                float fade = Mathf.Lerp(1f, 0f, Mathf.Clamp01((height - y - inset) / glossHeight)); // fades out at its lower edge: a hard edge near the middle read as a seam splitting the button in two (IR.32)
                color = Color.Lerp(color, Color.white, look.Gloss * within * fade);
            }

            if (look.Grain > 0f)
            {
                float noise = Hash((int)x, (int)y) - 0.5f;
                color += new Color(noise, noise, noise, 0f) * look.Grain;
            }

            if (look.Corrugate && depth <= baseStart)
            {
                float wave = Mathf.Sin(x * 0.52f) * 0.5f + 0.5f;
                color = Color.Lerp(color, look.Ink, 0.07f * wave);
            }

            Color result = Color.Lerp(ink, color, face);
            result.a = outer;
            return result;
        }

        /// <summary>A soft shadow plate (alpha only), to sit under a floating piece (P10).</summary>
        public static Sprite ShadowSprite(float radius, float blur, int height)
        {
            int r = Mathf.CeilToInt(radius + blur);
            int width = r * 2 + 16;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float distance = RoundBox(x + 0.5f, y + 0.5f, width / 2f, height / 2f, width / 2f - blur, height / 2f - blur, radius);
                    float alpha = 1f - Smooth(-blur, blur, distance);
                    pixels[y * width + x] = new Color(0.12f, 0.08f, 0.04f, alpha * 0.55f);
                }
            }

            texture.SetPixels(pixels);
            return MakeSprite(texture, new Vector4(r, r, r, r));
        }

        /// <summary>A radial glow (white to clear), for light rays behind the title and sparkles.</summary>
        public static Sprite GlowSprite(int size, float power)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size / 2f, size / 2f)) / (size / 2f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Pow(Mathf.Clamp01(1f - d), power));
                }
            }

            texture.SetPixels(pixels);
            return MakeSprite(texture, Vector4.zero);
        }

        /// <summary>A vertical band of ink that fades out: the vignette and the haze under the nav bar.</summary>
        public static Sprite FadeSprite(Color color, bool darkAtTop)
        {
            var texture = new Texture2D(4, 256, TextureFormat.RGBA32, false);
            var pixels = new Color[4 * 256];
            for (int y = 0; y < 256; y++)
            {
                float t = y / 255f; // 0 bottom
                float alpha = darkAtTop ? t : 1f - t;
                alpha *= alpha;
                for (int x = 0; x < 4; x++)
                {
                    pixels[y * 4 + x] = new Color(color.r, color.g, color.b, alpha * color.a);
                }
            }

            texture.SetPixels(pixels);
            return MakeSprite(texture, Vector4.zero);
        }

        // ---- icons: one family, parts drawn in order, each with the same ink outline and top-left light ----

        private delegate float Shape(float x, float y);

        private sealed class IconCanvas
        {
            public readonly int Size;
            public readonly Color[] Pixels;
            private readonly Color ink;
            private readonly float outline;

            public IconCanvas(int size, Color ink, float outline)
            {
                Size = size;
                Pixels = new Color[size * size];
                this.ink = ink;
                this.outline = outline;
            }

            public void Part(Shape shape, Color top, Color bottom, bool shine = true, float edge = -1f)
            {
                float line = edge < 0f ? outline : edge;
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float px = x + 0.5f;
                        float py = y + 0.5f;
                        float d = shape(px, py);
                        float outer = Cover(d - line * 0.0f);
                        float body = Cover(d + line);
                        if (outer <= 0f)
                        {
                            continue;
                        }

                        float v = Mathf.Clamp01(1f - (py - (Size * 0.12f)) / (Size * 0.76f));
                        Color color = Color.Lerp(top, bottom, v);
                        float gx = shape(px + 1f, py) - shape(px - 1f, py);
                        float gy = shape(px, py + 1f) - shape(px, py - 1f);
                        Vector2 normal = new Vector2(gx, gy).normalized;
                        float toLight = Mathf.Max(0f, Vector2.Dot(normal, new Vector2(-0.45f, 0.89f)));
                        float inside = -d - line;
                        if (shine && inside >= 0f)
                        {
                            color = Color.Lerp(color, Color.white, 0.55f * toLight * (1f - Smooth(0f, 6f, inside)));
                        }

                        Color result = Color.Lerp(ink, color, body);
                        result.a = outer;
                        Pixels[y * Size + x] = Over(Pixels[y * Size + x], result);
                    }
                }
            }

            public Sprite ToSprite()
            {
                var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
                texture.SetPixels(Pixels);
                return MakeSprite(texture, Vector4.zero);
            }
        }

        private static Shape Circle(float cx, float cy, float r) => (x, y) => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r;

        private static Shape Box(float cx, float cy, float hw, float hh, float r) => (x, y) => RoundBox(x, y, cx, cy, hw, hh, r);

        private static Shape Ellipse(float cx, float cy, float rx, float ry, float degrees = 0f)
        {
            float cos = Mathf.Cos(degrees * Mathf.Deg2Rad);
            float sin = Mathf.Sin(degrees * Mathf.Deg2Rad);
            float k = Mathf.Min(rx, ry);
            return (x, y) =>
            {
                float dx = x - cx;
                float dy = y - cy;
                float u = (dx * cos + dy * sin) / rx;
                float w = (-dx * sin + dy * cos) / ry;
                return (Mathf.Sqrt(u * u + w * w) - 1f) * k;
            };
        }

        private static Shape Ring(float cx, float cy, float r, float thick) => (x, y) => Mathf.Abs(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r) - thick;

        private static Shape Union(params Shape[] shapes) => (x, y) =>
        {
            float best = float.MaxValue;
            foreach (Shape shape in shapes)
            {
                best = Mathf.Min(best, shape(x, y));
            }

            return best;
        };

        private static Shape Cut(Shape from, Shape hole) => (x, y) => Mathf.Max(from(x, y), -hole(x, y));

        private static Shape Tilted(Shape shape, float cx, float cy, float degrees)
        {
            float cos = Mathf.Cos(-degrees * Mathf.Deg2Rad);
            float sin = Mathf.Sin(-degrees * Mathf.Deg2Rad);
            return (x, y) =>
            {
                float dx = x - cx;
                float dy = y - cy;
                return shape(cx + dx * cos - dy * sin, cy + dx * sin + dy * cos);
            };
        }

        public enum IconKind { Worlds, Shop, Crew, Album, Seed, Gear, Plus, Lock, Star, Leaf, Back, Check,
            Music, Sound, Vibration, Shield, Hat, Brush, Sparkle, Gift, Coin, Flag, Question, CrewBonus, CoinBonus }

        /// <summary>The icon family: 128 px, ink outline, top-left rim light, the studio's few hues only.</summary>
        public static Sprite Icon(IconKind kind, Palette colors, float outline)
        {
            const int size = 128;
            var icon = new IconCanvas(size, colors.Ink, outline);
            switch (kind)
            {
                case IconKind.Worlds: // a tree on a mound: the lot becoming a park
                    icon.Part(Ellipse(64, 24, 52, 17), colors.KraftTop, colors.KraftBase);
                    icon.Part(Box(64, 52, 9, 24, 4), colors.KraftTop, colors.KraftBase);
                    icon.Part(Union(Circle(64, 88, 30), Circle(40, 72, 22), Circle(88, 72, 22)), colors.LeafTop, colors.LeafBase);
                    break;
                case IconKind.Shop: // a kraft bag with a seed on it
                    icon.Part(Ring(64, 90, 22, 5), colors.Cream, colors.CreamShade, true, 3.5f);
                    icon.Part(Box(64, 52, 42, 40, 12), colors.KraftTop, colors.KraftBase);
                    icon.Part(Ellipse(64, 54, 15, 22, -25), colors.GoldTop, colors.GoldBase);
                    break;
                case IconKind.Crew: // a Bibopzi head: antenna, face plate, two eyes
                    icon.Part(Box(64, 108, 4, 12, 3), colors.Cream, colors.CreamShade, false, 3.5f);
                    icon.Part(Circle(64, 118, 8), colors.GoldTop, colors.GoldBase);
                    icon.Part(Box(64, 58, 46, 40, 20), colors.Cream, colors.CreamShade);
                    icon.Part(Box(64, 56, 33, 22, 11), colors.Ink, colors.Ink, false, 0.5f);
                    icon.Part(Circle(48, 56, 8), colors.LeafTop, colors.LeafTop, false, 0.5f);
                    icon.Part(Circle(80, 56, 8), colors.LeafTop, colors.LeafTop, false, 0.5f);
                    break;
                case IconKind.Album: // a framed picture: hill and sun
                    icon.Part(Box(64, 62, 48, 42, 12), colors.KraftTop, colors.KraftBase);
                    icon.Part(Box(64, 62, 36, 31, 6), colors.Cream, colors.CreamShade, false, 3.5f);
                    icon.Part(Circle(82, 74, 9), colors.GoldTop, colors.GoldBase, true, 3f);
                    icon.Part(Ellipse(52, 40, 34, 18), colors.LeafTop, colors.LeafBase, true, 3f);
                    break;
                case IconKind.Seed: // the resource: a gold seed
                    icon.Part(Ellipse(64, 64, 30, 46, 35), colors.GoldTop, colors.GoldBase);
                    icon.Part(Ellipse(64, 66, 3.5f, 28, 35), colors.GoldBase, colors.GoldBase, false, 0.5f);
                    break;
                case IconKind.Gear:
                {
                    var teeth = new List<Shape>();
                    for (int i = 0; i < 8; i++)
                    {
                        teeth.Add(Tilted(Box(64, 64, 11, 52, 4), 64, 64, i * 45f));
                    }

                    Shape cogs = Union(Union(teeth.ToArray()), Circle(64, 64, 40));
                    icon.Part(Cut(cogs, Circle(64, 64, 16)), colors.Cream, colors.CreamShade);
                    break;
                }

                case IconKind.Plus:
                    icon.Part(Union(Box(64, 64, 44, 13, 6), Box(64, 64, 13, 44, 6)), colors.LeafTop, colors.LeafBase);
                    break;
                case IconKind.Lock:
                    icon.Part(Ring(64, 74, 22, 7), colors.Cream, colors.CreamShade, true, 3.5f);
                    icon.Part(Box(64, 48, 38, 30, 10), colors.GoldTop, colors.GoldBase);
                    icon.Part(Circle(64, 50, 6), colors.Ink, colors.Ink, false, 0.5f);
                    break;
                case IconKind.Star:
                {
                    var points = new List<Shape>();
                    for (int i = 0; i < 5; i++)
                    {
                        points.Add(Tilted(Ellipse(64, 80, 13, 40), 64, 64, i * 72f));
                    }

                    icon.Part(Union(Union(points.ToArray()), Circle(64, 64, 24)), colors.GoldTop, colors.GoldBase);
                    break;
                }

                case IconKind.Back: // a chunky arrow pointing left
                    icon.Part(Union(Box(70, 64, 36, 12, 6), Tilted(Box(46, 80, 26, 12, 6), 46, 80, 45f), Tilted(Box(46, 48, 26, 12, 6), 46, 48, -45f)), colors.Cream, colors.CreamShade);
                    break;
                case IconKind.Check: // a tick
                    icon.Part(Union(Tilted(Box(42, 56, 20, 12, 6), 42, 56, -45f), Tilted(Box(76, 68, 36, 12, 6), 76, 68, 45f)), colors.Cream, colors.CreamShade);
                    break;
                case IconKind.Music: // an eighth note: gold head, cream stem, green flag
                    icon.Part(Box(78, 66, 7, 42, 2), colors.Cream, colors.CreamShade, false, 4f);
                    icon.Part(Tilted(Box(100, 94, 18, 9, 3), 100, 94, -35f), colors.LeafTop, colors.LeafBase, true, 4f);
                    icon.Part(Ellipse(56, 34, 27, 20, 20), colors.GoldTop, colors.GoldBase);
                    break;
                case IconKind.Sound: // a speaker with two sound waves
                    icon.Part(Cut(Ring(66, 64, 44, 5), Box(40, 64, 42, 90, 0)), colors.LeafTop, colors.LeafBase, true, 3.5f);
                    icon.Part(Cut(Ring(66, 64, 26, 5), Box(40, 64, 42, 90, 0)), colors.LeafTop, colors.LeafBase, true, 3.5f);
                    icon.Part(Union(Box(26, 64, 16, 20, 5), Ellipse(46, 64, 20, 38)), colors.Cream, colors.CreamShade);
                    break;
                case IconKind.Vibration: // a phone with waves on both sides
                    icon.Part(Box(14, 64, 7, 24, 3.5f), colors.LeafTop, colors.LeafBase, true, 3.5f);
                    icon.Part(Box(114, 64, 7, 24, 3.5f), colors.LeafTop, colors.LeafBase, true, 3.5f);
                    icon.Part(Box(64, 64, 30, 52, 11), colors.Cream, colors.CreamShade);
                    icon.Part(Box(64, 68, 20, 34, 6), colors.Ink, colors.Ink, false, 0.5f);
                    icon.Part(Circle(64, 28, 4.5f), colors.GoldTop, colors.GoldBase, false, 0.5f);
                    break;
                case IconKind.Shield: // a green shield with a cream tick: privacy
                    icon.Part(Union(Box(64, 82, 42, 32, 10), Tilted(Box(64, 52, 30, 30, 6), 64, 52, 45f)), colors.LeafTop, colors.LeafBase);
                    icon.Part(Union(Tilted(Box(54, 62, 11, 6, 3), 54, 62, -45f), Tilted(Box(70, 70, 20, 6, 3), 70, 70, 45f)), colors.Cream, colors.CreamShade, false, 3f);
                    break;
                case IconKind.Hat: // a cap with a band: the hats tab
                    icon.Part(Box(64, 66, 30, 26, 12), colors.LeafTop, colors.LeafBase);
                    icon.Part(Box(64, 50, 31, 6, 0), colors.GoldTop, colors.GoldBase, false, 3f);
                    icon.Part(Ellipse(64, 38, 52, 14), colors.KraftTop, colors.KraftBase);
                    break;
                case IconKind.Brush: // a palette with three paint dabs and a thumb hole: the paintings tab
                    icon.Part(Ellipse(64, 62, 54, 44), colors.Cream, colors.CreamShade);
                    icon.Part(Circle(80, 40, 9), colors.Ink, colors.Ink, false, 0.5f);
                    icon.Part(Circle(40, 70, 9), colors.LeafTop, colors.LeafBase, true, 3f);
                    icon.Part(Circle(64, 88, 9), colors.GoldTop, colors.GoldBase, true, 3f);
                    icon.Part(Circle(90, 76, 9), colors.KraftTop, colors.KraftBase, true, 3f);
                    break;
                case IconKind.Sparkle: // a four-point sparkle and a small one: the specials tab
                    icon.Part(Union(Ellipse(58, 62, 19, 54), Ellipse(58, 62, 54, 19)), colors.GoldTop, colors.GoldBase);
                    icon.Part(Union(Ellipse(100, 100, 9, 24), Ellipse(100, 100, 24, 9)), colors.Cream, colors.CreamShade, true, 4f);
                    break;
                case IconKind.Gift: // a wrapped box with a gold ribbon and bow: the bonus tab
                    icon.Part(Box(64, 44, 40, 30, 6), colors.LeafTop, colors.LeafBase);
                    icon.Part(Box(64, 78, 46, 12, 5), colors.LeafTop, colors.LeafBase);
                    icon.Part(Box(64, 58, 8, 46, 0), colors.GoldTop, colors.GoldBase, false, 3f);
                    icon.Part(Ellipse(50, 100, 15, 10, 30), colors.GoldTop, colors.GoldBase, true, 4f);
                    icon.Part(Ellipse(78, 100, 15, 10, -30), colors.GoldTop, colors.GoldBase, true, 4f);
                    break;
                case IconKind.Coin: // the soft currency: a gold coin with a recessed ring
                    icon.Part(Circle(64, 64, 50), colors.GoldTop, colors.GoldBase);
                    icon.Part(Ring(64, 64, 29, 5), colors.GoldBase, colors.GoldBase, false, 0.5f);
                    break;
                case IconKind.Flag: // a flag on a pole: the mission
                    icon.Part(Ellipse(40, 16, 20, 8), colors.KraftTop, colors.KraftBase, true, 4f);
                    icon.Part(Box(40, 62, 5, 46, 2), colors.Cream, colors.CreamShade, false, 4f);
                    icon.Part(Union(Box(72, 90, 30, 18, 6), Tilted(Box(98, 88, 14, 14, 3), 98, 88, 45f)), colors.LeafTop, colors.LeafBase);
                    break;
                case IconKind.Question: // a question mark: the piece not earned yet
                    icon.Part(Cut(Ring(64, 86, 24, 8), Box(32, 62, 32, 26, 0)), colors.Cream, colors.CreamShade, true, 4f);
                    icon.Part(Box(64, 56, 8, 14, 3), colors.Cream, colors.CreamShade, false, 4f);
                    icon.Part(Circle(64, 24, 10), colors.Cream, colors.CreamShade, true, 4f);
                    break;
                case IconKind.CrewBonus: // a Bibopzi head with a green plus badge
                    icon.Part(Box(56, 66, 40, 34, 18), colors.Cream, colors.CreamShade);
                    icon.Part(Box(56, 64, 28, 18, 9), colors.Ink, colors.Ink, false, 0.5f);
                    icon.Part(Circle(44, 64, 7), colors.LeafTop, colors.LeafTop, false, 0.5f);
                    icon.Part(Circle(68, 64, 7), colors.LeafTop, colors.LeafTop, false, 0.5f);
                    icon.Part(Box(56, 100, 4, 10, 3), colors.Cream, colors.CreamShade, false, 3.5f);
                    icon.Part(Circle(56, 112, 7), colors.GoldTop, colors.GoldBase, true, 4f);
                    icon.Part(Circle(98, 34, 26), colors.LeafTop, colors.LeafBase);
                    icon.Part(Union(Box(98, 34, 14, 5, 2), Box(98, 34, 5, 14, 2)), colors.Cream, colors.Cream, false, 0.5f);
                    break;
                case IconKind.CoinBonus: // a coin with a green plus badge
                    icon.Part(Circle(54, 74, 40), colors.GoldTop, colors.GoldBase);
                    icon.Part(Ring(54, 74, 23, 4), colors.GoldBase, colors.GoldBase, false, 0.5f);
                    icon.Part(Circle(98, 34, 26), colors.LeafTop, colors.LeafBase);
                    icon.Part(Union(Box(98, 34, 14, 5, 2), Box(98, 34, 5, 14, 2)), colors.Cream, colors.Cream, false, 0.5f);
                    break;
                case IconKind.Leaf:
                    icon.Part(Ellipse(64, 64, 20, 50, 40), colors.LeafTop, colors.LeafBase);
                    icon.Part(Ellipse(64, 64, 2.5f, 42, 40), colors.LeafBase, colors.LeafBase, false, 0.5f);
                    break;
            }

            return icon.ToSprite();
        }

        /// <summary>The colours of a look: the studio's hues (leaf green for action, gold for resources, kraft for the base).</summary>
        public sealed class Palette
        {
            public Color Ink, Cream, CreamShade;
            public Color KraftTop, KraftMid, KraftBase;
            public Color LeafTop, LeafMid, LeafBase;
            public Color GoldTop, GoldMid, GoldBase;
        }
    }
}
