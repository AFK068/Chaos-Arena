using ChaosArena.Shared;
using UnityEngine;

public sealed class BossMedal : MonoBehaviour, IInteractable
{
    public BossMove Move { get; set; }
    private BossMedal _other;
    private BossDuel _duel;
    private PickupFloat _floating;
    private Collider2D _area;

    public void PairWith(BossMedal other, BossDuel duel)
    {
        _other = other;
        _duel = duel;
        _floating = GetComponent<PickupFloat>();
        _area = GetComponent<Collider2D>();
        var label = gameObject.AddComponent<ProximityLabel>();
        label.SetContent(Move.key, Move.icon.name, 1.15f);
        label.Hint = () => LocalizationService.FormatText(LocalizationCatalog.GladiatorGets, other.Move.Name);
    }

    public Vector3 GetInteractionPosition() => transform.position;

    public bool CanInteract(GameObject interactor) =>
        _duel != null && _duel.Choosing && _floating.enabled && interactor != null &&
        interactor.CompareTag("Player") && _area.OverlapPoint(interactor.transform.position);

    public void Interact(GameObject interactor)
    {
        if (Time.timeScale == 0f || !CanInteract(interactor)) return;
        gameObject.SetActive(false);
        _other.gameObject.SetActive(false);
        _duel.Choose(Move, _other.Move);
        Destroy(_other.gameObject);
        Destroy(gameObject);
    }
}
