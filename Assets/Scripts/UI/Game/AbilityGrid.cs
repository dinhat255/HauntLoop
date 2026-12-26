using System.Collections.Generic;
using TMPro;
using UnityEngine;

// All abilities of the run. Shows the text of the ability below the mouse, otherwise of each one in turn.
public class AbilityGrid : MonoBehaviour
{
    private const float TextTime = 2.2f;

    [SerializeField] private PlayerCombat player;
    [SerializeField] private AbilityGridItem itemPrefab;
    [SerializeField] private Transform itemParent;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private TMP_Text descriptionLabel;

    private readonly List<AbilityGridItem> items = new List<AbilityGridItem>();
    private int focusedIndex;
    private float textTimer;

    private void OnEnable()
    {
        var abilities = player.Abilities.Owned;
        while (items.Count < abilities.Count) items.Add(Instantiate(itemPrefab, itemParent));
        for (int i = 0; i < abilities.Count; i++) items[i].Show(abilities[i]);
        nameLabel.text = "";
        descriptionLabel.text = "";
        if (abilities.Count > 0) Focus(0);
    }

    private void Update()
    {
        if (items.Count == 0) return;
        textTimer += UnscaledTime.DeltaTime;
        int hoveredIndex = items.FindIndex(item => item.IsHovered);
        if (hoveredIndex >= 0) Focus(hoveredIndex);
        else if (textTimer >= TextTime) Focus((focusedIndex + 1) % items.Count);
    }

    private void Focus(int index)
    {
        items[focusedIndex].SetFocused(false);
        focusedIndex = index;
        textTimer = 0;
        items[index].SetFocused(true);
        var ability = items[index].Ability;
        nameLabel.text = ability.DisplayName;
        nameLabel.color = ability.color;
        descriptionLabel.text = ability.GetDescription(ability.Level).Replace('\n', ' ');
    }
}
