using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FusionRow : MonoBehaviour
{
    [SerializeField] private Image firstIcon;
    [SerializeField] private Image secondIcon;
    [SerializeField] private Image fusionIcon;
    [SerializeField] private TMP_Text nameLabel;

    public void Show(Fusion fusion)
    {
        firstIcon.sprite = fusion.first.hudIcon;
        secondIcon.sprite = fusion.second.hudIcon;
        fusionIcon.sprite = fusion.hudIcon;
        nameLabel.text = fusion.DisplayName;
        nameLabel.color = fusion.color;
    }
}
