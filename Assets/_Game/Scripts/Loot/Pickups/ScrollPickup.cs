using UnityEngine;

public sealed class ScrollPickup : MonoBehaviour, IEquipmentEffect
{
    [SerializeField] private float spreadAngle = 20f;

    public void OnPickup(GameObject player) => player.GetComponent<PlayerShoot>().EnableSplit(spreadAngle);

    public void OnDrop(GameObject player) => player.GetComponent<PlayerShoot>().DisableSplit();
}
