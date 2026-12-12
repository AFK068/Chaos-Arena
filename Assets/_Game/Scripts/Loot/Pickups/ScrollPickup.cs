using UnityEngine;

public sealed class ScrollPickup : MonoBehaviour, IPickupEffect
{
    [SerializeField] private float spreadAngle = 20f;

    public void OnPickup(GameObject player) => player.GetComponent<PlayerShoot>().EnableSplit(spreadAngle);
}
