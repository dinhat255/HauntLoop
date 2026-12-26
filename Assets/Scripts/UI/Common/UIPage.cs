using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// One page of the UI. Always keeps one button selected for keyboard and gamepad.
[RequireComponent(typeof(CanvasGroup))]
public class UIPage : MonoBehaviour
{
    [SerializeField] private Selectable firstSelected;
    [Tooltip("Seconds until the page can be used, so a click from the fight does not press a button")]
    [SerializeField, Min(0)] private float inputDelay;

    private CanvasGroup group;
    private GameObject lastSelected;
    private float delayTimer;

    public bool IsReady => isActiveAndEnabled && delayTimer <= 0;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    private void Update()
    {
        if (!IsReady)
        {
            delayTimer -= UnscaledTime.DeltaTime;
            group.interactable = IsReady;
            if (!IsReady) return;
        }
        var selected = EventSystem.current.currentSelectedGameObject;
        if (selected) lastSelected = selected;
        else EventSystem.current.SetSelectedGameObject(lastSelected);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        lastSelected = firstSelected.gameObject;
        delayTimer = inputDelay;
        group.interactable = IsReady;
        EventSystem.current.SetSelectedGameObject(IsReady ? lastSelected : null);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
