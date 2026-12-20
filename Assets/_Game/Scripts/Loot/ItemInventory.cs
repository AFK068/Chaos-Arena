using System.Collections.Generic;
using UnityEngine;

public sealed class ItemInventory
{
    public const int Capacity = 5;
    private readonly List<GameObject> _items = new(Capacity);
    private readonly HashSet<ProjectileDefinition> _purchasedShots = new();

    public IReadOnlyList<GameObject> Items => _items;
    public bool Full => _items.Count == Capacity;

    public bool Contains(Object item) => item is ProjectileDefinition shot
        ? _purchasedShots.Contains(shot)
        : item is GameObject prefab && _items.Contains(prefab);

    public void RememberPurchase(ProjectileDefinition shot) => _purchasedShots.Add(shot);

    public bool CanAdd(GameObject item, int slot)
    {
        if (item == null || Contains(item) || !item.TryGetComponent<IEquipmentEffect>(out _)) return false;
        return Full ? slot >= 0 && slot < Capacity : slot == -1;
    }

    public bool Add(GameObject item, int slot = -1)
    {
        if (!CanAdd(item, slot)) return false;
        if (Full) _items[slot] = item;
        else _items.Add(item);
        return true;
    }

    public void Clear()
    {
        _items.Clear();
        _purchasedShots.Clear();
    }
}
