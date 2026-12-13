using ChaosArena.Shared;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using static ChaosArena.Shared.FirstRoomTutorialLayout;

namespace ChaosArena.Tests
{
    public sealed class FirstRoomTutorialLayoutTests
    {
        [TestCase(ControlScheme.Desktop)]
        [TestCase(ControlScheme.Touch)]
        public void EveryControlSchemeHasFourLocalizedSingleLineRows(ControlScheme scheme)
        {
            foreach (var language in new[] { "en", "ru", "tr" })
            {
                var rows = GetRows(scheme, language);

                Assert.That(rows, Has.Length.EqualTo(RowCount));
                foreach (var row in rows)
                {
                    Assert.That(row.Control, Is.Not.Empty);
                    Assert.That(row.Action, Is.Not.Empty);
                    Assert.That(row.Control, Does.Not.Contain("\n"));
                    Assert.That(row.Action, Does.Not.Contain("\n"));
                }
            }
        }

        [Test]
        public void TutorialRowsDescribeTheActualControlSchemes()
        {
            var desktop = GetRows(ControlScheme.Desktop, "en");
            var touch = GetRows(ControlScheme.Touch, "en");

            Assert.That(desktop.Select(row => row.Control), Is.EqualTo(new[] { "WASD", "ARROWS", "SHIFT", "E / F" }));
            Assert.That(desktop.Select(row => row.Action), Is.EqualTo(new[] { "MOVE", "AIM & FIRE", "DASH", "INTERACT" }));
            Assert.That(touch.Select(row => row.Control), Is.EqualTo(new[] { "STICK", "AUTO-AIM", "DASH", "INTERACT" }));
            Assert.That(touch.Select(row => row.Action), Is.EqualTo(new[] { "MOVE", "FIRE", "QUICK MOVE", "PICK UP / OPEN" }));
        }

        [TestCase(844f, 390f)]
        [TestCase(1366f, 768f)]
        [TestCase(1920f, 1080f)]
        public void RowBoundsStayInsideTheCompactCardAndNeverOverlap(float width, float height)
        {
            float visibleHeight = height * HudLayout.Viewport(width / height).height;
            float pixelsPerUnit = visibleHeight * WorldScale / 14.6f;
            var card = new Rect(0f, 0f, PanelWidth * pixelsPerUnit, PanelHeight * pixelsPerUnit);
            Assert.That(card.width, Is.LessThanOrEqualTo(width));
            Assert.That(card.height, Is.LessThanOrEqualTo(height));

            float previousBottom = 0f;
            for (int i = 0; i < RowCount; i++)
            {
                float top = (VerticalPadding + RowOffset(i)) * pixelsPerUnit;
                Assert.That(top, Is.GreaterThanOrEqualTo(previousBottom));
                previousBottom = top + RowHeight * pixelsPerUnit;
                Assert.That(previousBottom, Is.LessThanOrEqualTo(card.height));
            }
        }

        [Test]
        public void CompactWorldCardUsesBoundedReadableFontSizes()
        {
            Assert.That(PanelWidth, Is.InRange(820f, 980f));
            Assert.That(PanelHeight, Is.InRange(280f, 340f));
            Assert.That(FontSizeMin, Is.GreaterThanOrEqualTo(18f));
            Assert.That(FontSizeMax, Is.GreaterThan(FontSizeMin));
            Assert.That(RowHeight * RowCount
                        + RowGap * (RowCount - 1),
                Is.LessThanOrEqualTo(PanelHeight - 2f * VerticalPadding));
        }
    }
}
