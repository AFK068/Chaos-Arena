using UnityEngine;

namespace ChaosArena.YandexPlatform
{
    public static class FloorTransitionTiming
    {
        public const float MinimumRunDuration = 0.05f;
        public const float DefaultRunDuration = 1.4f;
        public const float DefaultLabelHoldDuration = 0.4f;
        public const float DefaultTravelWidthFraction = 0.56f;

        public static float ClampRunDuration(float duration) =>
            Mathf.Max(MinimumRunDuration, duration);

        public static float GetProgress(float elapsed, float duration) =>
            Mathf.Clamp01(elapsed / ClampRunDuration(duration));

        public static float GetRunPosition(float startX, float endX, float elapsed, float duration) =>
            Mathf.Lerp(startX, endX, GetProgress(elapsed, duration));

        public static float GetCentralTravelEndpoint(float halfCanvasWidth, float travelWidthFraction) =>
            Mathf.Max(0f, halfCanvasWidth) * Mathf.Clamp01(travelWidthFraction);

        public static float GetCenterHoldPosition(
            float startX,
            float endX,
            float elapsed,
            float duration,
            float holdDuration)
        {
            float safeDuration = ClampRunDuration(duration);
            float safeHoldDuration = Mathf.Clamp(holdDuration, 0f, safeDuration);
            float motionDuration = (safeDuration - safeHoldDuration) * 0.5f;
            float safeElapsed = Mathf.Clamp(elapsed, 0f, safeDuration);

            if (motionDuration <= 0f)
                return 0f;

            if (safeElapsed < motionDuration)
                return Mathf.SmoothStep(startX, 0f, safeElapsed / motionDuration);

            if (safeElapsed <= motionDuration + safeHoldDuration)
                return 0f;

            return Mathf.SmoothStep(
                0f,
                endX,
                (safeElapsed - motionDuration - safeHoldDuration) / motionDuration);
        }
    }
}
