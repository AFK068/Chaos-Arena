using System.Collections.Generic;
using ChaosArena.Platform;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runtime landscape controls overlay. Touch devices receive the one-hand
/// controls; desktop receives only a clickable pause button so fullscreen
/// browser players are not forced to rely on Escape.
/// </summary>
public sealed class MobileControlsController : MonoBehaviour
{
    // The WebGL template letterboxes to 16:9. At 844x390 the resulting
    // CanvasScaler factor is ~0.36, producing a ~94px stick and 49px actions.
    private const float ControlSize = 260f;
    private const float ActionButtonWidth = 250f;
    // At the smallest supported landscape viewport (844x390) a 136-unit
    // target renders just over 48 physical pixels after 16:9 containment.
    private const float ActionButtonHeight = 136f;
    private const float PauseButtonSize = 96f;
    private const float MinimumTouchTargetSize = 136f;
    private const float HorizontalEdgePadding = 28f;
    private const float BottomEdgePadding = 56f;
    private const float ControlGap = 18f;

    [Header("Visuals")]
    [SerializeField] private Sprite buttonFrame;
    [SerializeField] private Sprite pauseGlyph;

    private PlayerMovement _movement;
    private PlayerShoot _shoot;
    private PlayerInteractor _interactor;
    private PauseMenu _pauseMenu;
    private MobileAutoAimController _autoAim;
    private GameObject _overlay;
    private RectTransform _safeAreaRoot;
    private Rect _lastSafeArea;
    private Vector2Int _lastScreenSize;
    private bool _pauseOverlayOpen;
    private bool _landscapeGameplayActive;
    private bool _landscapeVisibilityInitialized;
    private MobileHand _hand;
    private RectTransform _moveStickRect;
    private RectTransform _dashButtonRect;
    private RectTransform _interactButtonRect;
    private RectTransform _pauseButtonRect;
    private readonly List<MobileLabel> _localizedLabels = new();

    private void Awake()
    {
        _movement = GetComponent<PlayerMovement>();
        _shoot = GetComponent<PlayerShoot>();
        _interactor = GetComponent<PlayerInteractor>();
    }

    private void Start()
    {
        YandexPlatformService.TouchDeviceReady += OnTouchDeviceReady;
    }

