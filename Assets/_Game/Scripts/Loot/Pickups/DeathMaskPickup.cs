using UnityEngine;

public sealed class DeathMaskPickup : MonoBehaviour, IPickupEffect
{
    [SerializeField, Range(0f, 1f)] private float triggerChance = 0.2f;
    [SerializeField] private RageSettings rage = new() { duration = 3f };

    public void OnPickup(GameObject player)
    {
        if (player.TryGetComponent<DeathMaskBuff>(out _)) return;
        player.AddComponent<DeathMaskBuff>().Init(rage, triggerChance);
    }
}
