using TMPro;
using UnityEngine;

public class ScoreRow : MonoBehaviour
{
    [SerializeField] private TMP_Text rankLabel;
    [SerializeField] private TMP_Text scoreLabel;
    [SerializeField] private TMP_Text timeLabel;
    [SerializeField] private GameObject clockIcon;

    // Without an entry the row stays empty.
    public void Show(int rank, ScoreEntry entry)
    {
        bool isEmpty = entry == null;
        rankLabel.text = rank.ToString();
        rankLabel.color = isEmpty ? UIColors.TextDisabled : UIColors.TextMuted;
        scoreLabel.text = isEmpty ? "-" : entry.score.ToString();
        scoreLabel.color = GetScoreColor(rank, isEmpty);
        timeLabel.color = scoreLabel.color;
        // The time is saved as mm:ss:ff. The page only shows minutes and seconds.
        timeLabel.text = isEmpty ? "" : entry.time[..^3];
        clockIcon.SetActive(!isEmpty);
    }

    private static Color GetScoreColor(int rank, bool isEmpty)
    {
        if (isEmpty) return UIColors.TextDisabled;
        return rank == 1 ? UIColors.Highlight : UIColors.Text;
    }
}
