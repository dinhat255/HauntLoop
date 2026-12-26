using UnityEngine;

public enum MenuPage { Title, Help, Scores, Heroes }

// Switches between the pages of the menu. The buttons call the public methods.
public class MenuUI : MonoBehaviour
{
    [Tooltip("In the order of MenuPage")]
    [SerializeField] private UIPage[] pages;
    [SerializeField] private TitleBackground background;
    [SerializeField] private GameObject quitButton;

    private PlayerInput controls;

    public MenuPage Page { get; private set; }

    private void Awake()
    {
        controls = new PlayerInput();
        quitButton.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
    }

    private void OnEnable()
    {
        controls.UI.Enable();
    }

    private void Start()
    {
        OpenTitle();
    }

    private void OnDisable()
    {
        controls.UI.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        if (Page == MenuPage.Title || SceneTransition.IsClosing) return;
        if (controls.UI.Cancel.WasPressedThisFrame()) OpenTitle();
    }

    public void OpenTitle()
    {
        Open(MenuPage.Title);
    }

    public void OpenHelp()
    {
        Open(MenuPage.Help);
    }

    public void OpenScores()
    {
        Open(MenuPage.Scores);
    }

    public void OpenHeroes()
    {
        Open(MenuPage.Heroes);
    }

    public void Quit()
    {
        Application.Quit();
    }

    private void Open(MenuPage page)
    {
        Page = page;
        foreach (var otherPage in pages) otherPage.Close();
        pages[(int)page].Open();
        background.Show(page);
    }
}
