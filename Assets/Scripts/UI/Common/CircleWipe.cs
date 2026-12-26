using UnityEngine;
using UnityEngine.UI;

// Dark area with a round hole. It is drawn row by row, so the edge has whole pixels.
[RequireComponent(typeof(CanvasRenderer))]
public class CircleWipe : MaskableGraphic
{
    private float openAmount;

    // 0 is dark, 1 is fully open.
    public void SetOpen(float amount)
    {
        openAmount = Mathf.Clamp01(amount);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var area = rectTransform.rect;
        float radius = area.size.magnitude * 0.5f * openAmount * openAmount;
        for (float y = area.yMin; y < area.yMax; y++)
        {
            float offset = y + 0.5f;
            float halfWidth = Mathf.Abs(offset) < radius ? Mathf.Round(Mathf.Sqrt(radius * radius - offset * offset)) : 0;
            AddRow(mesh, area.xMin, -halfWidth, y);
            AddRow(mesh, halfWidth, area.xMax, y);
        }
    }

    private void AddRow(VertexHelper mesh, float left, float right, float y)
    {
        if (left >= right) return;
        int first = mesh.currentVertCount;
        mesh.AddVert(new Vector3(left, y), color, Vector2.zero);
        mesh.AddVert(new Vector3(left, y + 1), color, Vector2.zero);
        mesh.AddVert(new Vector3(right, y + 1), color, Vector2.zero);
        mesh.AddVert(new Vector3(right, y), color, Vector2.zero);
        mesh.AddTriangle(first, first + 1, first + 2);
        mesh.AddTriangle(first, first + 2, first + 3);
    }
}
