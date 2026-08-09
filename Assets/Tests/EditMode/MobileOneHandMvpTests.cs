using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ChaosArena.Platform;
using NUnit.Framework;

namespace ChaosArena.Platform.Tests
{
    public sealed class MobileOneHandMvpTests
    {
        private static readonly Regex MetaGuidPattern = new(@"^guid: [0-9a-f]{32}$", RegexOptions.Compiled);

        [Test]
        public void AssetMetaFiles_ContainLowercase32CharacterGuids()
        {
            foreach (var metaPath in Directory.EnumerateFiles(Path.GetFullPath("Assets"), "*.meta", SearchOption.AllDirectories))
            {
                var hasValidGuid = false;
                foreach (var line in File.ReadLines(metaPath))
                {
                    if (!line.StartsWith("guid:"))
                        continue;

                    hasValidGuid = MetaGuidPattern.IsMatch(line);
                    break;
                }

                Assert.That(hasValidGuid, Is.True, metaPath);
            }
        }

        [Test]
        public void AutoAimHysteresis_OnlySwitchesForMateriallyCloserTarget()
        {
            Assert.That(MobileControlMath.ShouldSwitchAutoAimTarget(100f, 80f), Is.False);
            Assert.That(MobileControlMath.ShouldSwitchAutoAimTarget(100f, 70f), Is.True);
            Assert.That(MobileControlMath.ShouldSwitchAutoAimTarget(-1f, 100f), Is.True);
        }

        [Test]
        public void ResolveDashDirection_PrefersLiveDirectionThenRecentDirection()
        {
            var live = MobileControlMath.ResolveDashDirection(0f, 0.8f, 1f, 0f, 10f, 10.1f);
            var recent = MobileControlMath.ResolveDashDirection(0f, 0f, 1f, 0f, 10f, 10.4f);
            var stale = MobileControlMath.ResolveDashDirection(0f, 0f, 1f, 0f, 10f, 10.46f);
            var oneThumbRecent = MobileControlMath.ResolveOneThumbDashDirection(
                0f, 0f, 1f, 0f, 10f, 11.4f);
            var staleOneThumb = MobileControlMath.ResolveOneThumbDashDirection(
                0f, 0f, 1f, 0f, 10f, 11.6f);

            Assert.That(live.Y, Is.GreaterThan(0f));
            Assert.That(recent.X, Is.EqualTo(1f));
            Assert.That(stale.X, Is.EqualTo(0f));
            Assert.That(stale.Y, Is.EqualTo(0f));
            Assert.That(oneThumbRecent.X, Is.EqualTo(1f));
            Assert.That(staleOneThumb.X, Is.EqualTo(0f));
            Assert.That(staleOneThumb.Y, Is.EqualTo(0f));
        }

        [Test]
        public void HandPreference_DefaultsRightPersistsToggleAndMirrorsPlacement()
        {
            var store = new FakeHandStore();
            Assert.That(MobileHandPreference.Load(store), Is.EqualTo(MobileHand.Right));
            Assert.That(MobileHandPreference.Toggle(store), Is.EqualTo(MobileHand.Left));
            Assert.That(MobileHandPreference.Load(store), Is.EqualTo(MobileHand.Left));

            var left = MobileControlMath.GetHandPlacement(MobileHand.Left);
            var right = MobileControlMath.GetHandPlacement(MobileHand.Right);
            Assert.That(left.AnchorX, Is.EqualTo(0f));
            Assert.That(right.AnchorX, Is.EqualTo(1f));
            Assert.That(left.HorizontalSign, Is.EqualTo(-right.HorizontalSign));
        }

        [Test]
        public void OneHandLayout_PutsStickOppositeTheActionStackWithClearVerticalSeparation()
        {
            const float bottomPadding = 56f;
            const float actionHeight = 136f;
            const float gap = 18f;
            var interactOffsetY = MobileControlMath.GetStackedControlOffsetY(bottomPadding, actionHeight, gap);

            foreach (var hand in new[] { MobileHand.Left, MobileHand.Right })
            {
                var stick = MobileControlMath.GetHandPlacement(hand);
                var actions = MobileControlMath.GetHandPlacement(MobileControlMath.GetOppositeHand(hand));

                Assert.That(stick.AnchorX, Is.Not.EqualTo(actions.AnchorX));
                Assert.That(stick.HorizontalSign, Is.EqualTo(-actions.HorizontalSign));
            }

            Assert.That(interactOffsetY, Is.EqualTo(210f));
            Assert.That(interactOffsetY, Is.EqualTo(bottomPadding + actionHeight + gap));
            Assert.That(interactOffsetY - (bottomPadding + actionHeight), Is.EqualTo(gap));
        }

