using UnityEngine;

namespace ChaosArena.Shared
{
    public static class TooltipPlacementMath
    {
        // The bottom centre stays on the item anchor unless the screen edge clips the text.
        public static Vector2 PlaceAbove(Vector2 anchor, Vector2 size, Rect safeArea, float margin)
        {
            float sideInset = margin + size.x * 0.5f;
            return new Vector2(
                ClampOrCenter(anchor.x, safeArea.xMin + sideInset, safeArea.xMax - sideInset),
                ClampOrCenter(anchor.y, safeArea.yMin + margin, safeArea.yMax - margin - size.y));
        }

        private static float ClampOrCenter(float value, float min, float max) =>
            min <= max ? Mathf.Clamp(value, min, max) : (min + max) * 0.5f;
    }
}
