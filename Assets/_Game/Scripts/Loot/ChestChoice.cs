using ChaosArena.Shared;
using UnityEngine;

public sealed class ChestChoice : MonoBehaviour
{
    private const float Spacing = 4f;

    private bool _opened;

    public bool Open()
    {
        if (_opened) return false;
        _opened = true;
        var items = LootPool.Shared.ChestItems(GameManager.Instance);
        if (items.Count < 2) return false;

        var first = items[0];
        var second = items[1];
        var left = Spawn(first, second, -Spacing);
        var right = Spawn(second, first, Spacing);
        left.OnPurchased += () => Take(first, second, right.gameObject);
        right.OnPurchased += () => Take(second, first, left.gameObject);
        PickupNotificationUI.Show(LocalizationCatalog.ChooseItem);
        return true;
    }

    private InteractablePickup Spawn(GameObject item, GameObject other, float offset)
    {
        var drop = LootPool.Shared.Spawn(item, transform.position + Vector3.right * offset);
        var otherLabel = other.GetComponent<ProximityLabel>();
        drop.GetComponent<ProximityLabel>().Hint = () =>
            LocalizationService.FormatText(LocalizationCatalog.GladiatorGets, otherLabel.ItemName);
        var pickup = drop.GetComponent<InteractablePickup>();
        pickup.RequireContact = true;
        return pickup;
    }

    private static void Take(GameObject hero, GameObject gladiator, GameObject unused)
    {
        GameManager.Instance.PlayerInventory.Add(hero);
        GameManager.Instance.GladiatorInventory.Add(gladiator);
        unused.SetActive(false);
        Destroy(unused);
        PickupNotificationUI.Show(() => LocalizationService.FormatText(LocalizationCatalog.ItemSplit,
            hero.GetComponent<ProximityLabel>().ItemName, gladiator.GetComponent<ProximityLabel>().ItemName));
    }
}
