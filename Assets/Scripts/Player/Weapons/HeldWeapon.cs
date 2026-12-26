using UnityEngine;

// Draws the weapon behind the body and the arm that holds it in front of the body.
public class HeldWeapon : MonoBehaviour
{
    // Distance to the body in the drawing order. Nothing else fits in between.
    private const float SortDistance = 0.01f;

    [SerializeField] private SpriteRenderer body;
    [SerializeField] private SpriteRenderer weapon;
    [SerializeField] private SpriteRenderer arm;
    [Tooltip("How fast the weapon turns after an attack, in degrees per second")]
    [SerializeField] private float turnSpeed = 900;

    private Sprite[] armSprites;
    private float weaponAngle;

    public SpriteRenderer Body => body;
    public SpriteRenderer Weapon => weapon;
    public SpriteRenderer Arm => arm;

    private void Awake()
    {
        armSprites = PlayerLoadout.Hero.armSprites;
    }

    public void ShowRest(WeaponData data, Vector2 aim, bool isBackSwing)
    {
        var pose = WeaponPose.GetRestPose(data.type, isBackSwing);
        weaponAngle = Mathf.MoveTowards(weaponAngle, pose.WeaponAngle, turnSpeed * Time.deltaTime);
        Show(data, aim, pose);
    }

    // The progress of a swing goes from 0 to 1.
    public void ShowSwing(WeaponData data, Vector2 aim, float progress, bool isBackSwing)
    {
        var pose = WeaponPose.Evaluate(data.type, progress, isBackSwing);
        weaponAngle = pose.WeaponAngle;
        Show(data, aim, pose);
    }

    private void Show(WeaponData data, Vector2 aim, WeaponPose pose)
    {
        // Mirrored when the player faces left.
        float aimAngle = Mathf.Atan2(aim.y, body.flipX ? -aim.x : aim.x) * Mathf.Rad2Deg;
        int armIndex = pose.GetArmIndex(aimAngle);
        Vector2 shoulder = ArmSpriteInfo.Shoulder + HeroSpriteInfo.GetBodyOffset(body.sprite);
        Draw(arm, armSprites[armIndex], shoulder, -SortDistance);

        Vector2 weaponDirection = Quaternion.Euler(0, 0, WeaponPose.GetWeaponDirection(aimAngle, weaponAngle)) * Vector2.right;
        Sprite weaponSprite = data.heldClip.Sample(0, data.heldClip.GetDirection(weaponDirection));
        Draw(weapon, weaponSprite, shoulder + ArmSpriteInfo.GetHandOffset(armIndex), SortDistance);
    }

    private void Draw(SpriteRenderer part, Sprite sprite, Vector2 pixels, float sortDistance)
    {
        Vector3 position = PixelGrid.ToUnits(body.flipX ? -pixels.x : pixels.x, pixels.y);
        // Renderer2D.asset sorts by y + z. With this z the height of the hand does not matter.
        position.z = sortDistance - position.y;
        part.transform.localPosition = position;
        part.sprite = sprite;
        part.flipX = body.flipX;
        part.color = body.color;
        part.enabled = body.enabled;
    }
}
