using ChaosArena.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class DuelHud : MonoBehaviour
{
    private DuelFighter _hero, _rival;
    private TMP_Text _message, _key, _heroName, _rivalName, _rivalTitle;
    private Image _icon;
    private Canvas _canvas;
    private PauseMenu _pause;
    private int _seconds = -1;

    public void Bind(DuelFighter hero, DuelFighter rival)
    {
        _hero = hero;
        _rival = rival;
        _canvas = MessageOverlay.CreateCanvas(gameObject, 45, 1920f);
        _pause = FindFirstObjectByType<PauseMenu>();
        if (_pause != null) _pause.OverlayVisibilityChanged += SetHidden;
        gameObject.AddComponent<GraphicRaycaster>();
        _message = Text("Countdown", new Vector2(0f, 115f), 800, 54, TextAlignmentOptions.Center, true);

        _icon = Badge(hero.Move.icon, -1);
        _icon.raycastTarget = true;
        var button = _icon.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(hero.TryCast);
        Badge(rival.Move.icon, 1);
        _key = Text("Key", new Vector2(-203f, 121f), 260, 21, TextAlignmentOptions.Right);
        _rivalTitle = Text("Opponent", new Vector2(203f, 121f), 260, 21, TextAlignmentOptions.Left);
        _heroName = Text("Hero move", new Vector2(-210f, 80f), 274, 20, TextAlignmentOptions.Right);
        _rivalName = Text("Rival move", new Vector2(210f, 80f), 274, 20, TextAlignmentOptions.Left);
        _rivalTitle.color = new Color32(93, 235, 219, 255);
        _key.color = new Color32(255, 195, 86, 255);
        Refresh(null);
        LocalizationService.Instance.LanguageChanged += Refresh;
    }

    private void SetHidden(bool hidden) => _canvas.enabled = !hidden;

    private void OnDestroy()
    {
        if (_pause != null) _pause.OverlayVisibilityChanged -= SetHidden;
        if (LocalizationService.Instance != null) LocalizationService.Instance.LanguageChanged -= Refresh;
    }

    private void Refresh(string language)
    {
        _heroName.text = _hero.Move.Name;
        _rivalName.text = _rival.Move.Name;
        _rivalTitle.text = LocalizationService.GetText("duel.rival");
        _seconds = -1;
    }

    private void Update()
    {
        int seconds = Mathf.CeilToInt(_hero.Cooldown);
        if (seconds == _seconds) return;
        _seconds = seconds;
        _icon.color = seconds == 0 ? Color.white : Color.gray;
        _key.text = seconds > 0 ? seconds.ToString() : MobileControlMath.UseTouchControls
            ? LocalizationService.GetText("duel.use") : "[Q]";
    }

    public void Announce(string text) => _message.text = text;

    private Image Badge(Sprite sprite, int side)
    {
        var image = new GameObject("Medal").AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        image.rectTransform.SetParent(transform, false);
        image.rectTransform.anchorMin = image.rectTransform.anchorMax = new Vector2(0.5f, 0f);
        image.rectTransform.sizeDelta = new Vector2(84f, 84f);
        image.rectTransform.anchoredPosition = new Vector2(side * 394f, 106f);
        return image;
    }

    private TMP_Text Text(string label, Vector2 position, float width, float size,
        TextAlignmentOptions alignment, bool center = false)
    {
        var box = new GameObject(label, typeof(RectTransform));
        var rect = (RectTransform)box.transform;
        rect.SetParent(transform, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, center ? 0.5f : 0f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(width, center ? 84f : 36f);
        var text = MessageOverlay.CreateText(box, size, out var group);
        group.alpha = 1f;
        text.fontSharedMaterial = Resources.Load<Material>("TooltipText");
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return text;
    }
}
