using UnityEngine;

public class QuickHandsPickup : MonoBehaviour, IEquipmentEffect
{
    public const float RateMultiplier = 1.1f;

    public void OnPickup(GameObject player)
    {
        if (player.GetComponent<QuickHandsBuff>() != null) return;
        player.AddComponent<QuickHandsBuff>();
        player.GetComponent<PlayerShoot>()?.ModifyFireRate(1f / RateMultiplier);
    }

    public void OnDrop(GameObject player)
    {
        Destroy(player.GetComponent<QuickHandsBuff>());
        player.GetComponent<PlayerShoot>().ModifyFireRate(RateMultiplier);
    }
}

public class QuickHandsBuff : MonoBehaviour { }
