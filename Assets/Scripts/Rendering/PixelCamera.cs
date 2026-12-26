using UnityEngine;
using UnityEngine.Rendering.Universal;

// Sets the reference resolution of the pixel perfect camera from the window size.
[RequireComponent(typeof(PixelPerfectCamera))]
[DefaultExecutionOrder(-100)]
public class PixelCamera : MonoBehaviour
{
    private PixelPerfectCamera pixelPerfectCamera;
    private Vector2Int lastSize;

    private void Awake()
    {
        pixelPerfectCamera = GetComponent<PixelPerfectCamera>();
        pixelPerfectCamera.assetsPPU = PixelGrid.PixelsPerUnit;
        UpdateResolution();
    }

    private void Update()
    {
        UpdateResolution();
    }

    private void UpdateResolution()
    {
        var size = new Vector2Int(Screen.width, Screen.height);
        if (size == lastSize || size.x <= 0 || size.y <= 0) return;
        lastSize = size;
        var view = PixelView.Current;
        pixelPerfectCamera.refResolutionX = view.IsWholeZoom ? PixelGrid.ViewWidth : view.Size.x;
        pixelPerfectCamera.refResolutionY = view.IsWholeZoom ? PixelGrid.ViewHeight : view.Size.y;
        pixelPerfectCamera.cropFrame = view.IsWholeZoom ? PixelPerfectCamera.CropFrame.None : PixelPerfectCamera.CropFrame.StretchFill;
    }
}
