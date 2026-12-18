using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerProgressUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private PlayerStats playerStats;

    [Header("UI")]
    [SerializeField] private Slider expSlider;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI expText;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private TextMeshProUGUI speedText;

    private void Awake()
    {
        ResolveReferences();
    }

    private void OnEnable()
    {
        ResolveReferences();

        if (playerCombat != null)
        {
            playerCombat.StatsChanged += RefreshUI;
        }

        if (playerStats != null)
        {
            playerStats.StatsChanged += RefreshUI;
        }
    }

    private GameManager game;

    private void Update()
    {
        if (!playerCombat || playerCombat.PendingUpgrades == 0) return;
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null) return;
        if (!game) game = FindFirstObjectByType<GameManager>();
        if (!game) return;
        if (keyboard.digit1Key.wasPressedThisFrame) game.ChooseUpgrade(PlayerCombat.Upgrade.Damage);
        else if (keyboard.digit2Key.wasPressedThisFrame) game.ChooseUpgrade(PlayerCombat.Upgrade.Speed);
        else if (keyboard.digit3Key.wasPressedThisFrame) game.ChooseUpgrade(PlayerCombat.Upgrade.Health);
    }

    private void OnGUI()
    {
        if (playerCombat && playerCombat.PendingUpgrades > 0)
            GUI.Box(new Rect((Screen.width - 360) / 2f, Screen.height / 2f - 25, 360, 50),
                "Choose an upgrade\n[1] Damage     [2] Speed     [3] Max HP");
    }

    private void Start()
    {
        InitializeExpUI();
        RefreshUI();
    }

    private void OnDisable()
    {
        if (playerCombat != null)
        {
            playerCombat.StatsChanged -= RefreshUI;
        }

        if (playerStats != null)
        {
            playerStats.StatsChanged -= RefreshUI;
        }
    }

    private void ResolveReferences()
    {
        if (playerCombat == null)
        {
            playerCombat = GetComponentInParent<PlayerCombat>();
        }

        if (playerCombat == null)
        {
            playerCombat = FindFirstObjectByType<PlayerCombat>();
        }

        if (playerStats == null)
        {
            playerStats = GetComponentInParent<PlayerStats>();
        }

        if (playerStats == null)
        {
            playerStats = FindFirstObjectByType<PlayerStats>();
        }
    }

    private void InitializeExpUI()
    {
        if (expSlider == null || playerCombat == null)
        {
            return;
        }

        expSlider.minValue = 0;
        expSlider.maxValue = playerCombat.ExpToNextLevel;
        expSlider.interactable = false;
    }

    private void RefreshUI()
    {
        if (playerCombat == null || playerStats == null)
        {
            return;
        }

        if (expSlider != null)
        {
            expSlider.maxValue = playerCombat.ExpToNextLevel;
            expSlider.value = playerCombat.CurrentEXP;
        }

        if (levelText != null)
        {
            levelText.text = "Lv. " + playerCombat.currentLevel;
        }

        if (expText != null)
        {
            expText.text = playerCombat.CurrentEXP + " / " + playerCombat.ExpToNextLevel;
        }

        if (damageText != null)
        {
            damageText.text = "Damage: " + playerStats.Damage.ToString("0.0");
        }

        if (speedText != null)
        {
            speedText.text = "Speed: " + playerStats.MoveSpeed.ToString("0.0");
        }
    }
}
