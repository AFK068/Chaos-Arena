using System.Collections.Generic;
using UnityEngine;

public sealed class GladiatorLoadout
{
    private readonly List<GameObject> _items = new(ItemInventory.Capacity);
    public IReadOnlyList<GameObject> Items => _items;
    public bool Contains(GameObject item) => _items.Contains(item);
    public void Clear() => _items.Clear();

    public void Roll(int floor, IReadOnlyList<GameObject> pool)
    {
        Clear();
        int count = Mathf.Clamp(floor - 1, 0, ItemInventory.Capacity);
        if (count == 0) return;
        var choices = new List<GameObject>(pool);
        LootPool.Shuffle(choices);
        foreach (var item in choices)
        {
            Add(item);
            if (_items.Count == count) break;
        }
    }

    public GameObject WeakestWhenFull()
    {
        if (_items.Count < ItemInventory.Capacity) return null;
        var weakest = _items[0];
        int lowest = ItemRating.Score(weakest, _items);
        for (int i = 1; i < _items.Count; i++)
        {
            int score = ItemRating.Score(_items[i], _items);
            if (score >= lowest) continue;
            weakest = _items[i];
            lowest = score;
        }
        return weakest;
    }

    public void Add(GameObject item)
    {
        if (item == null || Contains(item) || !item.TryGetComponent<IEquipmentEffect>(out _)) return;
        var removed = WeakestWhenFull();
        if (removed != null) _items.Remove(removed);
        _items.Add(item);
    }
}
