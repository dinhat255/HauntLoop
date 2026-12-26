using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AbilityGridItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private Image frame;
    [SerializeField] private LevelMarks levelMarks;

    public Ability Ability { get; private set; }
    public bool IsHovered { get; private set; }

    private void OnDisable()
    {
        IsHovered = false;
    }

    public void Show(Ability ability)
    {
        Ability = ability;
        icon.sprite = ability.icon;
        frame.color = ability.color;
        levelMarks.Show(ability, ability.Level);
        SetFocused(false);
    }

    public void SetFocused(bool isFocused)
    {
        frame.gameObject.SetActive(isFocused);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        IsHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        IsHovered = false;
    }
}
