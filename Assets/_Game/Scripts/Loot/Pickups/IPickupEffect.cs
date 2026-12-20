public interface IPickupEffect
{
    void OnPickup(UnityEngine.GameObject player);
}

public interface IEquipmentEffect : IPickupEffect
{
    void OnDrop(UnityEngine.GameObject player);
}
