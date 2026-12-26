using UnityEngine;

public class FusionList : MonoBehaviour
{
    [SerializeField] private UpgradeDatabase upgrades;
    [SerializeField] private FusionRow rowPrefab;

    private void Start()
    {
        foreach (var fusion in upgrades.fusions)
        {
            // The melee version of a fusion has the same name as the ranged one.
            if (fusion.weaponRequirement != WeaponRequirement.Melee) Instantiate(rowPrefab, transform).Show(fusion);
        }
    }
}
