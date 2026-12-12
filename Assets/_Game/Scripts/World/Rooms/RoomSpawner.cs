using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public sealed class RoomSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float positionJitter = 0.3f;

    private readonly List<Transform> _available = new();

    public int Spawn(RoomData data, Action onEnemyDied)
    {
        if (data == null || spawnPoints == null || spawnPoints.Length == 0) return 0;

        _available.Clear();
        int spawned = 0;
        if (data.enemyPool != null && data.enemyPool.Length > 0)
        {
            int min = Mathf.Max(1, data.minCount);
            int count = Random.Range(min, Mathf.Max(min, data.maxCount) + 1);
            for (int i = 0; i < count; i++)
            {
                var prefab = data.enemyPool[Random.Range(0, data.enemyPool.Length)];
                if (SpawnOne(prefab, onEnemyDied)) spawned++;
            }
        }
        else if (data.enemies != null)
        {
            foreach (var entry in data.enemies)
                for (int i = 0; i < entry.count; i++)
                    if (SpawnOne(entry.prefab, onEnemyDied)) spawned++;
        }
        return spawned;
    }

    private bool SpawnOne(GameObject prefab, Action onEnemyDied)
    {
        if (prefab == null || !prefab.TryGetComponent<EnemyHealth>(out var template)) return false;

        if (_available.Count == 0) _available.AddRange(spawnPoints);
        int index = Random.Range(0, _available.Count);
        var point = _available[index];
        _available.RemoveAt(index);
        if (point == null) return false;

        Vector3 offset = new(Random.Range(-positionJitter, positionJitter), Random.Range(-positionJitter, positionJitter));
        var enemy = Instantiate(template, point.position + offset, Quaternion.identity, FloorManager.RuntimeRoot);
        if (enemy.TryGetComponent<EnemyAI>(out var ai)) ai.ChasePlayer();
        enemy.Died += onEnemyDied;
        return true;
    }
}
