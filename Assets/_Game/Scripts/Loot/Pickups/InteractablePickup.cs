using System.Collections;
using UnityEngine;

public class InteractablePickup : MonoBehaviour, IInteractable
{
    [SerializeField] private float attractSpeed = 6f;
    [SerializeField] private float destroyDistance = 0.2f;
    [SerializeField] private float playerShakeDuration = 0.3f;
    [SerializeField] private float playerShakeMagnitude = 0.08f;
    [SerializeField] private int price = 0;

    public void SetPrice(int p) => price = p;
    public bool RequireContact { get; set; }

    public event System.Action OnPurchased;

    private bool _interacted;

    public bool CanInteract(GameObject interactor)
    {
        if (!isActiveAndEnabled || _interacted || interactor == null) return false;
        if (RequireContact && !GetComponent<Collider2D>().OverlapPoint(interactor.transform.position)) return false;
        return price <= 0 || (interactor.TryGetComponent<PlayerWallet>(out var wallet) && wallet.Coins >= price);
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (price > 0 && !interactor.GetComponent<PlayerWallet>().TrySpend(price)) return;

        _interacted = true;
        OnPurchased?.Invoke();
        StartCoroutine(Collect(interactor));
    }

    public Vector3 GetInteractionPosition() => transform.position;

    private IEnumerator Collect(GameObject player)
    {
        yield return PickupMotion.Collect(gameObject, player, attractSpeed, destroyDistance, 1f);
        if (player != null && player.TryGetComponent<PlayerInteractor>(out var interactor))
            interactor.PlayPickupFeedback(playerShakeDuration, playerShakeMagnitude);
    }
}
