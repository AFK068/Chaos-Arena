using UnityEngine;

public class SwiftLegsPickup : MonoBehaviour, IEquipmentEffect
{
    private const float Speed = 1.1f;

    public void OnDrop(GameObject player)
    {
        Destroy(player.GetComponent<SwiftLegsBuff>());
        player.GetComponent<PlayerMovement>().ModifyMoveSpeed(1f / Speed);
    }

    public void OnPickup(GameObject player)
    {
        if (player.GetComponent<SwiftLegsBuff>() != null) return;
        player.AddComponent<SwiftLegsBuff>();
        player.GetComponent<PlayerMovement>()?.ModifyMoveSpeed(Speed);
    }
}

public class SwiftLegsBuff : MonoBehaviour { }
