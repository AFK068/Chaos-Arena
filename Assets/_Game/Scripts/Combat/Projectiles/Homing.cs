using UnityEngine;

public readonly struct Homing
{
    public readonly float TurnSpeed;
    private readonly float _rangeSquared;
    private readonly float _minDot;

    public Homing(float turnSpeed, float seekAngle, float maxRange)
    {
        TurnSpeed = turnSpeed;
        _rangeSquared = maxRange * maxRange;
        _minDot = Mathf.Cos(seekAngle * Mathf.Deg2Rad);
    }

    public bool CanLock(Vector2 offset, Vector2 forward) =>
        offset.sqrMagnitude <= _rangeSquared && Vector2.Dot(forward, offset.normalized) >= _minDot;

    public EnemyHealth FindTarget(Vector2 origin, Vector2 forward)
    {
        EnemyHealth nearest = null;
        float bestDistance = _rangeSquared;
        foreach (var enemy in EnemyHealth.ActiveEnemies)
        {
            if (enemy == null || !enemy.IsAlive) continue;

            Vector2 offset = (Vector2)enemy.transform.position - origin;
            float distance = offset.sqrMagnitude;
            if (distance > bestDistance || !CanLock(offset, forward)) continue;

            bestDistance = distance;
            nearest = enemy;
        }
        return nearest;
    }
}
