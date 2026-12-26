using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    private const float ExpFlashTime = 0.09f;
    private const float LevelFlashTime = 0.5f;
    private const float LevelBlinkTime = 0.08f;

    [SerializeField] private GameManager game;
    [SerializeField] private EnemyManager enemies;
    [SerializeField] private PlayerCombat playerCombat;

    [Header("Level")]
    [SerializeField] private Slider expBar;
    [SerializeField] private Image expFill;
    [SerializeField] private Color expColor;
    [SerializeField] private Color expFlashColor;
    [SerializeField] private TMP_Text levelLabel;

    [Header("Time")]
    [SerializeField] private GameObject clock;
    [SerializeField] private TMP_Text clockLabel;
    [SerializeField] private TMP_Text nightLabel;

    [Header("Boss")]
    [SerializeField] private Slider bossBar;
    [SerializeField] private Image bossFill;
    [SerializeField] private TMP_Text bossName;

    private float expFlashTimer;
    private float levelFlashTimer;
    private int shownExp;
    private int shownLevel;
    private int shownSecond = -1;
    private int shownNight;

    private void Update()
    {
        UpdateLevel();
        UpdateTime();
        UpdateBoss();
    }

    private void UpdateLevel()
    {
        expFlashTimer -= Time.deltaTime;
        levelFlashTimer -= Time.deltaTime;
        if (playerCombat.TotalExp > shownExp) expFlashTimer = ExpFlashTime;
        shownExp = playerCombat.TotalExp;
        if (playerCombat.CurrentLevel != shownLevel)
        {
            if (shownLevel > 0) levelFlashTimer = LevelFlashTime;
            shownLevel = playerCombat.CurrentLevel;
            levelLabel.text = "LV " + shownLevel;
        }
        SetValue(expBar, (float)playerCombat.CurrentExp / playerCombat.ExpToNextLevel);
        expFill.color = expFlashTimer > 0 ? expFlashColor : expColor;
        bool isBlinking = levelFlashTimer > 0 && Mathf.FloorToInt(levelFlashTimer / LevelBlinkTime) % 2 == 0;
        levelLabel.color = isBlinking ? UIColors.Text : UIColors.Highlight;
    }

    // Midnight counts down to the boss. Endless counts up.
    private void UpdateTime()
    {
        float time = PlayerLoadout.IsEndless ? game.PlayTime : enemies.TimeToBoss;
        int second = Mathf.Max(0, Mathf.FloorToInt(time));
        if (second != shownSecond)
        {
            shownSecond = second;
            clockLabel.text = $"{second / 60}:{second % 60:00}";
        }
        nightLabel.enabled = PlayerLoadout.IsEndless;
        if (enemies.Night == shownNight) return;
        shownNight = enemies.Night;
        nightLabel.text = "NIGHT " + shownNight;
    }

    private void UpdateBoss()
    {
        var boss = enemies.CurrentBoss;
        clock.SetActive(!boss);
        bossBar.gameObject.SetActive(boss);
        if (!boss) return;
        SetValue(bossBar, boss.Health / boss.MaxHealth);
        bossFill.color = boss.IsEnraged ? UIColors.EnragedBoss : UIColors.Boss;
        bossName.color = boss.IsEnraged ? UIColors.EnragedBoss : UIColors.Text;
    }

    // Rounded up, so the bar ends on a whole pixel and is only empty at zero.
    private static void SetValue(Slider bar, float value)
    {
        float width = ((RectTransform)bar.fillRect.parent).rect.width;
        bar.value = Mathf.Ceil(value * width) / width;
    }
}
