using System;
using System.Collections.Generic;
using ChaosArena.Shared;
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(EnemyStatusEffects), typeof(EnemyDeathEffect))]
public sealed class EnemyHealth : MonoBehaviour, IDamageable
{
    private static readonly HashSet<EnemyHealth> ActiveEnemyRegistry = new();
    public static IReadOnlyCollection<EnemyHealth> ActiveEnemies => ActiveEnemyRegistry;

    [SerializeField, Min(1)] private int maxHealth = 3;
    [SerializeField] private bool isBoss;

    private EnemyStatusEffects _effects;

    public bool IsBoss => isBoss;
    public int CurrentHealth { get; private set; }
    public bool IsAlive => CurrentHealth > 0;
    public event Action<int> Hit;
    public event Action Died;

    private void Awake()
    {
        _effects = GetComponent<EnemyStatusEffects>();
        CurrentHealth = DifficultyScaler.ScaleHp(maxHealth, FloorManager.FloorNumber, isBoss);
    }

    private void OnEnable() => ActiveEnemyRegistry.Add(this);
    private void OnDisable() => ActiveEnemyRegistry.Remove(this);

    public void ApplyHit(HitData hitData)
    {
        if (!IsAlive) return;
        TakeDamage(hitData.Damage);
        if (!IsAlive) return;

        _effects.Apply(hitData);
        if (IsAlive && hitData.Damage > 0) Hit?.Invoke(hitData.Damage);
    }

    internal void TakeDamage(int amount)
    {
        if (!IsAlive || amount <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        if (IsAlive)
        {
            AudioManager.Instance?.PlaySfx(SfxCue.EnemyHit);
            return;
        }

        enabled = false;
        _effects.enabled = false;
        AudioManager.Instance?.PlaySfx(SfxCue.EnemyDeath);
        Died?.Invoke();

        if (TryGetComponent<CoinDrop>(out var coins)) coins.DropImmediate(transform.position);
        GetComponent<EnemyDeathEffect>().Play();
    }
}
