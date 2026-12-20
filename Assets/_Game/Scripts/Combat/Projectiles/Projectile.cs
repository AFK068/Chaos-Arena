using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteSheetAnimator))]
public sealed class Projectile : MonoBehaviour
{
    private Rigidbody2D _body;
    private SpriteSheetAnimator _animator;
    private IObjectPool<Projectile> _pool;
    private ProjectileDefinition _definition;
    private HitData _hit;
    private float _expiresAt;
    private HashSet<IDamageable> _hitTargets;
    private Homing _homing;
    private EnemyHealth _target;
    private DuelFighter _rival;
    private float _nextScan;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _animator = GetComponent<SpriteSheetAnimator>();
    }

    public void Launch(IObjectPool<Projectile> pool, ProjectileDefinition definition,
        Vector3 origin, Vector2 direction, float damageMultiplier, Homing homing, DuelFighter rival = null)
    {
        _pool = pool;
        _definition = definition;
        _hit = definition.CreateHit(damageMultiplier);
        _expiresAt = Time.time + definition.LifeTime;
        _hitTargets?.Clear();
        _homing = homing;
        _rival = rival;
        _target = null;
        _nextScan = 0f;

        gameObject.SetActive(true);
        transform.position = origin;
        _body.position = origin;
        SetDirection(direction.normalized);
        definition.Play(_animator);
    }

    private void SetDirection(Vector2 direction)
    {
        _body.rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _body.linearVelocity = direction * _definition.Speed;
    }

    private void FixedUpdate()
    {
        if (Time.time >= _expiresAt)
        {
            _pool.Release(this);
            return;
        }

        if (_homing.TurnSpeed <= 0f) return;
        Vector2 forward = _body.linearVelocity.normalized;
        Vector2 offset;
        if (_rival != null)
        {
            offset = _rival.Position - _body.position;
            if (!_homing.CanLock(offset, forward)) return;
        }
        else
        {
            if (Time.time >= _nextScan)
            {
                _nextScan = Time.time + 0.2f;
                _target = _homing.FindTarget(_body.position, forward);
            }
            if (_target == null || !_target.IsAlive) return;
            offset = (Vector2)_target.transform.position - _body.position;
        }

        float angle = Vector2.SignedAngle(forward, offset);
        float step = _homing.TurnSpeed * Time.fixedDeltaTime;
        SetDirection(Quaternion.Euler(0f, 0f, Mathf.Clamp(angle, -step, step)) * forward);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled) return;
        if (other.TryGetComponent<IDamageable>(out var target))
        {
            if (target is DuelFighter fighter && fighter != _rival) return;
            if (_definition.Piercing)
            {
                _hitTargets ??= new HashSet<IDamageable>();
                if (!_hitTargets.Add(target)) return;
            }

            target.ApplyHit(_hit);
            if (!_definition.Piercing && isActiveAndEnabled) _pool.Release(this);
        }
        else if (other.CompareTag("Wall"))
        {
            _pool.Release(this);
        }
    }
}
