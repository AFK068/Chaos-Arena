using UnityEngine;

[RequireComponent(typeof(SpriteSheetAnimator), typeof(ProximityLabel))]
public sealed class ProjectilePickup : MonoBehaviour, IInteractable
{
    private ProjectileDefinition _definition;
    private float _availableAt;
    private int _price;
    private bool _taken;

    public event System.Action OnPurchased;
    public void SetPrice(int price) => _price = price;

    public void Configure(ProjectileDefinition definition, float cooldown)
    {
        _definition = definition;
        _availableAt = Time.time + cooldown;
        definition.Play(GetComponent<SpriteSheetAnimator>());
        definition.SetLabel(GetComponent<ProximityLabel>());
    }

    public bool CanInteract(GameObject interactor)
    {
        if (_taken || Time.time < _availableAt || interactor == null) return false;
        if (!interactor.TryGetComponent<PlayerProjectileLoadout>(out var loadout) || !loadout.CanSwapTo(_definition))
            return false;
        return _price <= 0 || (interactor.TryGetComponent<PlayerWallet>(out var wallet) && wallet.Coins >= _price);
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (_price > 0 && !interactor.GetComponent<PlayerWallet>().TrySpend(_price)) return;

        _taken = true;
        interactor.GetComponent<PlayerProjectileLoadout>().SwapProjectile(_definition);
        OnPurchased?.Invoke();
        GroundLoot.Collected(gameObject);
        Destroy(gameObject);
    }

    public Vector3 GetInteractionPosition() => transform.position;
}
