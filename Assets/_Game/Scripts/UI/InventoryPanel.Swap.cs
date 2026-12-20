using System;
using ChaosArena.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class InventoryPanel
{
    private RectTransform _swap;
    private GameObject _incoming;
    private Action<int> _confirmSwap;
    private int _swapOpenedFrame;
    private readonly Image[] _slots = new Image[Slots];
    private readonly Image[] _icons = new Image[Slots];
    private readonly Image[] _portraits = new Image[2];
    private readonly TMP_Text[] _roles = new TMP_Text[2], _titles = new TMP_Text[2], _effects = new TMP_Text[2];
    private TMP_Text _cancel, _replace, _chooseSlot;
    private Image _coin;
    private TMP_Text _price;

    private void BuildSwap(Transform frame, Action cancel)
    {
        _swap = Box(frame, "Swap", 200, 104, 400, 208);
        for (int i = 0; i < 2; i++)
        {
            int x = i * 192;
            _portraits[i] = Picture(_swap, "Item", null, x + 43, 68, 32, 32);
            // Extend a clean strip of the frame over the baked-in combat stats.
            var detail = Box(_swap, "Comparison", x + 130, 76, 120, 50).gameObject.AddComponent<RawImage>();
            detail.texture = _skin.frame.texture;
            detail.raycastTarget = false;
            var rect = _skin.frame.textureRect;
            detail.uvRect = new Rect((rect.x + x + 73) / detail.texture.width, (rect.yMax - 51) / detail.texture.height,
                117f / detail.texture.width, 12f / detail.texture.height);
            _roles[i] = Label(_swap, "Action", x + 132, 45, 114, 13, 37, i == 0 ? Gold : Teal, TextAlignmentOptions.Left);
            _titles[i] = Label(_swap, "Item title", x + 132, 61, 114, 17, 28, Cream, TextAlignmentOptions.Left, true);
            _effects[i] = Label(_swap, "Item effect", x + 132, 87, 114, 32, 34, Muted, TextAlignmentOptions.TopLeft);
            _titles[i].textWrappingMode = _effects[i].textWrappingMode = TextWrappingModes.Normal;
        }

        for (int i = 0; i < Slots; i++)
        {
            int slot = i;
            var image = Picture(_swap, $"Swap slot {i}", _skin.slot, 108 + 46 * i, 126, 38, 38);
            _slots[i] = image;
            _icons[i] = Picture(image.transform, "Icon", null, 19, 19, 23, 23);
            image.raycastTarget = true;
            var action = image.gameObject.AddComponent<InventorySlot>();
            action.Focus = action.Click = () => SelectSwap(slot);
        }

        var left = Picture(_swap, "Previous", _skin.arrow, 65, 126, 22, 19);
        var right = Picture(_swap, "Next", _skin.arrow, 335, 126, 22, 19);
        right.rectTransform.localScale = new Vector3(-1, 1, 1);
        left.raycastPadding = right.raycastPadding = Vector4.one * -24;
        Button(left, () => Step(-1));
        Button(right, () => Step(1));
        _cancel = SwapButton(124, 112, _skin.slot, "Esc", cancel);
        _replace = SwapButton(267, 148, _skin.gold, "E", ConfirmSwap);
        _coin = Picture(_replace.transform.parent, "Coin", _skin.coin, 114, 15, 13, 13);
        _price = Label(_coin.transform, "Price", 23, 6, 18, 12, 31, Gold, large: true);
        _chooseSlot = Label(_swap, "Swap hint", 200, 221, 340, 16, 40, Cream);
    }

    private TMP_Text SwapButton(int x, int width, Sprite background, string key, Action action)
    {
        var image = Picture(_swap, "Swap " + key, background, x, 176, width, 30);
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 0.25f;
        Button(image, action);
        int offset = 0;
        if (!MobileControlMath.UseTouchControls)
        {
            Picture(image.transform, "Key", _skin.key, 23, 15, 24, 14);
            Label(image.transform, "Shortcut", 23, 14, 22, 11, 34, Gold).text = key;
            offset = 28;
        }
        return Label(image.transform, "Action", (width + offset) / 2f, 14, width - offset - 20, 16, 32, Cream, large: true);
    }

    public void OpenSwap(GameObject incoming, int price, Action<int> confirm)
    {
        _swapOpenedFrame = Time.frameCount;
        _confirmSwap = confirm;
        _incoming = incoming;
        _chooseSlot.text = Text("chooseSlot");
        _cancel.text = Text("cancel");
        _replace.text = Text("replace");
        _coin.gameObject.SetActive(price > 0);
        _price.text = price.ToString();
        float rightEdge = price > 0 ? 105 : 138;
        _replace.rectTransform.offsetMax = new Vector2(rightEdge * 4, _replace.rectTransform.offsetMax.y);
        var items = GameManager.Instance.PlayerInventory.Items;
        for (int i = 0; i < Slots; i++) _icons[i].sprite = items[i].GetComponent<SpriteRenderer>().sprite;
        SelectSwap(0);
        Show(true);
    }

    private void SelectSwap(int slot)
    {
        _index = slot;
        for (int i = 0; i < Slots; i++)
        {
            _slots[i].sprite = i == slot ? _skin.gold : _skin.slot;
            _slots[i].rectTransform.localScale = Vector3.one * (i == slot ? 1.1f : 0.9f);
        }
        var items = GameManager.Instance.PlayerInventory.Items;
        ShowItem(0, new FighterInventory.Entry(items[slot], items));
        ShowItem(1, new FighterInventory.Entry(_incoming, items, items[slot]));
    }

    private void ShowItem(int side, FighterInventory.Entry entry)
    {
        _roles[side].text = $"{Text(side == 0 ? "drop" : "take")}  ·  {entry.Kind}";
        _portraits[side].sprite = entry.Icon;
        _titles[side].text = entry.Title;
        _effects[side].text = entry.Description.Contains('\n') ? entry.Description : entry.Description.Replace(" · ", "\n");
    }

    private void ConfirmSwap() => _confirmSwap?.Invoke(_index);
}
