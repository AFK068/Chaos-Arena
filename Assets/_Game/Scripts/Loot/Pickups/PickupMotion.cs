using System.Collections;
using UnityEngine;

public static class PickupMotion
{
    public static IEnumerator Collect(GameObject item, GameObject player, float speed, float distance, float fade)
    {
        yield return Fly(item, player.transform, speed, distance, fade);
        if (player != null)
            foreach (var effect in item.GetComponents<IPickupEffect>())
                effect.OnPickup(player);
        GroundLoot.Collected(item);
        Object.Destroy(item);
    }

    public static IEnumerator Fly(GameObject item, Transform target, float speed, float distance, float fade)
    {
        if (item.TryGetComponent<ItemDrop>(out var drop)) drop.StopAllCoroutines();
        if (item.TryGetComponent<PickupFloat>(out var floating)) floating.enabled = false;

        var renderers = item.GetComponentsInChildren<SpriteRenderer>();
        var source = item.transform;
        while (target != null)
        {
            float remaining = Vector2.Distance(source.position, target.position);
            if (remaining <= distance) yield break;

            float step = (speed + 2f / Mathf.Max(remaining, 0.1f)) * Time.deltaTime;
            source.position = Vector2.MoveTowards(source.position, target.position, step);
            if (remaining < fade)
            {
                foreach (var sprite in renderers)
                {
                    var color = sprite.color;
                    color.a = remaining / fade;
                    sprite.color = color;
                }
            }
            yield return null;
        }
    }
}
