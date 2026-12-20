using UnityEngine;

public class HollowVeinPickup : MonoBehaviour, IEquipmentEffect
{
    public const int HealthCap = 4;
    private const float Speed = 1.2f;

    public void OnPickup(GameObject player)
    {
        if (player.TryGetComponent<HollowVeinBuff>(out _)) return;
        player.AddComponent<HollowVeinBuff>();
        player.GetComponent<PlayerHealth>().ApplyMaxHealthCap(HealthCap);
        player.GetComponent<PlayerMovement>().ModifyMoveSpeed(Speed);
    }

    public void OnDrop(GameObject player)
    {
        Destroy(player.GetComponent<HollowVeinBuff>());
        player.GetComponent<PlayerHealth>().RemoveMaxHealthCap(HealthCap);
        player.GetComponent<PlayerMovement>().ModifyMoveSpeed(1f / Speed);
    }
}

public sealed class HollowVeinBuff : MonoBehaviour { }
