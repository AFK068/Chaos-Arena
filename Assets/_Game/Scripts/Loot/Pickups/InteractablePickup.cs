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
    public GameObject Item { get; internal set; }

    public event System.Action OnPurchased;

    private bool _interacted;
    private float _availableAt;

    public bool CanInteract(GameObject interactor)
    {
        if (!isActiveAndEnabled || _interacted || interactor == null || Time.time < _availableAt) return false;
        if (Item != null && GameManager.Instance.PlayerInventory.Contains(Item)) return false;
        if (RequireContact && !GetComponent<Collider2D>().OverlapPoint(interactor.transform.position)) return false;
        return price <= 0 || (interactor.TryGetComponent<PlayerWallet>(out var wallet) && wallet.Coins >= price);
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (Item != null && GameManager.Instance.PlayerInventory.Full)
        {
            FindFirstObjectByType<PauseMenu>()?.ChooseReplacement(Item, price, slot =>
            {
                if (this != null && CanInteract(interactor)) Take(interactor, slot);
            });
            return;
        }
        Take(interactor, -1);
    }

    private void Take(GameObject player, int slot)
    {
        var inventory = GameManager.Instance?.PlayerInventory;
        if (Item != null && !inventory.CanAdd(Item, slot)) return;
        if (price > 0 && !player.GetComponent<PlayerWallet>().TrySpend(price)) return;
        _interacted = true;
        if (Item != null)
        {
            var removed = slot >= 0 ? inventory.Items[slot] : null;
            inventory.Add(Item, slot);
            if (removed != null) Drop(player, removed);
            Item.GetComponent<IEquipmentEffect>().OnPickup(player);
        }

        if (Item == null && price > 0)
            foreach (var effect in GetComponents<IPickupEffect>()) effect.OnPickup(player);
        OnPurchased?.Invoke();
        GroundLoot.Collected(gameObject);
        StartCoroutine(Collect(player));
    }

    private void Drop(GameObject player, GameObject removed)
    {
        removed.GetComponent<IEquipmentEffect>().OnDrop(player);
        var origin = player.transform.position;
        var drop = LootPool.Shared.Spawn(removed, origin);
        drop.GetComponent<InteractablePickup>()._availableAt = Time.time + 0.45f;
        var target = transform.position;
        if ((target - origin).sqrMagnitude < 0.25f) target = origin + Vector3.down * 0.65f;
        GroundLoot.Track(drop, removed, target);
        ItemDrop.Throw(drop, target);
    }

    public Vector3 GetInteractionPosition() => transform.position;

    private IEnumerator Collect(GameObject player)
    {
        if (Item != null || price > 0)
        {
            yield return PickupMotion.Fly(gameObject, player.transform, attractSpeed, destroyDistance, 1f);
            Destroy(gameObject);
        }
        else yield return PickupMotion.Collect(gameObject, player, attractSpeed, destroyDistance, 1f);
        if (player != null && player.TryGetComponent<PlayerInteractor>(out var interactor))
            interactor.PlayPickupFeedback(playerShakeDuration, playerShakeMagnitude);
    }
}
