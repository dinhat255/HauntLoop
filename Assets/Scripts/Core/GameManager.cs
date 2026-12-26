using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private const string MenuSceneName = "MenuScene";
    private const int TargetFps = 60;
    // Must stay above zero because a time scale of 0 means the game is paused.
    private const float HitStopTimeScale = 0.05f;

    [Header("References")]
    [SerializeField] private AudioManager audioPrefab;
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Hit stop")]
    [Tooltip("Seconds until the next hit stop is possible")]
    [SerializeField] private float hitStopPause = 0.22f;

    private float hitStopTimer;
    private float hitStopCooldown;

    public float PlayTime { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsVictory { get; private set; }
    public bool IsPaused { get; private set; }
    private bool IsChoosingUpgrade => playerCombat.PendingUpgrades > 0 && !playerHealth.IsDead;

    public event Action PauseChanged;
    public event Action GameOverShown;

    private void OnEnable()
    {
        playerHealth.PlayerDied += ShowGameOver;
        playerCombat.UpgradeOffered += OnPauseChanged;
    }

    private void Start()
    {
        // The menu scene has its own audio manager.
        if (!AudioManager.Instance) Instantiate(audioPrefab);
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = TargetFps;
    }

    private void OnDisable()
    {
        playerHealth.PlayerDied -= ShowGameOver;
        playerCombat.UpgradeOffered -= OnPauseChanged;
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        PlayTime += Time.deltaTime;
        UpdateHitStop();
    }

    public void SetPaused(bool isPaused)
    {
        if (IsGameOver || IsChoosingUpgrade || playerHealth.IsDead) return;
        IsPaused = isPaused;
        OnPauseChanged();
    }

    // Stops the game for a moment to make a hit feel stronger.
    public void HitStop(float seconds)
    {
        if (Time.timeScale == 0 || hitStopCooldown > 0) return;
        hitStopTimer = seconds;
        hitStopCooldown = seconds + hitStopPause;
        UpdateTimeScale();
    }

    public void ChooseUpgrade(int slot)
    {
        if (IsGameOver) return;
        playerCombat.ChooseUpgrade(slot);
        OnPauseChanged();
    }

    public void Win()
    {
        if (IsGameOver || playerHealth.IsDead) return;
        IsVictory = true;
        if (AudioManager.Instance) AudioManager.Instance.PlayVictorySfx();
        ShowGameOver();
    }

    // Used by the buttons of the pause and result pages.
    public void PlayAgain()
    {
        SceneTransition.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        SceneTransition.LoadScene(MenuSceneName);
    }

    private void ShowGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        UpdateTimeScale();
        // The save manager comes from the menu scene. It is missing when this scene is started directly.
        if (SaveManager.Instance) SaveManager.Instance.SaveScore(playerCombat.TotalExp, FormatTime(PlayTime));
        GameOverShown?.Invoke();
    }

    private void OnPauseChanged()
    {
        UpdateTimeScale();
        if (Time.timeScale == 0 && AudioManager.Instance) AudioManager.Instance.SetPlayerMoveSfxActive(false);
        PauseChanged?.Invoke();
    }

    private void UpdateHitStop()
    {
        // Real time, because the time scale is changed.
        float dt = Time.deltaTime / Time.timeScale;
        hitStopCooldown -= dt;
        if (hitStopTimer <= 0) return;
        hitStopTimer -= dt;
        if (hitStopTimer <= 0) UpdateTimeScale();
    }

    private void UpdateTimeScale()
    {
        if (IsGameOver || IsPaused || IsChoosingUpgrade) Time.timeScale = 0;
        else if (hitStopTimer > 0) Time.timeScale = HitStopTimeScale;
        else Time.timeScale = 1;
    }

    private static string FormatTime(float time)
    {
        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);
        int hundredths = (int)(time * 100) % 100;
        return $"{minutes:00}:{seconds:00}:{hundredths:00}";
    }
}
