using System.Collections;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    public Vector3 LandingPosition { get; private set; }

    public static void Throw(GameObject item, Vector3 target, float duration = 0.4f)
    {
        if (!item.TryGetComponent<ItemDrop>(out var drop)) drop = item.AddComponent<ItemDrop>();
        drop.LandingPosition = target;
        if (item.TryGetComponent<PickupFloat>(out var floating)) floating.enabled = false;
        drop.StartCoroutine(drop.ThrowRoutine(target, duration));
    }

    private IEnumerator ThrowRoutine(Vector3 target, float duration)
    {
        var start = transform.position;
        var elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            var t = elapsed / duration;

            // Дуга вверх через sin
            var arc = Mathf.Sin(t * Mathf.PI) * 0.5f;
            var pos = Vector3.Lerp(start, target, t);
            pos.y += arc;
            transform.position = pos;

            // Небольшое вращение во время полёта
            transform.rotation = Quaternion.Euler(0f, 0f, t * 360f);

            yield return null;
        }

        transform.position = target;
        transform.rotation = Quaternion.identity;
        if (TryGetComponent<PickupFloat>(out var floating))
        {
            floating.SetOrigin(target);
            floating.enabled = true;
        }
    }
}
