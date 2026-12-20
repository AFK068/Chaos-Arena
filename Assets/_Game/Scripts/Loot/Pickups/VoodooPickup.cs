using UnityEngine;

public class VoodooPickup : MonoBehaviour, IEquipmentEffect
{
    [SerializeField] private int maxHealthCap = 4;
    [SerializeField, Min(0.01f)] private float damageMultiplier = 2f;

    public int MaxHealthCap => maxHealthCap;
    public float DamageMultiplier => damageMultiplier;

    public void OnPickup(GameObject player)
    {
        if (player.TryGetComponent<VoodooBuff>(out _)) return;
        player.AddComponent<VoodooBuff>();
        player.GetComponent<PlayerHealth>().ApplyMaxHealthCap(maxHealthCap);
        player.GetComponent<PlayerShoot>().ModifyProjectileDamage(damageMultiplier);
    }

    public void OnDrop(GameObject player)
    {
        Destroy(player.GetComponent<VoodooBuff>());
        player.GetComponent<PlayerHealth>().RemoveMaxHealthCap(maxHealthCap);
        player.GetComponent<PlayerShoot>().ModifyProjectileDamage(1f / damageMultiplier);
    }
}

public sealed class VoodooBuff : MonoBehaviour { }
