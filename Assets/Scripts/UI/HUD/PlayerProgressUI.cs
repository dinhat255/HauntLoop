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
