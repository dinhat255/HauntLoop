using UnityEngine;

public class ScoresPage : MonoBehaviour
{
    [SerializeField] private ScoreRow[] rows;

    private void OnEnable()
    {
        var scores = SaveManager.Instance.GetHighScores();
        for (int i = 0; i < rows.Length; i++) rows[i].Show(i + 1, i < scores.Count ? scores[i] : null);
    }
}
