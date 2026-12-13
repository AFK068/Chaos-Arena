using ChaosArena.Shared;
using NUnit.Framework;

namespace ChaosArena.Tests
{
    public sealed class MobileControlMathTests
    {
        [Test]
        public void NormalizeStick_ClampsDiagonalBeyondUnitCircle()
        {
            var value = MobileControlMath.NormalizeStick(3f, 4f);

            Assert.That(value.X, Is.EqualTo(0.6f).Within(0.0001f));
            Assert.That(value.Y, Is.EqualTo(0.8f).Within(0.0001f));
        }

        [Test]
        public void NormalizeStick_UsesDeadZone()
        {
            var value = MobileControlMath.NormalizeStick(0.05f, 0.05f);

            Assert.That(value.X, Is.EqualTo(0f));
            Assert.That(value.Y, Is.EqualTo(0f));
        }

        [TestCase(130f, 130f, 130f, 130f)] // bottom-left pivot
        [TestCase(-130f, 130f, -130f, 130f)] // bottom-right pivot
        public void NormalizeStickLocalPoint_VisualCenterIsNeutralForEitherBottomPivot(
            float localX, float localY, float centerX, float centerY)
        {
            var value = MobileControlMath.NormalizeStickLocalPoint(localX, localY, centerX, centerY, 130f);

            Assert.That(value.X, Is.EqualTo(0f));
            Assert.That(value.Y, Is.EqualTo(0f));
        }

        [TestCase(130f, 0f, 130f)] // bottom-left pivot: visual bottom edge
        [TestCase(-130f, 0f, -130f)] // bottom-right pivot: visual bottom edge
        public void NormalizeStickLocalPoint_BottomEdgeIsFullDownForEitherBottomPivot(
            float localX, float localY, float centerX)
        {
            var value = MobileControlMath.NormalizeStickLocalPoint(localX, localY, centerX, 130f, 130f);

            Assert.That(value.X, Is.EqualTo(0f));
            Assert.That(value.Y, Is.EqualTo(-1f));
        }

        [Test]
        public void NormalizeStickLocalPoint_UsesCenteredHalfTravelAndClampsDiagonal()
        {
            var halfDown = MobileControlMath.NormalizeStickLocalPoint(130f, 65f, 130f, 130f, 130f);
            var diagonal = MobileControlMath.NormalizeStickLocalPoint(260f, 260f, 130f, 130f, 130f);

            Assert.That(halfDown.X, Is.EqualTo(0f));
            Assert.That(halfDown.Y, Is.EqualTo(-0.5f));
            Assert.That(diagonal.X, Is.EqualTo(0.70710677f).Within(0.0001f));
            Assert.That(diagonal.Y, Is.EqualTo(0.70710677f).Within(0.0001f));
        }

        [Test]
        public void NormalizeStickLocalPoint_RejectsZeroRadius()
        {
            var value = MobileControlMath.NormalizeStickLocalPoint(100f, 100f, 0f, 0f, 0f);

            Assert.That(value.X, Is.EqualTo(0f));
            Assert.That(value.Y, Is.EqualTo(0f));
        }

        [Test]
        public void ToAnchors_ConvertsNotchedLandscapeSafeArea()
        {
            var area = MobileControlMath.ToAnchors(44f, 0f, 2252f, 1080f, 2400f, 1080f);

            Assert.That(area.MinX, Is.EqualTo(44f / 2400f).Within(0.0001f));
            Assert.That(area.MinY, Is.EqualTo(0f));
            Assert.That(area.MaxX, Is.EqualTo(2296f / 2400f).Within(0.0001f));
            Assert.That(area.MaxY, Is.EqualTo(1f));
        }

        [TestCase(false, false, false)]
        [TestCase(true, false, true)]
        [TestCase(false, true, true)]
        [TestCase(true, true, true)]
        public void TouchControlsAreRestrictedToMobileAndHandheldDevices(bool mobile, bool handheld, bool expected)
        {
            Assert.That(MobileControlMath.IsTouchRuntime(mobile, handheld), Is.EqualTo(expected));
        }

        [Test]
        public void CanvasHeightWeight_KeepsCompactTargetsAndReservesSpaceOnWideScreens()
        {
            Assert.That(MobileControlMath.CanvasHeightWeight(844f, 390f), Is.EqualTo(0.5f));
            Assert.That(MobileControlMath.CanvasHeightWeight(3840f, 1080f), Is.EqualTo(1f));
            var scale = System.MathF.Sqrt(844f / 1920f * (390f / 1080f));

            Assert.That(scale, Is.EqualTo(0.398f).Within(0.002f));
            Assert.That(144f * scale, Is.GreaterThan(56f));
            Assert.That(260f * scale, Is.GreaterThan(103f));
            Assert.That(112f * scale, Is.GreaterThanOrEqualTo(44f));
        }
    }
}
