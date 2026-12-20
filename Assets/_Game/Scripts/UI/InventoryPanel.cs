using System;
using ChaosArena.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed partial class InventoryPanel : MonoBehaviour
{
    private const int Slots = ItemInventory.Capacity;
    private const int DisplaySlots = Slots + 2; // The projectile and the boss move have their own icons.
    private static readonly Color Gold = new Color32(255, 190, 93, 255);
    private static readonly Color Teal = new Color32(112, 235, 219, 255);
    private static readonly Color Cream = new Color32(255, 231, 189, 255);
    private static readonly Color Muted = new Color32(212, 184, 173, 255);

    private sealed class Column
    {
        public FighterInventory Fighter;
        public TMP_Text Name, Health, Damage, Rate, Page;
        public readonly Image[] Frames = new Image[DisplaySlots];
        public readonly Image[] Icons = new Image[DisplaySlots];
        public int Count => Fighter.Entries.Count;
        public int PageSize => Count <= DisplaySlots ? DisplaySlots : DisplaySlots - 1;
        public int First;
    }

    private readonly Column[] _columns = { new(), new() };
    private readonly TMP_Text[,] _statLabels = new TMP_Text[2, 3];
    private InventorySkin _skin;
    private RectTransform _panel, _shortcut, _shadow;
    private GameObject _overlay;
    private TMP_Text _title, _name, _category, _description, _hint, _closeHint;
    private Image _preview;
    private int _side, _index;
    private float _openedAt;

    public bool IsOpen => _overlay != null && _overlay.activeSelf;

    public void Initialize(Action toggle)
    {
        _skin = Resources.Load<InventorySkin>("InventorySkin");
        MessageOverlay.CreateCanvas(gameObject, 150);
        gameObject.AddComponent<GraphicRaycaster>();
        var root = (RectTransform)transform;
        var bag = Picture(root, "Inventory shortcut", null, 0, 0, 38, 34);
        bag.color = Color.clear;
        _shortcut = bag.rectTransform;
        _shortcut.anchorMin = _shortcut.anchorMax = new Vector2(0, MobileControlMath.UseTouchControls ? 1 : 0);
        _shortcut.anchoredPosition = MobileControlMath.UseTouchControls ? new Vector2(88, -306) : new Vector2(95, 92);
        Picture(_shortcut, "Bag", _skin.bag, 19, 13, 16, 14);
        if (!MobileControlMath.UseTouchControls)
            Label(_shortcut, "Tab", 19, 26, 34, 9, 26, Cream).text = "[Tab]";
        Button(bag, toggle);

        var dim = Picture(root, "Inventory overlay", null, 0, 0, 0, 0);
        dim.color = new Color32(8, 4, 17, 200);
        dim.rectTransform.anchorMin = Vector2.zero;
        dim.rectTransform.anchorMax = Vector2.one;
        _overlay = dim.gameObject;
        Button(dim, toggle);
        var shadow = Picture(dim.transform, "Shadow", _skin.frame, 0, 0, 400, 208);
        _shadow = shadow.rectTransform;
        shadow.rectTransform.anchorMin = shadow.rectTransform.anchorMax = Vector2.one * 0.5f;
        shadow.rectTransform.anchoredPosition = new Vector2(0, -16);
        shadow.color = new Color(0, 0, 0, 0.6f);
        var panel = Picture(shadow.transform, "Inventory frame", _skin.frame, 200, 101, 400, 208);
        panel.raycastTarget = true;
        panel.gameObject.AddComponent<InventorySlot>();
        _panel = Box(panel.transform, "Equipment", 200, 104, 400, 208);
        _title = Label(panel.transform, "Title", 200, 21, 112, 18, 44, Cream, large: true);
        var close = Picture(panel.transform, "Close", _skin.close, 376, 21, 22, 22);
        var closeButton = Button(close, toggle);
        closeButton.transition = Selectable.Transition.SpriteSwap;
        closeButton.spriteState = new SpriteState { highlightedSprite = _skin.hover, pressedSprite = _skin.hover };
        close.raycastPadding = Vector4.one * -20;

        BuildColumn(0);
        BuildColumn(1);
        Picture(_panel, "Detail socket", _skin.inset, 43, 177, 36, 36);
        _preview = Picture(_panel, "Detail icon", null, 43, 177, 27, 27);
        _name = Label(_panel, "Item name", 176, 166, 212, 14, 30, Gold, TextAlignmentOptions.Left, true);
        _category = Label(_panel, "Owner", 335, 166, 92, 14, 35, Muted, TextAlignmentOptions.Right);
        _description = Label(_panel, "Effect", 225, 185, 310, 23, 40, Cream, TextAlignmentOptions.Left);
        _description.textWrappingMode = TextWrappingModes.Normal;
        BuildControls(toggle);
        BuildSwap(panel.transform, toggle);
        Close();
    }

    private void BuildControls(Action toggle)
    {
        if (MobileControlMath.UseTouchControls)
        {
            _hint = Label(_panel, "Tap", 200, 222, 360, 15, 36, Cream);
            return;
        }

        var left = Picture(_panel, "Previous item", _skin.arrow, 122, 222, 16, 14);
        var right = Picture(_panel, "Next item", _skin.arrow, 140, 222, 16, 14);
        right.rectTransform.localScale = new Vector3(-1, 1, 1);
        Button(left, () => Step(-1));
        Button(right, () => Step(1));
        _hint = Label(_panel, "Select", 172, 221, 39, 14, 36, Cream, TextAlignmentOptions.Left);
        var tab = Picture(_panel, "Return to game", _skin.key, 235, 222, 24, 14);
        Label(tab.transform, "Tab", 12, 6, 21, 10, 32, Gold).text = "Tab";
        Button(tab, toggle);
        _closeHint = Label(_panel, "Close hint", 276, 221, 46, 14, 36, Cream, TextAlignmentOptions.Left);
    }

    private void BuildColumn(int side)
    {
        var col = _columns[side];
        int dx = side * 192;
        bool hero = side == 0;
        Picture(_panel, hero ? "Hero" : "Gladiator", hero ? _skin.hero : _skin.gladiator,
            dx + 43, 69, hero ? 29 : 38, hero ? 33 : 38);
        col.Name = Label(_panel, "Name", dx + 128, 45, 106, 13, 34, hero ? Gold : Teal, TextAlignmentOptions.Left, true);
        col.Health = Stat(0, "health");
        col.Damage = Stat(1, "damage");
        col.Rate = Stat(2, "rate");
        TMP_Text Stat(int row, string key)
        {
            int y = 60 + row * 16;
            _statLabels[side, row] = Label(_panel, key, dx + 117, y, 54, 14, 39, Muted, TextAlignmentOptions.Left);
            return Label(_panel, key + " value", dx + 163, y, 40, 14, 24, Cream, TextAlignmentOptions.Right, true);
        }

        for (int i = 0; i < DisplaySlots; i++)
        {
            int slot = i;
            var frame = Picture(_panel, $"Slot {side}-{i}", _skin.empty, 0, 126, 34, 34);
            col.Frames[i] = frame;
            col.Icons[i] = Picture(frame.transform, "Icon", null, 17, 17, 20, 20);
            frame.raycastTarget = true;
            var action = frame.gameObject.AddComponent<InventorySlot>();
            action.Focus = () => Inspect(side, slot, false);
            action.Click = () => Inspect(side, slot, true);
        }
        col.Page = Label(col.Frames[^1].transform, "More", 17, 23, 26, 10, 28, Gold);
    }

    public void Open(GameObject player, Room boss)
    {
        _columns[0].Fighter = new FighterInventory(GameManager.Instance, player, true);
        _columns[1].Fighter = FighterInventory.Gladiator(GameManager.Instance, boss);
        Show(false);
        _hint.text = Text(MobileControlMath.UseTouchControls ? "tap" : "select");
        if (_closeHint != null) _closeHint.text = Text("close");
        foreach (var col in _columns)
        {
            col.First = 0;
            var data = col.Fighter;
            col.Name.text = data.Name;
            col.Health.text = $"{data.Health}/{data.MaxHealth}";
            col.Damage.text = data.Volley == 1 ? data.Damage.ToString() : $"{data.Damage}x{data.Volley}";
            var rate = data.Rate.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
            if (LocalizationService.Language != "en") rate = rate.Replace('.', ',');
            col.Rate.text = LocalizationService.FormatText("inventory.perSecond", rate);
        }
        foreach (var label in _statLabels) label.text = Text(label.name);
        Select(0, 0);
    }

    private void Show(bool swapping)
    {
        _panel.gameObject.SetActive(!swapping);
        _swap.gameObject.SetActive(swapping);
        _title.text = Text(swapping ? "swap" : "title");
        _overlay.SetActive(true);
        _openedAt = Time.unscaledTime;
        EventSystem.current?.SetSelectedGameObject(null);
        AudioManager.Instance?.PlaySfx(SfxCue.UiClick);
    }

    public void Close()
    {
        _confirmSwap = null;
        _overlay.SetActive(false);
    }

    public void ShowShortcut(bool show) => _shortcut.gameObject.SetActive(show);

    private void Inspect(int side, int slot, bool clicked)
    {
        var col = _columns[side];
        if (slot == col.PageSize)
        {
            if (clicked) Select(side, col.First + col.PageSize < col.Count ? col.First + col.PageSize : 0);
            return;
        }
        if (col.First + slot < col.Count) Select(side, col.First + slot);
    }

    private void Select(int side, int index)
    {
        _side = side;
        _index = index;
        var col = _columns[side];
        col.First = index / col.PageSize * col.PageSize;
        var item = col.Fighter.Entries[index];
        _preview.sprite = item.Icon;
        _name.text = item.Title;
        _name.color = side == 0 ? Gold : Teal;
        _description.text = item.Description;
        _category.text = $"{col.Fighter.Name}  ·  {item.Kind}";
        for (int s = 0; s < 2; s++) DrawSlots(s);
    }

    private void DrawSlots(int side)
    {
        var col = _columns[side];
        col.Page.text = col.Count <= DisplaySlots ? "" : $"{col.First / col.PageSize + 1}/{(col.Count - 1) / col.PageSize + 1}";
        int visible = Mathf.Clamp(col.Count, Slots, DisplaySlots);
        float scale = (float)Slots / visible;
        for (int i = 0; i < DisplaySlots; i++)
        {
            var frame = col.Frames[i];
            frame.gameObject.SetActive(i < visible);
            if (i >= visible) continue;
            float x = 104 + side * 192 + (i - (visible - 1) * 0.5f) * 35 * scale;
            frame.rectTransform.anchoredPosition = new Vector2(x, -126) * 4;
            var icon = col.Icons[i];
            int pos = col.First + i;
            bool next = i == col.PageSize;
            bool selected = side == _side && _index == pos && !next;
            frame.sprite = selected ? side == 0 ? _skin.gold : _skin.teal :
                pos < col.Count || next ? _skin.slot : _skin.empty;
            frame.rectTransform.localScale = Vector3.one * (scale * (selected ? 1f : 0.9f));
            icon.enabled = next || pos < col.Count;
            icon.sprite = next ? _skin.next : icon.enabled ? col.Fighter.Entries[pos].Icon : null;
            icon.rectTransform.anchoredPosition = new Vector2(68, next ? -50 : -68);
            icon.rectTransform.localScale = Vector3.one * (next ? 0.55f : 1f);
        }
    }

    private void Update()
    {
        if (MobileControlMath.UseTouchControls && _shortcut.gameObject.activeSelf)
        {
            var safe = Screen.safeArea;
            var anchor = new Vector2(safe.xMin / Screen.width, safe.yMax / Screen.height);
            if (_shortcut.anchorMin != anchor) _shortcut.anchorMin = _shortcut.anchorMax = anchor;
        }
        if (!IsOpen) return;
        float t = Mathf.Clamp01((Time.unscaledTime - _openedAt) / 0.14f);
        _shadow.localScale = Vector3.one * (1f - 0.04f * (1f - t) * (1f - t));
        var k = Keyboard.current;
        var pad = Gamepad.current;
        float scroll = Mouse.current?.scroll.ReadValue().y ?? 0;
        bool left = k?.leftArrowKey.wasPressedThisFrame == true || pad?.dpad.left.wasPressedThisFrame == true || scroll > 0;
        bool right = k?.rightArrowKey.wasPressedThisFrame == true || pad?.dpad.right.wasPressedThisFrame == true || scroll < 0;
        if (left || right) Step(left ? -1 : 1);
        else if (_confirmSwap != null)
        {
            if (Time.frameCount != _swapOpenedFrame &&
                (k?.eKey.wasPressedThisFrame == true || k?.fKey.wasPressedThisFrame == true || k?.enterKey.wasPressedThisFrame == true ||
                 pad?.buttonSouth.wasPressedThisFrame == true))
                ConfirmSwap();
        }
        else if (k?.upArrowKey.wasPressedThisFrame == true || k?.downArrowKey.wasPressedThisFrame == true ||
                 pad?.dpad.up.wasPressedThisFrame == true || pad?.dpad.down.wasPressedThisFrame == true)
            Select(1 - _side, Mathf.Min(_index, _columns[1 - _side].Count - 1));
    }

    private void Step(int direction)
    {
        int next = _index + direction;
        if (_confirmSwap != null)
        {
            SelectSwap((next + Slots) % Slots);
            return;
        }
        if (next < 0) Select(1 - _side, _columns[1 - _side].Count - 1);
        else if (next == _columns[_side].Count) Select(1 - _side, 0);
        else Select(_side, next);
    }

    private static string Text(string key) => LocalizationService.GetText("inventory." + key);

    private static Button Button(Image image, Action action)
    {
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() => action());
        return button;
    }

    // Layout uses the native pixel grid of the frame artwork.
    private static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
    {
        var box = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        box.SetParent(parent, false);
        box.anchorMin = box.anchorMax = new Vector2(0, 1);
        box.anchoredPosition = new Vector2(x, -y) * 4;
        box.sizeDelta = new Vector2(w, h) * 4;
        return box;
    }

    private static Image Picture(Transform parent, string name, Sprite sprite, float x, float y, float w, float h)
    {
        var image = Box(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    private TMP_Text Label(Transform parent, string name, float x, float y, float w, float h, float size,
        Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center, bool large = false)
    {
        var text = Box(parent, name, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        text.font = large ? TMP_Settings.defaultFontAsset : _skin.body;
        text.color = color;
        text.alignment = alignment;
        text.fontSize = text.fontSizeMax = size;
        text.fontSizeMin = size * 0.68f;
        text.enableAutoSizing = true;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return text;
    }
}
