using UnityEngine;

public sealed class PickupAttract : MonoBehaviour
{
    [SerializeField] private float attractSpeed = 5f;
    [SerializeField] private float fadeStartDistance = 0.8f;
    [SerializeField] private float destroyDistance = 0.2f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || !other.TryGetComponent<PlayerWallet>(out _)) return;
        enabled = false;
        StartCoroutine(PickupMotion.Collect(gameObject, other.gameObject, attractSpeed, destroyDistance, fadeStartDistance));
    }
}
