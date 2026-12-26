using UnityEngine;
using UnityEngine.UI;

// Scales the canvas like the game view, so all sprites have the same pixel size.
[RequireComponent(typeof(CanvasScaler))]
[DefaultExecutionOrder(-100)]
public class PixelCanvas : MonoBehaviour
{
    [Tooltip("Centered. Gets the size of the window in pixels of the pixel art")]
    [SerializeField] private RectTransform page;

    private CanvasScaler scaler;
    private Vector2Int lastSize;

    private void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
        UpdateSize();
    }

    private void Update()
    {
        UpdateSize();
    }

    private void UpdateSize()
    {
        var size = new Vector2Int(Screen.width, Screen.height);
        if (size == lastSize) return;
        lastSize = size;
        var view = PixelView.Current;
        scaler.scaleFactor = view.Zoom;
        page.sizeDelta = view.Size;
    }
}
