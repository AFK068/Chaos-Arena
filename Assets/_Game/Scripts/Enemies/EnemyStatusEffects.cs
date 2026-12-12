using ChaosArena.Shared;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyStatusEffects : MonoBehaviour
{
    [System.Serializable]
    private struct EffectOverride
    {
        public DebuffType type;
        public GameObject prefab;
        public Vector2 offset;
        public Vector2 scale;
    }

    [SerializeField] private EffectOverride[] effects;
    [SerializeField] private float hitFlashDuration = 0.08f;
    [SerializeField] private Color defaultHitColor = new(1f, 0.45f, 0.45f);
    [SerializeField] private Color poisonHitColor = new(0.45f, 1f, 0.45f);
    [SerializeField] private Color frozenHitColor = new(0.45f, 0.75f, 1f);
    [SerializeField] private Color burnHitColor = new(1f, 0.4f, 0f);
    [SerializeField, Range(0, 1)] private float debuffTintStrength = 0.35f;
    [SerializeField, Range(0, 1)] private float freezeSlowMultiplier = 0.3f;
    [SerializeField, Range(0, 1)] private float poisonSlowMultiplier = 0.7f;

    private EnemyHealth _health;
    private SpriteRenderer _sprite;
    private Color _baseColor;
    private float _flashUntil;
    private float _frozenUntil;
    private DamageOverTime _poison;
    private DamageOverTime _burn;
    private GameObject _iceEffect;
    private GameObject _poisonEffect;
    private GameObject _burnEffect;

    private float _slowUntil;
    private float _slowMultiplier;

    public float SpeedMultiplier
    {
        get
        {
            float now = Time.time;
            float speed = now < _slowUntil ? _slowMultiplier : 1f;
            if (now < _frozenUntil) speed = Mathf.Min(speed, freezeSlowMultiplier);
            if (_poison.Active(now)) speed = Mathf.Min(speed, poisonSlowMultiplier);
            return speed;
        }
    }

    public void Slow(float multiplier, float duration)
    {
        _slowUntil = Time.time + duration;
        _slowMultiplier = Mathf.Clamp01(multiplier);
    }

    private void Awake()
    {
        _health = GetComponent<EnemyHealth>();
        _sprite = GetComponentInChildren<SpriteRenderer>();
        if (_sprite != null) _baseColor = _sprite.color;
        enabled = false;
    }

    public void Apply(HitData hit)
    {
        float now = Time.time;
        if (enabled) Tick(now);
        if (!_health.IsAlive) return;

        enabled = true;
        _flashUntil = now + hitFlashDuration;
        Color flash = defaultHitColor;
        switch (hit.DebuffType)
        {
            case DebuffType.Frozen:
                _frozenUntil = now + hit.DebuffDuration;
                Show(ref _iceEffect, hit);
                flash = frozenHitColor;
                break;
            case DebuffType.Poison:
                _poison.Apply(now, hit.DebuffDuration, hit.DebuffPower, hit.DebuffTickInterval);
                Show(ref _poisonEffect, hit);
                flash = poisonHitColor;
                break;
            case DebuffType.Burn:
                _burn.Apply(now, hit.DebuffDuration, hit.DebuffPower, hit.DebuffTickInterval);
                Show(ref _burnEffect, hit);
                flash = burnHitColor;
                break;
        }

        if (_sprite != null) _sprite.color = flash;
    }

    private void Update() => Tick(Time.time);

    private void Tick(float now)
    {
        _health.TakeDamage(_poison.Tick(now) + _burn.Tick(now));
        if (!_health.IsAlive) return;

        bool frozen = now < _frozenUntil;
        bool poisoned = _poison.Active(now);
        bool burning = _burn.Active(now);
        if (!frozen) Hide(ref _iceEffect);
        if (!poisoned) Hide(ref _poisonEffect);
        if (!burning) Hide(ref _burnEffect);

        if (now < _flashUntil) return;
        if (!frozen && !poisoned && !burning)
        {
            enabled = false;
            return;
        }

        Color tint = frozen ? frozenHitColor : poisoned ? poisonHitColor : burnHitColor;
        if (_sprite != null) _sprite.color = Color.Lerp(_baseColor, tint, debuffTintStrength);
    }

    private void Show(ref GameObject instance, HitData hit)
    {
        if (instance != null || _sprite == null) return;
        GameObject prefab = hit.DebuffEffectPrefab;
        Vector2 offset = Vector2.zero;
        Vector2 scale = Vector2.zero;
        if (effects != null)
        {
            foreach (var effect in effects)
            {
                if (effect.type != hit.DebuffType) continue;
                if (effect.prefab != null) prefab = effect.prefab;
                offset = effect.offset;
                scale = effect.scale;
                break;
            }
        }
        if (prefab == null) return;

        instance = Instantiate(prefab, transform.position + (Vector3)offset, Quaternion.identity);
        if (scale != Vector2.zero) instance.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        instance.transform.SetParent(transform, true);
        if (instance.TryGetComponent<SpriteRenderer>(out var renderer))
        {
            renderer.sortingLayerID = _sprite.sortingLayerID;
            renderer.sortingOrder = _sprite.sortingOrder + 1;
        }
    }

    private static void Hide(ref GameObject effect)
    {
        if (effect == null) return;
        Destroy(effect);
        effect = null;
    }

    private void OnDisable()
    {
        if (_sprite != null) _sprite.color = _baseColor;
        Hide(ref _iceEffect);
        Hide(ref _poisonEffect);
        Hide(ref _burnEffect);
    }
}
