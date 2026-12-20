using UnityEngine;

public sealed class DeathMaskBuff : MonoBehaviour
{
    private RageSettings _rage;
    private PlayerHealth _health;
    private float _chance;
    private float _readyAt;

    public void Init(RageSettings rage, float chance)
    {
        _rage = rage;
        _chance = chance;
        _health = GetComponent<PlayerHealth>();
        _health.OnDamageTaken += TriggerRage;
    }

    private void OnDestroy()
    {
        if (_health != null) _health.OnDamageTaken -= TriggerRage;
        if (TryGetComponent<RageEffect>(out var rage) && rage.Source == _rage) rage.enabled = false;
    }

    private void TriggerRage()
    {
        if (Time.time < _readyAt || Random.value > _chance) return;
        _readyAt = Time.time + _rage.duration;
        _rage.Apply(gameObject);
    }
}
