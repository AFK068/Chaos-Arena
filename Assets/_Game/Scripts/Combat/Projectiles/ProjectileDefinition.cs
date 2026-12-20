using UnityEngine;

[CreateAssetMenu(menuName = "Chaos Arena/Projectile", fileName = "New Projectile")]
public sealed class ProjectileDefinition : ScriptableObject
{
    [Header("Pickup")]
    [SerializeField] private string contentKey;
    [SerializeField, TextArea] private string labelText;

    [Header("Appearance")]
    [SerializeField] private Sprite[] frames;
    [SerializeField, Min(0)] private float framesPerSecond = 8f;

    [Header("Flight")]
    [SerializeField, Min(0.01f)] private float speed = 10f;
    [SerializeField, Min(0.01f)] private float lifeTime = 2f;
    [SerializeField, Min(1)] private int damage = 1;
    [SerializeField] private bool piercing;

    [Header("On hit")]
    [SerializeField] private DebuffType debuffType;
    [SerializeField, Min(0)] private float debuffDuration = 1f;
    [SerializeField, Min(0)] private float debuffPower;
    [SerializeField, Min(0.01f)] private float debuffTickInterval = 0.5f;
    [SerializeField] private GameObject debuffEffectPrefab;

    public float Speed => speed;
    public float LifeTime => lifeTime;
    public bool Piercing => piercing;
    public Sprite Icon => frames[0];
    public string ContentKey => contentKey;

    public HitData CreateHit(float multiplier)
    {
        int scaledDamage = Mathf.Max(1, Mathf.RoundToInt(damage * multiplier));
        return new HitData(scaledDamage, debuffType, debuffDuration, debuffPower * multiplier,
            debuffTickInterval, debuffEffectPrefab);
    }

    public void Play(SpriteSheetAnimator animator) => animator.Play(frames, framesPerSecond);

    public void SetLabel(ProximityLabel label) =>
        label.SetContent(contentKey, string.IsNullOrWhiteSpace(labelText) ? name : labelText);
}
