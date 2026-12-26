using UnityEngine;

// F11 switches between fullscreen and window.
public class FullscreenToggle : MonoBehaviour
{
    // Leaves space for the title bar and the taskbar.
    private const float MaxScreenShare = 0.9f;

    private PlayerInput controls;

    private void Awake()
    {
        controls = new PlayerInput();
        // Browsers have their own fullscreen button.
        enabled = Application.platform != RuntimePlatform.WebGLPlayer;
    }

    private void OnEnable()
    {
        controls.UI.Fullscreen.Enable();
    }

    private void OnDisable()
    {
        controls.UI.Fullscreen.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        if (!controls.UI.Fullscreen.WasPressedThisFrame()) return;
        var screen = Screen.currentResolution;
        if (Screen.fullScreen)
        {
            int zoom = GetWindowZoom(screen);
            Screen.SetResolution(PixelGrid.ViewWidth * zoom, PixelGrid.ViewHeight * zoom, FullScreenMode.Windowed);
        }
        else
        {
            Screen.SetResolution(screen.width, screen.height, FullScreenMode.FullScreenWindow);
        }
    }

    // Largest whole number that fits on the screen.
    private static int GetWindowZoom(Resolution screen)
    {
        float zoomX = MaxScreenShare * screen.width / PixelGrid.ViewWidth;
        float zoomY = MaxScreenShare * screen.height / PixelGrid.ViewHeight;
        return Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(zoomX, zoomY)));
    }
}
