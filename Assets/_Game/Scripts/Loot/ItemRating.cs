using System.Collections.Generic;
using UnityEngine;
using static ChaosArena.Shared.LocalizationCatalog;

public static class ItemRating
{
    // Both grades are out of ten. Losing the duel ends a run, so it carries more weight.
    public static int Score(string key, IReadOnlyList<GameObject> gear, GameObject removed = null)
    {
        (int boss, int duel) = key switch
        {
            ItemArmorAmulet => (9, 10),
            ItemVoodoo => (9, 9),
            ItemTrackersLens => (7, 9),
            ItemCursedHourglass => (6, 9),
            ItemDeathMask => (7, 7),
            ItemVoidCarapace => (6, 7),
            ItemScrollOfSplitting => (8, 4),
            ItemQuickHands => (6, 6),
            ItemSwiftLegs => (5, 5),
            ItemShardOfRage => (5, 2),
            ItemHollowVein => (3, 3),
            ItemLeechFang => (2, 1),
            _ => (0, 0)
        };

        // Voodoo already pays the same health cost, leaving just the speed bonus.
        if (key == ItemHollowVein)
            for (int i = 0; i < gear.Count; i++)
                if (gear[i] != removed && gear[i].TryGetComponent<VoodooPickup>(out _)) return 7;

        return Mathf.RoundToInt((2 * boss + 3 * duel) / 5f);
    }

    public static int Score(GameObject item, IReadOnlyList<GameObject> gear) =>
        Score(item.GetComponent<ProximityLabel>().ContentKey, gear);
}
