using ChaosArena.Shared;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public sealed class HudBounds : MonoBehaviour
{
    private Rect _safeArea;
    private Vector2Int _screen;

    private void OnEnable() => Refresh(Screen.width, Screen.height, Screen.safeArea);

    private void LateUpdate()
    {
        if (_safeArea != Screen.safeArea || _screen.x != Screen.width || _screen.y != Screen.height)
            Refresh(Screen.width, Screen.height, Screen.safeArea);
    }

    private void Refresh(int width, int height, Rect safeArea)
    {
        _safeArea = safeArea;
        _screen = new Vector2Int(width, height);
        var bounds = HudLayout.Bounds(width, height, safeArea);
        float scale = Mathf.Clamp(1.25f * height / Mathf.Max(width, 1), 1f, 1.65f);
        var rect = (RectTransform)transform;
        rect.localScale = Vector3.one * scale;
        rect.anchorMin = bounds.center - bounds.size * (0.5f / scale);
        rect.anchorMax = bounds.center + bounds.size * (0.5f / scale);
    }
}
