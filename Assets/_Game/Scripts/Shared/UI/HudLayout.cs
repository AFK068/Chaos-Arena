using UnityEngine;

namespace ChaosArena.Shared
{
    public static class HudLayout
    {
        // The visible arena spans 20.9 world units in a 14.6-unit-high camera.
        public const float ArenaAspect = 1.43f;

        public static Rect Viewport(float aspect)
        {
            // Stop the world camera before the next room. Only the stands continue past it.
            float width = Mathf.Min(1f, 1.82f / aspect);
            float height = Mathf.Min(1f, aspect / ArenaAspect);
            return new Rect((1f - width) * 0.5f, (1f - height) * 0.5f, width, height);
        }

        // Keep the HUD near the arena even when a window spans multiple displays.
        public static Rect Bounds(float width, float height, Rect safeArea)
        {
            if (width <= 0f || height <= 0f || safeArea.width <= 0f || safeArea.height <= 0f)
                return new Rect(0f, 0f, 1f, 1f);

            float left = Mathf.Max(0f, (width - height * (21f / 9f)) * 0.5f);
            float bottom = Mathf.Max(0f, (height - width) * 0.5f);
            return Rect.MinMaxRect(
                Mathf.Max(left, safeArea.xMin) / width,
                Mathf.Max(bottom, safeArea.yMin) / height,
                Mathf.Min(width - left, safeArea.xMax) / width,
                Mathf.Min(height - bottom, safeArea.yMax) / height);
        }
    }
}
