using UnityEngine;

public class PickupFloat : MonoBehaviour
{
    [Header("Float")]
    [SerializeField] private float floatHeight = 0.15f;
    [SerializeField] private float floatSpeed = 2f;

    [Header("Rotation")]
    [SerializeField] private float swayAngle = 8f;
    [SerializeField] private float swaySpeed = 1.5f;

    [Header("Scale Pulse")]
    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float pulseSpeed = 3f;

    [Header("Rare items")]
    [SerializeField] private bool rare;
    [SerializeField] private float shakeIntensity = 0.05f;
    [SerializeField] private float shakeSpeed = 20f;

    [Header("Shadow")]
    [SerializeField] private SpriteRenderer shadow;

    public Vector3 Origin { get; private set; }

    private Vector3 _baseScale;
    private Vector3 _shadowBaseScale;
    private float _timeOffset;

    public void SetOrigin(Vector3 position) => Origin = position;

    private void Start()
    {
        Origin = transform.position;
        _baseScale = transform.localScale;
        _timeOffset = Random.Range(0f, Mathf.PI * 2f);

        if (shadow != null)
            _shadowBaseScale = shadow.transform.localScale;
    }

    private void Update()
    {
        float t = Time.time + _timeOffset;
        float phase = rare ? t * floatSpeed : Time.time * floatSpeed + _timeOffset;
        float wave = Mathf.Sin(phase);
        var offset = new Vector3(0f, wave * floatHeight, 0f);
        if (rare)
        {
            float noise = t * shakeSpeed;
            offset.x = (Mathf.PerlinNoise(noise, 0f) - 0.5f) * 2f * shakeIntensity;
            offset.y += (Mathf.PerlinNoise(0f, noise) - 0.5f) * 2f * shakeIntensity;
        }

        transform.position = Origin + offset;
        float sway = Mathf.Sin(rare ? t * swaySpeed : Time.time * swaySpeed + _timeOffset);
        transform.rotation = Quaternion.Euler(0f, 0f, sway * swayAngle);
        float pulse = rare ? Mathf.Abs(Mathf.Sin(t * pulseSpeed)) : Mathf.Sin(phase * pulseSpeed * 0.5f);
        transform.localScale = _baseScale * (1f + pulse * pulseAmount);

        if (shadow == null) return;
        float proximity = (1f - wave) * 0.5f;
        shadow.transform.localScale = _shadowBaseScale * Mathf.Lerp(rare ? 0.7f : 0.55f, 1f, proximity);
        if (rare) shadow.transform.rotation = Quaternion.identity;
        var color = shadow.color;
        color.a = rare ? Mathf.Lerp(0.3f, 0.55f, proximity) : Mathf.Lerp(0.15f, 0.45f, proximity);
        shadow.color = color;
    }
}
