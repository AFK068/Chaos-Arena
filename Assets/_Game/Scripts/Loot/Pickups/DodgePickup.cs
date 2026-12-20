using UnityEngine;

public class DodgePickup : MonoBehaviour, IEquipmentEffect
{
    [SerializeField] private float dodgeAmount = 0.15f;

    public void OnPickup(GameObject player)
    {
        player.GetComponent<PlayerHealth>()?.SetDodgeChance(dodgeAmount);
    }

    public void OnDrop(GameObject player) => player.GetComponent<PlayerHealth>().SetDodgeChance(0f);
}
