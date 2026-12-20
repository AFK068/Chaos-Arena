using System.Collections;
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
    public int MaxHealth => maxHealth;
    public bool ShieldActive { get; private set; }

    private float _dodgeChance;
    private Color _baseColor;
    private Coroutine _flashCoroutine;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        if (playerRenderer == null) playerRenderer = GetComponentInChildren<SpriteRenderer>();
        if (playerRenderer != null) _baseColor = playerRenderer.color;
    }

    public void AddDodgeChance(float amount) =>
        _dodgeChance = Mathf.Max(_dodgeChance, Mathf.Clamp01(amount));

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
        if (CurrentHealth == 0 || amount <= 0 || CurrentHealth == maxHealth) return;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
        Changed?.Invoke();
    }

    public void PrepareForDuel()
    {
        absoluteMaxHealth *= 3;
        maxHealth *= 3;
        CurrentHealth = maxHealth;
        Changed?.Invoke();
    }

    public void AddMaxHealth(int amount)
    {
        if (CurrentHealth == 0) return;
        maxHealth = Mathf.Clamp(maxHealth + amount, 1, absoluteMaxHealth);
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 1, maxHealth);
        Changed?.Invoke();
    }

    public void ApplyMaxHealthCap(int cap)
    {
        absoluteMaxHealth = Mathf.Max(1, cap);
        maxHealth = Mathf.Min(maxHealth, absoluteMaxHealth);
        CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);
        Changed?.Invoke();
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
