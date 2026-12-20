using UnityEngine;

public class CursedHourglassPickup : MonoBehaviour, IEquipmentEffect
{
    public void OnDrop(GameObject player) => Destroy(player.GetComponent<CursedHourglassBuff>());

    public void OnPickup(GameObject player)
    {
        if (player.GetComponent<CursedHourglassBuff>() != null) return;
        player.AddComponent<CursedHourglassBuff>();
    }
}

public class CursedHourglassBuff : MonoBehaviour
{
    private const float SlowRadius = 10f;
    private const float SlowMultiplier = 0.3f;
    private const float SlowDuration = 1.5f;

    private PlayerHealth _health;

    private void Awake()
    {
        _health = GetComponent<PlayerHealth>();
        _health.OnDamageTaken += OnDamage;
    }

    private void OnDestroy()
    {
        if (_health != null) _health.OnDamageTaken -= OnDamage;
    }

    private void OnDamage()
    {
        float rangeSquared = SlowRadius * SlowRadius;
        if (TryGetComponent<DuelFighter>(out var fighter) && fighter.Fighting &&
            (fighter.Position - fighter.Rival.Position).sqrMagnitude <= rangeSquared)
            fighter.Rival.Movement.Slow(SlowMultiplier, SlowDuration);
        foreach (var enemy in EnemyHealth.ActiveEnemies)
        {
            if ((enemy.transform.position - transform.position).sqrMagnitude > rangeSquared) continue;
            enemy.GetComponent<EnemyStatusEffects>().Slow(SlowMultiplier, SlowDuration);
        }
    }
}
