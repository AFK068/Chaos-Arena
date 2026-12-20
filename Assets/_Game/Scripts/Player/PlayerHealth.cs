using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 8;
    [SerializeField, Min(1)] private int absoluteMaxHealth = 10;
    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private float hitFlashDuration = 0.1f;
    [SerializeField] private Color hitFlashColor = new(1f, 0.45f, 0.45f);
    [SerializeField] private float deathDelay = 1.2f;

    public event System.Action Changed;
    public event System.Action OnDamageTaken;
    public event System.Action OnShieldBroken;
    public event System.Action OnPlayerDied;

    public int CurrentHealth { get; private set; }
    public int BaseMaxHealth => maxHealth;
    public int MaxHealth
    {
        get
        {
            int limit = maxHealth;
            foreach (int cap in _healthCaps) limit = Mathf.Min(limit, cap);
            return limit * _healthScale;
        }
    }
    public bool ShieldActive { get; private set; }

    private float _dodgeChance;
    private int _healthScale = 1;
    private readonly List<int> _healthCaps = new();
    private Color _baseColor;
    private Coroutine _flashCoroutine;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        if (playerRenderer == null) playerRenderer = GetComponentInChildren<SpriteRenderer>();
        if (playerRenderer != null) _baseColor = playerRenderer.color;
    }

    public void SetDodgeChance(float amount) => _dodgeChance = Mathf.Clamp01(amount);

    public void GrantShield() => ShieldActive = true;
    public void RemoveShield() => ShieldActive = false;

    public void TakeDamage(int amount)
    {
        if (CurrentHealth == 0 || amount <= 0) return;
        if (ShieldActive)
        {
            RemoveShield();
            OnShieldBroken?.Invoke();
            return;
        }
        if (_dodgeChance > 0f && Random.value < _dodgeChance) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        Changed?.Invoke();
        OnDamageTaken?.Invoke();
        AudioManager.Instance?.PlaySfx(CurrentHealth == 0 && CompareTag("Player") ? SfxCue.PlayerDeath : SfxCue.PlayerHit);
        if (playerRenderer != null)
        {
            if (_flashCoroutine != null) StopCoroutine(_flashCoroutine);
            _flashCoroutine = StartCoroutine(HitFlash());
        }
        if (CurrentHealth == 0) Die();
    }

    public void Heal(int amount)
    {
        if (CurrentHealth == 0 || amount <= 0 || CurrentHealth == MaxHealth) return;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
        Changed?.Invoke();
    }

    public void PrepareForDuel() => Restore(3);

    public void RestoreRun(int maximum, int current)
    {
        maxHealth = Mathf.Clamp(maximum, 1, absoluteMaxHealth);
        CurrentHealth = Mathf.Clamp(current, 1, MaxHealth);
        Changed?.Invoke();
    }

    public void FinishDuel()
    {
        if (ShieldActive)
        {
            RemoveShield();
            OnShieldBroken?.Invoke();
        }
        Restore(1);
    }

    private void Restore(int scale)
    {
        _healthScale = scale;
        CurrentHealth = MaxHealth;
        Changed?.Invoke();
    }

    public void AddMaxHealth(int amount)
    {
        if (CurrentHealth == 0) return;
        maxHealth = Mathf.Clamp(maxHealth + amount, 1, absoluteMaxHealth);
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 1, MaxHealth);
        Changed?.Invoke();
    }

    public void ApplyMaxHealthCap(int cap)
    {
        _healthCaps.Add(Mathf.Max(1, cap));
        CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);
        Changed?.Invoke();
    }

    public void RemoveMaxHealthCap(int cap)
    {
        if (_healthCaps.Remove(cap)) Changed?.Invoke();
    }

    private IEnumerator HitFlash()
    {
        playerRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashDuration);
        playerRenderer.color = _baseColor;
        _flashCoroutine = null;
    }

    private void Die()
    {
        OnPlayerDied?.Invoke();
        if (!CompareTag("Player")) return;
        if (TryGetComponent<PlayerInput>(out var input)) input.enabled = false;
        if (TryGetComponent<PlayerMovement>(out var movement)) movement.enabled = false;
        if (TryGetComponent<PlayerShoot>(out var shoot)) shoot.enabled = false;
        if (TryGetComponent<Rigidbody2D>(out var body))
        {
            body.linearVelocity = Vector2.zero;
            body.bodyType = RigidbodyType2D.Static;
        }

        if (!TryGetComponent<DuelFighter>(out _)) StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(deathDelay);
        GameManager.Instance.GoToGameOver();
    }
}
