using System.Collections;
using UnityEngine;

public sealed class EnemyDeathEffect : MonoBehaviour
{
    [SerializeField] private Sprite[] deathFrames;
    [SerializeField] private float fps = 12f;
    [SerializeField] private float lingerDuration = 0.5f;

    private static GameObject _defaultEffect;

    public void Play()
    {
        if (deathFrames == null || deathFrames.Length == 0)
        {
            if (_defaultEffect == null) _defaultEffect = Resources.Load<GameObject>("Effects/DeathEffect");
            if (_defaultEffect != null)
                Instantiate(_defaultEffect, transform.position, Quaternion.identity, FloorManager.RuntimeRoot);
            Destroy(gameObject);
            return;
        }

        if (TryGetComponent<BossTrapSpawner>(out var traps)) traps.Clear();
        var shadow = transform.Find("shadow");
        if (shadow != null) shadow.gameObject.SetActive(false);

        foreach (var behaviour in GetComponentsInChildren<MonoBehaviour>())
        {
            if (behaviour == null) continue;
            if (behaviour == this) continue;
            behaviour.StopAllCoroutines();
            behaviour.enabled = false;
        }

        foreach (var animator in GetComponentsInChildren<Animator>())
            animator.enabled = false;

        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        foreach (var col in GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return SpriteSheetAnimator.PlayOnce(GetComponentInChildren<SpriteRenderer>(), deathFrames, fps);
        float linger = TryGetComponent<EnemyHealth>(out var enemy) && enemy.IsBoss ? 0.3f : lingerDuration;
        yield return new WaitForSeconds(Mathf.Max(0f, linger));
        Destroy(gameObject);
    }
}
