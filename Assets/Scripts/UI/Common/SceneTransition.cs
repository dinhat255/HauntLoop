using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    private const string PrefabName = "SceneTransition";
    private const float CloseTime = 0.26f;
    private const float OpenTime = 0.34f;
    private const float MaxFrameTime = 1 / 30f;

    private static SceneTransition current;

    [SerializeField] private CircleWipe wipe;

    private string sceneName;
    private float time;
    private bool isOpening;

    public static bool IsClosing => current && !current.isOpening;

    private void Update()
    {
        // The first frame after loading is long and would skip the animation.
        time += Mathf.Min(UnscaledTime.DeltaTime, MaxFrameTime);
        if (!isOpening && time >= CloseTime) ChangeScene();
        else if (isOpening && time >= OpenTime) Destroy(gameObject);
        wipe.SetOpen(isOpening ? time / OpenTime : 1 - time / CloseTime);
    }

    public static void LoadScene(string name)
    {
        if (IsClosing) return;
        if (current) Destroy(current.gameObject);
        current = Instantiate(Resources.Load<SceneTransition>(PrefabName));
        current.sceneName = name;
        current.wipe.SetOpen(1);
        DontDestroyOnLoad(current.gameObject);
    }

    private void ChangeScene()
    {
        isOpening = true;
        wipe.raycastTarget = false;
        time = 0;
        // The game may be paused when the scene changes.
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneName);
    }
}
