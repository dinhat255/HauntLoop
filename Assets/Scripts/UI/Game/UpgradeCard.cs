using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public const float HideTime = 0.2f;
    // Offset of the icons when the card shows both abilities of a fusion.
    private const int PartnerOffset = 22;
    private const int ShowOffset = 26;
    private const int PickOffset = 12;
    private const int HideOffset = 300;
    private const float ShowTime = 0.16f;
    private const float ShowDelay = 0.05f;

    private static readonly Color PositiveColor = new Color(0.55f, 0.95f, 0.68f);
    private static readonly Color NegativeColor = new Color(1, 0.47f, 0.47f);
    private static readonly Color RareColor = new Color(0.93f, 0.62f, 0.24f);
    private static readonly Color BackgroundColor = new Color(0.09f, 0.06f, 0.16f);

    [SerializeField] private RectTransform content;
    [SerializeField] private Image border;
    [SerializeField] private Image icon;
    [SerializeField] private Image partnerIcon;
    [SerializeField] private Image iconBackground;
    [SerializeField] private TMP_Text number;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text effect;
    [SerializeField] private GameObject plusSign;
    [SerializeField] private LevelMarks levelMarks;
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color idleColor;

    private float animationTime;
    private bool isRare;
    private bool isHiding;
    private bool isPicked;

    private void Update()
    {
        if (animationTime >= Mathf.Max(ShowTime, HideTime)) return;
        animationTime += UnscaledTime.DeltaTime;
        UpdatePosition();
    }

    // The cards appear one after another.
    public void Show(CardData card, int slot)
    {
        animationTime = -slot * ShowDelay;
        isHiding = false;
        number.text = (slot + 1).ToString();
        ShowAbility(card);
        SetHighlighted(false);
        UpdatePosition();
    }

    // The picked card moves up, the others move down.
    public void Hide(bool picked)
    {
        isPicked = picked;
        isHiding = true;
        animationTime = 0;
        if (isPicked) border.color = Color.white;
    }

    public void OnSelect(BaseEventData eventData)
    {
        SetHighlighted(true);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        SetHighlighted(false);
    }

    private void ShowAbility(CardData card)
    {
        var ability = card.Ability;
        isRare = ability.IsRare;
        title.text = ability.DisplayName;
        title.color = ability.color;
        iconBackground.color = Color.Lerp(BackgroundColor, ability.color, isRare ? 0.34f : 0.2f);
        icon.sprite = ability.icon;
        bool hasPartner = card.Partner;
        icon.rectTransform.anchoredPosition = hasPartner ? Vector2.left * PartnerOffset : Vector2.zero;
        partnerIcon.gameObject.SetActive(hasPartner);
        plusSign.SetActive(hasPartner);
        if (hasPartner) partnerIcon.sprite = card.Partner.icon;
        effect.text = GetEffectText(ability.GetLevelData(card.Level));
        levelMarks.Show(ability, card.Level);
    }

    // Stat changes are green for a bonus and red for a penalty.
    private static string GetEffectText(Ability.LevelData level)
    {
        if (level.description.Length > 0) return level.description;
        var lines = new string[level.statChanges.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            var change = level.statChanges[i];
            string color = ColorUtility.ToHtmlStringRGB(change.amount > 0 ? PositiveColor : NegativeColor);
            lines[i] = $"<color=#{color}>{change}</color>";
        }
        return string.Join("\n", lines);
    }

    private void UpdatePosition()
    {
        float height;
        if (isHiding)
        {
            float t = Mathf.Clamp01(animationTime / HideTime);
            height = isPicked ? PickOffset * t * (2 - t) : -HideOffset * t * t;
        }
        else
        {
            float left = 1 - Mathf.Clamp01(animationTime / ShowTime);
            height = -ShowOffset * left * left;
        }
        content.anchoredPosition = Vector2.up * Mathf.Round(height);
    }

    private void SetHighlighted(bool isSelected)
    {
        Color normalColor = isRare ? RareColor : idleColor;
        border.color = isSelected ? selectedColor : normalColor;
        number.color = isSelected ? selectedColor : Color.white;
    }
}
