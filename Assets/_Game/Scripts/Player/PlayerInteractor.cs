using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactRadius = 1.2f;
    [SerializeField] private LayerMask interactLayerMask = ~0;
    [SerializeField] private GameObject interactPrompt;

    private readonly List<Collider2D> _hits = new(16);
    private readonly List<IInteractable> _candidates = new(2);

    private void Update()
    {
        if (interactPrompt == null || Time.timeScale == 0f) return;
        bool shouldShow = FindBestInteractable(out _) != null;
        if (interactPrompt.activeSelf != shouldShow)
            interactPrompt.SetActive(shouldShow);

        if (shouldShow)
        {
            var s = interactPrompt.transform.localScale;
            float desiredSign = Mathf.Sign(transform.localScale.x);
            if (Mathf.Sign(s.x) != desiredSign)
            {
                s.x = -s.x;
                interactPrompt.transform.localScale = s;
            }
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed) TryInteract();
    }

    public void TryInteract()
    {
        if (Time.timeScale == 0f) return;
        var target = FindBestInteractable(out var nearest);
        if (target != null)
            target.Interact(gameObject);
        else if (nearest is MonoBehaviour behaviour)
            behaviour.GetComponent<ShopPriceTag>()?.OnCannotAfford();
    }

    private IInteractable FindBestInteractable(out IInteractable nearest)
    {
        var mask = interactLayerMask.value == 0 ? Physics2D.DefaultRaycastLayers : interactLayerMask.value;
        var filter = new ContactFilter2D { useTriggers = Physics2D.queriesHitTriggers };
        filter.SetLayerMask(mask);
        Physics2D.OverlapCircle(transform.position, interactRadius, filter, _hits);

        nearest = null;
        IInteractable best = null;
        float nearestDistance = float.MaxValue;
        float bestDistance = float.MaxValue;
        foreach (var hit in _hits)
        {
            hit.GetComponents(_candidates);
            foreach (var candidate in _candidates)
            {
                float distance = (candidate.GetInteractionPosition() - transform.position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = candidate;
                }
                if (distance >= bestDistance || !candidate.CanInteract(gameObject)) continue;
                best = candidate;
                bestDistance = distance;
            }
        }
        return best;
    }

    public void PlayPickupFeedback(float duration, float magnitude)
    {
        if (duration > 0f && magnitude > 0f) StartCoroutine(Shake(duration, magnitude));
    }

    private IEnumerator Shake(float duration, float magnitude)
    {
        var sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite == null) yield break;
        var body = sprite.GetComponent<Rigidbody2D>();
        var start = sprite.transform.localPosition;
        var endOfFrame = new WaitForEndOfFrame();
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            yield return endOfFrame;
            Vector3 offset = Random.insideUnitCircle * magnitude;
            if (body != null) sprite.transform.position = (Vector3)body.position + offset;
            else sprite.transform.localPosition = start + offset;
        }
        if (body != null) sprite.transform.position = body.position;
        else sprite.transform.localPosition = start;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
