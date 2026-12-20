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
        var save = FloorManager.Instance.Checkpoint;
        save.chestOpened = true;
        save.choice = new[] { first.name, second.name };
        Offer(first, second);
        PickupNotificationUI.Show(LocalizationCatalog.ChooseItem);
        return true;
    }

    private void Start()
    {
        var save = FloorManager.Instance.Checkpoint;
        if (!save.chestOpened) return;
        if (save.choice.Length == 2)
            Offer((GameObject)LootPool.Shared.Find(save.choice[0]), (GameObject)LootPool.Shared.Find(save.choice[1]));
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void Offer(GameObject first, GameObject second)
    {
        var left = Spawn(first, second, -Spacing);
        var right = Spawn(second, first, Spacing);
        left.OnPurchased += () => Take(first, second, right.gameObject);
        right.OnPurchased += () => Take(second, first, left.gameObject);
    }

    private InteractablePickup Spawn(GameObject item, GameObject other, float offset)
    {
        var drop = LootPool.Shared.Spawn(item, transform.position + Vector3.right * offset);
        var otherLabel = other.GetComponent<ProximityLabel>();
        drop.GetComponent<ProximityLabel>().Hint = () =>
        {
            var rival = GameManager.Instance.GladiatorInventory;
            var removed = rival.WeakestWhenFull();
            int score = ItemRating.Score(otherLabel.ContentKey, rival.Items, removed);
            string reward = $"{otherLabel.ItemName} ({score}/10)";
            if (removed == null) return LocalizationService.FormatText(LocalizationCatalog.GladiatorGets, reward);
            string lost = $"{removed.GetComponent<ProximityLabel>().ItemName} ({ItemRating.Score(removed, rival.Items)}/10)";
            return LocalizationService.GetText("duel.rival") + $"\n+ {reward}\n- {lost}";
        };
        var pickup = drop.GetComponent<InteractablePickup>();
        pickup.RequireContact = true;
        return pickup;
    }

    private static void Take(GameObject hero, GameObject gladiator, GameObject unused)
    {
        FloorManager.Instance.Checkpoint.choice = System.Array.Empty<string>();
        GameManager.Instance.GladiatorInventory.Add(gladiator);
        unused.SetActive(false);
        Destroy(unused);
        PickupNotificationUI.Show(() => LocalizationService.FormatText(LocalizationCatalog.ItemSplit,
            hero.GetComponent<ProximityLabel>().ItemName, gladiator.GetComponent<ProximityLabel>().ItemName));
    }
}
