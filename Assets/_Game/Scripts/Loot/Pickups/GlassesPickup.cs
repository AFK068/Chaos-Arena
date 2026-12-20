using UnityEngine;

public sealed class GlassesPickup : MonoBehaviour, IEquipmentEffect
{
    [SerializeField, Min(0)] private float turnSpeed = 200f;
    [SerializeField, Range(0, 180)] private float seekAngle = 40f;
    [SerializeField, Min(0)] private float maxRange = 7f;

    public void OnPickup(GameObject player) =>
        player.GetComponent<PlayerShoot>().EnableHoming(new Homing(turnSpeed, seekAngle, maxRange));

    public void OnDrop(GameObject player) => player.GetComponent<PlayerShoot>().EnableHoming(default);
}
