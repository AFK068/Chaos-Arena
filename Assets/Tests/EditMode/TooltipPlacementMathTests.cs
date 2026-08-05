using NUnit.Framework;
using ChaosArena.Platform;
using UnityEngine;

public sealed class TooltipPlacementMathTests
{
    private static readonly Vector2 TooltipSize = new(274.44446f, 202.22223f);

    [Test]
    public void ShopItemOnCompactLandscape_FlipsBelowAndFitsTheSafeArea()
    {
        // Shop item y=0.92 at orthographic size 6 is about y=225. The serialized
        // +1.2..1.4 world offset adds 39..46 physical pixels at 390px high.
        var placement = TooltipPlacementMath.PlaceAboveThenBelow(
            new Vector2(346.6667f, 270.5f), TooltipSize, new Rect(0f, 0f, 693.3334f, 390f), 12f);
        var bounds = TooltipPlacementMath.GetBounds(placement.ScreenPosition, TooltipSize, placement.Pivot);

        Assert.That(placement.IsAbove, Is.False);
        Assert.That(placement.Pivot, Is.EqualTo(new Vector2(0.5f, 1f)));
        Assert.That(bounds.xMin, Is.GreaterThanOrEqualTo(12f));
        Assert.That(bounds.xMax, Is.LessThanOrEqualTo(681.3334f));
        Assert.That(bounds.yMin, Is.GreaterThanOrEqualTo(12f));
        Assert.That(bounds.yMax, Is.LessThanOrEqualTo(378f));
    }

    [TestCase(1920f, 1080f, 960f, 480f)]
    [TestCase(1366f, 768f, 683f, 360f)]
    [TestCase(2560f, 1080f, 1280f, 420f)]
    public void DesktopAndUltrawide_WhenAboveFits_KeepsTheAbovePlacement(float width, float height,
        float targetX, float targetY)
    {
        var placement = TooltipPlacementMath.PlaceAboveThenBelow(
            new Vector2(targetX, targetY), new Vector2(400f, 180f), new Rect(0f, 0f, width, height), 16f);

        Assert.That(placement.IsAbove, Is.True);
        Assert.That(placement.Pivot, Is.EqualTo(new Vector2(0.5f, 0f)));
    }

    [Test]
    public void ResizeAndScreenEdges_FlipThenClampTheCompleteTooltip()
    {
        var placement = TooltipPlacementMath.PlaceAboveThenBelow(
            new Vector2(8f, 748f), new Vector2(400f, 180f), new Rect(0f, 0f, 1366f, 768f), 16f,
            rotationDegrees: 6f);
        var bounds = TooltipPlacementMath.GetBounds(placement.ScreenPosition, new Vector2(400f, 180f),
            placement.Pivot, 6f);

        Assert.That(placement.IsAbove, Is.False);
        Assert.That(bounds.xMin, Is.GreaterThanOrEqualTo(16f));
        Assert.That(bounds.xMax, Is.LessThanOrEqualTo(1350f));
        Assert.That(bounds.yMin, Is.GreaterThanOrEqualTo(16f));
        Assert.That(bounds.yMax, Is.LessThanOrEqualTo(752f));
    }

    [Test]
    public void NotchedSafeArea_ClampsToInsetsInsteadOfFullScreenEdges()
    {
        var safeArea = new Rect(44f, 20f, 2252f, 1040f);
        var placement = TooltipPlacementMath.PlaceAboveThenBelow(
            new Vector2(2350f, 1030f), new Vector2(500f, 240f), safeArea, 18f);
        var bounds = TooltipPlacementMath.GetBounds(placement.ScreenPosition, new Vector2(500f, 240f), placement.Pivot);

        Assert.That(bounds.xMin, Is.GreaterThanOrEqualTo(62f));
        Assert.That(bounds.xMax, Is.LessThanOrEqualTo(2278f));
        Assert.That(bounds.yMin, Is.GreaterThanOrEqualTo(38f));
        Assert.That(bounds.yMax, Is.LessThanOrEqualTo(1042f));
    }

    [Test]
    public void TooltipTallerThanSafeArea_CentersItsUnavoidableOverflowDeterministically()
    {
        var safeArea = new Rect(0f, 0f, 693.3334f, 180f);
        var placement = TooltipPlacementMath.PlaceAboveThenBelow(
            new Vector2(346f, 160f), TooltipSize, safeArea, 12f);
        var bounds = TooltipPlacementMath.GetBounds(placement.ScreenPosition, TooltipSize, placement.Pivot);

        Assert.That(placement.IsAbove, Is.False);
        Assert.That(bounds.center.y, Is.EqualTo(safeArea.center.y).Within(0.001f));
    }
}
