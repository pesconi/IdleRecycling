using System.Collections.Generic;
using JungleDegree.IdleRecycling.Editor;
using JungleDegree.StudioCast;
using JungleDegree.StudioKit.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The stage scene of IR.3, as saved by <c>ProjectSetup.Configure</c> (run the configuration before the tests).</summary>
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
        public void TheSceneHoldsTheLotTheLineTheCastAndTheHud()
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
                Mesh mesh = piece.GetComponent<MeshFilter>().sharedMesh;
                Assert.IsNotNull(mesh, placement.Model + " mesh");
                triangles += (int)mesh.GetIndexCount(0) / 3;
                Assert.AreEqual(StageModels.Find(placement.Model).Outline > 0f, piece.Find("Outline") != null, placement.Model + " outline");
            }

            Assert.LessOrEqual(triangles, StageModels.StageBudget, "bodies on the stage");
            Assert.IsNotNull(lot.Find("Shadows"), "shadows");
            Assert.IsNotNull(lot.Find("Apron"), "apron");

            BibopziStage cast = Object.FindAnyObjectByType<BibopziStage>();
            Assert.IsNotNull(cast, "cast");
            Assert.IsNull(cast.Validate());
            Assert.AreEqual(1, cast.FigureCount);

            Canvas hud = Object.FindAnyObjectByType<Canvas>();
            Assert.IsNotNull(hud, "hud");
            Assert.AreEqual(StageHud.UpgradeNames.Length, hud.GetComponentsInChildren<Button>(true).Length, "upgrade buttons");
        }

        [Test]
        public void TheHudFitsTheFourPortraitShapes()
        {
            var problems = new List<string>();
            using (var stage = new StageShots.Stage())
            {
                for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                {
                    RenderTexture target = stage.Draw(ScreenFit.Width, ScreenFit.Heights[shape]);
                    string where = ScreenFit.ShapeNames[shape];
                    ScreenFit.CheckButtons(stage.CanvasRect, where, problems);
                    ScreenFit.CheckGrid(stage.CanvasRect, where, problems);
                    ScreenFit.CheckTexts(stage.CanvasRect, where, problems);
                    stage.Release(target);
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
