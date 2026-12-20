using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class BossTrapSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] trapPrefabs;
    [SerializeField, Min(0.1f)] private float spawnInterval = 2f;
    [SerializeField] private float spawnRadius = 0.8f;
    [SerializeField] private float armDelay = 0.3f;
    [SerializeField] private float warnDelay = 0.8f;
    [SerializeField] private Vector2 warningOffset;

    private readonly List<GameObject> _traps = new();
    private float _nextSpawn;

    private void OnEnable() => _nextSpawn = Time.time + spawnInterval;

    private void Update()
    {
        if (Time.time < _nextSpawn) return;
        _nextSpawn = Time.time + spawnInterval;

        var player = FloorManager.ClosestFighter(transform.position);
        if (player == null || trapPrefabs == null || trapPrefabs.Length == 0) return;

        var prefab = trapPrefabs[Random.Range(0, trapPrefabs.Length)];
        Vector3 offset = Random.insideUnitCircle * spawnRadius;
        Vector3 position = player.position + offset;
        if (Physics2D.OverlapPoint(position, LayerMask.GetMask("Walls")))
            position = player.position - offset;
        if (prefab != null) StartCoroutine(Spawn(prefab, position));
    }

    private IEnumerator Spawn(GameObject prefab, Vector3 position)
    {
        if (warnDelay > 0f)
        {
            SpawnEffect.Play(position + (Vector3)warningOffset);
            yield return new WaitForSeconds(warnDelay);
        }

        _traps.RemoveAll(trap => trap == null);
        var trap = Instantiate(prefab, position, prefab.transform.rotation, FloorManager.RuntimeRoot);
        if (trap.TryGetComponent<HazardZone>(out var hazard)) hazard.ArmAfterDelay(armDelay);
        _traps.Add(trap);
    }

    public void Clear()
    {
        StopAllCoroutines();
        foreach (var trap in _traps)
            if (trap != null) Destroy(trap);
        _traps.Clear();
    }

    private void OnDestroy() => Clear();
}
