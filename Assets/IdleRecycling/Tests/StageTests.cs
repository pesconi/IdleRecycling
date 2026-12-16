using System.Collections.Generic;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.IdleRecycling.Editor;
using JungleDegree.StudioKit.Toon;
using JungleDegree.StudioKit.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The stage scene (IR.3, playable since IR.4), as saved by <c>ProjectSetup.Configure</c> (run the configuration before the tests).</summary>
    public sealed class StageTests
    {
        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        [Test]
        public void ModelsAreTheScriptsOutputAndWithinTheirBudgets()
        {
            List<string> problems = StageModels.Problems();
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        [Test]
        public void FontAndLicenceAreTheRegisteredFiles()
        {
            List<string> problems = StageFonts.Problems();
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        [Test]
        public void SoundsAreTheScriptsOutputImportedAndRegistered()
        {
            Assert.IsNull(StageAudio.Problem());
        }

        [Test]
        public void TheSceneCarriesItsLightColoursAndTouchToTheDevice()
        {
            // The device only has what the scene saved: the appliers set the light and the colours when the game starts
            // (the Editor captures dress the scene by themselves, so they cannot see a missing reference).
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            var vinyl = new SerializedObject(Object.FindAnyObjectByType<ToonVinylLookApplier>());
            var palette = new SerializedObject(Object.FindAnyObjectByType<ToonPaletteApplier>());

            Assert.AreEqual(StageLook.LookPath, AssetDatabase.GetAssetPath(vinyl.FindProperty("look").objectReferenceValue));
            Assert.IsNotNull(vinyl.FindProperty("keyLight").objectReferenceValue, "key light");
            Assert.AreEqual(StageLook.PalettePath, AssetDatabase.GetAssetPath(palette.FindProperty("palette").objectReferenceValue));
            Assert.AreEqual(StageLook.SkyPath, AssetDatabase.GetAssetPath(palette.FindProperty("skyMaterial").objectReferenceValue));

            // The buttons hear touches: one event system, with the Input System's module (the only input the project reads).
            UnityEngine.EventSystems.EventSystem[] systems = Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include);
            Assert.AreEqual(1, systems.Length, "one event system");
            var module = systems[0].GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            Assert.IsNotNull(module, "input module");
            Assert.IsTrue(module.actionsAsset == null || AssetDatabase.Contains(module.actionsAsset), "the module's actions are an asset");

            // Every text of the HUD can show the coin: a tag without the icons prints as raw text on the device.
            foreach (TMPro.TMP_Text text in Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Include))
            {
                Assert.IsNotNull(text.spriteAsset, text.name + " has no icons");
            }
        }

        [Test]
        public void TheSceneHoldsTheLotTheLineTheCrewAndTheHud()
        {
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            Camera camera = Object.FindAnyObjectByType<Camera>();
            Assert.IsNotNull(camera, "camera");
            Assert.IsNotNull(camera.GetComponent<PortraitFraming>(), "framing");
            Assert.IsNotNull(Object.FindAnyObjectByType<GameBoot>(), "boot");

            Transform lot = GameObject.Find("Lot").transform;
            int triangles = 0;
            LineGame game = Object.FindAnyObjectByType<LineGame>();
            Assert.IsNotNull(game, "game");
            Assert.IsNull(game.Validate());

            // Every machine in its four models (one shown, a group at its place), each with its ink and its own shadow, the
            // belt's with the U belt of its tier (D5); the heaviest ones count. A world's own machine lives in its world's prefab
            // (IR.5c), never in the scene.
            Transform machines = lot.Find("Machines");
            for (int machine = LineMachines.Crusher + 1; machine < StageModels.MachineModels.Length; machine++)
            {
                Assert.IsNull(machines.Find(StageModels.MachineModels[machine][0]), "the world machine " + machine + " stays out of the scene");
            }

            foreach (int machine in new[] { LineMachines.Funnel, LineMachines.Belt, LineMachines.Crusher, LineMachines.Press })
            {
                string[] models = machine == LineMachines.Press ? StageModels.PressModels : StageModels.MachineModels[machine];
                int heaviest = 0;
                for (int tier = 0; tier < models.Length; tier++)
                {
                    Transform group = machines.Find(models[tier]);
                    Assert.IsNotNull(group, models[tier]);
                    Assert.AreEqual(tier == 0, group.gameObject.activeSelf, models[tier] + " shown");
                    Assert.AreEqual(Vector3.one, group.localScale, models[tier] + ": the pop squashes the group from 1");
                    Transform model = group.Find(models[tier]);
                    Assert.IsNotNull(model, models[tier] + " model");
                    Assert.IsNotNull(model.Find("Shadow"), models[tier] + " shadow");
                    int weight = Triangles(model, models[tier]);
                    // IR.4f: the crusher's rollers and gears are pieces of their own in its group.
                    foreach (Transform piece in group)
                    {
                        if (piece.name == StageModels.RollerModels[tier] || piece.name == StageModels.GearModel || piece.name == StageModels.BrushModel)
                        {
                            weight += Triangles(piece, piece.name);
                        }
                    }

                    if (machine == LineMachines.Press)
                    {
                        // D22: the press's plate and what stands on it, pieces of their own in its group.
                        foreach (string piece in new[] { StageModels.PlateModels[tier], StageModels.RamModels[tier] })
                        {
                            Assert.IsNotNull(group.Find(piece), piece);
                            weight += Triangles(group.Find(piece), piece);
                        }
                    }

                    if (machine == 1)
                    {
                        string bend = StageModels.CurveModels[tier];
                        Transform curve = group.Find(bend);
                        Assert.IsNotNull(curve, bend);
                        Assert.IsNotNull(curve.Find("Shadow"), bend + " shadow");
                        weight += Triangles(curve, bend);
                    }

                    heaviest = Mathf.Max(heaviest, weight);
                }

                triangles += heaviest;
            }

            // The truck that takes the bales (D5): a model per model of the press (D22), one shown, each with its shadow riding
            // along; the heaviest counts.
            TruckView truck = Object.FindAnyObjectByType<TruckView>();
            Assert.IsNotNull(truck, "the truck");
            Assert.IsNull(truck.Validate(), "the truck");
            int heaviestTruck = 0;
            for (int tier = 0; tier < StageModels.TruckModels.Length; tier++)
            {
                string name = StageModels.TruckModels[tier];
                Transform model = truck.transform.Find(PlayScene.TruckBodyName + "/" + name);
                Assert.IsNotNull(model, name);
                Assert.AreEqual(tier == 0, model.gameObject.activeSelf, name + " shown");
                Assert.IsNotNull(model.Find("Shadow"), name + " shadow");
                heaviestTruck = Mathf.Max(heaviestTruck, Triangles(model, name));
            }

            triangles += heaviestTruck;

            // IR.4f: the bale table beside the press.
            Transform table = truck.transform.Find(StageModels.TableModel);
            Assert.IsNotNull(table, "the bale table");
            Assert.IsNotNull(table.Find("Shadow"), "the bale table's shadow");
            triangles += Triangles(table, StageModels.TableModel);

            // Each world's own (IR.5b), a prefab loaded on a world change (IR.5c): its ground and backdrop, its machine's heaviest
            // model, its villain's heaviest mood, and (IR.4b, D11) the lot revived, every piece of its park at once with its ink
            // and one area's party in the air; the heaviest world counts. The scene holds none of them.
            WorldScenery scenery = lot.GetComponentInChildren<WorldScenery>(true);
            Assert.IsNotNull(scenery, "the worlds' scenery");
            Assert.IsNull(scenery.Validate(), "the worlds' scenery");
            Assert.AreEqual(LotWorlds.All.Length, scenery.Count, "one scenery per world with art");
            Assert.IsNull(scenery.Set, "no world is in the saved scene");
            int heaviestWorld = 0, park = 0;
            string perWorld = "";
            for (int w = 0; w < LotWorlds.All.Length; w++)
            {
                LotWorld world = LotWorlds.All[w];
                Assert.IsNull(lot.Find(StageScene.WorldRootName(world)), world.Tag + " stays out of the scene");
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayScene.WorldsFolder + "/" + StageScene.WorldRootName(world) + ".prefab");
                Assert.IsNotNull(prefab, world.Tag + " prefab");
                Assert.AreEqual("Assets/IdleRecycling/Resources/" + scenery.PathOf(w) + ".prefab", AssetDatabase.GetAssetPath(prefab), world.Tag + " path");
                Transform root = prefab.transform;
                var set = prefab.GetComponent<WorldSet>();
                Assert.IsNotNull(set, world.Tag + " set");
                Assert.IsNull(set.Validate(), world.Tag + " set");
                Assert.IsNotNull(root.Find(StageScene.ApronName), world.Tag + " apron");
                Assert.AreEqual(LineMachines.MachineOf(new LineTuning().WorldMachineOf(w)), set.Machine, world.Tag + " machine");
                int machineWeight = 0;
                for (int t = 0; t < (set.MachineModels?.Length ?? 0); t++)
                {
                    GameObject model = set.MachineModels[t];
                    Assert.IsFalse(model.activeSelf, model.name + " hidden until bought");
                    Assert.IsNotNull(model.transform.Find(model.name).Find("Shadow"), model.name + " shadow");
                    int weight = Triangles(model.transform.Find(model.name), model.name) + Triangles(set.Spinners[t], set.Spinners[t].name);
                    machineWeight = Mathf.Max(machineWeight, weight);
                }

                int own = Triangles(root.Find(world.Ground), world.Ground) + Triangles(root.Find(world.Backdrop), world.Backdrop) + machineWeight;
                Transform villain = root.Find(PlayScene.VillainName(world));
                Assert.AreSame(set.Villain, villain.GetComponent<MontaoView>(), world.Tag + " villain");
                int heaviestMood = 0;
                foreach (string mood in world.Villain)
                {
                    Transform model = villain.Find(mood);
                    Assert.IsNotNull(model, mood);
                    heaviestMood = Mathf.Max(heaviestMood, Triangles(model, mood));
                }

                TerrainRevival revival = set.Revival;
                Assert.IsNotNull(revival, world.Tag + " revival");
                Assert.IsNull(revival.Validate(), world.Tag + " revival");
                int worldPark = ParkTriangles(revival);
                perWorld += " " + world.Tag + ": own " + own + ", villain " + heaviestMood + ", park " + worldPark + ";";
                if (own + heaviestMood + worldPark > heaviestWorld)
                {
                    heaviestWorld = own + heaviestMood + worldPark;
                    park = worldPark;
                }
            }

            triangles += heaviestWorld;
            Assert.LessOrEqual(triangles, StageModels.StageBudget, "bodies on the heaviest screen: " + triangles + " (the park: " + park + ";" + perWorld + ")");

            HelperCrew crew = Object.FindAnyObjectByType<HelperCrew>();
            Assert.IsNull(crew.Validate(), "the crew");
            Assert.AreEqual(PlayScene.VisibleBibopzis, crew.Most, "D4: up to 8 Bibopzis shown, the rest a number");
            Assert.Less(crew.Most, new LineTuning().MaxHelpers);
            // The shop's hats (IR.5e): each a prefab under Resources, out of the scene, worn and taken off with its sheet.
            Assert.AreEqual(1, crew.GetComponentsInChildren<JungleDegree.StudioCast.BibopziStage>(true).Length, "only the base's stage is in the scene");
            for (int hat = 1; hat <= ShopLooks.HatIds.Length; hat++)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayScene.HatsFolder + "/" + ShopLooks.HatIds[hat - 1] + ".prefab");
                Assert.IsNotNull(prefab, ShopLooks.HatIds[hat - 1] + " prefab");
                Assert.IsTrue(crew.Wear(hat), ShopLooks.HatIds[hat - 1] + " worn");
                Assert.AreNotSame(BibopziStageOf(crew), crew.Figures, ShopLooks.HatIds[hat - 1] + " on its own stage");
                Assert.IsFalse(crew.Wear(hat), "the same hat again changes nothing");
            }

            Assert.IsTrue(crew.Wear(0), "no hat again");
            Assert.AreSame(BibopziStageOf(crew), crew.Figures, "the base's stage");
            Assert.AreEqual(1, crew.GetComponentsInChildren<JungleDegree.StudioCast.BibopziStage>(true).Length, "the hats' stages are gone");
            TantrumView tantrum = Object.FindAnyObjectByType<TantrumView>();
            Assert.IsNotNull(tantrum, "the tantrum's junk");
            Assert.IsNull(tantrum.Validate(), "the tantrum");

            Canvas hud = Object.FindAnyObjectByType<Canvas>();
            Assert.IsNotNull(hud, "hud");
            Assert.AreEqual(StageHud.UpgradeNames.Length + 57 + 2 * WorldsScreen.WorldNames.Length, hud.GetComponentsInChildren<Button>(true).Length,
                "six upgrades (the press and the world's machine included), the park's button, the park card's ad and \"recomeçar\", \"proteger\", \"desentupir\", the ad's \"2×\", the offline card's ad and OK, the new-piece modal's two buttons, the seeds' button, the home panel (play, settings, four shortcuts) and the menu's five screens, each screen's \"X\", the shop's four tabs, five offers (each with its action), the crew's five hats and three specials, the settings' three switches and two privacy links, the album's nine paintings, the big one, \"usar\" and \"voltar\", and the worlds' \"jogar\" and shut plate per world");
            Assert.AreEqual(1, Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include).Length, "one listener");

            // The gallery's pictures stay out of memory until it opens: the scene names them, it does not hold them.
            SerializedProperty postcards = new SerializedObject(Object.FindAnyObjectByType<WorldsScreen>(FindObjectsInactive.Include)).FindProperty("postcards");
            for (int i = 0; i < postcards.arraySize; i++)
            {
                SerializedProperty card = postcards.GetArrayElementAtIndex(i);
                var picture = (UnityEngine.UI.Image)card.FindPropertyRelative("picture").objectReferenceValue;
                Assert.IsNull(picture.sprite, "postcard " + i + " held by the scene");
                Assert.IsNotNull(Resources.Load<Sprite>(card.FindPropertyRelative("resource").stringValue), "postcard " + i);
            }
        }

        // The park at once with its ink and one area's party in the air.
        private static int ParkTriangles(TerrainRevival revival)
        {
            int park = 0;
            for (int i = 0; i < revival.BloomCount; i++)
            {
                TerrainRevival.Bloom bloom = revival.BloomAt(i);
                if (!bloom.leaves)
                {
                    InstancedLook look = revival.LookAt(bloom.look);
                    park += Indices(look.body) + (look.outline != null ? Indices(look.outline) : 0);
                }
            }

            for (int k = 0; k < TerrainRevival.ButterfliesPerParty; k++)
            {
                park += 2 * Indices(revival.ButterflyAt(k % revival.ButterflyCount).body);
            }

            return park;
        }

        private static int Indices(Mesh mesh) => (int)mesh.GetIndexCount(0) / 3;

        // The base's stage of the crew (its hats' stages come and go beside it).
        private static JungleDegree.StudioCast.BibopziStage BibopziStageOf(HelperCrew crew) =>
            crew.transform.Find("Crew Figures").GetComponent<JungleDegree.StudioCast.BibopziStage>();

        private static int Triangles(Transform piece, string model)
        {
            Mesh mesh = piece.GetComponent<MeshFilter>().sharedMesh;
            Assert.IsNotNull(mesh, model + " mesh");
            Assert.AreEqual(StageModels.Find(model).Outline > 0f, piece.Find("Outline") != null, model + " outline");
            return (int)mesh.GetIndexCount(0) / 3;
        }

        [Test]
        public void TheHudFitsTheFourPortraitShapesInEveryPoseAndLanguage()
        {
            var problems = new List<string>();
            using (var stage = new StageShots.Stage())
            {
                ScreenFit.CheckEveryLanguage(GameTexts.Set, (language, found) =>
                {
                    foreach (StageShots.Pose pose in StageShots.Poses)
                    {
                        stage.Show(pose);
                        for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                        {
                            RenderTexture target = stage.Draw(ScreenFit.Width, ScreenFit.Heights[shape]);
                            string where = pose.Name + ", " + ScreenFit.ShapeNames[shape];
                            List<GameObject> covered = StageShots.HideCovered(stage.CanvasRect);
                            ScreenFit.CheckButtons(stage.CanvasRect, where, found);
                            ScreenFit.CheckGrid(stage.CanvasRect, where, found);
                            ScreenFit.CheckTexts(stage.CanvasRect, where, found);
                            covered.ForEach(piece => piece.SetActive(true));
                            stage.Release(target);
                        }
                    }
                }, problems);
            }

            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        [Test]
        public void TheAdsSdkCarriesGooglesSampleAppIdOnly()
        {
            var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AndroidSetup.AdsSettingsPath);
            Assert.IsNotNull(settings, AndroidSetup.AdsSettingsPath);
            Assert.AreEqual(AndroidSetup.SampleAndroidAppId, new SerializedObject(settings).FindProperty("adMobAndroidAppId").stringValue);
            StringAssert.StartsWith("ca-app-pub-3940256099942544~", AndroidSetup.SampleAndroidAppId);
        }

        [Test]
        public void TheLineSitsOnTheHudAndTheVillainUnderTheBannerOnEveryShape()
        {
            // IR.4e (T17): the line's lowest edge on the HUD's top on every shape; the villain's top under the tantrum's
            // banner; the camera moves back only where the villain would not fit (16:9), and not much.
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            var framing = Object.FindAnyObjectByType<PortraitFraming>();
            for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
            {
                float aspect = (float)ScreenFit.Width / ScreenFit.Heights[shape];
                float unit = 1f / ScreenFit.Heights[shape];
                framing.Solve(aspect, 0f, 0f, out Vector3 position, out float pitch, out float distance);
                float vertical = PortraitFraming.VerticalFov(framing.HorizontalFov, aspect);
                string where = ScreenFit.ShapeNames[shape];
                Assert.AreEqual((StageHud.Top + StageScene.FramingMargin) * unit,
                    PortraitFraming.ViewportY(position, pitch, PlayScene.LineBottom, vertical, StageScene.CameraYaw), 1e-3f, where + ": line on the HUD");
                Assert.LessOrEqual(PortraitFraming.ViewportY(position, pitch, PlayScene.VillainTop, vertical, StageScene.CameraYaw),
                    1f - (StageHud.BannerBottom + StageScene.FramingMargin) * unit + 1e-4f, where + ": villain under the banner");
                if (shape == 0)
                {
                    Assert.Greater(distance, 1f, where + ": the camera moves back");
                    Assert.LessOrEqual(distance, 1.26f, where + ": the line keeps most of its size (D23: the menu's bar lifts the HUD)");
                }
                else
                {
                    Assert.AreEqual(1f, distance, 1e-5f, where + ": the camera stays");
                }
            }
        }

        [Test]
        public void WhatTheBodiesHideIsDrawnAfterThem()
        {
            // IR.4d GPU gate: the ink, the shadow sheet and the ground come after the bodies, so the depth test drops what
            // the bodies cover before it is shaded.
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            int Queue(string path) => GameObject.Find(path).GetComponent<Renderer>().sharedMaterial.renderQueue;
            const string Press = "Lot/Machines/press_1/press_1";
            int body = Queue(Press);
            Assert.Less(body, Queue(Press + "/Outline"));
            Assert.Less(Queue(Press + "/Outline"), Queue(Press + "/Shadow"));
            // Every world's prefab (IR.5c) shares the ground's materials.
            foreach (LotWorld lotWorld in LotWorlds.All)
            {
                Transform world = World(lotWorld).transform;
                int WorldQueue(string path) => world.Find(path).GetComponent<Renderer>().sharedMaterial.renderQueue;
                Assert.Less(Queue(Press + "/Shadow"), WorldQueue(lotWorld.Ground), lotWorld.Tag);
                Assert.AreEqual(WorldQueue(lotWorld.Ground), WorldQueue(StageScene.ApronName), lotWorld.Tag);
                Assert.AreEqual(WorldQueue(lotWorld.Ground), WorldQueue(LotRevival.GroundTopName), lotWorld.Tag);
            }
        }

        private static GameObject World(LotWorld world)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayScene.WorldsFolder + "/" + StageScene.WorldRootName(world) + ".prefab");
            Assert.IsNotNull(prefab, world.Tag + " prefab");
            return prefab;
        }

        [Test]
        public void TheSceneSteersItsQualityWithTheLaddersData()
        {
            // D8 / T16: the adaptive quality rides on the boot object with the ladder as data and, as its details, only the
            // scenery's ink and shadows (characters, machines and the truck keep theirs on every step): the far backdrop's ink
            // (IR.4e) as a renderer; since IR.4b the lot's props are the revival's batches, which read StageDetail.
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            AdaptiveQuality quality = GameObject.Find("Boot").GetComponent<AdaptiveQuality>();
            Assert.IsNotNull(quality, "adaptive quality");
            Assert.IsNull(QualityLadder.Problem(quality.Tiers, quality.Steering));
            Assert.AreEqual(StageQuality.Tiers, quality.Tiers);
            Assert.AreEqual(StageQuality.Steering, quality.Steering);
            // Every world's far backdrop's ink (IR.5b) rides in its prefab (IR.5c): the world's set follows the quality's step.
            CollectionAssert.IsEmpty(quality.DetailOutlines);
            CollectionAssert.IsEmpty(quality.DetailShadows);
            Renderer backdropInk = null;
            foreach (LotWorld lotWorld in LotWorlds.All)
            {
                GameObject world = World(lotWorld);
                Renderer ink = world.transform.Find(lotWorld.Backdrop + "/Outline").GetComponent<Renderer>();
                CollectionAssert.AreEquivalent(new[] { ink }, world.GetComponent<WorldSet>().Ink, lotWorld.Tag);
                Assert.IsTrue(ink.enabled, lotWorld.Tag + ": the prefab is saved at the best step");
                backdropInk = backdropInk != null ? backdropInk : ink;
            }

            Assert.AreEqual(1, quality.DetailVeils.Length, "the park card's veil");
            Assert.IsNotNull(quality.DetailVeils[0], "the park card's veil");
            Assert.IsTrue(quality.DetailVeils[0].enabled, "the veil is saved at the best step");
            Assert.IsTrue(backdropInk.enabled, "the scene is saved at the best step");
            Assert.AreEqual(ProjectSetup.Msaa, ((UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)
                UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline).msaaSampleCount, "multisampling is not a step");
            Assert.IsTrue(PlayerSettings.enableFrameTimingStats, "every build reads the GPU's time");
        }

        private static readonly string[] WorldTags = System.Array.ConvertAll(LotWorlds.All, w => w.Tag);

        [Test]
        public void TheApronIsTheDirtFramingTheSlabOverItsBorder([ValueSource(nameof(WorldTags))] string tag)
        {
            LotWorld world = System.Array.Find(LotWorlds.All, w => w.Tag == tag);
            var ground = AssetDatabase.LoadAssetAtPath<Mesh>(StageModels.Find(world.Ground).BodyPath);
            Mesh apron = StageScene.Apron(ground, world);
            try
            {
                Color32 dirt = world.Dirt;
                foreach (Color32 color in apron.colors32)
                {
                    Assert.AreEqual((dirt.r, dirt.g, dirt.b), (color.r, color.g, color.b));
                }

                Assert.AreEqual(StageScene.ApronHeight, apron.bounds.max.y, 1e-5f, "over the slab's border");
                Assert.LessOrEqual(apron.bounds.min.z, ground.bounds.min.z + 1e-4f, "reaches the slab's back edge on the sides");
                Assert.AreEqual(16, apron.vertexCount, "a frame of four pieces (IR.4e: one behind, under the far hills), no sheet under the slab");
                Assert.AreEqual(StageScene.FarGroundEnd, apron.bounds.min.z, 1e-4f, "the far ground ends under the hills");
            }
            finally
            {
                Object.DestroyImmediate(apron);
            }
        }

        [Test]
        public void TheFullClockLoadIsReadOnlyWhenValid()
        {
            Assert.AreEqual(0, GpuLoad.ReadPasses(null));
            Assert.AreEqual(0, GpuLoad.ReadPasses(new[] { GpuLoad.Argument }), "no value");
            Assert.AreEqual(0, GpuLoad.ReadPasses(new[] { GpuLoad.Argument, "0" }));
            Assert.AreEqual(0, GpuLoad.ReadPasses(new[] { GpuLoad.Argument, "33" }), "over the most passes");
            Assert.AreEqual(0, GpuLoad.ReadPasses(new[] { GpuLoad.Argument, "-4" }));
            Assert.AreEqual(0, GpuLoad.ReadPasses(new[] { GpuLoad.Argument, "4.5" }));
            Assert.AreEqual(0, GpuLoad.ReadPasses(new[] { "-irgpuload", "4" }), "case matters, like the other arguments");
            Assert.AreEqual(1, GpuLoad.ReadPasses(new[] { GpuLoad.Argument, "1" }), "1: only the cap lifted");
            Assert.AreEqual(16, GpuLoad.ReadPasses(new[] { "-irQuality", "min", GpuLoad.Argument, "16" }));
        }

        [Test]
        public void TheGatesRenderArgumentsAreReadOnlyWhenValid()
        {
            var pipeline = ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>();
            try
            {
                pipeline.msaaSampleCount = 4;
                pipeline.renderScale = 1f;
                GameBoot.ApplyRenderArguments(new[] { GameBoot.MsaaArgument, "3", GameBoot.RenderScaleArgument, "2" }, pipeline);
                Assert.AreEqual(4, pipeline.msaaSampleCount, "3 samples is not a setting");
                Assert.AreEqual(1f, pipeline.renderScale, "a scale over 1 is ignored");
                GameBoot.ApplyRenderArguments(new[] { GameBoot.MsaaArgument, "2", GameBoot.RenderScaleArgument, "0.85" }, pipeline);
                Assert.AreEqual(2, pipeline.msaaSampleCount);
                Assert.AreEqual(0.85f, pipeline.renderScale, 1e-4f);
                Assert.AreEqual("no pipeline", GameBoot.ApplyRenderArguments(new string[0], null));
            }
            finally
            {
                Object.DestroyImmediate(pipeline);
            }
        }

        [Test]
        public void OutputPathsMustBeAbsoluteAndOutsideTheProject()
        {
            Assert.Throws<System.ArgumentException>(() => AndroidSetup.ReadApkPath(new[] { AndroidSetup.ApkArgument, "build/game.apk" }));
            Assert.Throws<System.ArgumentException>(() => AndroidSetup.ReadApkPath(new[] { AndroidSetup.ApkArgument,
                System.IO.Path.GetFullPath("Library/game.apk") }));
            Assert.Throws<System.ArgumentException>(() => AndroidSetup.ReadApkPath(new[] { AndroidSetup.ApkArgument, @"C:\temp\game.exe" }));
            Assert.AreEqual(AndroidSetup.DefaultApkPath, AndroidSetup.ReadApkPath(new string[0]));
            Assert.Throws<System.ArgumentException>(() => StageShots.ReadFolder(new[] { StageShots.FolderArgument, "shots" }));
            Assert.Throws<System.ArgumentException>(() => StageShots.ReadFolder(new[] { StageShots.FolderArgument,
                System.IO.Path.GetFullPath("Assets") }));
        }
    }
}
