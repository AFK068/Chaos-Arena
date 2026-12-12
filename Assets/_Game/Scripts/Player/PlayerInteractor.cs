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
        if (interactPrompt == null) return;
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
        if (!context.performed)
        {
            return;
        }

        TryInteract();
    }

    public void TryInteract()
    {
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
