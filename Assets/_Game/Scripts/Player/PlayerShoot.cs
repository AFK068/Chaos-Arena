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
    private float? _spreadAngle;
    private Homing _homing;

    private Vector2 Aim => manualShootDir.sqrMagnitude >= 0.01f ? manualShootDir : mobileAutoAimDir;
    public bool IsShooting => Aim.sqrMagnitude >= 0.01f;
    public float ShotsPerSecond => _rateBuff / fireRate;
    public float DamageMultiplier => _damageMultiplier;
    public int VolleySize => _spreadAngle.HasValue ? 3 : 1;
    public const float SplitInterval = 2f;
    public DuelFighter Rival { get; set; }

    public void CeaseFire()
    {
        enabled = false;
        manualShootDir = mobileAutoAimDir = Vector2.zero;
        _fireTimer = 0f;
        foreach (var shot in _projectiles.GetComponentsInChildren<Projectile>())
            _pool.Release(shot);
    }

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

    public void OnShoot(InputAction.CallbackContext context) =>
        SetAimDirection(context.ReadValue<Vector2>());
    public void SetAimDirection(Vector2 direction) => manualShootDir = Vector2.ClampMagnitude(direction, 1f);
    public void SetMobileAutoAimDirection(Vector2 direction) => mobileAutoAimDir = Vector2.ClampMagnitude(direction, 1f);

    public void ModifyFireRate(float multiplier) => fireRate *= multiplier;
    public void ModifyProjectileDamage(float multiplier) => _damageMultiplier *= Mathf.Max(0f, multiplier);

    public void EnableHoming(Homing homing) => _homing = homing;

    public void EnableSplit(float spreadAngle)
    {
        if (_spreadAngle.HasValue) return;
        _spreadAngle = spreadAngle;
        ModifyFireRate(SplitInterval);
    }

    public void DisableSplit()
    {
        if (!_spreadAngle.HasValue) return;
        _spreadAngle = null;
        ModifyFireRate(1f / SplitInterval);
    }

    public void SetRageFireRate(float multiplier) => _rateBuff = multiplier;

    private void Update()
    {
        if (Time.timeScale == 0f) return;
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
        _pool.Get().Launch(_pool, _loadout.Current, shootPoint.position, direction, _damageMultiplier, homing, Rival);
    }
}
