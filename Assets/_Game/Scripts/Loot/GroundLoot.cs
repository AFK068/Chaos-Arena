using UnityEngine;

// Free drops only. Shops and paired rewards keep their own interaction state.
public sealed class GroundLoot : MonoBehaviour
{
    public RunSave.Drop Data { get; private set; }

    public static void Track(GameObject drop, Object source, Vector2 position)
    {
        drop.AddComponent<GroundLoot>().Data = new RunSave.Drop { id = source.name, position = position };
    }

    public static void Restore(RunSave.Drop saved)
    {
        var pool = LootPool.Shared;
        var drop = pool.Spawn(pool.Find(saved.id), saved.position);
        drop.AddComponent<GroundLoot>().Data = saved;
    }

    public static void Collected(GameObject drop)
    {
        if (drop.TryGetComponent<GroundLoot>(out var loot)) loot.enabled = false;
        if (FloorManager.Instance != null) FloorManager.Instance.RequestSave();
    }
}
