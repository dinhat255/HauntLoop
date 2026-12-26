using UnityEngine;

// More damage. The last level kills enemies with low health.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Edge")]
public class EdgeAbility : Ability
{
    [Header("Execute")]
    [SerializeField] private int executeLevel = 3;
    [SerializeField, Range(0, 1)] private float executeThreshold = 0.15f;

    public override void OnHit(ref HitInfo hit)
    {
        if (Level >= executeLevel) hit.ExecuteThreshold = Mathf.Max(hit.ExecuteThreshold, executeThreshold);
    }
}
