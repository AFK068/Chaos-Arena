using System.Collections.Generic;

namespace ChaosArena.Shared
{
    public static class FirstRoomTutorialLayout
    {
        public const int RowCount = 4;

        public const float WorldScale = 0.009f;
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

        public enum ControlScheme
        {
            Desktop,
            Touch
        }

        public static float RowOffset(int index) => index * (RowHeight + RowGap);

        public static IReadOnlyList<(string Control, string Action)> GetRows(ControlScheme scheme, string languageCode)
        {
            var keys = scheme == ControlScheme.Touch ? TouchRows : DesktopRows;
            var rows = new (string, string)[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                var (control, action) = keys[i];
                rows[i] = (LocalizationCatalog.Get(control, languageCode), LocalizationCatalog.Get(action, languageCode));
            }
            return rows;
        }

        private static readonly (string, string)[] DesktopRows =
        {
            (LocalizationCatalog.TutorialDesktopMoveControl, LocalizationCatalog.TutorialDesktopMoveAction),
            (LocalizationCatalog.TutorialDesktopAimControl, LocalizationCatalog.TutorialDesktopAimAction),
            (LocalizationCatalog.TutorialDesktopDashControl, LocalizationCatalog.TutorialDesktopDashAction),
            (LocalizationCatalog.TutorialDesktopInteractControl, LocalizationCatalog.TutorialDesktopInteractAction)
        };

        private static readonly (string, string)[] TouchRows =
        {
            (LocalizationCatalog.TutorialTouchMoveControl, LocalizationCatalog.TutorialTouchMoveAction),
            (LocalizationCatalog.TutorialTouchAimControl, LocalizationCatalog.TutorialTouchAimAction),
            (LocalizationCatalog.TutorialTouchDashControl, LocalizationCatalog.TutorialTouchDashAction),
            (LocalizationCatalog.TutorialTouchInteractControl, LocalizationCatalog.TutorialTouchInteractAction)
        };
    }
}
