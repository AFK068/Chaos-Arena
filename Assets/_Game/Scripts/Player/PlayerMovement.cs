using System.Collections;
using ChaosArena.Shared;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 3f;
    [SerializeField, Min(1)] private int dashCharges = 1;
    [SerializeField] private TrailRenderer trail;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private Vector2 _lastNonZeroMoveDirection;
    private float _lastNonZeroMoveTime = float.NegativeInfinity;
    private Vector2 _lastFacingDirection = Vector2.down;
    private Animator _animator;
    private PlayerShoot _playerShoot;

    private bool _isFacingRight = true;
    private bool _isDashing;
    private bool _locked;
    private float _slowUntil;
    private float _slowFactor;

    private int _currentCharges;
    private float _speedMultiplier = 1f;
    private float _recoveryMultiplier = 1f;
    private float _recoveryTimer;

    public int DashCharges => dashCharges;
    public int AvailableCharges => _currentCharges;
    public bool IsDashing => _isDashing;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _playerShoot = GetComponent<PlayerShoot>();
        _currentCharges = dashCharges;
    }

    public void RefillDashCharges()
    {
        _currentCharges = dashCharges;
        _recoveryTimer = 0f;
    }

    public bool RestoreDashCharge()
    {
        if (_currentCharges >= dashCharges) return false;
        _currentCharges++;
        _recoveryTimer = 0f;
        return true;
    }

    public void SetRageMultipliers(float speed, float recovery)
    {
        _speedMultiplier = speed;
        _recoveryMultiplier = recovery;
    }

    public void ModifyMoveSpeed(float multiplier) => moveSpeed *= multiplier;

    private void Update()
    {
        if (_currentCharges >= dashCharges) return;
        _recoveryTimer += Time.deltaTime * _recoveryMultiplier;
        if (_recoveryTimer >= dashCooldown) RestoreDashCharge();
    }

    private void FixedUpdate()
    {
        if (_isDashing || _locked) return;

        float slow = Time.time < _slowUntil ? _slowFactor : 1f;
        _rb.linearVelocity = _moveInput * (moveSpeed * _speedMultiplier * slow);

        if (_playerShoot != null && !_playerShoot.IsShooting && _moveInput.sqrMagnitude > 0.01f)
            _lastFacingDirection = _moveInput.normalized;

        if (_animator != null) UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        _animator.SetFloat("Horizontal", _lastFacingDirection.x);
        _animator.SetFloat("Vertical", _lastFacingDirection.y);

        var moveDirection = Vector2.Dot(_moveInput, _lastFacingDirection) < 0f ? -_moveInput : _moveInput;
        _animator.SetFloat("MoveX", moveDirection.x);
        _animator.SetFloat("MoveY", moveDirection.y);
        _animator.SetFloat("Speed", _moveInput.sqrMagnitude);

        if (_lastFacingDirection.x > 0 && !_isFacingRight) Flip();
        else if (_lastFacingDirection.x < 0 && _isFacingRight) Flip();
    }

    public void SetFacingDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.01f)
            _lastFacingDirection = direction.normalized;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        SetMoveInput(context.ReadValue<Vector2>());
    }

    public void SetMoveInput(Vector2 moveInput)
    {
        _moveInput = Vector2.ClampMagnitude(moveInput, 1f);
        if (_moveInput.sqrMagnitude < 0.01f)
            return;

        _lastNonZeroMoveDirection = _moveInput.normalized;
        _lastNonZeroMoveTime = Time.unscaledTime;
    }

    public void ClearMoveInput()
    {
        _moveInput = Vector2.zero;
        _lastNonZeroMoveDirection = Vector2.zero;
        _lastNonZeroMoveTime = float.NegativeInfinity;
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.started) TryDash(_moveInput);
    }

    /// <summary>Touch dash may use a just-released stick direction, unlike manual Dash.</summary>
    public void TryMobileDash()
    {
        var direction = MobileControlMath.ResolveOneThumbDashDirection(
            _moveInput.x, _moveInput.y,
            _lastNonZeroMoveDirection.x, _lastNonZeroMoveDirection.y,
            _lastNonZeroMoveTime, Time.unscaledTime);
        TryDash(new Vector2(direction.X, direction.Y));
    }

    public void TryDash(Vector2 direction)
    {
        if (Time.timeScale == 0f || _locked) return;
        if (_isDashing || _currentCharges <= 0 || direction.sqrMagnitude < 0.01f) return;

        _currentCharges--;
        AudioManager.Instance?.PlaySfx(SfxCue.Dash);
        Burst(direction, dashSpeed, dashDuration);
    }

    public void SetLocked(bool locked)
    {
        _locked = locked;
        if (!locked) return;
        StopAllCoroutines();
        _isDashing = false;
        trail.emitting = false;
        _rb.linearVelocity = Vector2.zero;
        ClearMoveInput();
        if (_animator != null) UpdateAnimation();
    }

    public void Slow(float factor, float seconds)
    {
        _slowFactor = factor;
        _slowUntil = Time.time + seconds;
    }

    public void Burst(Vector2 direction, float speed, float duration)
    {
        if (_locked) return;
        StopAllCoroutines();
        StartCoroutine(DashRoutine(direction * speed, duration));
    }

    private IEnumerator DashRoutine(Vector2 velocity, float duration)
    {
        _isDashing = true;
        trail.emitting = true;
        _rb.linearVelocity = velocity;

        yield return new WaitForSeconds(duration);

        trail.emitting = false;
        _isDashing = false;
    }

    private void Flip()
    {
        _isFacingRight = !_isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}