    private void OnTouchDeviceReady(bool isTouchDevice)
    {
        if (_overlay != null)
            return;

        _pauseMenu = FindFirstObjectByType<PauseMenu>();
        if (_pauseMenu != null)
        {
            _pauseMenu.OverlayVisibilityChanged += OnPauseOverlayVisibilityChanged;
            _pauseOverlayOpen = _pauseMenu.IsOverlayOpen;
        }
        if (isTouchDevice && LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
        if (isTouchDevice)
        {
            _autoAim = GetComponent<MobileAutoAimController>();
            if (_autoAim == null)
                _autoAim = gameObject.AddComponent<MobileAutoAimController>();
            _hand = MobileHandPreference.Load(new PlayerPrefsMobileHandStore());
        }
        CreateOverlay(isTouchDevice);
        RefreshSafeArea();
        UpdateLandscapeVisibility();
    }

    private void LateUpdate()
    {
        if (_safeAreaRoot == null || (_lastSafeArea == Screen.safeArea && _lastScreenSize.x == Screen.width && _lastScreenSize.y == Screen.height))
            return;

        RefreshSafeArea();
        UpdateLandscapeVisibility();
    }

    private void OnDisable()
    {
        ClearMobileGameplayInput();
    }

    private void OnDestroy()
    {
        YandexPlatformService.TouchDeviceReady -= OnTouchDeviceReady;
        if (_pauseMenu != null)
            _pauseMenu.OverlayVisibilityChanged -= OnPauseOverlayVisibilityChanged;
        if (LocalizationService.Instance != null)
            LocalizationService.Instance.LanguageChanged -= OnLanguageChanged;
    }

    private void CreateOverlay(bool isTouchDevice)
    {
        var overlayName = isTouchDevice ? "MobileControls" : "DesktopPauseControl";
        _overlay = new GameObject(overlayName, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        _overlay.transform.SetParent(null, false);

        var canvas = _overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = _overlay.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        _safeAreaRoot = CreateRect("SafeArea", _overlay.transform);
        Stretch(_safeAreaRoot);

        if (isTouchDevice)
        {
            var moveStick = CreateStick("MoveStick");
            moveStick.ValueChanged += value => _movement?.SetMoveInput(value);

            _dashButtonRect = CreateButton("DashButton", LocalizationCatalog.MobileDash,
                new Vector2(ActionButtonWidth, ActionButtonHeight), () => _movement?.TryMobileDash(), MobileButtonStyle.Action);
            _interactButtonRect = CreateButton("InteractButton", LocalizationCatalog.MobileInteract,
                new Vector2(ActionButtonWidth, ActionButtonHeight), () => _interactor?.TryInteract(), MobileButtonStyle.Action);
        }
        _pauseButtonRect = CreatePauseButton();
        ApplyHandLayout();
    }

    private MobileTouchStick CreateStick(string name)
    {
        _moveStickRect = CreateRect(name, _safeAreaRoot);
        _moveStickRect.sizeDelta = Vector2.one * ControlSize;
        var image = _moveStickRect.gameObject.AddComponent<Image>();
        ApplyPixelFrame(image, new Color(1f, 1f, 1f, 0.78f));

        var knob = CreateRect("Knob", _moveStickRect);
        knob.anchorMin = knob.anchorMax = new Vector2(0.5f, 0.5f);
        knob.sizeDelta = Vector2.one * (ControlSize * 0.42f);
        var knobImage = knob.gameObject.AddComponent<Image>();
        ApplyPixelFrame(knobImage, new Color(0.92f, 0.52f, 0.56f, 0.96f));
        knobImage.raycastTarget = false;

        var stick = _moveStickRect.gameObject.AddComponent<MobileTouchStick>();
        stick.Initialize(knob);
        return stick;
    }

    private RectTransform CreateButton(string name, string localizationKey, Vector2 size,
        UnityEngine.Events.UnityAction action, MobileButtonStyle style)
    {
        var isUtility = style == MobileButtonStyle.Utility;
        var buttonRect = CreateButtonFrame(name, size, action, isUtility);

        var textRect = CreateRect("Label", buttonRect);
        Stretch(textRect);
        var text = textRect.gameObject.AddComponent<TextMeshProUGUI>();
        text.text = LocalizationService.GetText(localizationKey);
        text.alignment = TextAlignmentOptions.Center;
        text.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/Press Start 2P Font");
        text.enableAutoSizing = true;
        text.margin = isUtility
            ? new Vector4(18f, 14f, 18f, 14f)
            : new Vector4(28f, 16f, 28f, 16f);
        text.fontSizeMin = isUtility ? 14f : 16f;
        text.fontSizeMax = isUtility ? 26f : 32f;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.color = new Color(0.88f, 0.84f, 0.84f, 1f);
        text.raycastTarget = false;
        _localizedLabels.Add(new MobileLabel(text, localizationKey));
        return buttonRect;
    }

    private RectTransform CreatePauseButton()
    {
        var buttonRect = CreateButtonFrame("PauseButton", Vector2.one * PauseButtonSize,
            () => _pauseMenu?.Toggle(), true);
        var glyphRect = CreateRect("PauseGlyph", buttonRect);
        Stretch(glyphRect);
        glyphRect.offsetMin = Vector2.one * 22f;
        glyphRect.offsetMax = Vector2.one * -22f;

        var glyphImage = glyphRect.gameObject.AddComponent<Image>();
        glyphImage.sprite = pauseGlyph;
        glyphImage.preserveAspect = true;
        glyphImage.raycastTarget = false;
        return buttonRect;
    }

    private RectTransform CreateButtonFrame(string name, Vector2 size,
        UnityEngine.Events.UnityAction action, bool isUtility)
    {
        var buttonRect = CreateRect(name, _safeAreaRoot);
        buttonRect.sizeDelta = size;

        var image = buttonRect.gameObject.AddComponent<Image>();
        ApplyPixelFrame(image, isUtility ? new Color(1f, 1f, 1f, 0.74f) : Color.white);
        var hitPadding = MobileControlMath.GetRaycastPaddingForMinimumTarget(
            Mathf.Min(size.x, size.y), MinimumTouchTargetSize);
        image.raycastPadding = Vector4.one * hitPadding;
        var button = buttonRect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.colors = CreateButtonColors(isUtility);
        button.onClick.AddListener(action);
        return buttonRect;
    }

    private static ColorBlock CreateButtonColors(bool isUtility)
    {
        return new ColorBlock
        {
            normalColor = isUtility ? new Color(1f, 1f, 1f, 0.74f) : Color.white,
            highlightedColor = isUtility ? new Color(1f, 0.85f, 0.69f, 0.9f) : new Color(1f, 0.85f, 0.69f, 1f),
            pressedColor = isUtility ? new Color(0.63f, 0.31f, 0.31f, 0.96f) : new Color(0.63f, 0.31f, 0.31f, 1f),
            selectedColor = isUtility ? new Color(1f, 1f, 1f, 0.78f) : Color.white,
            disabledColor = new Color(0.53f, 0.53f, 0.53f, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
    }

    private void ApplyPixelFrame(Image image, Color color)
    {
        image.color = color;
        if (buttonFrame == null)
            return;

        image.sprite = buttonFrame;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 4f;
    }

    private void RefreshSafeArea()
    {
        _lastSafeArea = Screen.safeArea;
        _lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        var anchors = MobileControlMath.ToAnchors(_lastSafeArea.x, _lastSafeArea.y, _lastSafeArea.width, _lastSafeArea.height,
            Screen.width, Screen.height);
        _safeAreaRoot.anchorMin = new Vector2(anchors.MinX, anchors.MinY);
        _safeAreaRoot.anchorMax = new Vector2(anchors.MaxX, anchors.MaxY);
        _safeAreaRoot.offsetMin = Vector2.zero;
        _safeAreaRoot.offsetMax = Vector2.zero;
    }

    private void ApplyHandLayout()
    {
        var movementSide = MobileControlMath.GetHandPlacement(_hand);
        var interactionHand = MobileControlMath.GetOppositeHand(_hand);
        var interactionSide = MobileControlMath.GetHandPlacement(interactionHand);

        PlaceBottomControl(_moveStickRect, movementSide, new Vector2(HorizontalEdgePadding, BottomEdgePadding));
        PlaceBottomControl(_dashButtonRect, interactionSide,
            new Vector2(HorizontalEdgePadding, BottomEdgePadding));
        PlaceBottomControl(_interactButtonRect, interactionSide, new Vector2(HorizontalEdgePadding,
            MobileControlMath.GetStackedControlOffsetY(BottomEdgePadding, ActionButtonHeight, ControlGap)));

        // The safe-area left-middle remains clear of the status HUD, minimap,
        // first-room tutorial and the bottom control clusters in both hand modes.
        PlaceLeftMiddle(_pauseButtonRect);
    }

    private static void PlaceBottomControl(RectTransform rect, MobileHandPlacement placement, Vector2 offset)
    {
        if (rect == null)
            return;

        rect.anchorMin = rect.anchorMax = new Vector2(placement.AnchorX, 0f);
        rect.pivot = new Vector2(placement.AnchorX, 0f);
        rect.anchoredPosition = new Vector2(offset.x * placement.HorizontalSign, offset.y);
    }

    private static void PlaceLeftMiddle(RectTransform rect)
    {
        if (rect == null)
            return;

        var placement = MobileControlMath.GetLeftMiddlePlacement(HorizontalEdgePadding);
        rect.anchorMin = rect.anchorMax = new Vector2(placement.AnchorX, placement.AnchorY);
        rect.pivot = new Vector2(placement.AnchorX, placement.AnchorY);
        rect.anchoredPosition = new Vector2(placement.PositionX, placement.PositionY);
    }

    private void UpdateLandscapeVisibility()
    {
        var visible = Screen.width >= Screen.height && !_pauseOverlayOpen;
        if (_landscapeVisibilityInitialized && _landscapeGameplayActive == visible)
            return;

        _landscapeVisibilityInitialized = true;
        _landscapeGameplayActive = visible;
        _overlay.SetActive(visible);
        _autoAim?.SetGameplayActive(visible);
        if (!visible)
            ClearMobileGameplayInput();
    }

    private void OnPauseOverlayVisibilityChanged(bool isOpen)
    {
        _pauseOverlayOpen = isOpen;
        if (!isOpen)
        {
            _hand = MobileHandPreference.Load(new PlayerPrefsMobileHandStore());
            ApplyHandLayout();
        }
        UpdateLandscapeVisibility();
    }

    private void OnLanguageChanged(string _)
    {
        foreach (var label in _localizedLabels)
            label.Text.text = LocalizationService.GetText(label.Key);
    }

    private void ClearMobileGameplayInput()
    {
        _movement?.ClearMoveInput();
        _shoot?.SetMobileAutoAimDirection(Vector2.zero);
        _autoAim?.SetGameplayActive(false);
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        var child = new GameObject(name, typeof(RectTransform));
        var rect = child.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private readonly struct MobileLabel
    {
        public MobileLabel(TextMeshProUGUI text, string key)
        {
            Text = text;
            Key = key;
        }

        public TextMeshProUGUI Text { get; }
        public string Key { get; }
    }

    private enum MobileButtonStyle
    {
        Action,
        Utility
    }

    private sealed class PlayerPrefsMobileHandStore : IMobileHandPreferenceStore
    {
        public string GetString(string key, string defaultValue) => PlayerPrefs.GetString(key, defaultValue);
        public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);
    }
}
