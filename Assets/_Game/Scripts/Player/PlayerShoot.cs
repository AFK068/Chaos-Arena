using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

[RequireComponent(typeof(PlayerProjectileLoadout))]
public sealed class PlayerShoot : MonoBehaviour
{
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField, Min(0.01f)] private float fireRate = 0.3f;

    private PlayerMovement _movement;
    private PlayerProjectileLoadout _loadout;
    private Transform _projectiles;
    private ObjectPool<Projectile> _pool;
    private Vector2 manualShootDir;
    private Vector2 mobileAutoAimDir;
    private float _fireTimer;
    private float _damageMultiplier = 1f;
    private float _rateBuff = 1f;
    private Coroutine _rateRoutine;
    private float? _spreadAngle;
    private Homing _homing;

    private Vector2 Aim => manualShootDir.sqrMagnitude >= 0.01f ? manualShootDir : mobileAutoAimDir;
    public bool IsShooting => Aim.sqrMagnitude >= 0.01f;

    private void Awake()
    {
        _movement = GetComponent<PlayerMovement>();
        _loadout = GetComponent<PlayerProjectileLoadout>();
        if (shootPoint == null) shootPoint = transform;
        _projectiles = new GameObject("Projectiles").transform;
        _pool = new ObjectPool<Projectile>(
            () => Instantiate(projectilePrefab, _projectiles),
            actionOnRelease: shot => shot.gameObject.SetActive(false),
            actionOnDestroy: shot => { if (shot != null) Destroy(shot.gameObject); },
            defaultCapacity: 16, maxSize: 64);
    }

    private void OnDestroy()
    {
        _pool?.Dispose();
        if (_projectiles != null) Destroy(_projectiles.gameObject);
    }

    public void OnShoot(InputAction.CallbackContext context) => SetShootDirection(context.ReadValue<Vector2>());
    public void SetShootDirection(Vector2 direction) => manualShootDir = Vector2.ClampMagnitude(direction, 1f);
    public void SetMobileAutoAimDirection(Vector2 direction) => mobileAutoAimDir = Vector2.ClampMagnitude(direction, 1f);

    public void ModifyFireRate(float multiplier) => fireRate *= multiplier;
    public void ModifyProjectileDamage(float multiplier) => _damageMultiplier *= Mathf.Max(0f, multiplier);

    public void EnableHoming(Homing homing) => _homing = homing;

    public void EnableSplit(float spreadAngle)
    {
        if (_spreadAngle.HasValue) return;
        _spreadAngle = spreadAngle;
        ModifyFireRate(2f);
    }

    public void ApplyFireRateBuff(float multiplier, float duration)
    {
        if (_rateRoutine != null) StopCoroutine(_rateRoutine);
        _rateRoutine = StartCoroutine(FireRateRoutine(multiplier, duration));
    }

    private IEnumerator FireRateRoutine(float multiplier, float duration)
    {
        _rateBuff = multiplier;
        yield return new WaitForSeconds(duration);
        _rateBuff = 1f;
        _rateRoutine = null;
    }

    private void Update()
    {
        _fireTimer += Time.deltaTime;
        if (!IsShooting || _fireTimer * _rateBuff < fireRate) return;
        _fireTimer = 0f;
        Shoot(Aim);
    }

    private void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null || _loadout.Current == null) return;

        _movement?.SetFacingDirection(direction);
        Fire(direction, _homing);
        if (_spreadAngle.HasValue)
        {
            Fire(Quaternion.Euler(0f, 0f, _spreadAngle.Value) * direction);
            Fire(Quaternion.Euler(0f, 0f, -_spreadAngle.Value) * direction);
        }
        AudioManager.Instance?.PlaySfx(SfxCue.Shoot);
    }

    private void Fire(Vector2 direction, Homing homing = default)
    {
        _pool.Get().Launch(_pool, _loadout.Current, shootPoint.position, direction, _damageMultiplier, homing);
    }
}
