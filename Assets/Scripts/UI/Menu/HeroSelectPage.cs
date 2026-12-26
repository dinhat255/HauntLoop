using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroSelectPage : MonoBehaviour
{
    private const string GameScene = "GamePlayScene";
    // Empty weapon slots of a hero who is not playable yet.
    private const int LockedSlots = 2;

    [SerializeField] private HeroCarouselView carousel;
    [SerializeField] private OptionRow heroRow;
    [SerializeField] private OptionRow weaponRow;
    [SerializeField] private OptionRow modeRow;
    [SerializeField] private TMP_Text heroName;
    [SerializeField] private TMP_Text weaponName;
    [SerializeField] private TMP_Text weaponDescription;
    [SerializeField] private TMP_Text modeName;
    [SerializeField] private TMP_Text modeInfo;
    [SerializeField] private WeaponSlot slotPrefab;
    [SerializeField] private Transform slotParent;
    [SerializeField] private Button modeButton;
    [SerializeField] private Button startButton;

    private readonly List<WeaponSlot> slots = new List<WeaponSlot>();
    private PlayerInput controls;

    private HeroData Hero => carousel.SelectedHero;

    private void Awake()
    {
        controls = new PlayerInput();
        heroRow.Changed += carousel.Move;
        weaponRow.Changed += ChangeWeapon;
        modeRow.Changed += step => ChangeMode();
        heroRow.Submitted += StartRun;
        weaponRow.Submitted += StartRun;
        modeRow.Submitted += StartRun;
        carousel.HeroChanged += OnHeroChanged;
        modeButton.onClick.AddListener(OnModeClicked);
        startButton.onClick.AddListener(StartRun);
    }

    private void OnEnable()
    {
        controls.UI.Enable();
        carousel.Show(PlayerLoadout.Hero);
        UpdatePage();
    }

    private void OnDisable()
    {
        controls.UI.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        if (controls.UI.ChangeMode.WasPressedThisFrame()) ChangeMode();
    }

    private void StartRun()
    {
        if (Hero.comingSoon) carousel.Shake();
        else SceneTransition.LoadScene(GameScene);
    }

    private void OnHeroChanged()
    {
        heroRow.Select();
        if (!Hero.comingSoon) PlayerLoadout.Select(Hero, PlayerLoadout.GetWeapon(Hero));
        OnSelectionChanged();
    }

    private void ChangeWeapon(int step)
    {
        if (Hero.comingSoon) return;
        int index = System.Array.IndexOf(Hero.weapons, PlayerLoadout.GetWeapon(Hero));
        SelectWeapon(Hero.weapons[(index + step + Hero.weapons.Length) % Hero.weapons.Length]);
    }

    private void SelectWeapon(WeaponData weapon)
    {
        PlayerLoadout.Select(Hero, weapon);
        OnSelectionChanged();
    }

    private void OnSlotClicked(WeaponSlot slot)
    {
        weaponRow.Select();
        SelectWeapon(slot.Weapon);
    }

    private void OnModeClicked()
    {
        modeRow.Select();
        ChangeMode();
    }

    private void ChangeMode()
    {
        PlayerLoadout.IsEndless = !PlayerLoadout.IsEndless;
        OnSelectionChanged();
    }

    private void OnSelectionChanged()
    {
        if (AudioManager.Instance) AudioManager.Instance.PlayFocusSfx();
        UpdatePage();
    }

    private void UpdatePage()
    {
        bool isLocked = Hero.comingSoon;
        heroName.text = isLocked ? "COMING SOON" : Hero.heroName;
        heroName.color = isLocked ? UIColors.TextMuted : UIColors.Highlight;
        startButton.interactable = !isLocked;
        UpdateWeapons(isLocked);
        modeName.text = PlayerLoadout.IsEndless ? "ENDLESS" : "MIDNIGHT";
        modeInfo.text = PlayerLoadout.IsEndless ? "NO END" : "BOSS AT 6:00";
    }

    private void UpdateWeapons(bool isLocked)
    {
        int count = isLocked ? LockedSlots : Hero.weapons.Length;
        while (slots.Count < count) AddSlot();
        var equipped = isLocked ? null : PlayerLoadout.GetWeapon(Hero);
        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].gameObject.SetActive(i < count);
            if (i >= count) continue;
            var weapon = isLocked ? null : Hero.weapons[i];
            slots[i].Show(weapon, weapon && weapon == equipped);
        }
        weaponRow.ShowArrows(!isLocked && count > 1);
        weaponName.text = isLocked ? "" : equipped.weaponName;
        weaponDescription.text = isLocked ? "" : equipped.description;
    }

    private void AddSlot()
    {
        var slot = Instantiate(slotPrefab, slotParent);
        slot.Clicked += OnSlotClicked;
        slots.Add(slot);
    }
}
