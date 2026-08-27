using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private const string MenuSceneName = "MenuScene";
    private const int TargetFps = 60;

    [Header("References")]
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private PlayerHealth playerHealth;

    private float playTime = 0f;
    private bool isGameOver = false;
    private bool eventsBound = false;

    public float PlayTime => playTime;
    public bool IsGameOver => isGameOver;

    public event Action<float> PlayTimeChanged;
    public event Action<int, string> GameOverShown;

    private void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = TargetFps;

        ResolveReferences();
        BindEvents();
        PlayTimeChanged?.Invoke(playTime);
    }

    private void Update()
    {
        if (isGameOver)
        {
            return;
        }

        playTime += Time.deltaTime;
        PlayTimeChanged?.Invoke(playTime);
    }

    public void ShowGameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        Time.timeScale = 0f;

        int finalScore = playerCombat != null ? playerCombat.totalEXP : 0;
        string formattedTime = FormatTime(playTime);

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveScore(finalScore, formattedTime);
        }

        GameOverShown?.Invoke(finalScore, formattedTime);
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MenuSceneName);
    }

    private void OnDestroy()
    {
        UnbindEvents();
    }

    private void ResolveReferences()
    {
        if (playerCombat == null)
        {
            playerCombat = FindFirstObjectByType<PlayerCombat>();
        }

        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }
    }

    private void BindEvents()
    {
        if (eventsBound)
        {
            return;
        }

        if (playerHealth != null)
        {
            playerHealth.PlayerDied += ShowGameOver;
        }

        eventsBound = true;
    }

    private void UnbindEvents()
    {
        if (!eventsBound)
        {
            return;
        }

        if (playerHealth != null)
        {
            playerHealth.PlayerDied -= ShowGameOver;
        }

        eventsBound = false;
    }

    public static string FormatTime(float timeValue)
    {
        int minutes = (int)(timeValue / 60);
        int seconds = (int)(timeValue % 60);
        int fraction = (int)((timeValue - (int)timeValue) * 100);

        return $"{minutes:00}:{seconds:00}:{fraction:00}";
    }
}
