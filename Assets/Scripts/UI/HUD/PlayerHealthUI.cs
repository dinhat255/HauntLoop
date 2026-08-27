using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI healthText;

    private void Awake()
    {
        ResolveReferences();
    }

    private void OnEnable()
    {
        ResolveReferences();

        if (playerHealth != null)
        {
            playerHealth.HealthChanged += RefreshUI;
        }
    }

    private void Start()
    {
        InitializeHealthUI();
        RefreshUI();
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.HealthChanged -= RefreshUI;
        }
    }

    private void ResolveReferences()
    {
        if (playerHealth == null)
        {
            playerHealth = GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }
    }

    private void InitializeHealthUI()
    {
        if (healthSlider == null)
        {
            return;
        }

        healthSlider.minValue = 0f;
        healthSlider.interactable = false;
    }

    private void RefreshUI()
    {
        if (playerHealth == null)
        {
            return;
        }

        RefreshUI(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void RefreshUI(float currentHealth, float maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (healthText != null)
        {
            int cur = Mathf.RoundToInt(currentHealth);
            int max = Mathf.RoundToInt(maxHealth);
            healthText.text = cur + " / " + max;
        }
    }
}
