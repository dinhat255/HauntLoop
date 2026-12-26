using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityBar : MonoBehaviour
{
    private const float SwitchTime = 0.12f;
    private const int JumpHeight = 4;

    [SerializeField] private PlayerCombat player;

    [Header("Weapon")]
    [SerializeField] private RectTransform weaponSlot;
    [SerializeField] private Image weaponBorder;
    [SerializeField] private Image weaponIcon;
    [Tooltip("Key to switch the weapon")]
    [SerializeField] private GameObject switchKey;

    [Header("Abilities")]
    [SerializeField] private AbilitySlot slotPrefab;
    [SerializeField] private Transform slotParent;
    [SerializeField] private Image relicPrefab;
    [SerializeField] private Transform relicParent;

    private readonly List<AbilitySlot> slots = new List<AbilitySlot>();
    private readonly List<Image> relics = new List<Image>();
    private WeaponData weapon;
    private float switchTimer;

    private void OnEnable()
    {
        player.StatsChanged += UpdateAbilities;
        UpdateAbilities();
    }

    private void OnDisable()
    {
        player.StatsChanged -= UpdateAbilities;
    }

    private void Update()
    {
        switchTimer -= UnscaledTime.DeltaTime;
        if (weapon != PlayerLoadout.Weapon)
        {
            if (weapon) switchTimer = SwitchTime;
            weapon = PlayerLoadout.Weapon;
            weaponIcon.sprite = weapon.icon;
            switchKey.SetActive(PlayerLoadout.Hero.weapons.Length > 1);
        }
        bool isSwitching = switchTimer > 0;
        weaponBorder.color = isSwitching ? UIColors.Text : UIColors.Highlight;
        weaponSlot.anchoredPosition = isSwitching ? Vector2.up * JumpHeight : Vector2.zero;
    }

    private void UpdateAbilities()
    {
        int slotCount = 0;
        int relicCount = 0;
        foreach (var ability in player.Abilities.Owned)
        {
            if (ability.type == AbilityType.Relic)
            {
                ShowRelic(relicCount, ability);
                relicCount++;
            }
            else
            {
                ShowAbility(slotCount, ability);
                slotCount++;
            }
        }
        // Without abilities the weapon is in the center.
        slotParent.gameObject.SetActive(slotCount > 0);
    }

    private void ShowAbility(int index, Ability ability)
    {
        if (index == slots.Count) slots.Add(Instantiate(slotPrefab, slotParent));
        slots[index].Show(ability);
    }

    private void ShowRelic(int index, Ability relic)
    {
        if (index == relics.Count) relics.Add(Instantiate(relicPrefab, relicParent));
        relics[index].sprite = relic.hudIcon;
    }
}
