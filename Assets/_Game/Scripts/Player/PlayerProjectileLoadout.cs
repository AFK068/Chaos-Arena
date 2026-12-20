using UnityEngine;

public sealed class PlayerProjectileLoadout : MonoBehaviour
{
    [SerializeField] private ProjectileDefinition current;
    [SerializeField] private Vector2 dropOffset = new(0f, -0.35f);
    [SerializeField, Min(0)] private float droppedPickupCooldown = 0.5f;

    public ProjectileDefinition Current => current;
    public void Restore(ProjectileDefinition saved) => current = saved;

    public bool CanSwapTo(ProjectileDefinition next) => next != null && next != current;

    public void SwapProjectile(ProjectileDefinition next)
    {
        if (!CanSwapTo(next)) return;
        if (current != null)
            LootPool.Shared.DropProjectile(current, (Vector2)transform.position + dropOffset, droppedPickupCooldown);
        current = next;
    }
}
