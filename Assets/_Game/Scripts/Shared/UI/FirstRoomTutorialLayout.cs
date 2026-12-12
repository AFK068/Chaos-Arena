using System.Collections.Generic;
using UnityEngine;

namespace ChaosArena.Shared
{
    /// <summary>
    /// Pure content and geometry contract for the first-room, world-space tutorial.
    /// Runtime UI consumes this model; tests can verify the compact layout without a
    /// scene, camera, or TextMeshPro dependency.
    /// </summary>
    public static class FirstRoomTutorialLayout
    {
        public const int RowCount = 4;

        // Canvas units used by the world-space tutorial. With its current world scale
        // this is approximately a 360 x 140px floor card at the 844 x 390 target.
        public const float PanelWidth = 920f;
        public const float PanelHeight = 280f;
        public const float HorizontalPadding = 36f;
        public const float VerticalPadding = 16f;
        public const float RowHeight = 50f;
        public const float RowGap = 16f;
        public const float ControlCellWidth = 260f;
        public const float CellGap = 20f;
        public const float FontSizeMin = 18f;
        public const float FontSizeMax = 24f;

        // Pixel-space expectations used only for deterministic viewport tests.
        public const float ExpectedCardWidth = 360f;
        public const float ExpectedCardHeight = 144f;

        public enum ControlScheme
        {
            Desktop,
            Touch
        }

        public readonly struct Row
        {
            public Row(string control, string action)
            {
                Control = control ?? string.Empty;
                Action = action ?? string.Empty;
            }

            public string Control { get; }
            public string Action { get; }
        }

        /// <summary>Returns the localized, single-line text for the four fixed rows.</summary>
        public static IReadOnlyList<Row> GetRows(ControlScheme scheme, string languageCode)
        {
            var keys = scheme == ControlScheme.Touch ? TouchRows : DesktopRows;
            return new[]
            {
                new Row(LocalizationCatalog.Get(keys[0].controlKey, languageCode), LocalizationCatalog.Get(keys[0].actionKey, languageCode)),
                new Row(LocalizationCatalog.Get(keys[1].controlKey, languageCode), LocalizationCatalog.Get(keys[1].actionKey, languageCode)),
                new Row(LocalizationCatalog.Get(keys[2].controlKey, languageCode), LocalizationCatalog.Get(keys[2].actionKey, languageCode)),
                new Row(LocalizationCatalog.Get(keys[3].controlKey, languageCode), LocalizationCatalog.Get(keys[3].actionKey, languageCode))
            };
        }

        /// <summary>
        /// Row bounds in a physical reference card. The card remains compact in every
        /// supported viewport; only its centered origin changes with viewport size.
        /// </summary>
        public static IReadOnlyList<Rect> GetRowBounds(Vector2 viewportSize)
        {
            var cardSize = new Vector2(
                Mathf.Min(ExpectedCardWidth, Mathf.Max(1f, viewportSize.x - 32f)),
                Mathf.Min(ExpectedCardHeight, Mathf.Max(1f, viewportSize.y - 24f)));
            var scale = Mathf.Min(cardSize.x / ExpectedCardWidth, cardSize.y / ExpectedCardHeight);
            var rowHeight = 27f * scale;
            var rowGap = 4f * scale;
            var usedHeight = RowCount * rowHeight + (RowCount - 1) * rowGap;
            var startX = (viewportSize.x - cardSize.x) * 0.5f;
            var startY = (viewportSize.y - usedHeight) * 0.5f;

            return new[]
            {
                new Rect(startX, startY, cardSize.x, rowHeight),
                new Rect(startX, startY + rowHeight + rowGap, cardSize.x, rowHeight),
                new Rect(startX, startY + (rowHeight + rowGap) * 2f, cardSize.x, rowHeight),
                new Rect(startX, startY + (rowHeight + rowGap) * 3f, cardSize.x, rowHeight)
            };
        }

        private static readonly RowKeys[] DesktopRows =
        {
            new(LocalizationCatalog.TutorialDesktopMoveControl, LocalizationCatalog.TutorialDesktopMoveAction),
            new(LocalizationCatalog.TutorialDesktopAimControl, LocalizationCatalog.TutorialDesktopAimAction),
            new(LocalizationCatalog.TutorialDesktopDashControl, LocalizationCatalog.TutorialDesktopDashAction),
            new(LocalizationCatalog.TutorialDesktopInteractControl, LocalizationCatalog.TutorialDesktopInteractAction)
        };

        private static readonly RowKeys[] TouchRows =
        {
            new(LocalizationCatalog.TutorialTouchMoveControl, LocalizationCatalog.TutorialTouchMoveAction),
            new(LocalizationCatalog.TutorialTouchAimControl, LocalizationCatalog.TutorialTouchAimAction),
            new(LocalizationCatalog.TutorialTouchDashControl, LocalizationCatalog.TutorialTouchDashAction),
            new(LocalizationCatalog.TutorialTouchInteractControl, LocalizationCatalog.TutorialTouchInteractAction)
        };

        private readonly struct RowKeys
        {
            public RowKeys(string controlKey, string actionKey)
            {
                this.controlKey = controlKey;
                this.actionKey = actionKey;
            }

            public readonly string controlKey;
            public readonly string actionKey;
        }
    }
}
