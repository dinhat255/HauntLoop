using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Icon of one ability with its cooldown. It flashes when the ability is triggered.
public class AbilitySlot : MonoBehaviour
{
    private const int IconSize = 18;
    private const int JumpHeight = 2;
    private const float FlashTime = 0.16f;
    private const float NewTime = 0.5f;
    private const float NewBlinkTime = 0.1f;

    [SerializeField] private RectTransform content;
    [SerializeField] private Image border;
    [SerializeField] private Image background;
    [SerializeField] private Image icon;
    [SerializeField] private Image cooldown;
    [SerializeField] private LevelMarks levelMarks;
    [SerializeField] private TMP_Text levelLabel;
    [SerializeField] private Color borderColor;

    private Ability ability;
    private float newTimer;

    private void Update()
    {
        newTimer -= UnscaledTime.DeltaTime;
        bool isBlinking = newTimer > 0 && Mathf.FloorToInt(newTimer / NewBlinkTime) % 2 == 0;
        bool isHighlighted = isBlinking || Time.time - ability.LastTriggerTime < FlashTime;
        content.anchoredPosition = isHighlighted ? Vector2.up * JumpHeight : Vector2.zero;
        Color normalColor = ability.IsRare ? UIColors.Highlight : borderColor;
        border.color = isHighlighted ? UIColors.Text : normalColor;
        background.color = isHighlighted ? ability.color : UIColors.Panel;
        cooldown.fillAmount = Mathf.Round(IconSize * (1 - ability.Charge)) / IconSize;
    }

    public void Show(Ability newAbility)
    {
        if (ability != newAbility) newTimer = NewTime;
        ability = newAbility;
        icon.sprite = ability.hudIcon;
        levelMarks.Show(ability, ability.Level);
        // Bonuses have no marks because they have no last level.
        levelLabel.text = ability.MaxLevel == 1 && ability.Level > 1 ? ability.Level.ToString() : "";
        Update();
    }
}
