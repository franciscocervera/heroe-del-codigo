using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UIHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public UnityEvent onPress;
    public UnityEvent onRelease;

    public void OnPointerDown(PointerEventData eventData)
    {
        onPress.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        onRelease.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        onRelease.Invoke();
    }
}