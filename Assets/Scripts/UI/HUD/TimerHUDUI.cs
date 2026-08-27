using TMPro;
using UnityEngine;

public class TimerHUDUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;

    private void Awake()
    {
        ResolveReferences();
    }

    private void OnEnable()
    {
        ResolveReferences();

        if (gameManager != null)
        {
            gameManager.PlayTimeChanged += RefreshUI;
        }
    }

    private void Start()
    {
        RefreshUI(gameManager != null ? gameManager.PlayTime : 0f);
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.PlayTimeChanged -= RefreshUI;
        }
    }

    private void ResolveReferences()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (timerText == null)
        {
            timerText = GetComponent<TextMeshProUGUI>();
        }
    }

    private void RefreshUI(float playTime)
    {
        if (timerText != null)
        {
            timerText.text = GameManager.FormatTime(playTime);
        }
    }
}
