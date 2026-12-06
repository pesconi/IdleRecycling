using System.Collections.Generic;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.IdleRecycling.Editor;
using JungleDegree.StudioCast;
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
            foreach (StageScene.Placement placement in StageScene.Lot)
            {
                Transform piece = lot.Find(placement.Model);
                Assert.IsNotNull(piece, placement.Model);
                triangles += Triangles(piece, placement.Model);
            }

            Assert.IsNotNull(lot.Find("Shadows"), "shadows");
            Assert.IsNotNull(lot.Find("Apron"), "apron");

            LineGame game = Object.FindAnyObjectByType<LineGame>();
            Assert.IsNotNull(game, "game");
            Assert.IsNull(game.Validate());

            // Every machine in its four models (one shown), each with its ink and its own shadow; the heaviest ones count.
            Transform machines = lot.Find("Machines");
            foreach (string[] models in StageModels.MachineModels)
            {
                int heaviest = 0;
                for (int tier = 0; tier < models.Length; tier++)
                {
                    Transform model = machines.Find(models[tier]);
                    Assert.IsNotNull(model, models[tier]);
                    Assert.AreEqual(tier == 0, model.gameObject.activeSelf, models[tier] + " shown");
                    Assert.IsNotNull(model.Find("Shadow"), models[tier] + " shadow");
                    heaviest = Mathf.Max(heaviest, Triangles(model, models[tier]));
                }

                triangles += heaviest;
            }

            Transform villain = lot.Find("Montao");
            int heaviestMood = 0;
            foreach (string mood in StageModels.VillainModels)
            {
                Transform model = villain.Find(mood);
                Assert.IsNotNull(model, mood);
                heaviestMood = Mathf.Max(heaviestMood, Triangles(model, mood));
            }

            triangles += heaviestMood;
            Assert.LessOrEqual(triangles, StageModels.StageBudget, "bodies on the heaviest screen");

            HelperCrew crew = Object.FindAnyObjectByType<HelperCrew>();
            Assert.AreEqual(new LineTuning().MaxHelpers, crew.Most, "a stage per head count");
            BibopziStage[] stages = crew.GetComponentsInChildren<BibopziStage>(true);
            Assert.AreEqual(crew.Most, stages.Length);
            foreach (BibopziStage stage in stages)
            {
                Assert.IsNull(stage.Validate(), stage.name);
                Assert.AreEqual("Crew " + stage.FigureCount, stage.name);
                Assert.IsFalse(stage.gameObject.activeSelf, "only the empty crew is on before the game starts");
            }

            Canvas hud = Object.FindAnyObjectByType<Canvas>();
            Assert.IsNotNull(hud, "hud");
            Assert.AreEqual(StageHud.UpgradeNames.Length + 2, hud.GetComponentsInChildren<Button>(true).Length,
                "four upgrades, the park's button and the next terrain's");
            Assert.AreEqual(1, Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include).Length, "one listener");
        }

        private static int Triangles(Transform piece, string model)
        {
            Mesh mesh = piece.GetComponent<MeshFilter>().sharedMesh;
            Assert.IsNotNull(mesh, model + " mesh");
            Assert.AreEqual(StageModels.Find(model).Outline > 0f, piece.Find("Outline") != null, model + " outline");
            return (int)mesh.GetIndexCount(0) / 3;
        }

        [Test]
        public void TheHudFitsTheFourPortraitShapesInEveryPose()
        {
            var problems = new List<string>();
            using (var stage = new StageShots.Stage())
            {
                foreach (StageShots.Pose pose in StageShots.Poses)
                {
                    stage.Show(pose);
                    for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                    {
                        RenderTexture target = stage.Draw(ScreenFit.Width, ScreenFit.Heights[shape]);
                        string where = pose.Name + ", " + ScreenFit.ShapeNames[shape];
                        ScreenFit.CheckButtons(stage.CanvasRect, where, problems);
                        ScreenFit.CheckGrid(stage.CanvasRect, where, problems);
                        ScreenFit.CheckTexts(stage.CanvasRect, where, problems);
                        stage.Release(target);
                    }
                }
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
        public void ATallerPhoneSendsMostOfItsExtraViewUnderTheHud()
        {
            const float Fov = 22f, Pitch = 48f, Reference = 9f / 16f, Share = 0.25f;
            Assert.AreEqual(Pitch, PortraitFraming.PitchFor(Pitch, Fov, Reference, Reference, Share), 1e-4f);
            float tall = 1080f / 2520f;
            float extra = PortraitFraming.VerticalFov(Fov, tall) - PortraitFraming.VerticalFov(Fov, Reference);
            float topEdge = PortraitFraming.PitchFor(Pitch, Fov, Reference, tall, Share) - PortraitFraming.VerticalFov(Fov, tall) * 0.5f;
            float referenceTop = Pitch - PortraitFraming.VerticalFov(Fov, Reference) * 0.5f;
            Assert.AreEqual(referenceTop - Share * extra, topEdge, 1e-3f, "the top edge rises by its share only");
        }

        [Test]
        public void TheApronIsTheDirtFramingTheSlabOverItsBorder()
        {
            var ground = AssetDatabase.LoadAssetAtPath<Mesh>(StageModels.Find("ground_lot1").BodyPath);
            Mesh apron = StageScene.Apron(ground);
            try
            {
                Color32 dirt = StageLook.Dirt;
                foreach (Color32 color in apron.colors32)
                {
                    Assert.AreEqual((dirt.r, dirt.g, dirt.b), (color.r, color.g, color.b));
                }

                Assert.AreEqual(StageScene.ApronHeight, apron.bounds.max.y, 1e-5f, "over the slab's border");
                Assert.LessOrEqual(apron.bounds.min.z, ground.bounds.min.z + 1e-4f, "reaches the slab's back edge on the sides");
                Assert.AreEqual(12, apron.vertexCount, "a frame of three pieces, no sheet under the slab");
            }
            finally
            {
                Object.DestroyImmediate(apron);
            }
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
