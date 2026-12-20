using System.Collections.Generic;
using TMPro;
using ChaosArena.Shared;
using UnityEngine;

public class LabelUI : MonoBehaviour
{
    public static LabelUI Instance { get; private set; }

    private TextMeshProUGUI _text;
    private CanvasGroup _canvasGroup;
    private ProximityLabel _currentLabel;
    private RectTransform _labelRect;
    private Canvas _canvas;

    private const float MaxTextWidth = 552f;
    private const float TooltipScreenMargin = 12f;

    private readonly List<ProximityLabel> _stack = new();

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        _canvas = MessageOverlay.CreateCanvas(gameObject, 100, 1080f);
        var container = new GameObject("Label", typeof(RectTransform));
        _labelRect = (RectTransform)container.transform;
        _labelRect.SetParent(transform, false);
        _labelRect.anchorMin = _labelRect.anchorMax = _labelRect.pivot = new Vector2(0.5f, 0f);
        _text = MessageOverlay.CreateText(container, 19f, out _canvasGroup);
        _text.fontSharedMaterial = Resources.Load<Material>("TooltipText");
        _text.color = new Color32(255, 235, 201, 255);
        _text.enableAutoSizing = false;
        _text.lineSpacing = 24f;
        _text.paragraphSpacing = 14f;

        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged -= OnLanguageChanged;
        if (Instance == this)
            Instance = null;
    }

    private void RefreshText()
    {
        // The catalog keeps the full story between the name and the effect.
        var content = _currentLabel.LabelText;
        var sections = content.Split("\n\n");
        var title = sections[0];
        if (_currentLabel.TryGetComponent<IEquipmentEffect>(out _) && GameManager.Instance != null)
        {
            int score = ItemRating.Score(_currentLabel.ContentKey, GameManager.Instance.PlayerInventory.Items);
            title += $"\n<size=16>{LocalizationService.FormatText("inventory.power", score)}</size>";
        }
        _text.text = sections.Length < 2 ? content
            : $"<color=#FFBC62><size=21>{title}</size></color>\n{sections[^1]}";
        var hint = _currentLabel.Hint?.Invoke();
        if (!string.IsNullOrEmpty(hint))
            _text.text += $"\n<color=#FFBC62><size=17>{hint}</size></color>";
        var size = _text.GetPreferredValues(_text.text, MaxTextWidth, Mathf.Infinity);
        _labelRect.sizeDelta = new Vector2(Mathf.Ceil(size.x), Mathf.Ceil(size.y));
    }

    private void LateUpdate()
    {
        float targetAlpha = _currentLabel != null ? 1f : 0f;
        if (_canvasGroup.alpha != targetAlpha)
            _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, targetAlpha, 5f * Time.deltaTime);
        if (_currentLabel == null) return;

        var screenPos = Camera.main.WorldToScreenPoint(_currentLabel.AnchorPosition);
        var screenSize = _labelRect.rect.size * _canvas.scaleFactor;
        _labelRect.position = TooltipPlacementMath.PlaceAbove(
            screenPos, screenSize, Screen.safeArea, TooltipScreenMargin);
    }

    public void Register(ProximityLabel label)
    {
        _stack.Remove(label);
        _stack.Add(label);
        _currentLabel = label;
        RefreshText();
    }

    public void Refresh(ProximityLabel label)
    {
        if (_currentLabel == label) RefreshText();
    }

    public void Unregister(ProximityLabel label)
    {
        if (!_stack.Remove(label) || label != _currentLabel) return;
        _currentLabel = _stack.Count == 0 ? null : _stack[^1];
        if (_currentLabel != null) RefreshText();
    }

    private void OnLanguageChanged(string _)
    {
        if (_currentLabel != null)
            RefreshText();
    }
}
