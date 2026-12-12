using ChaosArena.Platform;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Non-interactive, runtime-only floor text for the first room of each run.
/// It is parented to FloorRuntime, so changing floor or leaving the gameplay
/// scene tears it down without any persisted tutorial state.
/// </summary>
public sealed class FirstRoomTutorial : MonoBehaviour
{
    private const float WorldScale = 0.009f;

    private readonly List<RowVisual> _rows = new();
    private PauseMenu _pauseMenu;
    private Room _room;

    public static FirstRoomTutorial Create(Room room, Transform runtimeRoot, PauseMenu pauseMenu)
    {
        var tutorialObject = new GameObject("FirstRoomTutorial");
        tutorialObject.transform.SetParent(runtimeRoot, false);
        tutorialObject.transform.position = room.Center + new Vector3(0f, -2.2f, 0f);
        return tutorialObject.AddComponent<FirstRoomTutorial>().Initialize(room, pauseMenu);
    }

    private FirstRoomTutorial Initialize(Room room, PauseMenu pauseMenu)
    {
        _room = room;
        _pauseMenu = pauseMenu;
        if (_room != null)
            _room.OnLeft += OnRoomLeft;
        if (_pauseMenu != null)
            _pauseMenu.OverlayVisibilityChanged += OnPauseOverlayVisibilityChanged;
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
        YandexPlatformService.TouchDeviceReady += OnTouchDeviceReady;

        CreateVisual();
        RefreshText();
        gameObject.SetActive(_pauseMenu == null || !_pauseMenu.IsOverlayOpen);
        return this;
    }

    private void OnDestroy()
    {
        if (_room != null)
            _room.OnLeft -= OnRoomLeft;
        if (_pauseMenu != null)
            _pauseMenu.OverlayVisibilityChanged -= OnPauseOverlayVisibilityChanged;
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged -= OnLanguageChanged;
        YandexPlatformService.TouchDeviceReady -= OnTouchDeviceReady;
    }

    private void CreateVisual()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 10;
        canvas.worldCamera = Camera.main;

        var canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        var rect = GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(FirstRoomTutorialLayout.PanelWidth, FirstRoomTutorialLayout.PanelHeight);
        rect.localScale = Vector3.one * WorldScale;

        var frame = new GameObject("Frame", typeof(RectTransform), typeof(Image));
        frame.transform.SetParent(transform, false);
        var frameRect = frame.GetComponent<RectTransform>();
        frameRect.anchorMin = Vector2.zero;
        frameRect.anchorMax = Vector2.one;
        frameRect.offsetMin = Vector2.zero;
        frameRect.offsetMax = Vector2.zero;
        var frameImage = frame.GetComponent<Image>();
        frameImage.color = new Color(0.03f, 0.06f, 0.11f, 0.72f);
        frameImage.raycastTarget = false;

        var content = new GameObject("Rows", typeof(RectTransform));
        content.transform.SetParent(frame.transform, false);
        var contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.one;
        contentRect.offsetMin = new Vector2(FirstRoomTutorialLayout.HorizontalPadding, FirstRoomTutorialLayout.VerticalPadding);
        contentRect.offsetMax = new Vector2(-FirstRoomTutorialLayout.HorizontalPadding, -FirstRoomTutorialLayout.VerticalPadding);

        var font = Resources.Load<TMP_FontAsset>("Fonts & Materials/Press Start 2P Font");
        if (font == null)
        {
            Debug.LogError("Press Start 2P Font is missing from Resources.", this);
            return;
        }

        for (var index = 0; index < FirstRoomTutorialLayout.RowCount; index++)
            _rows.Add(CreateRow(content.transform, font, index));
    }

    private void RefreshText()
    {
        if (_rows.Count != FirstRoomTutorialLayout.RowCount)
            return;

        var language = LocalizationService.Instance != null
            ? LocalizationService.Instance.CurrentLanguage
            : LocalizationLanguagePolicy.English;
        var platform = YandexPlatformService.IsTouchDevice
            ? FirstRoomTutorialLayout.Platform.Touch
            : FirstRoomTutorialLayout.Platform.Desktop;
        var rows = FirstRoomTutorialLayout.GetRows(platform, language);
        for (var index = 0; index < rows.Count; index++)
        {
            _rows[index].Control.text = rows[index].Control;
            _rows[index].Action.text = rows[index].Action;
        }
    }

    private void OnLanguageChanged(string _) => RefreshText();

    private void OnTouchDeviceReady(bool _) => RefreshText();

    private void OnPauseOverlayVisibilityChanged(bool isOpen) => gameObject.SetActive(!isOpen);

    private void OnRoomLeft() => Destroy(gameObject);

    private static RowVisual CreateRow(Transform parent, TMP_FontAsset font, int index)
    {
        var rowObject = new GameObject($"Row {index + 1}", typeof(RectTransform));
        rowObject.transform.SetParent(parent, false);
        var rowRect = rowObject.GetComponent<RectTransform>();
        rowRect.anchorMin = new Vector2(0f, 1f);
        rowRect.anchorMax = new Vector2(1f, 1f);
        rowRect.pivot = new Vector2(0.5f, 1f);
        rowRect.sizeDelta = new Vector2(0f, FirstRoomTutorialLayout.RowHeight);
        rowRect.anchoredPosition = new Vector2(0f,
            -index * (FirstRoomTutorialLayout.RowHeight + FirstRoomTutorialLayout.RowGap));

        var control = CreateCell("Control", rowRect, font, TextAlignmentOptions.MidlineLeft, new Color(1f, 0.76f, 0.38f, 1f));
        var controlRect = control.rectTransform;
        controlRect.anchorMin = new Vector2(0f, 0f);
        controlRect.anchorMax = new Vector2(0f, 1f);
        controlRect.offsetMin = Vector2.zero;
        controlRect.offsetMax = new Vector2(FirstRoomTutorialLayout.ControlCellWidth, 0f);

        var action = CreateCell("Action", rowRect, font, TextAlignmentOptions.MidlineLeft, new Color(0.96f, 0.88f, 0.70f, 1f));
        var actionRect = action.rectTransform;
        actionRect.anchorMin = new Vector2(0f, 0f);
        actionRect.anchorMax = new Vector2(1f, 1f);
        actionRect.offsetMin = new Vector2(FirstRoomTutorialLayout.ControlCellWidth + FirstRoomTutorialLayout.CellGap, 0f);
        actionRect.offsetMax = Vector2.zero;

        return new RowVisual(control, action);
    }

    private static TextMeshProUGUI CreateCell(
        string name,
        RectTransform parent,
        TMP_FontAsset font,
        TextAlignmentOptions alignment,
        Color color)
    {
        var cell = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        cell.transform.SetParent(parent, false);
        var text = cell.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.alignment = alignment;
        text.fontSize = FirstRoomTutorialLayout.FontSizeMax;
        text.enableAutoSizing = true;
        text.fontSizeMin = FirstRoomTutorialLayout.FontSizeMin;
        text.fontSizeMax = FirstRoomTutorialLayout.FontSizeMax;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }

    private sealed class RowVisual
    {
        public RowVisual(TextMeshProUGUI control, TextMeshProUGUI action)
        {
            Control = control;
            Action = action;
        }

        public TextMeshProUGUI Control { get; }
        public TextMeshProUGUI Action { get; }
    }
}
