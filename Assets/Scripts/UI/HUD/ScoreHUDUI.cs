using TMPro;
using UnityEngine;

public class ScoreHUDUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCombat playerCombat;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI pointsText;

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
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnDisable()
    {
        if (playerCombat != null)
        {
            playerCombat.StatsChanged -= RefreshUI;
        }
    }

    private void ResolveReferences()
    {
        if (playerCombat == null)
        {
            playerCombat = FindFirstObjectByType<PlayerCombat>();
        }

        if (pointsText == null)
        {
            pointsText = GetComponent<TextMeshProUGUI>();
        }
    }

    private void RefreshUI()
    {
        if (playerCombat == null || pointsText == null)
        {
            return;
        }

        pointsText.text = "Points: " + playerCombat.totalEXP;
    }
}
