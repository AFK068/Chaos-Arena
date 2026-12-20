using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardZone : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float armDelay = 0f;
    [SerializeField] private float damageCooldown = 0.8f;
    [SerializeField] private bool autoDestroyAfterAnimation = true;
    [SerializeField] private float fallbackLifetime = 2f;
    [SerializeField] private float postArmLifetime = 0.5f;

    private readonly Dictionary<PlayerHealth, float> _nextHit = new();
    private float _armedAt;
    private Coroutine _lifetime;

    private void OnEnable() => ArmAfterDelay(armDelay);

    public void ArmAfterDelay(float delay)
    {
        delay = Mathf.Max(0f, delay);
        _armedAt = Time.time + delay;
        _nextHit.Clear();
        if (!autoDestroyAfterAnimation) return;

        float lifetime = fallbackLifetime;
        if (TryGetComponent<SpriteSheetAnimator>(out var animator) && animator.AnimationDuration > 0f)
            lifetime = animator.AnimationDuration;

        float activeTime = Mathf.Max(postArmLifetime, damageCooldown + 0.05f);
        if (_lifetime != null) StopCoroutine(_lifetime);
        _lifetime = StartCoroutine(Expire(Mathf.Max(lifetime, delay + activeTime)));
    }

    private void OnTriggerEnter2D(Collider2D other) => TryDamage(other);
    private void OnTriggerStay2D(Collider2D other) => TryDamage(other);

    private void TryDamage(Collider2D other)
    {
        if (!isActiveAndEnabled || Time.time < _armedAt) return;
        if (!other.TryGetComponent<PlayerHealth>(out var player)) return;
        if (_nextHit.TryGetValue(player, out var ready) && Time.time < ready) return;
        _nextHit[player] = Time.time + Mathf.Max(0.01f, damageCooldown);
        player.TakeDamage(damage);
    }

    private IEnumerator Expire(float lifetime)
    {
        yield return new WaitForSeconds(lifetime);
        Destroy(gameObject);
    }
}
