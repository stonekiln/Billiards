using System;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class ButtonBase : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData) => Push();
    protected abstract void Push();
}