        [Test]
        public void CompactPauseKeepsAFullTouchTargetAtLeftMiddleWithoutUiOverlap()
        {
            const float visualSize = 96f;
            const float minimumTarget = 136f;
            var padding = MobileControlMath.GetRaycastPaddingForMinimumTarget(visualSize, minimumTarget);
            var pausePlacement = MobileControlMath.GetLeftMiddlePlacement(28f);
            var pause = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                pausePlacement.AnchorX, pausePlacement.AnchorY, 0f, 0.5f,
                pausePlacement.PositionX, pausePlacement.PositionY, visualSize, visualSize);
            var minimapInitial = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                1f, 1f, 0.5f, 0.5f, -80f, -80f, 100f, 100f);
            var minimapMaximum = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                1f, 1f, 0.5f, 0.5f, -80f, -80f, 312f, 312f);
            var hearts = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                0f, 1f, 0.5f, 0.5f, 178f, -48f, 300f, 60f);
            var dashHud = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                0f, 1f, 0.5f, 0.5f, 105f, -100f, 150f, 36f);
            var tutorial = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                0.5f, 0.5f, 0.5f, 0.5f, 0f, 0f, 640f, 240f);
            var notification = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                0.5f, 1f, 0.5f, 1f, 0f, -160f, 640f, 96f);

            Assert.That(padding, Is.EqualTo(20f));
            Assert.That(visualSize + padding * 2f, Is.EqualTo(minimumTarget));
            Assert.That(pausePlacement.AnchorX, Is.EqualTo(0f));
            Assert.That(pausePlacement.AnchorY, Is.EqualTo(0.5f));
            Assert.That(pausePlacement.PositionX, Is.EqualTo(28f));
            Assert.That(pausePlacement.PositionY, Is.EqualTo(0f));
            Assert.That(pause.Overlaps(minimapInitial), Is.False);
            Assert.That(pause.Overlaps(minimapMaximum), Is.False);
            Assert.That(pause.Overlaps(hearts), Is.False);
            Assert.That(pause.Overlaps(dashHud), Is.False);
            foreach (var hand in new[] { MobileHand.Left, MobileHand.Right })
            {
                var stickSide = MobileControlMath.GetHandPlacement(hand);
                var actionSide = MobileControlMath.GetHandPlacement(MobileControlMath.GetOppositeHand(hand));
                var stick = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                    stickSide.AnchorX, 0f, stickSide.AnchorX, 0f,
                    stickSide.HorizontalSign * 28f, 56f, 260f, 260f);
                var actionStack = MobileControlMath.GetAnchoredRect(1920f, 1080f,
                    actionSide.AnchorX, 0f, actionSide.AnchorX, 0f,
                    actionSide.HorizontalSign * 28f, 210f, 250f, 136f);

                Assert.That(pause.Overlaps(stick), Is.False, $"{hand} stick");
                Assert.That(pause.Overlaps(actionStack), Is.False, $"{hand} action stack");
            }
            Assert.That(pause.Overlaps(tutorial), Is.False);
            Assert.That(pause.Overlaps(notification), Is.False);
        }

        [Test]
        public void SettingsPrefab_KeepsFiveRowsInOrderAndFitsItsColumn()
        {
            var settings = ReadProjectFile("Assets/Prefabs/PlayerUI/SettingsPanel.prefab");
            var handToggle = ReadProjectFile("Assets/Scripts/UI/MobileHandToggleUI.cs");
            const string orderedChildren = "  - {fileID: 6095494928547068502}\n"
                + "  - {fileID: 8034596491268424633}\n"
                + "  - {fileID: 5637513938353309080}\n"
                + "  - {fileID: 911000000000000002}\n"
                + "  - {fileID: 4172196386572862852}";

            Assert.That(settings, Does.Contain(orderedChildren));
            Assert.That(settings, Does.Contain("m_Name: Hand"));
            Assert.That(settings, Does.Contain("m_SizeDelta: {x: 500, y: 580}"));
            Assert.That(settings, Does.Contain("Assembly-CSharp::MobileHandToggleUI"));
            Assert.That(5f * 100f + 4f * 20f, Is.EqualTo(580f));
            Assert.That(handToggle, Does.Contain("MobileHandPreference.Toggle(_store)"));
            Assert.That(handToggle, Does.Contain("PlayerPrefs.Save()"));
            Assert.That(handToggle, Does.Contain("gameObject.SetActive(false)"));
        }

        [Test]
        public void OneHandMobileLocalization_IsCompleteAndTutorialDescribesAutoAim()
        {
            foreach (var language in new[] { "en", "ru", "tr" })
            {
                Assert.That(LocalizationCatalog.Get(LocalizationCatalog.MobileHandLeft, language), Is.Not.Empty);
                Assert.That(LocalizationCatalog.Get(LocalizationCatalog.MobileHandRight, language), Is.Not.Empty);
                Assert.That(LocalizationCatalog.Get(LocalizationCatalog.TutorialMobile, language), Is.Not.Empty);
            }

            Assert.That(LocalizationCatalog.Get(LocalizationCatalog.TutorialMobile, "en"), Does.Contain("AUTO AIM"));
            Assert.That(LocalizationCatalog.Get(LocalizationCatalog.TutorialMobile, "tr"), Does.Contain("OTOMATİK NİŞAN"));
            Assert.That(FirstRoomTutorialGate.ShouldShow(1, 0, false), Is.True);
            Assert.That(FirstRoomTutorialGate.ShouldShow(1, 0, true), Is.False);
        }

        [Test]
        public void RuntimeContracts_KeepDesktopInputAndUseOneHandAutoAimPath()
        {
            var overlay = ReadProjectFile("Assets/Scripts/UI/MobileControlsController.cs");
            var shoot = ReadProjectFile("Assets/Scripts/Player/PlayerShoot.cs");
            var movement = ReadProjectFile("Assets/Scripts/Player/PlayerMovement.cs");
            var autoAim = ReadProjectFile("Assets/Scripts/UI/MobileAutoAimController.cs");
            var health = ReadProjectFile("Assets/Scripts/PathFinder/EnemyHealth.cs");
            var gameplayScene = ReadProjectFile("Assets/Scenes/Gameplay.unity");

            Assert.That(overlay, Does.Not.Contain("AimAndFireStick"));
            Assert.That(overlay, Does.Contain("DesktopPauseControl"));
            Assert.That(overlay, Does.Contain("CreateOverlay(isTouchDevice)"));
            Assert.That(overlay, Does.Not.Contain("if (!isTouchDevice || _overlay != null)"));
            Assert.That(overlay, Does.Contain("TryMobileDash"));
            Assert.That(overlay, Does.Contain("PlaceLeftMiddle(_pauseButtonRect"));
            Assert.That(overlay, Does.Contain("private const float PauseButtonSize = 96f"));
            Assert.That(overlay, Does.Not.Contain("HandSelector"));
            Assert.That(overlay, Does.Not.Contain("_handButtonRect"));
            Assert.That(overlay, Does.Contain("interactionHand"));
            Assert.That(overlay, Does.Contain("Image.Type.Sliced"));
            Assert.That(overlay, Does.Contain("text.margin"));
            Assert.That(overlay, Does.Contain("TextOverflowModes.Ellipsis"));
            Assert.That(overlay, Does.Contain("raycastPadding"));
            Assert.That(overlay, Does.Contain("new Color(1f, 1f, 1f, 0.74f)"));
            Assert.That(overlay, Does.Not.Contain("\"II\""));
            Assert.That(overlay, Does.Contain("[SerializeField] private Sprite pauseGlyph;"));
            Assert.That(overlay, Does.Contain("glyphImage.sprite = pauseGlyph"));
            Assert.That(overlay, Does.Contain("glyphImage.preserveAspect = true"));
            Assert.That(overlay, Does.Contain("glyphImage.raycastTarget = false"));
            Assert.That(overlay, Does.Contain("glyphRect.offsetMin = Vector2.one * 22f"));
            Assert.That(gameplayScene, Does.Contain(
                "buttonFrame: {fileID: 649223268058989734, guid: 3b0abc9aa0ff44d56a117eb089344871, type: 3}"));
            Assert.That(gameplayScene, Does.Contain(
                "pauseGlyph: {fileID: 21300000, guid: a4b7f7c8d99b4915ae6f21c4a2b55ef4, type: 3}"));
            Assert.That(overlay, Does.Contain("SetGameplayActive(visible)"));
            Assert.That(overlay, Does.Contain("if (!isOpen)"));
            Assert.That(overlay, Does.Contain("_hand = MobileHandPreference.Load"));
            Assert.That(overlay, Does.Contain("ApplyHandLayout();"));
            Assert.That(shoot, Does.Contain("manualShootDir"));
            Assert.That(shoot, Does.Contain("mobileAutoAimDir"));
            Assert.That(movement, Does.Contain("ResolveOneThumbDashDirection"));
            Assert.That(movement, Does.Contain("if (_isDashing || _currentCharges <= 0 || direction.sqrMagnitude < 0.01f) return;"));
            Assert.That(autoAim, Does.Contain("LayerMask.GetMask(\"Walls\")"));
            Assert.That(autoAim, Does.Contain("SetMobileAutoAimDirection(Vector2.zero)"));
            Assert.That(health, Does.Contain("ActiveEnemyRegistry"));
            Assert.That(health, Does.Contain("IsAlive"));
        }

        private static string ReadProjectFile(string path) => File.ReadAllText(Path.GetFullPath(path));

        private sealed class FakeHandStore : IMobileHandPreferenceStore
        {
            private readonly Dictionary<string, string> _values = new();

            public string GetString(string key, string defaultValue) =>
                _values.TryGetValue(key, out var value) ? value : defaultValue;

            public void SetString(string key, string value) => _values[key] = value;
        }
    }
}
