using UnityEngine;
using UnityEngine.EventSystems;

public enum GameScreen { Playing, Upgrade, Paused, Result }

// Shows the HUD or the page that fits the state of the run.
public class GameUI : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject abilityBar;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private UpgradePage upgradePage;
    [SerializeField] private UIPage pausePage;
    [SerializeField] private UIPage resultPage;

    private PlayerInput controls;

    public GameScreen CurrentScreen { get; private set; }

    private void Awake()
    {
        controls = new PlayerInput();
    }

    private void OnEnable()
    {
        controls.UI.Enable();
        game.PauseChanged += UpdateScreen;
        game.GameOverShown += UpdateScreen;
    }

    private void Start()
    {
        UpdateScreen();
    }

    private void OnDisable()
    {
        controls.UI.Disable();
        game.PauseChanged -= UpdateScreen;
        game.GameOverShown -= UpdateScreen;
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        if (SceneTransition.IsClosing) return;
        switch (CurrentScreen)
        {
            case GameScreen.Playing:
                if (controls.UI.Pause.WasPressedThisFrame()) game.SetPaused(true);
                break;
            case GameScreen.Paused:
                if (controls.UI.Pause.WasPressedThisFrame() || controls.UI.Cancel.WasPressedThisFrame()) game.SetPaused(false);
                break;
            case GameScreen.Upgrade:
                if (controls.UI.Card1.WasPressedThisFrame()) upgradePage.Pick(0);
                else if (controls.UI.Card2.WasPressedThisFrame()) upgradePage.Pick(1);
                else if (controls.UI.Card3.WasPressedThisFrame()) upgradePage.Pick(2);
                break;
        }
    }

    private GameScreen GetScreen()
    {
        if (game.IsGameOver) return GameScreen.Result;
        if (playerCombat.PendingUpgrades > 0) return GameScreen.Upgrade;
        return game.IsPaused ? GameScreen.Paused : GameScreen.Playing;
    }

    private void UpdateScreen()
    {
        CurrentScreen = GetScreen();
        bool isPlaying = CurrentScreen == GameScreen.Playing;
        hud.SetActive(isPlaying);
        crosshair.SetActive(isPlaying);
        abilityBar.SetActive(isPlaying || CurrentScreen == GameScreen.Upgrade);
        upgradePage.gameObject.SetActive(CurrentScreen == GameScreen.Upgrade);
        pausePage.gameObject.SetActive(CurrentScreen == GameScreen.Paused);
        resultPage.gameObject.SetActive(CurrentScreen == GameScreen.Result);
        switch (CurrentScreen)
        {
            case GameScreen.Playing: EventSystem.current.SetSelectedGameObject(null); break;
            case GameScreen.Upgrade: upgradePage.Open(); break;
            case GameScreen.Paused: pausePage.Open(); break;
            case GameScreen.Result: resultPage.Open(); break;
        }
    }
}
