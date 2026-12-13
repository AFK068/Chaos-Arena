using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public sealed class MenuFocus : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private GameObject highlight;
    [SerializeField] private bool selectOnOpen;

    private Selectable _control;

    private void Awake() => _control = GetComponent<Selectable>();

    private void OnEnable()
    {
        if (selectOnOpen && EventSystem.current != null)
            _control.Select();

        highlight.SetActive(EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_control.IsInteractable()) _control.Select();
    }

    public void OnSelect(BaseEventData eventData) => highlight.SetActive(true);
    public void OnDeselect(BaseEventData eventData) => highlight.SetActive(false);
    private void OnDisable()
    {
        if (highlight != null) highlight.SetActive(false);
    }
}
