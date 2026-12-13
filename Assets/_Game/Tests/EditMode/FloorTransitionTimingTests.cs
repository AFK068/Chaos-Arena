using System.IO;
using ChaosArena.Shared;
using NUnit.Framework;

namespace ChaosArena.Tests
{
    public sealed class FloorTransitionTimingTests
    {
        private const string TransitionPath = "Assets/_Game/Scripts/UI/FloorTransitionFX.cs";
        private const string GameplayScenePath = "Assets/_Game/Scenes/Gameplay.unity";

        [TestCase(844f)]
        [TestCase(1366f)]
        [TestCase(1920f)]
        [TestCase(2560f)]
        public void CentralRunDuration_IsIndependentOfCanvasWidth(float canvasWidth)
        {
            float endpoint = FloorTransitionTiming.GetCentralTravelEndpoint(
                canvasWidth * 0.5f,
                FloorTransitionTiming.DefaultTravelWidthFraction);
            float startX = -endpoint;
            float endX = endpoint;

            Assert.That(FloorTransitionTiming.ClampRunDuration(FloorTransitionTiming.DefaultRunDuration),
                Is.EqualTo(FloorTransitionTiming.DefaultRunDuration));
            Assert.That(FloorTransitionTiming.GetCenterHoldPosition(
                startX,
                endX,
                FloorTransitionTiming.DefaultRunDuration,
                FloorTransitionTiming.DefaultRunDuration,
                FloorTransitionTiming.DefaultLabelHoldDuration),
                Is.EqualTo(endX).Within(0.0001f));
        }

        [TestCase(844f)]
        [TestCase(1366f)]
        [TestCase(1920f)]
        [TestCase(2560f)]
        public void CentralTravel_CoversFiftySixPercentOfCanvasWidth(float canvasWidth)
        {
            float endpoint = FloorTransitionTiming.GetCentralTravelEndpoint(
                canvasWidth * 0.5f,
                FloorTransitionTiming.DefaultTravelWidthFraction);

            Assert.That(endpoint, Is.EqualTo(canvasWidth * 0.28f).Within(0.0001f));
            Assert.That(endpoint * 2f, Is.EqualTo(canvasWidth * 0.56f).Within(0.0001f));
        }

        [Test]
        public void CenterHoldPosition_ApproachesHoldsThenExitsSmoothly()
        {
            const float startX = -236.32f;
            const float endX = 236.32f;
            const float approachDuration = 0.5f;
            const float holdDuration = FloorTransitionTiming.DefaultLabelHoldDuration;
            const float totalDuration = FloorTransitionTiming.DefaultRunDuration;

            Assert.That(FloorTransitionTiming.GetCenterHoldPosition(
                startX, endX, 0f, totalDuration, holdDuration), Is.EqualTo(startX).Within(0.0001f));
            Assert.That(FloorTransitionTiming.GetCenterHoldPosition(
                startX, endX, approachDuration, totalDuration, holdDuration), Is.Zero.Within(0.0001f));
            Assert.That(FloorTransitionTiming.GetCenterHoldPosition(
                startX, endX, approachDuration + holdDuration, totalDuration, holdDuration), Is.Zero.Within(0.0001f));
            Assert.That(FloorTransitionTiming.GetCenterHoldPosition(
                startX, endX, totalDuration, totalDuration, holdDuration), Is.EqualTo(endX).Within(0.0001f));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void RunDuration_ClampsInvalidValues(float requestedDuration)
        {
            Assert.That(FloorTransitionTiming.ClampRunDuration(requestedDuration),
                Is.EqualTo(FloorTransitionTiming.MinimumRunDuration));
            Assert.That(FloorTransitionTiming.GetCenterHoldPosition(-1f, 1f, 100f, requestedDuration, 0f),
                Is.EqualTo(1f));
        }

        [Test]
        public void Timing_UsesOnePointFourSecondRunAndPointThreeSecondTotalFade()
        {
            const float fadeDuration = 0.15f;

            Assert.That(FloorTransitionTiming.DefaultRunDuration, Is.EqualTo(1.4f));
            Assert.That(FloorTransitionTiming.DefaultLabelHoldDuration, Is.EqualTo(0.4f));
            Assert.That((FloorTransitionTiming.DefaultRunDuration - FloorTransitionTiming.DefaultLabelHoldDuration) * 0.5f,
                Is.EqualTo(0.5f));
            Assert.That(fadeDuration * 2f, Is.EqualTo(0.3f));
        }

        [Test]
        public void Transition_SourceInvokesMidpointOnceBeforeRunAndUsesScaledDeltaTime()
        {
            var source = File.ReadAllText(TransitionPath);
            const string midpointInvocation = "onMidpoint?.Invoke();";

            Assert.That(CountOccurrences(source, midpointInvocation), Is.EqualTo(1));
            Assert.That(source.IndexOf(midpointInvocation), Is.LessThan(source.IndexOf("GetCentralTravelEndpoint")));
            Assert.That(source, Does.Contain("Time.deltaTime"));
            Assert.That(source, Does.Not.Contain("Time.unscaledDeltaTime"));
            Assert.That(source, Does.Not.Contain("moveSpeed * Time.deltaTime"));
            Assert.That(source, Does.Contain("MessageOverlay.CreateCanvas(gameObject, 200)"));
            Assert.That(source, Does.Contain("GetCenterHoldPosition"));
            Assert.That(source, Does.Contain("new Vector2(520f, 96f)"));
        }

        [Test]
        public void GameplayScene_SerializesNewTimingValues()
        {
            var scene = File.ReadAllText(GameplayScenePath);

            Assert.That(scene, Does.Contain("runDuration: 1.4"));
            Assert.That(scene, Does.Contain("travelWidthFraction: 0.56"));
            Assert.That(scene, Does.Contain("labelHoldDuration: 0.4"));
            Assert.That(scene, Does.Contain("fadeDuration: 0.15"));
            Assert.That(scene, Does.Not.Contain("legacyMoveSpeed:"));
            Assert.That(scene, Does.Contain("spacing: 334"));
            Assert.That(scene, Does.Contain("fontSize: 52"));
        }

        private static int CountOccurrences(string text, string value)
        {
            int count = 0;
            int index = 0;
            while ((index = text.IndexOf(value, index, System.StringComparison.Ordinal)) >= 0)
            {
                count++;
                index += value.Length;
            }

            return count;
        }
    }
}
