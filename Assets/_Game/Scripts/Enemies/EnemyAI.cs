using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(AIPath), typeof(ContactDamage))]
public sealed class EnemyAI : MonoBehaviour
{
    [SerializeField] private float aggroRange = 10f;
    [SerializeField] private bool alwaysChase;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 5f;
    [SerializeField] private bool canLeavePatrolArea;
    [SerializeField] private float patrolRadius = 5f;

    private AIPath _path;
    private EnemyStatusEffects _effects;
    private Transform _player;
    private Vector3 _origin;
    private Vector3 _patrolPoint;
    private bool _chasing;

    private void Start()
    {
        _path = GetComponent<AIPath>();
        _effects = GetComponent<EnemyStatusEffects>();
        _player = FloorManager.Player;
        _origin = _patrolPoint = transform.position;
    }

    public void ChasePlayer() => alwaysChase = true;

    private void Update()
    {
        if (_player == null) return;

        bool chase = alwaysChase || (_player.position - transform.position).sqrMagnitude <= aggroRange * aggroRange;
        if (!chase && (_chasing || (transform.position - _patrolPoint).sqrMagnitude < 0.25f))
        {
            Vector3 center = canLeavePatrolArea ? transform.position : _origin;
            TryPatrolPoint(center, patrolRadius, out _patrolPoint);
        }

        _chasing = chase;
        _path.maxSpeed = (chase ? chaseSpeed : patrolSpeed) * _effects.SpeedMultiplier;
        _path.destination = chase ? _player.position : _patrolPoint;
    }

    public static bool TryPatrolPoint(Vector3 center, float radius, out Vector3 point)
    {
        point = center;
        if (AstarPath.active == null) return false;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            Vector3 offset = (Vector3)Random.insideUnitCircle * radius;
            var node = AstarPath.active.GetNearest(center + offset).node;
            if (node == null || !node.Walkable) continue;
            point = (Vector3)node.position;
            return true;
        }
        return false;
    }
}
