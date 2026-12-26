using UnityEngine;
using UnityEngine.UI;

public class LevelMarks : MonoBehaviour
{
    [SerializeField] private Image[] marks;
    [SerializeField] private Color emptyColor;

    // Fusions and relics have only one level and show no marks.
    public void Show(Ability ability, int level)
    {
        gameObject.SetActive(ability.MaxLevel > 1);
        for (int i = 0; i < marks.Length; i++)
        {
            marks[i].enabled = i < ability.MaxLevel;
            marks[i].color = i < level ? ability.color : emptyColor;
        }
    }
}
