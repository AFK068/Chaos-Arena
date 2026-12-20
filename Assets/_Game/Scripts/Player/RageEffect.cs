using UnityEngine;

[System.Serializable]
public class RageSettings
{
    [Min(0f)] public float duration = 8f;
    [Min(0f)] public float speedMultiplier = 1.5f;
    [Min(0f)] public float fireRateMultiplier = 2f;
    [Min(0f)] public float dashCooldownMultiplier = 2f;
    public GameObject effectPrefab;

    public void Apply(GameObject player)
    {
        if (!player.TryGetComponent<RageEffect>(out var rage))
            rage = player.AddComponent<RageEffect>();
        rage.Activate(this);
    }
}

public sealed class RageEffect : MonoBehaviour
{
    private PlayerMovement _movement;
    private PlayerShoot _shoot;
    private GameObject _visual;
    private float _endsAt;
    public RageSettings Source { get; private set; }

    private void Awake()
    {
        _movement = GetComponent<PlayerMovement>();
        _shoot = GetComponent<PlayerShoot>();
    }

    public void Activate(RageSettings settings)
    {
        Source = settings;
        enabled = true;
        _endsAt = Time.time + settings.duration;
        _movement.SetRageMultipliers(settings.speedMultiplier, settings.dashCooldownMultiplier);
        _shoot.SetRageFireRate(settings.fireRateMultiplier);

        if (_visual != null) Destroy(_visual);
        if (settings.effectPrefab == null) return;
        _visual = Instantiate(settings.effectPrefab, transform);
        _visual.transform.localPosition = new Vector3(0f, 0.8f);
    }

    private void Update()
    {
        if (Time.time >= _endsAt) enabled = false;
    }

    private void OnDisable()
    {
        if (_movement != null) _movement.SetRageMultipliers(1f, 1f);
        if (_shoot != null) _shoot.SetRageFireRate(1f);
        if (_visual != null) Destroy(_visual);
    }
}
