using UnityEngine;

namespace ChaosArena.Platform
{
    /// <summary>
    /// Screen-space placement for a world-following tooltip. Inputs and outputs are
    /// physical screen pixels so it can be shared by any CanvasScaler setup.
    /// </summary>
    public static class TooltipPlacementMath
    {
        public static TooltipPlacement PlaceAboveThenBelow(Vector2 targetScreenPosition, Vector2 sizeInScreenPixels,
            Rect safeAreaInScreenPixels, float marginInScreenPixels, float rotationDegrees = 0f,
            float belowGapInScreenPixels = 0f)
        {
            var safeArea = Inset(safeAreaInScreenPixels, marginInScreenPixels);
            var size = new Vector2(Mathf.Max(0f, sizeInScreenPixels.x), Mathf.Max(0f, sizeInScreenPixels.y));
            var above = new TooltipPlacement(targetScreenPosition, new Vector2(0.5f, 0f), true);

            if (Contains(safeArea, GetBounds(above.ScreenPosition, size, above.Pivot, rotationDegrees)))
                return above;

            var below = new TooltipPlacement(
                targetScreenPosition + Vector2.down * Mathf.Max(0f, belowGapInScreenPixels),
                new Vector2(0.5f, 1f),
                false);
            var bounds = GetBounds(below.ScreenPosition, size, below.Pivot, rotationDegrees);
            return below.WithScreenPosition(below.ScreenPosition + GetClampTranslation(bounds, safeArea));
        }

        /// <summary>
        /// Returns the axis-aligned screen bounds of a RectTransform with the given
        /// physical size, pivot and rotation. Rotation is about the pivot.
        /// </summary>
        public static Rect GetBounds(Vector2 pivotScreenPosition, Vector2 sizeInScreenPixels, Vector2 pivot,
            float rotationDegrees = 0f)
        {
            var size = new Vector2(Mathf.Max(0f, sizeInScreenPixels.x), Mathf.Max(0f, sizeInScreenPixels.y));
            var normalizedPivot = new Vector2(Mathf.Clamp01(pivot.x), Mathf.Clamp01(pivot.y));
            var radians = rotationDegrees * Mathf.Deg2Rad;
            var cosine = Mathf.Cos(radians);
            var sine = Mathf.Sin(radians);

            var min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            var max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            for (var x = 0; x <= 1; x++)
            for (var y = 0; y <= 1; y++)
            {
                var local = new Vector2((x - normalizedPivot.x) * size.x, (y - normalizedPivot.y) * size.y);
                var rotated = new Vector2(
                    local.x * cosine - local.y * sine,
                    local.x * sine + local.y * cosine);
                var point = pivotScreenPosition + rotated;
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        private static Rect Inset(Rect safeArea, float margin)
        {
            var normalized = Rect.MinMaxRect(
                Mathf.Min(safeArea.xMin, safeArea.xMax),
                Mathf.Min(safeArea.yMin, safeArea.yMax),
                Mathf.Max(safeArea.xMin, safeArea.xMax),
                Mathf.Max(safeArea.yMin, safeArea.yMax));
            var inset = Mathf.Max(0f, margin);
            var horizontalInset = Mathf.Min(inset, normalized.width * 0.5f);
            var verticalInset = Mathf.Min(inset, normalized.height * 0.5f);
            return Rect.MinMaxRect(
                normalized.xMin + horizontalInset,
                normalized.yMin + verticalInset,
                normalized.xMax - horizontalInset,
                normalized.yMax - verticalInset);
        }

        private static bool Contains(Rect outer, Rect inner) =>
            inner.xMin >= outer.xMin && inner.xMax <= outer.xMax
            && inner.yMin >= outer.yMin && inner.yMax <= outer.yMax;

        private static Vector2 GetClampTranslation(Rect bounds, Rect safeArea)
        {
            return new Vector2(
                GetAxisClampTranslation(bounds.xMin, bounds.xMax, safeArea.xMin, safeArea.xMax),
                GetAxisClampTranslation(bounds.yMin, bounds.yMax, safeArea.yMin, safeArea.yMax));
        }

        private static float GetAxisClampTranslation(float min, float max, float safeMin, float safeMax)
        {
            var minTranslation = safeMin - min;
            var maxTranslation = safeMax - max;

            // When the tooltip is larger than the available safe area, no full
            // containment is possible. Centre the overflow deterministically.
            if (minTranslation > maxTranslation)
                return (minTranslation + maxTranslation) * 0.5f;

            return Mathf.Clamp(0f, minTranslation, maxTranslation);
        }
    }

    public readonly struct TooltipPlacement
    {
        public TooltipPlacement(Vector2 screenPosition, Vector2 pivot, bool isAbove)
        {
            ScreenPosition = screenPosition;
            Pivot = pivot;
            IsAbove = isAbove;
        }

        public Vector2 ScreenPosition { get; }
        public Vector2 Pivot { get; }
        public bool IsAbove { get; }

        public TooltipPlacement WithScreenPosition(Vector2 screenPosition) =>
            new(screenPosition, Pivot, IsAbove);
    }
}
