using System;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class InventorySlot : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public Action Focus;
    public Action Click;

    public void OnPointerEnter(PointerEventData eventData) => Focus?.Invoke();

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) Click?.Invoke();
    }
}
