using System;
using ChaosArena.Shared;
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(EnemyHealth))]
public sealed class ContactDamage : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 1;
    [SerializeField, Min(0.01f)] private float cooldown = 0.8f;

    private EnemyHealth _health;
    private int _scaledDamage;
    private float _readyAt;

    public event Action HitPlayer;
    public bool CoolingDown => Time.time < _readyAt;

    private void Awake()
    {
        _health = GetComponent<EnemyHealth>();
        _scaledDamage = DifficultyScaler.ScaleDamage(damage, FloorManager.FloorNumber, _health.IsBoss);
    }

    private void OnCollisionStay2D(Collision2D collision) => TryHit(collision.collider);
    private void OnTriggerStay2D(Collider2D other) => TryHit(other);

    public void TryHit(Collider2D other)
    {
        if (!isActiveAndEnabled || !_health.IsAlive || CoolingDown) return;
        if (!other.TryGetComponent<PlayerHealth>(out var player)) return;

        _readyAt = Time.time + cooldown;
        player.TakeDamage(_scaledDamage);
        HitPlayer?.Invoke();
    }
}
