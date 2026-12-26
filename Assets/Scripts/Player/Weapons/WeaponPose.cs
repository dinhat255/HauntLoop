using UnityEngine;

// Position of the arm and the weapon during a swing. All angles are relative to the aim direction.
public readonly struct WeaponPose
{
    private readonly struct Keyframe
    {
        public readonly float Time;
        public readonly WeaponPose Pose;

        public Keyframe(float time, float weaponAngle, float armAngle, float armLength)
        {
            Time = time;
            Pose = new WeaponPose(weaponAngle, armAngle, armLength);
        }
    }

    // Part of the swing after which the damage is applied.
    public const float HitTime = 0.5f;
    // The arm follows the aim less than the weapon, so the hand stays beside the body.
    private const float ArmFollow = 0.75f;
    // The weapon turns less when the player aims up or down, otherwise it would disappear behind the body.
    private const float VerticalTurnLoss = 0.85f;

    // The first keyframe is also the pose of a player who does not attack.
    private static readonly Keyframe[] Slash =
    {
        new Keyframe(0, 62, -40, 5),
        new Keyframe(0.34f, 115, 35, 5),
        new Keyframe(HitTime, 8, 0, 7),
        new Keyframe(0.64f, -80, -35, 6),
        new Keyframe(1, -62, -40, 5)
    };

    private static readonly Keyframe[] BackSlash =
    {
        new Keyframe(0, -62, -40, 5),
        new Keyframe(0.34f, -115, -65, 5),
        new Keyframe(HitTime, -8, 0, 7),
        new Keyframe(0.64f, 80, 30, 6),
        new Keyframe(1, 62, -40, 5)
    };

    private static readonly Keyframe[] Slam =
    {
        new Keyframe(0, 62, -40, 5),
        new Keyframe(0.36f, 125, 45, 5),
        new Keyframe(HitTime, -8, -10, 7),
        new Keyframe(0.74f, -14, -15, 6),
        new Keyframe(1, 62, -40, 5)
    };

    private static readonly Keyframe[] Shoot =
    {
        new Keyframe(0, 0, 0, 8),
        new Keyframe(0.42f, 0, 0, 8),
        new Keyframe(HitTime, 0, 0, 6),
        new Keyframe(0.66f, 0, 0, 7),
        new Keyframe(1, 0, 0, 8)
    };

    private static readonly Keyframe[] Cast =
    {
        new Keyframe(0, 22, -40, 5),
        new Keyframe(0.36f, 48, 10, 5),
        new Keyframe(HitTime, 0, 0, 7),
        new Keyframe(0.74f, 0, -5, 6),
        new Keyframe(1, 22, -40, 5)
    };

    public readonly float WeaponAngle;
    public readonly float ArmAngle;
    // In pixels.
    public readonly float ArmLength;

    private WeaponPose(float weaponAngle, float armAngle, float armLength)
    {
        WeaponAngle = weaponAngle;
        ArmAngle = armAngle;
        ArmLength = armLength;
    }

    // Swords hit back in the other direction on the second attack.
    public static bool HasBackSwing(WeaponType type)
    {
        return type == WeaponType.Sword;
    }

    public static WeaponPose GetRestPose(WeaponType type, bool isBackSwing = false)
    {
        return GetKeyframes(type, isBackSwing)[0].Pose;
    }

    // The progress of a swing goes from 0 to 1.
    public static WeaponPose Evaluate(WeaponType type, float progress, bool isBackSwing)
    {
        var keyframes = GetKeyframes(type, isBackSwing);
        int next = 1;
        while (next < keyframes.Length - 1 && progress > keyframes[next].Time) next++;
        var from = keyframes[next - 1];
        var to = keyframes[next];
        float t = Mathf.InverseLerp(from.Time, to.Time, progress);
        return new WeaponPose(
            Mathf.Lerp(from.Pose.WeaponAngle, to.Pose.WeaponAngle, t),
            Mathf.Lerp(from.Pose.ArmAngle, to.Pose.ArmAngle, t),
            Mathf.Lerp(from.Pose.ArmLength, to.Pose.ArmLength, t));
    }

    // Direction of the weapon in degrees.
    public static float GetWeaponDirection(float aimAngle, float weaponAngle)
    {
        bool turnsBehindBody = aimAngle * weaponAngle > 0;
        if (turnsBehindBody) weaponAngle *= 1 - Mathf.Abs(aimAngle) / 90 * VerticalTurnLoss;
        return aimAngle + weaponAngle;
    }

    // Index of the arm sprite.
    public int GetArmIndex(float aimAngle)
    {
        return ArmSpriteInfo.GetIndex(aimAngle * ArmFollow + ArmAngle, ArmLength);
    }

    private static Keyframe[] GetKeyframes(WeaponType type, bool isBackSwing)
    {
        switch (type)
        {
            case WeaponType.Sword: return isBackSwing ? BackSlash : Slash;
            case WeaponType.Hammer: return Slam;
            case WeaponType.Bow: return Shoot;
            default: return Cast;
        }
    }
}
