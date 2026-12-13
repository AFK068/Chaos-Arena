using NUnit.Framework;
using ChaosArena.Shared;
using UnityEngine;

public sealed class TooltipPlacementMathTests
{
    [TestCase(1920f, 1080f)]
    [TestCase(1366f, 768f)]
    [TestCase(2560f, 1080f)]
    [TestCase(844f, 390f)]
    public void ShortAndLongTextKeepTheSameBottomAnchor(float width, float height)
    {
        var screen = new Rect(0f, 0f, width, height);
        var anchor = new Vector2(width * 0.5f, height * 0.6f);

        Assert.That(TooltipPlacementMath.PlaceAbove(anchor, new Vector2(260f, 48f), screen, 12f), Is.EqualTo(anchor));
        Assert.That(TooltipPlacementMath.PlaceAbove(anchor, new Vector2(400f, 120f), screen, 12f), Is.EqualTo(anchor));
    }

    [Test]
    public void SideEdgeOnlyShiftsTheTextHorizontally()
    {
        var position = TooltipPlacementMath.PlaceAbove(new Vector2(8f, 360f), new Vector2(400f, 180f),
            new Rect(0f, 0f, 1366f, 768f), 16f);

        Assert.That(position, Is.EqualTo(new Vector2(216f, 360f)));
    }

    [Test]
    public void TopEdgeKeepsTheTextInsideTheSafeAreaWithoutFlipping()
    {
        var safeArea = new Rect(44f, 20f, 2252f, 1040f);
        var size = new Vector2(500f, 240f);
        var position = TooltipPlacementMath.PlaceAbove(new Vector2(2350f, 1030f), size, safeArea, 18f);

        Assert.That(position.x + size.x / 2f, Is.EqualTo(safeArea.xMax - 18f));
        Assert.That(position.y + size.y, Is.EqualTo(safeArea.yMax - 18f));
    }

    [Test]
    public void OversizedTextCentersItsUnavoidableOverflow()
    {
        var safeArea = new Rect(0f, 0f, 694f, 180f);
        var size = new Vector2(760f, 202f);
        var position = TooltipPlacementMath.PlaceAbove(new Vector2(346f, 160f), size, safeArea, 12f);

        Assert.That(position.x, Is.EqualTo(safeArea.center.x));
        Assert.That(position.y + size.y / 2f, Is.EqualTo(safeArea.center.y));
    }
}
