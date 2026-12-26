using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Mouse, keyboard and gamepad share one selection.
[RequireComponent(typeof(Selectable))]
public class SelectOnHover : MonoBehaviour, IPointerMoveHandler, ISelectHandler
{
    private Selectable selectable;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (!selectable.IsInteractable() || EventSystem.current.currentSelectedGameObject == gameObject) return;
        EventSystem.current.SetSelectedGameObject(gameObject, eventData);
    }

    // No sound when a page selects its first button.
    public void OnSelect(BaseEventData eventData)
    {
        bool isUserInput = eventData is PointerEventData || eventData is AxisEventData;
        if (isUserInput && AudioManager.Instance) AudioManager.Instance.PlayFocusSfx();
    }
}
