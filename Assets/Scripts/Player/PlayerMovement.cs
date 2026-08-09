using System.Collections;
using ChaosArena.Platform;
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
    [SerializeField] private int dashCharges = 1;
    [SerializeField] private int maxDashCharges = 3;
    [SerializeField] private TrailRenderer trail;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private Vector2 _lastNonZeroMoveDirection;
    private float _lastNonZeroMoveTime = float.NegativeInfinity;
    private Vector2 _lastFacingDirection = Vector2.down;
    private Animator _animator;
    private PlayerShoot _playerShoot;

    private bool _isFacingRight = true;
    private bool _isDashing = false;

    private int _currentCharges;
    private float[] _chargesCooldown;
    private float _recoveryTimer;

    public bool IsDashing => _isDashing;
    public int MaxCharges => dashCharges;
    public int AbsoluteMaxCharges => maxDashCharges;
    public float[] ChargesCooldownNormalized => _chargesCooldown;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _playerShoot = GetComponent<PlayerShoot>();
        InitCharges(dashCharges);
    }

    private void InitCharges(int count)
    {
        _chargesCooldown = new float[count];
        for (int i = 0; i < count; i++)
            _chargesCooldown[i] = 1f;
        _currentCharges = count;
        _recoveryTimer = 0f;
    }

    public bool RestoreDashCharge()
    {
        if (_currentCharges >= dashCharges)
            return false;

        for (int i = 0; i < _chargesCooldown.Length; i++)
        {
            if (_chargesCooldown[i] < 1f)
            {
                _chargesCooldown[i] = 1f;
                _currentCharges++;
                _recoveryTimer = 0f;
                return true;
            }
        }

        return false;
    }

    private bool _rageActive;
    private Coroutine _rageCoroutine;

    public void ApplyRageBuff(float speedMult, float dashMult, float duration)
    {
        if (_rageCoroutine != null) StopCoroutine(_rageCoroutine);
        _rageCoroutine = StartCoroutine(RageBuffRoutine(speedMult, dashMult, duration));
    }

    private IEnumerator RageBuffRoutine(float speedMult, float dashMult, float duration)
    {
        if (!_rageActive)
        {
            moveSpeed *= speedMult;
            dashCooldown /= dashMult;
            _rageActive = true;
        }
        yield return new WaitForSeconds(duration);
        moveSpeed /= speedMult;
        dashCooldown *= dashMult;
        _rageActive = false;
    }

    public void ModifyMoveSpeed(float multiplier) => moveSpeed *= multiplier;

    public void AddDashCharge()
    {
        if (dashCharges >= maxDashCharges) return;
        dashCharges++;
        _currentCharges++;
        var newCooldowns = new float[dashCharges];
        for (int i = 0; i < _chargesCooldown.Length; i++)
            newCooldowns[i] = _chargesCooldown[i];
        newCooldowns[dashCharges - 1] = 1f;
        _chargesCooldown = newCooldowns;
    }

    private void Update()
    {
        if (dashCharges != _chargesCooldown.Length)
            InitCharges(dashCharges);

        // Находим самый левый пустой слот — он восстанавливается
        int leftmost = -1;
        for (int i = 0; i < _chargesCooldown.Length; i++)
        {
            if (_chargesCooldown[i] < 1f) { leftmost = i; break; }
        }

        if (leftmost >= 0)
        {
            _recoveryTimer += Time.deltaTime;
            _chargesCooldown[leftmost] = Mathf.Clamp01(_recoveryTimer / dashCooldown);

            if (_recoveryTimer >= dashCooldown)
            {
                _chargesCooldown[leftmost] = 1f;
                _currentCharges++;
                _recoveryTimer = 0f;
            }
        }
        else
        {
            _recoveryTimer = 0f;
        }
    }

    private void FixedUpdate()
    {
        if (_isDashing) return;

        _rb.linearVelocity = _moveInput * moveSpeed;

        if (_playerShoot != null && !_playerShoot.IsShooting && _moveInput.sqrMagnitude > 0.01f)
            _lastFacingDirection = _moveInput.normalized;

        UpdateAnimation();
    }

    public void UpdateAnimation()
    {
        _animator.SetFloat("Horizontal", _lastFacingDirection.x);
        _animator.SetFloat("Vertical", _lastFacingDirection.y);

        Vector2 moveDirection = _moveInput;

        if (_moveInput.sqrMagnitude > 0.01f && _lastFacingDirection.sqrMagnitude > 0.01f)
        {
            float dot = Vector2.Dot(_moveInput.normalized, _lastFacingDirection);
            if (dot < 0)
                moveDirection = -_moveInput;
        }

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

    /// <summary>Clears touch movement and its dash fallback on pause/orientation exit.</summary>
    public void ClearMoveInput()
    {
        _moveInput = Vector2.zero;
        _lastNonZeroMoveDirection = Vector2.zero;
        _lastNonZeroMoveTime = float.NegativeInfinity;
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        TryDash();
    }

    public void TryDash()
    {
        TryDash(_moveInput);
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
        direction = Vector2.ClampMagnitude(direction, 1f);
        if (_isDashing || _currentCharges <= 0 || direction.sqrMagnitude < 0.01f) return;

        int slot = -1;
        for (int i = _chargesCooldown.Length - 1; i >= 0; i--)
        {
            if (_chargesCooldown[i] >= 1f) { slot = i; break; }
        }
        if (slot == -1) return;

        _currentCharges--;
        _chargesCooldown[slot] = 0f;

        // Сбрасываем таймер только если это первый потраченный заряд
        if (_currentCharges == dashCharges - 1)
            _recoveryTimer = 0f;

        AudioManager.Instance?.PlaySfx(SfxCue.Dash);
        StartCoroutine(DashRoutine(direction));
    }

    private IEnumerator DashRoutine(Vector2 direction)
    {
        _isDashing = true;
        trail.emitting = true;
        _rb.linearVelocity = direction * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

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
