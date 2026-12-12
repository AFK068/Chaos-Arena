using UnityEngine;

public class VoodooPickup : MonoBehaviour, IPickupEffect
{
    [SerializeField] private int maxHealthCap = 4;
    [SerializeField] private float damageMultiplier = 2f;

    public void OnPickup(GameObject player)
    {
        if (player.TryGetComponent<VoodooBuff>(out _)) return;
        player.AddComponent<VoodooBuff>();
        player.GetComponent<PlayerHealth>().ApplyMaxHealthCap(maxHealthCap);
        player.GetComponent<PlayerShoot>().ModifyProjectileDamage(damageMultiplier);
    }
}

public sealed class VoodooBuff : MonoBehaviour { }
