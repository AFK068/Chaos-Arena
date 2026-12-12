using UnityEngine;

public class PlayerDeathAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] deathFrames;
    [SerializeField] private float fps = 3f;

    private PlayerHealth _health;

    private void Awake() => _health = GetComponent<PlayerHealth>();
    private void OnEnable() => _health.OnPlayerDied += Play;
    private void OnDisable() => _health.OnPlayerDied -= Play;

    private void Play()
    {
        if (TryGetComponent<Animator>(out var animator)) animator.enabled = false;
        StartCoroutine(SpriteSheetAnimator.PlayOnce(GetComponentInChildren<SpriteRenderer>(), deathFrames, fps));
    }
}
