using UnityEngine;
using UnityEngine.EventSystems;

// Moves a centered element with an odd width by half a pixel, so its edges are on whole pixels.
[RequireComponent(typeof(RectTransform))]
public class PixelCenter : UIBehaviour
{
    protected override void OnRectTransformDimensionsChange()
    {
        var rectTransform = (RectTransform)transform;
        bool isOdd = Mathf.RoundToInt(rectTransform.rect.width) % 2 == 1;
        rectTransform.anchoredPosition = new Vector2(isOdd ? 0.5f : 0, rectTransform.anchoredPosition.y);
    }
}
