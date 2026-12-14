using System;
using System.IO;
using JungleDegree.IdleRecycling.Editor;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>IR.9: what the store bundle accepts from outside the repository (the ad IDs file, the output path).</summary>
    public sealed class StoreBuildTests
    {
        // Made-up numbers in AdMob's format: no real account.
        private const string AppId = "ca-app-pub-1111111111111111~2222222222";
        private const string Unit = "ca-app-pub-1111111111111111/3333333333";

        [Test]
        public void AGoodFileGivesBothIds()
        {
            AdIds ids = AdIds.Parse(Json(AppId, Unit));
            Assert.AreEqual(AppId, ids.AppId);
            Assert.AreEqual(Unit, ids.RewardedUnitId);
        }

        [TestCase("")]
        [TestCase("not json")]
        [TestCase("{}")]
        public void AFileWithoutIdsIsRefused(string json)
        {
            Assert.Throws<InvalidDataException>(() => AdIds.Parse(json));
        }

        [TestCase(Unit, Unit, TestName = "A unit in the app ID's place is refused")]
        [TestCase(AppId, AppId, TestName = "An app ID in the unit's place is refused")]
        [TestCase(AppId, "ca-app-pub-4444444444444444/3333333333", TestName = "Two AdMob accounts are refused")]
        [TestCase("ca-app-pub-3940256099942544~3347511713", "ca-app-pub-3940256099942544/5224354917", TestName = "Google's samples are refused")]
        public void BadIdsAreRefused(string appId, string unit)
        {
            Assert.Throws<InvalidDataException>(() => AdIds.Parse(Json(appId, unit)));
        }

        [Test]
        public void TheBundleGoesToAnAabOutsideTheProject()
        {
            const string path = @"C:\temp\idlerecycling\JunkToPark.aab";
            Assert.AreEqual(path, Output(path));
            Assert.Throws<ArgumentException>(() => Output(@"C:\temp\idlerecycling\JunkToPark.apk"));
            Assert.Throws<ArgumentException>(() => Output(Path.GetFullPath("JunkToPark.aab")));
            Assert.Throws<ArgumentException>(() => AndroidSetup.ReadOutputPath(Array.Empty<string>(), StoreBuild.AabArgument, ".aab", null));
        }

        private static string Output(string path)
        {
            return AndroidSetup.ReadOutputPath(new[] { StoreBuild.AabArgument, path }, StoreBuild.AabArgument, ".aab", null);
        }

        private static string Json(string appId, string unit)
        {
            return "{\"appId\":\"" + appId + "\",\"rewardedUnitId\":\"" + unit + "\"}";
        }
    }
}
