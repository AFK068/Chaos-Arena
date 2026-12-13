using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class MessageOverlay
{
    public static Canvas CreateCanvas(GameObject root, int order, float referenceWidth = 1920f)
    {
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(referenceWidth, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        return canvas;
    }

    public static TextMeshProUGUI CreateText(GameObject parent, float size, out CanvasGroup group)
    {
        group = parent.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;

        var text = new GameObject("Text").AddComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent.transform, false);
        var rect = text.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        text.raycastTarget = false;
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = text.fontSizeMax = size;
        text.enableAutoSizing = true;
        text.fontSizeMin = 18f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(0.96f, 0.88f, 0.70f, 1f);
        text.textWrappingMode = TextWrappingModes.Normal;
        return text;
    }
}
