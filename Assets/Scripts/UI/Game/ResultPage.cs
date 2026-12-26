using TMPro;
using UnityEngine;

public class ResultPage : MonoBehaviour
{
    private const float CountTime = 0.7f;

    [SerializeField] private GameManager game;
    [SerializeField] private EnemyManager enemies;
    [SerializeField] private PlayerCombat player;
    [SerializeField] private TMP_Text header;
    [SerializeField] private TMP_Text scoreLabel;
    [SerializeField] private TMP_Text timeLabel;
    [SerializeField] private TMP_Text killsLabel;
    [SerializeField] private TMP_Text levelLabel;

    private float time;

    private void OnEnable()
    {
        header.text = game.IsVictory ? "DAWN BREAKS" : "NIGHT FALLS";
        levelLabel.text = "LV " + player.CurrentLevel;
        time = 0;
        ShowNumbers(0);
    }

    private void Update()
    {
        if (time >= CountTime) return;
        time += UnscaledTime.DeltaTime;
        ShowNumbers(Mathf.Min(1, time / CountTime));
    }

    private void ShowNumbers(float progress)
    {
        int seconds = Mathf.RoundToInt((int)game.PlayTime * progress);
        scoreLabel.text = "SCORE " + Mathf.RoundToInt(player.TotalExp * progress);
        timeLabel.text = $"{seconds / 60}:{seconds % 60:00}";
        killsLabel.text = Mathf.RoundToInt(enemies.KillCount * progress).ToString();
    }
}
