using UnityEngine;

public class HollowVeinPickup : MonoBehaviour, IPickupEffect
{
    public void OnPickup(GameObject player)
    {
        if (player.TryGetComponent<HollowVeinBuff>(out _)) return;
        player.AddComponent<HollowVeinBuff>();
        var health = player.GetComponent<PlayerHealth>();
        int newMax = Mathf.Clamp(health.MaxHealth, 2, 4);
        if (newMax != health.MaxHealth) health.AddMaxHealth(newMax - health.MaxHealth);
        player.GetComponent<PlayerMovement>().ModifyMoveSpeed(1.2f);
    }
}

public sealed class HollowVeinBuff : MonoBehaviour { }
