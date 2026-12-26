using UnityEngine;
using UnityEngine.UI;

public class HeroSlot : MonoBehaviour
{
    [SerializeField] private Image body;
    [SerializeField] private Image weaponImage;
    [SerializeField] private Image armImage;
    [Tooltip("For all heroes that are not selected")]
    [SerializeField] private Material silhouetteMaterial;

    public void Show(HeroData hero, int frame, bool isSelected)
    {
        body.sprite = hero.idleFrames[frame];
        var material = isSelected && !hero.comingSoon ? null : silhouetteMaterial;
        body.material = material;
        weaponImage.material = material;
        armImage.material = material;
        // The picture of a locked hero already includes a weapon.
        weaponImage.enabled = !hero.comingSoon;
        armImage.enabled = !hero.comingSoon;
        if (hero.comingSoon) return;
        var weapon = PlayerLoadout.GetWeapon(hero);
        // Same pose as in the game. The positions are relative to the pivot of the hero.
        int armIndex = WeaponPose.GetRestPose(weapon.type).GetArmIndex(0);
        Vector2 shoulder = ArmSpriteInfo.Shoulder + HeroSpriteInfo.GetBodyOffset(body.sprite);
        armImage.sprite = hero.armSprites[armIndex];
        armImage.rectTransform.anchoredPosition = shoulder;
        weaponImage.sprite = weapon.portrait;
        weaponImage.rectTransform.anchoredPosition = shoulder + ArmSpriteInfo.GetHandOffset(armIndex);
    }
}
