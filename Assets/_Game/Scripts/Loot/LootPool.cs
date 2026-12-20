using System.Collections.Generic;
using UnityEngine;

public sealed class LootPool : ScriptableObject
{
    [Header("Chests and shops")]
    [SerializeField] private ProjectilePickup projectilePickup;
    [SerializeField] private ProjectileDefinition[] projectiles;
    [SerializeField] private GameObject[] items;

    [Header("Guaranteed chest drops")]
    [SerializeField] private GameObject[] guaranteedItems;

    [Header("Extra shop slot")]
    [SerializeField] private GameObject[] additionalItemPool;

    private static LootPool _shared;
    public static LootPool Shared
    {
        get
        {
            if (_shared == null) _shared = Resources.Load<LootPool>("LootPool");
            return _shared;
        }
    }

    public GameObject[] GuaranteedItems => guaranteedItems;
    public IReadOnlyList<GameObject> Items => items;
    public IReadOnlyList<GameObject> ShopExtras => additionalItemPool;

    public List<GameObject> ChestItems(GameManager run)
    {
        var choices = new List<GameObject>();
        foreach (var item in items)
            if (item != null && !run.PlayerInventory.Contains(item) &&
                !run.GladiatorInventory.Contains(item) && !choices.Contains(item))
                choices.Add(item);

        Shuffle(choices);
        return choices;
    }

    public static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public List<Object> Available(IReadOnlyList<GameObject> overrides)
    {
        var result = new List<Object>();
        var owned = GameManager.Instance?.PlayerInventory;
        if (overrides != null && overrides.Count > 0)
        {
            AddAvailable(overrides);
        }
        else
        {
            AddAvailable(projectiles);
            AddAvailable(items);
        }
        return result;

        void AddAvailable(IReadOnlyList<Object> entries)
        {
            foreach (var item in entries)
                if (item != null && (owned == null || !owned.Contains(item)))
                    result.Add(item);
        }
    }

    public GameObject Spawn(Object item, Vector3 position)
    {
        if (item is ProjectileDefinition definition)
            return DropProjectile(definition, position, 0f).gameObject;
        var prefab = (GameObject)item;
        var drop = Instantiate(prefab, position, Quaternion.identity, FloorManager.RuntimeRoot);
        if (drop.TryGetComponent<InteractablePickup>(out var pickup) && drop.TryGetComponent<IEquipmentEffect>(out _))
            pickup.Item = prefab;
        return drop;
    }

    public ProjectilePickup DropProjectile(ProjectileDefinition definition, Vector3 position, float cooldown)
    {
        var pickup = Instantiate(projectilePickup, position, Quaternion.identity, FloorManager.RuntimeRoot);
        pickup.Configure(definition, cooldown);
        return pickup;
    }
}
