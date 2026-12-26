using TMPro;
using UnityEngine;

// Centered text can start on half a pixel. This moves every line to whole pixels.
[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class PixelText : MonoBehaviour
{
    // Halves are always rounded up.
    private const float RoundingBias = 0.1f;

    private TMP_Text text;

    private void OnEnable()
    {
        text = GetComponent<TMP_Text>();
        text.OnPreRenderText += AlignLines;
    }

    private void OnDisable()
    {
        text.OnPreRenderText -= AlignLines;
    }

    private static void AlignLines(TMP_TextInfo info)
    {
        for (int i = 0; i < info.characterCount; i++)
        {
            var character = info.characterInfo[i];
            if (!character.isVisible) continue;
            // All characters of a line move by the same distance.
            int firstCharacter = info.lineInfo[character.lineNumber].firstCharacterIndex;
            float left = info.characterInfo[firstCharacter].origin;
            float offsetX = Mathf.Round(left + RoundingBias) - left;
            float offsetY = Mathf.Round(character.baseLine + RoundingBias) - character.baseLine;
            var offset = new Vector3(offsetX, offsetY);
            var vertices = info.meshInfo[character.materialReferenceIndex].vertices;
            for (int corner = 0; corner < 4; corner++) vertices[character.vertexIndex + corner] += offset;
        }
    }
}
