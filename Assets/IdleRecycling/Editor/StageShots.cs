using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioCast;
using JungleDegree.StudioKit.Toon;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The stage's captures at fixed framings, drawn by the scene's own camera in the Editor, in the poses of a terrain
    /// being played (IR.4: before, halfway, clean, the park and a late line with every model; IR.4c: a tantrum's warning
    /// and its throw, decision D4): the whole screen on the four
    /// portrait shapes of the art standard (<see cref="ScreenFit"/>) with the fit checks, the sheet of the four side by side,
    /// and two crops of a double-size frame, the line and the lot (with the villain), for the "low-cost" list. Batchmode
    /// (Editor closed), from the repository root:
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.CaptureAndQuit
    ///     [-idleRecyclingShots C:\temp\idlerecycling\shots]
    /// Exit code 0 when every shape passes the fit checks, 1 otherwise. Nothing in the project changes.
    /// </summary>
    public static partial class StageShots
    {
        public const string FolderArgument = "-idleRecyclingShots";
        public const string DefaultFolder = @"C:\temp\idlerecycling\shots";

        /// <summary>The shape of the crops (19.5:9, the commonest phone) and how much bigger than the screen they are drawn.</summary>
        public const int CropShape = 1;

        /// <summary>The store's shape (Play's phone screenshots are 1080x1920): each pose is also saved at it as <c>&lt;pose&gt;-16x9.png</c> (IR.7).</summary>
        public const int StoreShape = 0;
        public const int CropScale = 2;

        /// <summary>The crops, as fractions of the screen from its bottom-left corner: the line and the lot with the villain.</summary>
        public static readonly (string name, Rect area)[] Crops =
        {
            ("crop-line", new Rect(0.04f, 0.24f, 0.92f, 0.3f)), // the U line since IR.4e, with the press, the table and the truck
            ("crop-lot", new Rect(0.04f, 0.56f, 0.92f, 0.36f)),
        };

        private const int SheetGap = 24;

        /// <summary>
        /// A moment of play to capture: the upgrade levels (the Bibopzis bought past the first), how clean the lot is,
        /// whether the park is on, and how many seconds into a tantrum (from its warning; 0: none).
        /// </summary>
        /// <summary>How far into an area's party the "festa" capture shows it (seconds).</summary>
        public const float PartyShownAt = 1.1f;

        /// <summary>What a tantrum left (D13): nothing, the junk gold, a machine buried, the Bibopzis it hit at the workshop.</summary>
        /// <summary>The menu in a shot (D23): closed, the shop, the worlds, the crew, the settings or the home panel.</summary>
        public enum SeedsMenu
        {
            None,
            Shop,
            Gallery,
            Crew,
            Settings,
            Home,
            Album,
            AlbumView,
        }

        /// <summary>The seeds the shop's shot holds (the Lixão's 10 and a cycle's more), to show both faces of its buttons.</summary>
        public const double ShownSeeds = 30d;

        public enum Trouble
        {
            None,
            Gold,
            Buried,
            Workshop,
            /// <summary>D22: a buried machine with the repair minigame open, after some hits.</summary>
            Repair,
        }

        public readonly struct Pose
        {
            public Pose(string name, int hopper, int belt, int crusher, int helpers, float cleaned, bool park = false, float tantrum = 0f,
                bool card = true, int party = -1, Trouble trouble = Trouble.None, string speech = null, SeedsMenu menu = SeedsMenu.None,
                ShopTab tab = ShopTab.Hats, int specials = 0, int paint = 0, bool find = false, int world = 0, int machine = 0, int hat = 0,
                int press = 0, int fix = 0, int hits = 0, int pieces = -1, bool news = false, int backdrop = -1, bool away = false, double money = 0d, bool showcase = false, float blend = 1f)
            {
                Showcase = showcase;
                Blend = blend;
                Money = money;
                Away = away;
                Pieces = pieces;
                Backdrop = backdrop;
                News = news;
                Fix = fix;
                Hits = hits;
                World = world;
                Hat = hat;
                Tab = tab;
                Specials = specials;
                Paint = paint;
                Find = find;
                What = trouble;
                Menu = menu;
                Speech = speech;
                Name = name;
                Levels = new[] { hopper, belt, crusher, helpers, machine, press };
                Cleaned = cleaned;
                Park = park;
                Tantrum = tantrum;
                Card = card;
                Party = party;
            }

            public string Name { get; }
            public int[] Levels { get; }
            public float Cleaned { get; }
            public bool Park { get; }
            public float Tantrum { get; }

            /// <summary>With the park on: whether its card is up (off: the park itself, after the card).</summary>
            public bool Card { get; }

            /// <summary>The area whose party is in the air (D11: butterflies 0.7 s in), or -1.</summary>
            public int Party { get; }

            /// <summary>What a tantrum left in the shot (D13).</summary>
            public Trouble What { get; }

            /// <summary>The villain's line in its balloon (D14), or null.</summary>
            public string Speech { get; }

            /// <summary>The seeds' page up in the shot (D18), with seeds from a world cleaned once.</summary>
            public SeedsMenu Menu { get; }

            /// <summary>D19: the shop's tab shown, the special Bibopzis in the crew (mask), the machines' paint, a find showing.</summary>
            public ShopTab Tab { get; }
            public int Specials { get; }
            public int Paint { get; }
            public bool Find { get; }

            /// <summary>IR.5b: the world played (0 the Lixão, 1 the Praia, reached by cleaning the Lixão once).</summary>
            public int World { get; }

            /// <summary>IR.5b: the hat the crew wears (0 none; the shop's hats bought up to it).</summary>
            public int Hat { get; }

            /// <summary>IR.15c: the pieces of the world's painting earned (-1 leaves the album empty), and whether the last one just came (its modal up).</summary>
            public int Pieces { get; }

            /// <summary>IR.15d: the painting shown behind the stage (-1: none; the album poses fill the album: four paintings in all states).</summary>
            public int Backdrop { get; }
            public bool News { get; }
            public bool Away { get; }

            /// <summary>IR.34b (D47): the clean park as the whole screen: the camera in the world's showcase framing and the exit alone in the HUD.</summary>
            public bool Showcase { get; }

            /// <summary>IR.34b: how far the camera is along its glide to the showcase (0 the line's framing, 1 the showcase), for the transition's shots.</summary>
            public float Blend { get; }

            /// <summary>IR.34: money in hand on top of what the upgrades cost (the big figures of the HUD's strip).</summary>
            public double Money { get; }

            /// <summary>D22, with <see cref="Trouble.Repair"/>: the machine buried and the hits landed.</summary>
            public int Fix { get; }
            public int Hits { get; }
        }

        /// <summary>
        /// The poses: the lot as it starts, halfway and clean at the levels the economy's casual player reaches
        /// (docs/economia/linha-do-tempo.csv), the park's card, a late line with every last model and every Bibopzi (the
        /// heaviest screen), and a tantrum (D4) as it warns (the banner and "proteger") and as the junk flies. IR.4b: the lot
        /// coming back to life a quarter and three quarters of the way, and the park revealed without its card. IR.4h:
        /// what a tantrum leaves (the gold junk, a buried machine, the Bibopzis at the workshop) and the villain's balloon.
        /// </summary>
        public static readonly Pose[] Poses =
        {
            new Pose("antes", 0, 0, 0, 0, 0f),
            new Pose("quarto", 24, 21, 18, 4, 0.28f, press: 6),
            new Pose("meio", 31, 27, 24, 6, 0.53f, press: 8),
            new Pose("tres-quartos", 33, 30, 26, 7, 0.78f, press: 10),
            new Pose("fim", 35, 32, 28, 7, 1f, press: 10),
            new Pose("parque", 35, 32, 28, 7, 1f, true, press: 10),
            new Pose("revelado", 35, 32, 28, 7, 1f, true, 0f, false, -1, Trouble.None, VillainLines.Montao.Park, press: 10, showcase: true),
            // IR.34b (D47): the glide to the showcase, at its start (the line, the clean HUD) and halfway; its end is "revelado".
            new Pose("transicao-inicio", 35, 32, 28, 7, 1f, true, 0f, false, press: 10),
            new Pose("transicao-meio", 35, 32, 28, 7, 1f, true, 0f, false, press: 10, showcase: true, blend: 0.5f),
            // IR.34 (D46): the strip with a high layer and big figures (14,4K and 1,2M), the lot clean and the Bibopzis playing in the park.
            new Pose("camada-alta", 33, 30, 26, 7, 0.88f, press: 10, money: 14400d),
            new Pose("dinheiro-grande", 33, 30, 26, 7, 0.58f, press: 10, money: 1200000d),
            new Pose("festa", 31, 27, 24, 6, 0.5f, false, 0f, true, 3, press: 8),
            new Pose("tarde", 100, 100, 100, 39, 0.3f, press: 100),
            new Pose("aviso", 9, 6, 4, 1, 0.05f, false, 1.6f, true, -1, Trouble.None, VillainLines.Montao.Warning[0]),
            new Pose("birra", 25, 22, 19, 4, 0.2f, false, 4.4f),
            new Pose("dourado", 25, 22, 19, 4, 0.2f, false, 0f, true, -1, Trouble.Gold, VillainLines.Montao.Missed[0]),
            new Pose("soterrada", 25, 22, 19, 4, 0.2f, false, 0f, true, -1, Trouble.Buried, VillainLines.Montao.Hit[0]),
            new Pose("conserto", 31, 27, 24, 6, 0.5f, false, 0f, true, -1, Trouble.Workshop, press: 8),
            // D25 (IR.11): a full crew, the heap just fallen: the clocks and the strip of the ones struck.
            new Pose("golpe", 31, 27, 24, 8, 0.5f, false, 0f, true, -1, Trouble.Buried, press: 8),
            // D22: the repair minigame over the buried funnel, belt and crusher, one in each world.
            new Pose("desentupir", 25, 22, 19, 4, 0.2f, trouble: Trouble.Repair, fix: 0),
            new Pose("praia-secando", 25, 22, 19, 4, 0.2f, trouble: Trouble.Repair, fix: 1, hits: 1, world: 1, machine: 12),
            new Pose("ferro-desamassando", 25, 22, 19, 4, 0.2f, trouble: Trouble.Repair, fix: 2, hits: 2, world: 2, machine: 12),
            new Pose("loja", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Shop, tab: ShopTab.Bonus),
            new Pose("galeria", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Gallery),
            new Pose("equipe-tela", 31, 27, 24, 9, 0.5f, menu: SeedsMenu.Crew, specials: 1, hat: 2),
            new Pose("ajustes", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Settings),
            new Pose("painel-inicial", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Home),
            // IR.27: the notice on coming back (the offline card) in style B.
            new Pose("volta", 12, 10, 8, 2, 0.1f, away: true),
            // IR.15c: the painting's puzzle: the home panel with none, three and all eight pieces, the HUD's chip, the modal of a new piece and of the finished painting.
            new Pose("pintura-0", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Home, pieces: 0),
            new Pose("pintura-3", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Home, pieces: 3),
            new Pose("pintura-8", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Home, pieces: 8),
            new Pose("pintura-chip", 31, 27, 24, 6, 0.53f, pieces: 3),
            new Pose("peca-nova", 31, 27, 24, 6, 0.53f, pieces: 4, news: true),
            new Pose("pintura-completa", 35, 32, 28, 7, 0.9f, pieces: 8, news: true),
            // IR.15d: the album's grid (done, under way, locked, the chosen), a painting open big, and the chosen one behind the stage.
            new Pose("album", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Album, backdrop: 1),
            new Pose("album-pintura", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.AlbumView, backdrop: 1),
            new Pose("fundo", 31, 27, 24, 6, 0.53f, backdrop: 1),
            new Pose("fundo-painel", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Home, backdrop: 1),
            // D19 (IR.5d): the three specials and the gear past the 8th, the machines in a paint of the shop; a find on the belt;
            // the shop's tabs.
            new Pose("equipe", 31, 27, 24, 9, 0.5f, specials: 7, paint: 1, press: 8),
            new Pose("pintura", 100, 100, 100, 20, 0.3f, specials: 7, paint: 3, press: 100),
            new Pose("achado", 24, 21, 18, 4, 0.25f, find: true),
            new Pose("loja-pinturas", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Shop, tab: ShopTab.Paints, paint: 1),
            new Pose("loja-especiais", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Shop, tab: ShopTab.Specials, specials: 1),
            new Pose("loja-chapeus", 12, 10, 8, 2, 0.1f, menu: SeedsMenu.Shop, tab: ShopTab.Hats, hat: 2),
            // IR.5b (D18): the Praia, its washer, the Marolão and its wave, the soaked machine, the beach revived.
            new Pose("praia-antes", 0, 0, 0, 0, 0f, world: 1),
            new Pose("praia-meio", 31, 27, 24, 6, 0.5f, world: 1, machine: 18, press: 26),
            new Pose("praia-aviso", 9, 6, 4, 1, 0.05f, false, 1.6f, true, -1, Trouble.None, VillainLines.Marolao.Warning[0], world: 1, machine: 2),
            new Pose("praia-onda", 25, 22, 19, 4, 0.2f, false, 4.4f, world: 1, machine: 12),
            new Pose("praia-encharcada", 25, 22, 19, 4, 0.2f, false, 0f, true, -1, Trouble.Buried, VillainLines.Marolao.Hit[0], world: 1, machine: 12),
            new Pose("praia-fim", 35, 32, 28, 7, 1f, world: 1, machine: 24),
            new Pose("praia-parque", 35, 32, 28, 7, 1f, true, world: 1, machine: 24),
            new Pose("praia-revelada", 35, 32, 28, 7, 1f, true, 0f, false, -1, Trouble.None, VillainLines.Marolao.Park, world: 1, machine: 24, showcase: true),
            // The store's park (IR.9): the same revived beach without the balloon, which the feature graphic's crop would cut.
            new Pose("praia-loja", 35, 32, 28, 7, 1f, true, 0f, false, world: 1, machine: 24),
            new Pose("praia-tarde", 100, 100, 100, 39, 0.3f, world: 1, machine: 100, press: 100),
            // IR.5c (D18): the Ferro-velho, its magnet, the Ferrugão and his rolling scrap, the dented machine, the yard revived.
            new Pose("ferro-antes", 0, 0, 0, 0, 0f, world: 2),
            new Pose("ferro-meio", 31, 27, 24, 6, 0.5f, world: 2, machine: 18, press: 26),
            new Pose("ferro-aviso", 9, 6, 4, 1, 0.05f, false, 1.6f, true, -1, Trouble.None, VillainLines.Ferrugao.Warning[0], world: 2, machine: 2),
            new Pose("ferro-sucata", 25, 22, 19, 4, 0.2f, false, 4.4f, world: 2, machine: 12),
            new Pose("ferro-amassada", 25, 22, 19, 4, 0.2f, false, 0f, true, -1, Trouble.Buried, VillainLines.Ferrugao.Hit[0], world: 2, machine: 12),
            new Pose("ferro-fim", 35, 32, 28, 7, 1f, world: 2, machine: 30),
            new Pose("ferro-parque", 35, 32, 28, 7, 1f, true, world: 2, machine: 30),
            new Pose("ferro-revelado", 35, 32, 28, 7, 1f, true, 0f, false, -1, Trouble.None, VillainLines.Ferrugao.Park, world: 2, machine: 30, showcase: true),
            new Pose("ferro-tarde", 100, 100, 100, 39, 0.3f, world: 2, machine: 100, press: 100),
            // The worlds' menu after the Lixão's first park (the Praia's visit fresh: "jogar" on the Lixão), the crew in a hat.
            new Pose("mundos", 0, 0, 0, 0, 0f, menu: SeedsMenu.Gallery, world: 1),
            new Pose("mundos-ferro", 0, 0, 0, 0, 0f, menu: SeedsMenu.Gallery, world: 2),
            new Pose("chapeus", 31, 27, 24, 6, 0.5f, hat: 4, press: 8),
        };

        /// <summary>
        /// The machines moving (IR.4f): frames of the line's crop at <see cref="MotionStep"/> seconds apart in a pose with every
        /// machine working, written as numbered JPEGs into a "movimento" folder (the acceptance page plays them).
        /// </summary>
        public static readonly Pose MotionPose = new Pose("movimento", 31, 27, 24, 6, 0.5f);

        /// <summary>
        /// The icon's moment (IR.7, D2: the Bibopzis on the icon): the lot and its villain, seen from where a Bibopzi walks
        /// toward the camera, without the HUD nor the crew, and the kit's portrait of the straw hat standing in front (IR.8d),
        /// sharp at any size; drawn as <c>icone.png</c> (<see cref="IconSize"/> square).
        /// </summary>
        public static readonly Pose IconPose = new Pose("icone", 31, 27, 24, 7, 0.5f, hat: 4);

        public const int IconSize = 2048;

        /// <summary>The icon camera, in metres at the figure's size: how far in front, how high, where it looks and its field of view.</summary>
        public const float IconDistance = 2.4f, IconHeight = 1.1f, IconLookHeight = 0.55f, IconFieldOfView = 34f;

        /// <summary>How far round from the Bibopzi's front the icon camera stands (degrees): a little off the front, so the face reads with some depth.</summary>
        public const float IconTurn = 20f;
        public const int MotionFrames = 30;
        public const float MotionStep = 0.1f;

        public static void CaptureAndQuit()
        {
            try
            {
                List<string> problems = Capture(ReadFolder(Environment.GetCommandLineArgs()));
                foreach (string problem in problems)
                {
                    Debug.LogError("[IdleRecycling] shots: " + problem);
                }

                Debug.Log("[IdleRecycling] " + (problems.Count == 0 ? "PASS" : "FAIL") + " shots");
                EditorApplication.Exit(problems.Count == 0 ? 0 : 1);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL shots");
                EditorApplication.Exit(1);
            }
        }

        /// <summary>
        /// The postcard's shot (D18): the clean park without its card nor the HUD, a 2:1 band of the lot around the park.
        /// </summary>
        public static readonly Pose PostcardPose = new Pose("postal", 35, 32, 28, 7, 1f, true, 0f, false);

        /// <summary>The band of the screen the postcard takes (fractions from the bottom-left corner, on the crops' shape).</summary>
        public static readonly Rect PostcardArea = new Rect(0.04f, 0.585f, 0.92f, 0.212f);

        /// <summary>
        /// Renders each world's postcard from the scene itself into <see cref="MenuHudBuilder.PostcardPaths"/> and imports
        /// it as a sprite (the gallery's picture); run it once the scene is built, then configure again to wire it. Batchmode:
        ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.PostcardAndQuit
        /// </summary>
        public static void PostcardAndQuit()
        {
            try
            {
                for (int world = 0; world < LotWorlds.All.Length; world++)
                {
                    Postcard(world);
                }

                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL postcard");
                EditorApplication.Exit(1);
            }
        }

        // A world's postcard: its park revealed without the card, rendered and imported as a sprite.
        private static void Postcard(int world)
        {
            {
                string path = MenuHudBuilder.PostcardPaths[world];
                using (var stage = new Stage())
                {
                    stage.Show(new Pose(PostcardPose.Name, 35, 32, 28, 7, 1f, true, 0f, false, world: world, machine: world > 0 ? 24 : 0));
                    stage.Canvas.enabled = false;
                    RenderTexture big = stage.Draw(ScreenFit.Width * CropScale, ScreenFit.Heights[CropShape] * CropScale);
                    var band = RenderTexture.GetTemporary(MenuHudBuilder.PictureWidth, MenuHudBuilder.PictureHeight, 0,
                        RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                    Graphics.Blit(big, band, PostcardArea.size, PostcardArea.position);
                    Texture2D image = Read(band, new RectInt(0, 0, band.width, band.height));
                    RenderTexture.ReleaseTemporary(band);
                    stage.Release(big);
                    ProjectSetup.EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
                    File.WriteAllBytes(path, image.EncodeToPNG());
                    UnityEngine.Object.DestroyImmediate(image);
                }

                AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
                Debug.Log("[IdleRecycling] PASS postcard " + path);
            }
        }

        /// <summary>
        /// Only the icon's frame (<see cref="IconPose"/>), into the shots folder. Batchmode:
        ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.IconAndQuit [-idleRecyclingShots folder]
        /// </summary>
        public static void IconAndQuit()
        {
            try
            {
                string folder = ReadFolder(Environment.GetCommandLineArgs());
                Directory.CreateDirectory(folder);
                using (var stage = new Stage())
                {
                    Icon(stage, folder);
                }

                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL icon");
                EditorApplication.Exit(1);
            }
        }

        private static void Icon(Stage stage, string folder)
        {
            stage.Show(IconPose);
            RenderTexture icon = stage.DrawIcon(IconSize);
            Texture2D frame = Read(icon, new RectInt(0, 0, icon.width, icon.height));
            PutHero(frame, ShopLooks.HatIds[IconPose.Hat - 1]);
            Save(frame, Path.Combine(folder, IconPose.Name + ".png"));
            stage.Release(icon);
        }

        /// <summary>
        /// Writes every capture into <paramref name="folder"/>, one folder per language (<c>en</c>, <c>pt</c>: D3), with the fit
        /// checked in each (<see cref="ScreenFit.CheckEveryLanguage"/>); returns the fit problems (none passes).
        /// </summary>
        public static List<string> Capture(string folder)
        {
            var problems = new List<string>();
            ScreenFit.CheckEveryLanguage(GameTexts.Set, (language, found) => CaptureLanguage(Path.Combine(folder, language), found), problems);
            return problems;
        }

        private static void CaptureLanguage(string folder, List<string> problems)
        {
            Directory.CreateDirectory(folder);
            using (var stage = new Stage())
            {
                foreach (Pose pose in Poses)
                {
                    stage.Show(pose);
                    Texture2D sheet = ScreenFit.NewSheet(SheetGap);
                    for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                    {
                        int height = ScreenFit.Heights[shape];
                        RenderTexture target = stage.Draw(ScreenFit.Width, height);
                        string where = pose.Name + ", shape " + ScreenFit.ShapeNames[shape];
                        List<GameObject> covered = HideCovered(stage.CanvasRect);
                        ScreenFit.CheckButtons(stage.CanvasRect, where, problems);
                        ScreenFit.CheckGrid(stage.CanvasRect, where, problems);
                        ScreenFit.CheckTexts(stage.CanvasRect, where, problems);
                        covered.ForEach(piece => piece.SetActive(true));
                        if (shape == CropShape)
                        {
                            Save(Read(target, new RectInt(0, 0, target.width, target.height)), Path.Combine(folder, pose.Name + ".png"));
                        }

                        if (shape == StoreShape)
                        {
                            Save(Read(target, new RectInt(0, 0, target.width, target.height)), Path.Combine(folder, pose.Name + "-" + ScreenFit.ShapeNames[shape] + ".png"));
                        }

                        ScreenFit.Paste(target, sheet, shape, SheetGap);
                        stage.Release(target);
                    }

                    Save(sheet, Path.Combine(folder, pose.Name + "-4-shapes.png"));
                    RenderTexture big = stage.Draw(ScreenFit.Width * CropScale, ScreenFit.Heights[CropShape] * CropScale);
                    foreach ((string name, Rect area) in Crops)
                    {
                        var pixels = new RectInt(Mathf.RoundToInt(area.x * big.width), Mathf.RoundToInt(area.y * big.height),
                            Mathf.RoundToInt(area.width * big.width), Mathf.RoundToInt(area.height * big.height));
                        Save(Read(big, pixels), Path.Combine(folder, pose.Name + "-" + name + ".png"));
                    }

                    stage.Release(big);
                }

                Icon(stage, folder);
                PressModels(stage, folder);

                string motion = Path.Combine(folder, MotionPose.Name);
                Directory.CreateDirectory(motion);
                stage.Show(MotionPose);
                (string _, Rect line) = Crops[0];
                for (int frame = 0; frame < MotionFrames; frame++)
                {
                    RenderTexture target = stage.Draw(ScreenFit.Width, ScreenFit.Heights[CropShape]);
                    var pixels = new RectInt(Mathf.RoundToInt(line.x * target.width), Mathf.RoundToInt(line.y * target.height),
                        Mathf.RoundToInt(line.width * target.width), Mathf.RoundToInt(line.height * target.height));
                    Texture2D image = Read(target, pixels);
                    File.WriteAllBytes(Path.Combine(motion, frame.ToString("00") + ".jpg"), image.EncodeToJPG(82));
                    UnityEngine.Object.DestroyImmediate(image);
                    stage.Release(target);
                    stage.Advance(MotionStep);
                }
            }
        }

        /// <summary>
        /// The press's four models close up (D22), with the truck and the bales that change with it: side by side in
        /// <c>modelos-prensa.png</c> and <c>modelos-caminhao.png</c> (two by two, the bed and the table loaded) and
        /// <c>modelos-fardo.png</c>. Batchmode, alone:
        ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.ModelsAndQuit [-idleRecyclingShots folder]
        /// </summary>
        public static void ModelsAndQuit()
        {
            try
            {
                string folder = ReadFolder(Environment.GetCommandLineArgs());
                Directory.CreateDirectory(folder);
                using (var stage = new Stage())
                {
                    PressModels(stage, folder);
                }

                Debug.Log("[IdleRecycling] PASS models " + folder);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL models");
                EditorApplication.Exit(1);
            }
        }

        /// <summary>A close-up: its file, what the camera looks at (lot), how far back, how many side by side.</summary>
        private static readonly (string name, Vector3 target, float distance, int columns)[] CloseUps =
        {
            ("modelos-prensa", PlayScene.PressPlace + new Vector3(0f, 0.72f, 0f), 6.6f, 4),
            ("modelos-caminhao", new Vector3(PlayScene.TruckParked + 0.05f, 0.65f, PlayScene.TruckRow), 10.5f, 2),
            ("modelos-fardo", PlayScene.TablePlace + new Vector3(0.35f, 0.45f, 0.15f), 4.6f, 4),
        };

        private const int CloseUpWidth = 720;
        private const int CloseUpHeight = 720;
        private const float CloseUpFieldOfView = 16f;

        private static void PressModels(Stage stage, string folder)
        {
            var tuning = new LineTuning();
            var sheets = new Texture2D[CloseUps.Length];
            int models = StageModels.PressModels.Length;
            for (int tier = 0; tier < models; tier++)
            {
                int level = tier == 0 ? 0 : tuning.TierLevel(tier - 1);
                stage.Show(new Pose("modelos", 12, 10, 8, 2, 0.1f, press: level));
                stage.ClearLine();
                for (int i = 0; i < CloseUps.Length; i++)
                {
                    (string _, Vector3 target, float distance, int columns) = CloseUps[i];
                    int rows = (models + columns - 1) / columns;
                    if (sheets[i] == null)
                    {
                        sheets[i] = new Texture2D(columns * (CloseUpWidth + SheetGap) - SheetGap, rows * (CloseUpHeight + SheetGap) - SheetGap,
                            TextureFormat.RGB24, false);
                    }

                    if (i == 1)
                    {
                        stage.LoadBales(); // the press alone first, then the truck and the bales it carries
                    }

                    RenderTexture shot = stage.DrawCloseUp(CloseUpWidth, CloseUpHeight, target, distance, CloseUpFieldOfView);
                    Texture2D image = Read(shot, new RectInt(0, 0, shot.width, shot.height));
                    sheets[i].SetPixels32(tier % columns * (CloseUpWidth + SheetGap), (rows - 1 - tier / columns) * (CloseUpHeight + SheetGap),
                        CloseUpWidth, CloseUpHeight, image.GetPixels32());
                    UnityEngine.Object.DestroyImmediate(image);
                    stage.Release(shot);
                }
            }

            for (int i = 0; i < sheets.Length; i++)
            {
                sheets[i].Apply();
                Save(sheets[i], Path.Combine(folder, CloseUps[i].name + ".png"));
            }
        }

        /// <summary>
        /// A line in <paramref name="pose"/>: the levels bought, the lot cleaned so far and a little money left (enough for
        /// the cheapest upgrade, so the HUD shows both faces of its buttons).
        /// </summary>
        public static LineSession Session(Pose pose)
        {
            var session = new LineSession(new LineTuning());
            for (int world = 0; world < pose.World; world++)
            {
                session.Terrain.Add(session.Terrain.Goal); // each world before cleaned once, its park revealed, on to the next
                session.FinishWorld(pose.World + 1);
            }

            for (int upgrade = 0; upgrade < LineTuning.UpgradeCount; upgrade++)
            {
                var which = (LineUpgrade)upgrade;
                while (session.Level(which) < pose.Levels[upgrade] && !session.IsMaxed(which))
                {
                    session.Economy.Earn(LineTuning.MoneyCurrency, session.Price(which));
                    session.TryBuy(which);
                }
            }

            if (pose.Money > 0d)
            {
                session.Economy.Earn(LineTuning.MoneyCurrency, pose.Money);
            }

            if (pose.Menu != SeedsMenu.None && pose.World == 0)
            {
                // The Lixão cleaned once (its seeds, one bought), as the shop and the gallery first show them.
                session.Loop.TryStartAt(0, 1, ShownSeeds, 1);
                session.Loop.TryBuy(SeedItem.Multiplier);
            }

            if (pose.Backdrop >= 0 || pose.Menu == SeedsMenu.Album || pose.Menu == SeedsMenu.AlbumView)
            {
                // Some of the album: two done (the second the background), one under way, one with two pieces, the rest locked.
                session.Paintings.TrySet(0, PaintingCatalog.PiecesPerPainting, false);
                session.Paintings.TrySet(1, PaintingCatalog.PiecesPerPainting, false);
                session.Paintings.TrySet(4, 5, false);
                session.Paintings.TrySet(7, 2, false);
                session.Paintings.TryChoose(pose.Backdrop);
            }

            if (pose.Pieces >= 0)
            {
                // The painting of this visit with the pieces earned; a modal pose holds the last one back for the HUD to announce.
                int index = PaintingProgress.IndexOf(session.Loop.World, session.Loop.Cycle);
                session.Paintings.TrySet(index < 0 ? PaintingCatalog.Index(session.Loop.World, PaintingLight.Night) : index,
                    pose.News ? pose.Pieces - 1 : pose.Pieces, false);
            }

            // D19: the specials and the paint, bought with the seeds they cost (the shop's shots spend the Lixão's own).
            if (pose.Specials != 0 || pose.Paint > 0)
            {
                double cost = pose.Paint > 0 ? session.Loop.Price((SeedItem)((int)SeedItem.FirstPaint + pose.Paint - 1)) : 0d;
                for (int bit = 0; bit < LineTuning.SpecialCount; bit++)
                {
                    cost += ((pose.Specials >> bit) & 1) != 0 ? session.Loop.Price((SeedItem)((int)SeedItem.Runner + bit)) : 0d;
                }

                if (pose.Menu == SeedsMenu.None)
                {
                    session.Loop.EarnSeeds(cost);
                }

                for (int bit = 0; bit < LineTuning.SpecialCount; bit++)
                {
                    if (((pose.Specials >> bit) & 1) != 0)
                    {
                        session.Loop.TryBuy((SeedItem)((int)SeedItem.Runner + bit));
                    }
                }

                if (pose.Paint > 0)
                {
                    session.Loop.TryBuy((SeedItem)((int)SeedItem.FirstPaint + pose.Paint - 1));
                    session.Loop.TryWear(pose.Paint);
                }
            }

            // IR.5b: the hats bought up to the pose's, with the seeds they cost, and worn.
            for (int hat = 1; hat <= pose.Hat; hat++)
            {
                session.Loop.EarnSeeds(session.Loop.Price(SeedItem.Hat));
                session.Loop.TryBuy(SeedItem.Hat);
            }

            session.Loop.TryWearHat(pose.Hat);
            session.Crew.Win(); // a capture shows the line after its first win (D19: the tantrums run)

            session.Terrain.Add(session.Terrain.Goal * pose.Cleaned);
            double cheapest = double.MaxValue;
            for (int upgrade = 0; upgrade < LineTuning.UpgradeCount; upgrade++)
            {
                if (!session.IsMaxed((LineUpgrade)upgrade))
                {
                    cheapest = Math.Min(cheapest, session.Price((LineUpgrade)upgrade));
                }
            }

            session.Economy.Earn(LineTuning.MoneyCurrency, cheapest < double.MaxValue ? cheapest * 1.1d : 100d);
            return session;
        }

        /// <summary>The folder after <see cref="FolderArgument"/>: absolute and outside the project.</summary>
        public static string ReadFolder(string[] arguments)
        {
            string path = DefaultFolder;
            for (int i = 0; i < arguments.Length - 1; i++)
            {
                if (arguments[i] == FolderArgument)
                {
                    path = arguments[i + 1];
                }
            }

            if (!Path.IsPathRooted(path))
            {
                throw new ArgumentException(FolderArgument + " must be an absolute path: " + path);
            }

            string full = Path.GetFullPath(path);
            string project = Path.GetFullPath(Directory.GetCurrentDirectory()).TrimEnd(Path.DirectorySeparatorChar);
            if (full.StartsWith(project + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || string.Equals(full, project, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(FolderArgument + " must be outside the project: " + path);
            }

            return full;
        }

        /// <summary>
        /// The saved scene opened for drawing: the look applied, shaders compiled before use, and the play's views posed by
        /// hand (in edit mode nothing runs: the line, the crew and the tantrum are stepped and every batch drawn for the camera).
        /// </summary>
        public sealed class Stage : IDisposable
        {
            /// <summary>Seconds of play run before a capture, so the line is full.</summary>
            public const float WarmSeconds = 14f;

            private readonly bool asyncShaders;
            private readonly LineFlow flow;
            private readonly LineMachines machines;
            private readonly WorldScenery scenery;
            private readonly List<BibopziStage> enabled = new List<BibopziStage>();
            private MontaoView villain;
            private readonly HelperCrew crew;
            private readonly TantrumView tantrum;
            private readonly BuriedView buried;
            private readonly FindView finds;
            private readonly TerrainAreas areas;
            private TerrainRevival revival;
            private readonly TruckView truck;
            private readonly LineGame game;
            private readonly LineHud hud;
            private float blend = 1f;
            private readonly MenuHud menu;
            private readonly ParticleSystem confetti;
            private readonly Vector3 confettiPoint;

            public Stage()
            {
                asyncShaders = ShaderUtil.allowAsyncCompilation;
                ShaderUtil.allowAsyncCompilation = false;
                EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
                Camera = UnityEngine.Object.FindAnyObjectByType<Camera>() ?? throw new InvalidOperationException("the stage has no camera");
                Framing = Camera.GetComponent<PortraitFraming>();
                Canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>() ?? throw new InvalidOperationException("the stage has no HUD");
                CanvasRect = (RectTransform)Canvas.transform;
                StageHud.UseCamera(Canvas, Camera);
                var look = UnityEngine.Object.FindAnyObjectByType<ToonVinylLookApplier>();
                var palette = UnityEngine.Object.FindAnyObjectByType<ToonPaletteApplier>();
                StageLook.Set set = StageLook.Ensure();
                Light sun = UnityEngine.Object.FindAnyObjectByType<Light>();
                if (look == null || palette == null || sun == null)
                {
                    throw new InvalidOperationException("the stage has no look (rebuild the scene)");
                }

                ToonVinylLookApplier.ApplyGlobally(set.Look, sun);
                ToonPaletteApplier.ApplyGlobally(set.Palette, set.Sky);
                game = UnityEngine.Object.FindAnyObjectByType<LineGame>() ?? throw new InvalidOperationException("the stage has no game");
                string error = game.Validate();
                if (error != null)
                {
                    throw new InvalidOperationException("the game: " + error);
                }

                var wiring = new SerializedObject(game);
                flow = (LineFlow)wiring.FindProperty("flow").objectReferenceValue;
                machines = (LineMachines)wiring.FindProperty("machines").objectReferenceValue;
                scenery = (WorldScenery)wiring.FindProperty("scenery").objectReferenceValue;
                scenery.Show(0); // the worlds are prefabs loaded one at a time (IR.5c); the capture's own copy is never saved
                villain = scenery.Set.Villain;
                machines.AttachWorld(scenery.Set);
                crew = (HelperCrew)wiring.FindProperty("crew").objectReferenceValue;
                tantrum = (TantrumView)wiring.FindProperty("tantrum").objectReferenceValue;
                buried = (BuriedView)wiring.FindProperty("buried").objectReferenceValue;
                finds = (FindView)wiring.FindProperty("finds").objectReferenceValue;
                // In edit mode nothing enables the cast's stage; the capture does (as the cast's own sample test does).
                Enable(crew.Figures);
                areas = (TerrainAreas)wiring.FindProperty("areas").objectReferenceValue;
                revival = scenery.Set.Revival;
                truck = (TruckView)wiring.FindProperty("truck").objectReferenceValue;
                hud = (LineHud)wiring.FindProperty("hud").objectReferenceValue;
                confetti = (ParticleSystem)wiring.FindProperty("confetti").objectReferenceValue;
                confettiPoint = wiring.FindProperty("confettiPoint").vector3Value;
                Message(hud, "Awake")();
                menu = (MenuHud)wiring.FindProperty("menu").objectReferenceValue;
                Message(menu, "Awake")();
            }

            public Camera Camera { get; }
            public PortraitFraming Framing { get; }
            public Canvas Canvas { get; }
            public RectTransform CanvasRect { get; }

            /// <summary>The world now on stage (its own light and palette).</summary>
            public WorldSet World => scenery.Set;

            /// <summary>D25: the Bibopzis in repair as the game's board shows them, a moment after the hit (flash and pop on the way out).</summary>
            private void ShowBoard(LineSession session, bool park)
            {
                var watch = new RepairWatch(RepairBoard.Slots);
                var points = new Vector2[RepairBoard.Slots];
                var looks = new int[RepairBoard.Slots];
                int shown = park ? 0 : Math.Min(Math.Min(session.Helpers, crew.Shown), RepairBoard.Slots);
                watch.Refresh(session.Crew, shown);
                for (int i = 0; i < shown; i++)
                {
                    // The play's hit Bibopzi limps to its place at the workshop, where the clock follows it; the stage shows that place.
                    points[i] = Camera.WorldToScreenPoint(session.Crew.InRepair(i) ? crew.WorkshopPlace(i) : crew.Spot(i));
                    looks[i] = RepairBoard.LookOf(crew.WornHat, crew.BodyOf(i));
                }

                hud.ShowRepairBoard(watch, points, looks, Camera, 0.25f);
            }

            /// <summary>Poses every view as the game would show <paramref name="pose"/>.</summary>
            public void Show(Pose pose)
            {
                LineSession session = Session(pose);
                posed = session;
                repairPaid = 0d;
                clock = Clock;
                ShowWorld(session);
                for (int machine = 0; machine < LineMachines.Count; machine++)
                {
                    machines.SetTier(machine, session.Tier(LineMachines.UpgradeOf(machine)), LineMachines.Present(machine, session.Run.Machine));
                }

                LineGame.ShowBales(session, flow, truck);
                LineGame.ShowLifts(machines, flow, crew);

                areas.SetCleaned(session.Terrain.Fraction);
                revival.SetCleaned(session.Terrain.Fraction, pose.Park, false);
                if (pose.Party >= 0)
                {
                    revival.Celebrate(pose.Party);
                    revival.Advance(PartyShownAt);
                }
                villain.Return();
                villain.SetCleaned(session.Terrain.Fraction);
                villain.gameObject.SetActive(true);

                crew.SetParty(false);
                crew.SetCrew(session.Rates, session.Run.Specials, session.Tuning);
                crew.SetCount(session.Helpers);
                ShopLooks.Wear(session.Loop.Paint);
                crew.Wear(session.Loop.Hat);
                Enable(crew.Figures); // the hat's stage, enabled by hand in edit mode as the base's
                finds.Clear();
                crew.Scatter();
                tantrum.Clear();
                buried.Clear();
                flow.Clear();
                truck.Clear();
                machines.Clear();
                float speed = game.BeltSpeed(machines.Shown(1));
                posedSpeed = speed;
                for (float t = 0f; t < WarmSeconds; t += Step)
                {
                    Play(session, speed, false);
                }

                if (pose.Tantrum > 0f)
                {
                    // On to the next tantrum's warning (the calm is the economy's), then into it.
                    for (int guard = 0; session.Crew.Phase == TantrumPhase.Calm && guard < 100000; guard++)
                    {
                        Play(session, speed, false);
                    }

                    for (float t = 0f; t < pose.Tantrum; t += Step)
                    {
                        Play(session, speed, false);
                    }
                }

                if (pose.What == Trouble.Repair)
                {
                    OpenRepair(session, speed, pose);
                }
                else if (pose.What != Trouble.None)
                {
                    // A tantrum from its warning to its end, dodged for the gold and taken for the rest, then on a little: the
                    // gold junk 2 s in, the heap 2.5 s in, the struck Bibopzis 22 s in (at the workshop, the heap gone by then).
                    for (int guard = 0; session.Crew.Phase == TantrumPhase.Calm && guard < 100000; guard++)
                    {
                        Play(session, speed, false);
                    }

                    if (pose.What == Trouble.Gold)
                    {
                        session.Protect();
                    }

                    for (int guard = 0; session.Crew.Phase != TantrumPhase.Calm && guard < 100000; guard++)
                    {
                        Play(session, speed, false);
                    }

                    float after = pose.What == Trouble.Gold ? 2f : pose.What == Trouble.Buried ? 2.5f : 22f;
                    for (float t = 0f; t < after; t += Step)
                    {
                        Play(session, speed, false);
                    }
                }

                if (!pose.Park && session.IsParkReady)
                {
                    for (float t = 0f; t < 7f; t += Step)
                    {
                        Play(session, speed, false); // the clean lot before the reveal (IR.32): the line is still, the Bibopzis play
                    }
                }

                if (pose.Park)
                {
                    crew.SetParty(true);
                    for (float t = 0f; t < 1.5f; t += Step)
                    {
                        Play(session, speed, true); // the villain left: the line empties, the Bibopzis cheer
                    }

                    if (!pose.Card)
                    {
                        crew.SetParty(false); // IR.34: the cheering is over, the Bibopzis play in the park until the player leaves
                        for (float t = 0f; t < 4f; t += Step)
                        {
                            Play(session, speed, true);
                        }
                    }
                }

                if (pose.Find)
                {
                    // The first find of the visit, on the belt, a moment after it showed.
                    session.TickFinds(FindClock.Interval(session.Tuning, session.Finds.Number) + 0.01d);
                    finds.Run(0.8f, session.Finds, machines.Lift(1));
                }

                LineCrew bibopzis = session.Crew;
                TantrumPhase phase = pose.Park ? TantrumPhase.Calm : bibopzis.Phase;
                float length = (float)(phase == TantrumPhase.Warning ? session.Tuning.TantrumWarningSeconds : session.Tuning.TantrumThrowSeconds);
                villain.SetTantrum(phase, (float)bibopzis.PhaseLeft, length);
                int buriedMachine = pose.Park ? LineCrew.NoMachine : bibopzis.Buried;
                int repairing = 0;
                for (int i = 0; i < Math.Min(session.Helpers, bibopzis.Tracked); i++)
                {
                    repairing += bibopzis.InRepair(i) ? 1 : 0;
                }

                hud.ShowTrouble(phase, bibopzis.Covering, buriedMachine, bibopzis.Repair.Open, pose.Park ? 0d : bibopzis.GoldLeft,
                    session.Tuning.GoldValue, repairing);
                hud.ShowRepair(bibopzis.Repair);
                ShowBoard(session, pose.Park);
                hud.HideCard();
                hud.HideOffline();
                menu.Close();
                menu.Bind(session, game.OpenWorlds);
                menu.Show(session);
                menu.ShowExit(session.IsParkReady || pose.Park);
                if (pose.Menu == SeedsMenu.Shop)
                {
                    menu.Screen<ShopScreen>().Show(pose.Tab);
                    menu.Open(MenuPage.Shop);
                }
                else if (pose.Menu == SeedsMenu.Home)
                {
                    menu.OpenHome();
                    UnityEngine.Object.FindAnyObjectByType<HomeJuice>(FindObjectsInactive.Include)?.Settle();
                }
                else if (pose.Menu == SeedsMenu.Album || pose.Menu == SeedsMenu.AlbumView)
                {
                    menu.Open(MenuPage.Album);
                    if (pose.Menu == SeedsMenu.AlbumView)
                    {
                        menu.Screen<AlbumScreen>().OpenPainting(0);
                    }
                }
                else if (pose.Menu != SeedsMenu.None)
                {
                    menu.Open(pose.Menu == SeedsMenu.Gallery ? MenuPage.Worlds : pose.Menu == SeedsMenu.Crew ? MenuPage.Crew : MenuPage.Settings);
                }

                UnityEngine.Object.FindAnyObjectByType<StageBackdrop>()?.Choose(session.Paintings.Chosen);
                hud.ClosePieceModal();
                hud.Show(session, pose.Park);
                Framing.SetShowcase(pose.Showcase, scenery.Set.ShowcaseBottom, scenery.Set.ShowcaseTop);
                hud.SetShowcase(pose.Showcase);
                menu.SetShowcase(pose.Showcase);
                blend = pose.Blend;
                if (pose.News)
                {
                    int shown = PaintingProgress.IndexOf(session.Loop.World, session.Loop.Cycle);
                    session.Paintings.TrySet(shown < 0 ? PaintingCatalog.Index(session.Loop.World, PaintingLight.Night) : shown, pose.Pieces, true);
                    hud.Show(session, pose.Park); // the last piece came: the modal opens
                    hud.SettlePieceModal();
                }

                foreach (TextBinding binding in Canvas.GetComponentsInChildren<TextBinding>(true))
                {
                    binding.Refresh(); // what LateUpdate does in play
                }

                hud.HideSpeech();
                speech = pose.Speech;
                unburyAt = buriedMachine == LineCrew.NoMachine ? (Vector3?)null : machines.Top(buriedMachine);
                if (pose.Park)
                {
                    villain.SetGone();
                }
                confetti.Clear();
                if (pose.Park && pose.Card)
                {
                    hud.ShowCard(LineGame.WorldName(session.Loop.World), session.Terrain.Goal, session.Loop.ParkSeeds, session.Tuning.MoneyPerSeed, true,
                        session.Loop.VisitSeconds, session.Loop.Record(session.Loop.World), session.Loop.BeatsRecord, session.Loop.RecordBonus);
                    confetti.transform.position = confettiPoint;
                    confetti.Emit(140);
                    confetti.Simulate(0.55f, true, false, false);
                }

                if (pose.Away)
                {
                    hud.ShowOffline(1234d, 7200d, true);
                }

                // The screens' entry (IR.27) is over in a shot: every page of the menu and every card shows at rest.
                foreach (HomeJuice juice in UnityEngine.Object.FindObjectsByType<HomeJuice>(FindObjectsInactive.Exclude))
                {
                    juice.Settle();
                }
            }

            // D22: the pose's machine buried (the heap fallen on it), the repair opened and its hits landed, the last one's
            // coins still up and its pieces gone.
            private void OpenRepair(LineSession session, float speed, Pose pose)
            {
                session.Crew.Stage(pose.Fix, 0d, 0d);
                for (float t = 0f; t < 1.5f; t += Step)
                {
                    Play(session, speed, false);
                }

                session.StartRepair();
                RepairGame repair = session.Crew.Repair;
                for (int hit = 0; hit < pose.Hits; hit++)
                {
                    double aim = repair.NextCentre(repair.Elapsed + session.Tuning.RepairPlayerHitSeconds);
                    while (repair.Elapsed < aim)
                    {
                        Play(session, speed, false);
                    }

                    session.TapRepair(aim, out repairPaid);
                }

                for (float t = 0f; t < 0.7f; t += Step)
                {
                    Play(session, speed, false);
                }
            }

            // The world's scenery, looks, villain and lines, as LineGame.ShowWorld does on a load or a new world.
            private void ShowWorld(LineSession session)
            {
                int world = session.Loop.World;
                scenery.Show(world);
                WorldSet set = scenery.Set;
                villain = set.Villain;
                revival = set.Revival;
                machines.AttachWorld(set);
                areas.SetWorld(world, session.Tuning.WorldLayers(world));
                flow.SetWorld(world);
                tantrum.SetWorld(world, session.Tuning.TantrumOf(world), set);
                buried.SetWorld(world);
                finds.SetWorld(world);
                hud.SetVillain(VillainLines.For(world));
            }

            // In edit mode nothing enables a cast's stage: the capture does, once each (the base's and each hat's shown).
            private void Enable(BibopziStage figures)
            {
                if (!enabled.Contains(figures))
                {
                    enabled.Add(figures);
                    Message(figures, "OnEnable")();
                }
            }

            private const float Step = 0.05f;

            // The cast's clock in the capture: each clip has run a while, the figures out of step (the stage offsets them).
            private const float Clock = 0.4f;
            private float clock = Clock;
            private LineSession posed;
            private float posedSpeed = 1f;
            private string speech;
            private Vector3? unburyAt;
            private double repairPaid;

            /// <summary>Plays the shown pose on for <paramref name="seconds"/> (the figures' clips too): the next frame of a motion.</summary>
            public void Advance(float seconds)
            {
                for (float t = 0f; t < seconds - 1e-4f; t += Step)
                {
                    Play(posed, posedSpeed, false);
                }

                clock += seconds;
            }

            // One step of play, as the game's Update runs it (the sales are not counted: a capture shows a session as posed).
            private void Play(LineSession session, float speed, bool party)
            {
                LinePlay.Step(Step, session, party, speed, crew, tantrum, buried, flow, machines, truck);
            }

            /// <summary>One frame at <paramref name="width"/> × <paramref name="height"/>: framed, laid out, drawn.</summary>
            public RenderTexture Draw(int width, int height)
            {
                var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
                {
                    antiAliasing = ProjectSetup.Msaa,
                };
                Camera.targetTexture = target;
                float aspect = (float)width / height;
                Framing.Frame(aspect);
                if (blend < 1f && Framing.Showcase)
                {
                    // IR.34b: a moment of the glide: between the line's framing and the showcase, as the camera eases between them.
                    Framing.Solve(aspect, 0f, 0f, out Vector3 from, out float fromPitch, out float fromDistance);
                    float t = blend * blend * (3f - 2f * blend);
                    Camera.transform.SetPositionAndRotation(Vector3.Lerp(from, Camera.transform.position, t),
                        Quaternion.Euler(Mathf.LerpAngle(fromPitch, Camera.transform.eulerAngles.x, t), StageScene.CameraYaw, 0f));
                }

                // A first render sizes the camera canvas to the target; the scaler and the captions follow it.
                Camera.Render();
                Message(Canvas.GetComponent<CanvasScaler>(), "Handle")();
                // What stands over the lot (the balloon, the dig-out button) is placed for this shape's framing.
                if (speech != null)
                {
                    Vector3 from = villain.Gone ? villain.BedHead : villain.Head;
                    hud.ShowSpeech(GameTexts.Get(speech), Camera.WorldToScreenPoint(from), Camera, 10f);
                }

                if (unburyAt.HasValue)
                {
                    hud.PlaceOverBuried(Camera.WorldToScreenPoint(unburyAt.Value), Camera);
                }

                hud.ClearRepairGain();
                if (repairPaid > 0d)
                {
                    hud.ShowRepairGain(repairPaid);
                }

                Canvas.ForceUpdateCanvases();
                foreach (TMP_Text text in Canvas.GetComponentsInChildren<TMP_Text>(false))
                {
                    text.ForceMeshUpdate();
                }

                Canvas.ForceUpdateCanvases();
                FrameBatches();
                Camera.Render();
                return target;
            }

            /// <summary>
            /// The icon's ground (<see cref="IconPose"/>): framed as the game would, then the camera moves in front of the shown
            /// Bibopzi that faces it most, looking back at the lot; neither the HUD nor the crew is drawn.
            /// </summary>
            public RenderTexture DrawIcon(int size)
            {
                Canvas.enabled = false;
                RenderTexture target = Draw(size, size);
                Vector3 view = Vector3.ProjectOnPlane(Camera.transform.forward, Vector3.up).normalized;
                BibopziStage figures = crew.Figures;
                int best = 0;
                float facing = float.MaxValue;
                for (int i = 0; i < figures.Visible; i++)
                {
                    float toward = Vector3.Dot(Quaternion.Euler(0f, figures.YawOf(i), 0f) * Vector3.forward, view);
                    if (toward < facing)
                    {
                        facing = toward;
                        best = i;
                    }
                }

                Vector3 feet = figures.PositionOf(best);
                Vector3 toCamera = Quaternion.Euler(0f, figures.YawOf(best) + IconTurn, 0f) * Vector3.forward;
                Camera.transform.position = feet + toCamera * IconDistance + Vector3.up * IconHeight;
                Camera.transform.LookAt(feet + Vector3.up * IconLookHeight);
                Camera.fieldOfView = IconFieldOfView;
                FrameLot();
                Camera.Render();
                Canvas.enabled = true;
                return target;
            }

            /// <summary>Takes the junk off the line and the bales off the truck and the table (a close-up of a machine).</summary>
            public void ClearLine()
            {
                flow.Clear();
                truck.Clear();
            }

            /// <summary>Six bales on the parked truck's bed and four waiting on the table (a close-up of the models).</summary>
            public void LoadBales()
            {
                truck.Clear();
                truck.Receive(1d, 6);
                for (int guard = 0; truck.Parked && guard < 1000; guard++)
                {
                    truck.Run(Step); // off with its load
                }

                truck.Receive(1d, 4); // while it is away: onto the table
                for (int guard = 0; !truck.Parked && guard < 1000; guard++)
                {
                    truck.Run(Step);
                }

                truck.Receive(1d, 6);
            }

            /// <summary>
            /// A frame of <paramref name="target"/> from the game's own direction, <paramref name="distance"/> metres back,
            /// without the HUD.
            /// </summary>
            public RenderTexture DrawCloseUp(int width, int height, Vector3 target, float distance, float fieldOfView)
            {
                Canvas.enabled = false;
                var texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
                {
                    antiAliasing = ProjectSetup.Msaa,
                };
                Camera.targetTexture = texture;
                Framing.Frame((float)ScreenFit.Width / ScreenFit.Heights[CropShape]);
                Camera.transform.position = target - Camera.transform.forward * distance;
                Camera.fieldOfView = fieldOfView;
                Camera.aspect = (float)width / height;
                FrameBatches();
                Camera.Render();
                Camera.ResetAspect();
                Canvas.enabled = true;
                return texture;
            }

            // Every batch laid out for the camera as it stands (the figures, the line, the lot), before a render.
            private void FrameBatches()
            {
                crew.Figures.Frame(clock, Camera);
                crew.Frame(Camera);
                FrameLot();
            }

            // Everything but the crew: the icon puts its own Bibopzi in front (the figures of play are too small to be seen close).
            private void FrameLot()
            {
                tantrum.Frame(Camera);
                buried.Frame(Camera);
                revival.Frame(Camera);
                areas.Frame(Camera);
                flow.Frame(0.4f, Camera);
                machines.Frame(Camera);
                truck.Frame(Camera);
                finds.Frame(Camera);
            }

            public void Release(RenderTexture target)
            {
                Camera.targetTexture = null;
                target.Release();
                UnityEngine.Object.DestroyImmediate(target);
            }

            /// <summary>Releases the batches, puts the shader setting back and reopens the scene as saved.</summary>
            public void Dispose()
            {
                foreach (BibopziStage figures in enabled)
                {
                    Message(figures, "OnDisable")();
                }

                crew.Wear(0);
                Message(crew, "OnDestroy")();
                Message(tantrum, "OnDestroy")();
                Message(buried, "OnDestroy")();
                Message(finds, "OnDestroy")();
                ShopLooks.Wear(0);
                Message(flow, "OnDestroy")();
                Message(areas, "OnDestroy")();
                revival.Release();
                Message(truck, "OnDestroy")();
                Message(machines, "OnDestroy")();

                ShaderUtil.allowAsyncCompilation = asyncShaders;
                EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            }
        }

        private static Texture2D Read(RenderTexture target, RectInt area)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var image = new Texture2D(area.width, area.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(area.x, area.y, area.width, area.height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            return image;
        }

        private static void Save(Texture2D image, string path)
        {
            File.WriteAllBytes(path, image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);
        }

        private static Action Message(object target, string name)
        {
            MethodInfo method = null;
            for (Type type = target.GetType(); method == null && type != null; type = type.BaseType)
            {
                method = type.GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly,
                    null, Type.EmptyTypes, null);
            }

            return method == null
                ? throw new MissingMethodException(target.GetType().Name, name)
                : (Action)Delegate.CreateDelegate(typeof(Action), target, method);
        }
    }
}
