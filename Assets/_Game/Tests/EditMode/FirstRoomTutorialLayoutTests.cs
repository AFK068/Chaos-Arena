using ChaosArena.Shared;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace ChaosArena.Tests
{
    public sealed class FirstRoomTutorialLayoutTests
    {
        [TestCase(FirstRoomTutorialLayout.ControlScheme.Desktop)]
        [TestCase(FirstRoomTutorialLayout.ControlScheme.Touch)]
        public void EveryControlSchemeHasFourLocalizedSingleLineRows(FirstRoomTutorialLayout.ControlScheme scheme)
        {
            foreach (var language in new[] { "en", "ru", "tr" })
            {
                var rows = FirstRoomTutorialLayout.GetRows(scheme, language);

                Assert.That(rows, Has.Length.EqualTo(FirstRoomTutorialLayout.RowCount));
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
            var desktop = FirstRoomTutorialLayout.GetRows(FirstRoomTutorialLayout.ControlScheme.Desktop, "en");
            var touch = FirstRoomTutorialLayout.GetRows(FirstRoomTutorialLayout.ControlScheme.Touch, "en");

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
            var rows = FirstRoomTutorialLayout.GetRowBounds(new Vector2(width, height));

            Assert.That(rows, Has.Length.EqualTo(FirstRoomTutorialLayout.RowCount));
            for (var index = 0; index < rows.Count; index++)
            {
                Assert.That(rows[index].width, Is.GreaterThan(0f));
                Assert.That(rows[index].height, Is.GreaterThan(0f));
                Assert.That(rows[index].xMin, Is.GreaterThanOrEqualTo(0f));
                Assert.That(rows[index].xMax, Is.LessThanOrEqualTo(width));
                Assert.That(rows[index].yMin, Is.GreaterThanOrEqualTo(0f));
                Assert.That(rows[index].yMax, Is.LessThanOrEqualTo(height));

                for (var other = index + 1; other < rows.Count; other++)
                    Assert.That(rows[index].Overlaps(rows[other]), Is.False, $"Rows {index} and {other}");
            }
        }

        [Test]
        public void CompactWorldCardUsesBoundedReadableFontSizes()
        {
            Assert.That(FirstRoomTutorialLayout.PanelWidth, Is.InRange(820f, 980f));
            Assert.That(FirstRoomTutorialLayout.PanelHeight, Is.InRange(280f, 340f));
            Assert.That(FirstRoomTutorialLayout.FontSizeMin, Is.GreaterThanOrEqualTo(18f));
            Assert.That(FirstRoomTutorialLayout.FontSizeMax, Is.GreaterThan(FirstRoomTutorialLayout.FontSizeMin));
            Assert.That(FirstRoomTutorialLayout.RowHeight * FirstRoomTutorialLayout.RowCount
                        + FirstRoomTutorialLayout.RowGap * (FirstRoomTutorialLayout.RowCount - 1),
                Is.LessThanOrEqualTo(FirstRoomTutorialLayout.PanelHeight - 2f * FirstRoomTutorialLayout.VerticalPadding));
        }
    }
}
