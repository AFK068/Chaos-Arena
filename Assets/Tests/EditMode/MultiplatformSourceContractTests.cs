using System.IO;
using NUnit.Framework;

namespace ChaosArena.Platform.Tests
{
    public sealed class MultiplatformSourceContractTests
    {
        private static readonly string ProjectRoot = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, ".."));

        [TestCase("Assets/Scripts/Management/GameManager.cs")]
        [TestCase("Assets/Scripts/Management/FirstRoomTutorial.cs")]
        [TestCase("Assets/Scripts/UI/GameOverUI.cs")]
        [TestCase("Assets/Scripts/UI/MainMenuUI.cs")]
        [TestCase("Assets/Scripts/UI/MobileControlsController.cs")]
        [TestCase("Assets/Scripts/UI/MobileHandToggleUI.cs")]
        [TestCase("Assets/Scripts/UI/PauseMenu.cs")]
        public void GameplayAndUiDoNotReferenceYandexAdapters(string relativePath)
        {
            var source = File.ReadAllText(Path.Combine(ProjectRoot, relativePath));
            StringAssert.DoesNotContain("YandexPlatformService", source);
            StringAssert.DoesNotContain("YandexAdsService", source);
            StringAssert.Contains("GamePlatform", source);
        }

        [Test]
        public void CrazyGamesCanonicalArtifactVersionRemainsUnpatched()
        {
            var source = File.ReadAllText(Path.Combine(ProjectRoot, "Assets/CrazySDK/Scripts/CrazySDK.cs"));
            StringAssert.Contains("public const string Version = \"5.31.0\";", source);
        }

        [Test]
        public void PlaygamaNetworkProfileUsesNeutralNameAndDisablesRewardedPreloadAndAnalytics()
        {
            var config = File.ReadAllText(Path.Combine(
                ProjectRoot,
                "Assets/WebGLTemplates/Bridge/playgama-bridge-config.json"));
            var adapter = File.ReadAllText(Path.Combine(
                ProjectRoot,
                "Assets/Scripts/PlatformAdapters/PlaygamaPlatformService.cs"));
            StringAssert.Contains("\"preloadOnStart\": false", config);
            StringAssert.Contains("\"sendAnalyticsEvents\": false", config);
            StringAssert.Contains("ProfileId => \"playgama\"", adapter);
            StringAssert.DoesNotContain("portal-only", adapter.ToLowerInvariant());
        }

        [Test]
        public void BuildProfilesKeepAdaptersMutuallyExclusive()
        {
            var source = File.ReadAllText(Path.Combine(
                ProjectRoot,
                "Assets/Editor/Multiplatform/ChaosMultiplatformBuild.cs"));
            StringAssert.Contains("CHAOS_PLATFORM_FOREIGN", source);
            StringAssert.Contains("CHAOS_PLATFORM_NEUTRAL", source);
            StringAssert.Contains("CHAOS_PLATFORM_CRAZYGAMES", source);
            StringAssert.Contains("CHAOS_PLATFORM_PLAYGAMA", source);
            StringAssert.Contains("CHAOS_PLATFORM_GAMEPIX", source);
            StringAssert.Contains("CHAOS_PLATFORM_GAMEMONETIZE", source);
        }

        [Test]
        public void DecompressionFallbackIsEnabledOnlyForPlaygama()
        {
            var source = File.ReadAllText(Path.Combine(
                ProjectRoot,
                "Assets/Editor/Multiplatform/ChaosMultiplatformBuild.cs"));

            StringAssert.Contains("ConfigureCommonReleaseSettings(profile);", source);
            StringAssert.Contains(
                "string.Equals(profile, \"playgama\", StringComparison.Ordinal)",
                source);
            StringAssert.DoesNotContain("PlayerSettings.WebGL.decompressionFallback = true;", source);
        }

        [Test]
        public void GameMonetizeUsesSharedSystemLanguagePolicy()
        {
            var source = File.ReadAllText(Path.Combine(
                ProjectRoot,
                "Assets/GameMonetizeV5/Demo Scene/Script/GameMonetizePlatformService.cs"));

            StringAssert.Contains(
                "LocalizationLanguagePolicy.FromSystemLanguage(Application.systemLanguage)",
                source);
            StringAssert.DoesNotContain(
                "CompleteInitialization(LocalizationLanguagePolicy.English)",
                source);
        }

        [Test]
        public void NeutralTemplateIsResponsiveAndUsedByNonPortalProfiles()
        {
            var template = File.ReadAllText(Path.Combine(
                ProjectRoot,
                "Assets/WebGLTemplates/ChaosNeutral/index.html"));
            var build = File.ReadAllText(Path.Combine(
                ProjectRoot,
                "Assets/Editor/Multiplatform/ChaosMultiplatformBuild.cs"));

            StringAssert.Contains("width=device-width", template);
            StringAssert.Contains("width: 100vw", template);
            StringAssert.Contains("height: 100dvh", template);
            StringAssert.DoesNotContain("width: 960px", template);
            StringAssert.DoesNotContain("height: 600px", template);
            Assert.That(
                build.Split(new[] { "PROJECT:ChaosNeutral" }, System.StringSplitOptions.None).Length - 1,
                Is.GreaterThanOrEqualTo(4));
        }
    }
}
