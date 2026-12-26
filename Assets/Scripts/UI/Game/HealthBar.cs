using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// One heart for every two points of health.
public class HealthBar : MonoBehaviour
{
    private const float DamageFlashTime = 0.22f;
    private const float WarningTime = 0.3f;

    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image heartPrefab;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite halfHeart;
    [SerializeField] private Sprite emptyHeart;

    private readonly List<Image> hearts = new List<Image>();
    private RectTransform rectTransform;
    private Vector2 startPosition;
    private float lastHealth;
    private float flashTimer;

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
        startPosition = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        float health = playerHealth.CurrentHealth;
        if (health < lastHealth) flashTimer = DamageFlashTime;
        lastHealth = health;
        flashTimer -= Time.deltaTime;
        // Blinks while only one heart is left.
        bool isWarning = health <= PlayerStats.HealthPerHeart && Time.time % (WarningTime * 2) < WarningTime;
        ShowHearts(health, flashTimer > 0 || isWarning);
        rectTransform.anchoredPosition = startPosition + (flashTimer > 0 ? Vector2.up : Vector2.zero);
    }

    private void ShowHearts(float health, bool isFlashing)
    {
        int count = Mathf.CeilToInt(playerHealth.MaxHealth / PlayerStats.HealthPerHeart);
        while (hearts.Count < count) hearts.Add(Instantiate(heartPrefab, transform));
        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].gameObject.SetActive(i < count);
            float points = health - i * PlayerStats.HealthPerHeart;
            hearts[i].sprite = GetHeart(points);
            hearts[i].color = isFlashing && points < 1 ? UIColors.Highlight : Color.white;
        }
    }

    private Sprite GetHeart(float points)
    {
        if (points >= 2) return fullHeart;
        return points >= 1 ? halfHeart : emptyHeart;
    }
}
