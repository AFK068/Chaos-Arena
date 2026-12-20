using System.Collections.Generic;
using UnityEngine;

public sealed class LootPool : ScriptableObject
{
    private const int MaxChestGap = 2;

    [Header("Chests and shops")]
    [SerializeField] private ProjectilePickup projectilePickup;
    [SerializeField] private ProjectileDefinition defaultProjectile;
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
    public IReadOnlyList<ProjectileDefinition> Projectiles => projectiles;

    // Asset names survive a restart and don't depend on the order in the inspector.
    private Dictionary<string, Object> _byName;

    public Object Find(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (_byName == null)
        {
            _byName = new Dictionary<string, Object> { [defaultProjectile.name] = defaultProjectile };
            foreach (var item in items) _byName[item.name] = item;
            foreach (var shot in projectiles) _byName[shot.name] = shot;
            foreach (var extra in additionalItemPool) _byName[extra.name] = extra;
            foreach (var entry in Resources.Load<CoinDropConfig>("CoinDropConfig").coinPool)
                _byName[entry.prefab.name] = entry.prefab;
        }
        return _byName.GetValueOrDefault(id);
    }

    public List<GameObject> ChestItems(GameManager run)
    {
        var choices = new List<GameObject>();
        foreach (var item in items)
            if (item != null && !run.PlayerInventory.Contains(item) &&
                !run.GladiatorInventory.Contains(item) && !choices.Contains(item))
                choices.Add(item);

        Shuffle(choices);
        if (choices.Count <= 2) return choices;

        // The chest takes the first two items. The editor preview uses the entire list.
        var (first, second) = FindChestPair(choices, run);
        (choices[0], choices[first]) = (choices[first], choices[0]);
        (choices[1], choices[second]) = (choices[second], choices[1]);
        return choices;
    }

    private static (int first, int second) FindChestPair(List<GameObject> choices, GameManager run)
    {
        var rival = run.GladiatorInventory;
        var removed = rival.WeakestWhenFull();
        var scores = choices.ConvertAll(item =>
        {
            var key = item.GetComponent<ProximityLabel>().ContentKey;
            return (hero: ItemRating.Score(key, run.PlayerInventory.Items),
                    rival: ItemRating.Score(key, rival.Items, removed));
        });

        var closest = (0, 1);
        int smallestGap = int.MaxValue;
        for (int i = 0; i < scores.Count; i++)
        for (int j = i + 1; j < scores.Count; j++)
        {
            // Either item can go to the hero, so both splits must be fair.
            int gap = Mathf.Max(Mathf.Abs(scores[i].hero - scores[j].rival),
                                Mathf.Abs(scores[j].hero - scores[i].rival));
            if (gap <= MaxChestGap) return (i, j);
            if (gap >= smallestGap) continue;
            smallestGap = gap;
            closest = (i, j);
        }
        return closest;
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
