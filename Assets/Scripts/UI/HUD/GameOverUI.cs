using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalTimeText;
    [SerializeField] private TextMeshProUGUI finalPointsText;

    private void Awake()
    {
        ResolveReferences();
    }

    private void OnEnable()
    {
        ResolveReferences();

        if (gameManager != null)
        {
            gameManager.GameOverShown += Show;
        }
    }

    private void Start()
    {
        if (gameOverPanel != null && (gameManager == null || !gameManager.IsGameOver))
        {
            gameOverPanel.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.GameOverShown -= Show;
        }
    }

    private void ResolveReferences()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (gameOverPanel == null)
        {
            gameOverPanel = gameObject;
        }
    }

    private void Show(int finalScore, string formattedTime)
    {
        if (finalPointsText != null)
        {
            finalPointsText.text = "Points: " + finalScore;
        }

        if (finalTimeText != null)
        {
            finalTimeText.text = formattedTime;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}
