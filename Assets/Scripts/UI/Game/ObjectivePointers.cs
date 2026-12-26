using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Shows an icon at the edge of the screen for every objective outside the view.
public class ObjectivePointers : MonoBehaviour
{
    private const int EdgeMargin = 14;
    // Space for the timer.
    private const int TopMargin = 40;

    [SerializeField] private ObjectiveManager objectives;
    [SerializeField] private Image iconPrefab;
    [Tooltip("In the order of ObjectiveType")]
    [SerializeField] private Sprite[] icons;

    private readonly List<ObjectiveMarker> markers = new List<ObjectiveMarker>();
    private readonly List<Image> images = new List<Image>();
    private Transform cameraTransform;

    private void Awake()
    {
        cameraTransform = Camera.main.transform;
    }

    private void LateUpdate()
    {
        objectives.GetMarkers(markers);
        while (images.Count < markers.Count) images.Add(Instantiate(iconPrefab, transform));
        Vector2Int limit = PixelView.Current.Size / 2 - Vector2Int.one * EdgeMargin;
        for (int i = 0; i < images.Count; i++)
        {
            images[i].enabled = false;
            if (i >= markers.Count) continue;
            Vector2 offset = (markers[i].Position - (Vector2)cameraTransform.position) * PixelGrid.PixelsPerUnit;
            // Above 1 the objective is outside the view.
            float distance = Mathf.Max(Mathf.Abs(offset.x) / limit.x, Mathf.Abs(offset.y) / limit.y);
            if (distance <= 1) continue;
            offset /= distance;
            offset.y = Mathf.Min(offset.y, limit.y + EdgeMargin - TopMargin);
            images[i].enabled = true;
            images[i].sprite = icons[(int)markers[i].Type];
            // The icons are 11 pixels wide, so the center is on half a pixel.
            var position = new Vector2(Mathf.Round(offset.x) + 0.5f, Mathf.Round(offset.y) - 0.5f);
            images[i].rectTransform.anchoredPosition = position;
        }
    }
}
