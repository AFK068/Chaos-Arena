using UnityEngine;

[System.Serializable]
public struct CoinDropEntry
{
    public GameObject prefab;
    [Range(0f, 1f)] public float weight;
}

public class CoinDrop : MonoBehaviour
{
    [SerializeField] private float spawnRadius = 0.3f;

    private static CoinDropConfig _config;

    public void DropImmediate(Vector3 position)
    {
        if (_config == null) _config = Resources.Load<CoinDropConfig>("CoinDropConfig");
        if (_config == null || _config.coinPool == null || _config.coinPool.Length == 0) return;
        if (Random.value > _config.dropChance) return;

        var prefab = PickWeighted(_config.coinPool);
        if (prefab == null) return;
        var instance = Instantiate(prefab, position, Quaternion.identity, FloorManager.RuntimeRoot);
        var target = position + (Vector3)(Random.insideUnitCircle.normalized * spawnRadius);
        GroundLoot.Track(instance, prefab, target);
        ItemDrop.Throw(instance, target);
    }

    private static GameObject PickWeighted(CoinDropEntry[] pool)
    {
        float roll = Random.value;
        float cumulative = 0f;
        foreach (var entry in pool)
        {
            cumulative += entry.weight;
            if (roll <= cumulative) return entry.prefab;
        }
        return pool[pool.Length - 1].prefab;
    }
}
