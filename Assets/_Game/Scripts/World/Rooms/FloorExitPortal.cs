using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FloorExitPortal : MonoBehaviour, IInteractable
{
    private bool _used;

    public bool CanInteract(GameObject interactor) => !_used && Time.timeScale > 0f &&
        interactor != null && interactor.CompareTag("Player") && GameManager.Instance.CurrentRun.Result == DuelResult.Victory;

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        _used = true;
        PickupNotificationUI.Hide();
        var movement = interactor.GetComponent<PlayerMovement>();
        var gun = interactor.GetComponent<PlayerShoot>();
        movement.SetLocked(true);
        gun.CeaseFire();

        if (FloorTransitionFX.Instance == null)
            new GameObject("FloorTransitionFX").AddComponent<FloorTransitionFX>();

        FloorTransitionFX.Instance.Play(
            FloorManager.Instance.CurrentFloor + 1,
            FloorManager.Instance.GoToNextFloor,
            () =>
            {
                movement.SetLocked(false);
                gun.enabled = true;
            });
    }

    public Vector3 GetInteractionPosition() => transform.position;
}
