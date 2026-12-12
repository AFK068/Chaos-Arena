using ChaosArena.Shared;
using UnityEngine;

public sealed class RagePickup : MonoBehaviour, IPickupEffect
{
    [SerializeField] private RageSettings rage = new();

    public void OnPickup(GameObject player)
    {
        rage.Apply(player);
        PickupNotificationUI.Show(LocalizationCatalog.PickupRageNotice);
    }
}
