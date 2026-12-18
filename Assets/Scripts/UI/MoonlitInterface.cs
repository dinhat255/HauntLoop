using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

// Binds run events to the pixel interface. Gameplay and progression stay on their owners.
public sealed class MoonlitInterface : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private EnemyManager enemies;
    [SerializeField] private PlayerCombat combat;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private Texture2D atlas;
    [SerializeField] private TextAsset layout;
    private PlayerStats stats;
    private MoonlitGraphic view;
    private WeaponHolder holder;
    private EnemyAgent boss;
    private int seconds = -1;
    private Rect lastSafeArea;
    private Vector2Int lastSize;

    private void Awake()
    {
        var layer = new GameObject("Moonlit UI", typeof(RectTransform), typeof(CanvasRenderer), typeof(MoonlitGraphic));
        layer.layer = gameObject.layer;
        layer.transform.SetParent(transform, false);
        view = layer.GetComponent<MoonlitGraphic>();
        view.Initialize(atlas, layout);
        view.rectTransform.sizeDelta = new Vector2(384, 216);
        if (combat)
        {
            stats = combat.GetComponent<PlayerStats>();
            holder = combat.GetComponentInChildren<WeaponHolder>();
        }
        Fit();
    }

    private void Fit()
    {
        var safe = Screen.safeArea;
        var size = new Vector2Int(Screen.width, Screen.height);
        if (size == lastSize && safe == lastSafeArea) return;
        lastSafeArea = safe;
        lastSize = size;
        if (safe.width <= 0 || safe.height <= 0) safe = new Rect(0, 0, size.x, size.y);
        var ratio = Mathf.Min(safe.width / 384, safe.height / 216);
        view.rectTransform.localScale = Vector3.one * ratio;
        view.rectTransform.anchoredPosition = safe.center - (Vector2)size * 0.5f;
    }

    private void OnEnable()
    {
        view.Activated += Activate;
        if (!game)
        {
            view.Show("menu");
            return;
        }
        game.PlayTimeChanged += OnTime;
        game.PauseChanged += OnState;
        game.GameOverShown += OnGameOver;
        combat.StatsChanged += OnStats;
        health.HealthChanged += OnHealth;
        stats.StatsChanged += OnStats;
        enemies.WaveChanged += OnWave;
        enemies.BossChanged += BindBoss;
        BindBoss(enemies.Boss);
        if (holder) holder.PointerOverControl = view.IsButton;
        OnState();
    }

    private void Start()
    {
        if (!game) return;
        OnStats();
        OnTime(game.PlayTime);
        OnWave(enemies.currentWave);
    }

    private void OnDisable()
    {
        view.Activated -= Activate;
        if (!game) return;
        game.PlayTimeChanged -= OnTime;
        game.PauseChanged -= OnState;
        game.GameOverShown -= OnGameOver;
        combat.StatsChanged -= OnStats;
        health.HealthChanged -= OnHealth;
        stats.StatsChanged -= OnStats;
        enemies.WaveChanged -= OnWave;
        enemies.BossChanged -= BindBoss;
        BindBoss(null);
        if (holder) holder.PointerOverControl = null;
    }

    private void BindBoss(EnemyAgent next)
    {
        if (boss)
        {
            boss.Damaged -= ShowBoss;
            boss.PhaseChanged -= ShowBoss;
        }
        boss = next;
        if (boss)
        {
            boss.Damaged += ShowBoss;
            boss.PhaseChanged += ShowBoss;
        }
        ShowBoss();
    }

    private void ShowBoss() => view.SetBoss(boss ? boss.Health / boss.MaxHealth : 0, boss && boss.Enraged);

    private void OnTime(float time)
    {
        int next = Mathf.FloorToInt(time);
        if (seconds == next) return;
        seconds = next;
        view.SetValue("time", $"{seconds / 60:00}:{seconds % 60:00}");
    }

    private void OnWave(int wave) => view.SetValue("wave", wave.ToString());

    private void OnHealth(float current, float max)
    {
        view.SetValue("health", $"{Mathf.CeilToInt(current)}/{Mathf.RoundToInt(max)}");
        view.SetBars(max > 0 ? current / max : 0, (float)combat.CurrentEXP / Mathf.Max(1, combat.ExpToNextLevel));
    }

    private void OnStats()
    {
        view.SetValue("score", combat.totalEXP.ToString());
        view.SetValue("level", combat.currentLevel.ToString());
        view.SetValue("damage", stats.Damage.ToString("F1", CultureInfo.InvariantCulture));
        view.SetValue("speed", stats.MoveSpeed.ToString("F1", CultureInfo.InvariantCulture));
        OnHealth(health.CurrentHealth, health.MaxHealth);
    }

    private void OnState()
    {
        view.Show(game.IsGameOver ? "over" : combat.PendingUpgrades > 0 ? "upgrade" :
                  game.IsPaused ? "paused" : "playing");
    }

    private void OnGameOver(int points, string time)
    {
        view.SetValue("score", points.ToString());
        view.Show("over");
    }

    private void Scores()
    {
        var entries = SaveManager.Instance?.GetHighScores();
        for (int i = 0; i < 5; i++)
        {
            var entry = entries != null && i < entries.Count ? entries[i] : null;
            string time = entry?.time ?? "-";
            view.SetValue("score" + i, entry?.score.ToString() ?? "-");
            view.SetValue("time" + i, time.Length >= 8 ? time[..^3] : time);
        }
        view.Show("scores");
    }

    private void Activate(string action)
    {
        switch (action)
        {
            case "play": SceneManager.LoadScene("GamePlayScene"); break;
            case "exit": Application.Quit(); break;
            case "help": view.Show("help"); break;
            case "back": view.Show("menu"); break;
            case "scores": Scores(); break;
            case "menu": game.QuitGame(); break;
            case "retry": game.PlayAgain(); break;
            case "pause": game.SetPaused(true); break;
            case "resume": game.SetPaused(false); break;
            case "sound":
                AudioListener.pause = !AudioListener.pause;
                view.SetVerticesDirty();
                break;
            case "gift0": game.ChooseUpgrade(PlayerCombat.Upgrade.Damage); break;
            case "gift1": game.ChooseUpgrade(PlayerCombat.Upgrade.Speed); break;
            case "gift2": game.ChooseUpgrade(PlayerCombat.Upgrade.Health); break;
        }
    }

    private void Update()
    {
        Fit();
        switch (MoonlitNavigation.Read(view.ScreenName))
        {
            case MenuCommand.Back:
                if (view.ScreenName == "playing") Activate("pause");
                else if (view.ScreenName == "paused") Activate("resume");
                else if (view.ScreenName is "scores" or "help") Activate("back");
                break;
            case MenuCommand.Previous: view.Navigate(-1); break;
            case MenuCommand.Next: view.Navigate(1); break;
            case MenuCommand.Submit: view.Submit(); break;
            case MenuCommand.FirstCard: Activate("gift0"); break;
            case MenuCommand.SecondCard: Activate("gift1"); break;
            case MenuCommand.ThirdCard: Activate("gift2"); break;
        }
    }
}
