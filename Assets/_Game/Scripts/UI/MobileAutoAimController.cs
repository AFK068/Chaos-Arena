using ChaosArena.Shared;
using UnityEngine;

/// <summary>
/// Runtime-only touch aim source. It does not own projectile firing: it merely
/// supplies a direction to PlayerShoot while touch gameplay is live.
/// </summary>
public sealed class MobileAutoAimController : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float targetRange = 12f;
    [SerializeField, Range(0.10f, 0.15f)] private float scanInterval = 0.12f;
    [SerializeField, Range(0.5f, 0.99f)] private float switchDistanceRatio = 0.85f;

    private PlayerShoot _shoot;
    private Camera _camera;
    private EnemyHealth _target;
    private float _nextScanTime;
    private int _wallsMask;
    private bool _gameplayActive;

    private void Awake()
    {
        _shoot = GetComponent<PlayerShoot>();
        _wallsMask = LayerMask.GetMask("Walls");
    }

    private void OnDisable() => Clear();

    public void SetGameplayActive(bool active)
    {
        _gameplayActive = active;
        if (!active)
            Clear();
        else
            _nextScanTime = 0f;
    }

    private void Update()
    {
        if (!_gameplayActive)
            return;

        if (_shoot.Rival != null)
        {
            var offset = _shoot.Rival.transform.position - transform.position;
            _shoot.SetMobileAutoAimDirection(_shoot.Rival.Fighting ? offset.normalized : Vector3.zero);
            return;
        }

        var camera = GetCamera();
        if (camera == null)
        {
            Clear();
            return;
        }

        if (!TryGetDistance(_target, camera, out float distance)) Clear();
        if (Time.unscaledTime < _nextScanTime) return;

        _nextScanTime = Time.unscaledTime + scanInterval;
        foreach (var candidate in EnemyHealth.ActiveEnemies)
        {
            if (candidate == _target || !TryGetDistance(candidate, camera, out float next)) continue;
            if (_target != null && !MobileControlMath.ShouldSwitchAutoAimTarget(distance, next, switchDistanceRatio))
                continue;

            _target = candidate;
            distance = next;
        }
        ApplyTargetDirection();
    }

    private bool TryGetDistance(EnemyHealth enemy, Camera camera, out float distanceSquared)
    {
        distanceSquared = 0f;
        if (enemy == null || !enemy.isActiveAndEnabled || !enemy.IsAlive) return false;

        Vector3 position = enemy.transform.position;
        distanceSquared = ((Vector2)(position - transform.position)).sqrMagnitude;
        return distanceSquared <= targetRange * targetRange && IsInViewport(position, camera) &&
               !IsWallBlocking(transform.position, position);
    }

    private Camera GetCamera()
    {
        if (_camera == null || !_camera.isActiveAndEnabled)
            _camera = Camera.main;
        return _camera;
    }

    private static bool IsInViewport(Vector3 worldPosition, Camera camera)
    {
        var viewport = camera.WorldToViewportPoint(worldPosition);
        return viewport.z >= 0f && viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f;
    }

    private bool IsWallBlocking(Vector3 from, Vector3 to)
    {
        return _wallsMask != 0 && Physics2D.Linecast(from, to, _wallsMask).collider != null;
    }

    private void ApplyTargetDirection()
    {
        if (_target == null)
        {
            _shoot?.SetMobileAutoAimDirection(Vector2.zero);
            return;
        }

        var direction = (Vector2)(_target.transform.position - transform.position);
        _shoot?.SetMobileAutoAimDirection(direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.zero);
    }

    private void Clear()
    {
        _target = null;
        _shoot?.SetMobileAutoAimDirection(Vector2.zero);
    }
}
