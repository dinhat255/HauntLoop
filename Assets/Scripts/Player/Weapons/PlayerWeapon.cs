using UnityEngine;

[RequireComponent(typeof(WeaponAttacker), typeof(HeldWeapon))]
public class PlayerWeapon : MonoBehaviour
{
    [Tooltip("Seconds of a swing at normal attack speed")]
    [SerializeField] private float swingTime = 0.4f;
    [Tooltip("The next swing goes the other way if the player attacks again within this time")]
    [SerializeField] private float comboTime = 0.5f;

    private WeaponAttacker attacker;
    private HeldWeapon heldWeapon;
    private PlayerStats playerStats;
    private PlayerController playerController;
    private PlayerEffects playerEffects;
    private PlayerAbilities abilities;
    private HeroData hero;
    private WeaponData weapon;
    // Waits until the current swing is over.
    private WeaponData nextWeapon;
    private Vector2 aim = Vector2.right;
    // From 0 to 1.
    private float swingProgress;
    private float cooldownTimer;
    private float idleTime;
    private bool isHitPending;
    private bool isBackSwing;

    public bool IsAttacking { get; private set; }
    // The player moves slower while attacking.
    public float MoveSpeedMultiplier => IsAttacking ? weapon.moveSpeedMultiplier : 1;

    private void Awake()
    {
        attacker = GetComponent<WeaponAttacker>();
        heldWeapon = GetComponent<HeldWeapon>();
        playerStats = GetComponentInParent<PlayerStats>();
        playerController = GetComponentInParent<PlayerController>();
        playerEffects = GetComponentInParent<PlayerEffects>();
        abilities = GetComponentInParent<PlayerCombat>().Abilities;
        hero = PlayerLoadout.Hero;
        weapon = PlayerLoadout.Weapon;
    }

    private void OnDisable()
    {
        abilities.Stop();
    }

    private void Update()
    {
        cooldownTimer -= Time.deltaTime;
        if (IsAttacking)
        {
            UpdateSwing();
        }
        else
        {
            idleTime += Time.deltaTime;
            if (idleTime > comboTime) isBackSwing = false;
        }
        if (nextWeapon && !IsAttacking) Equip(nextWeapon);
        abilities.Tick(Time.deltaTime);
    }

    private void LateUpdate()
    {
        if (IsAttacking) heldWeapon.ShowSwing(weapon, aim, swingProgress, isBackSwing);
        else heldWeapon.ShowRest(weapon, aim, isBackSwing);
    }

    public void EquipNext()
    {
        var current = nextWeapon ? nextWeapon : weapon;
        int index = System.Array.IndexOf(hero.weapons, current);
        nextWeapon = hero.weapons[(index + 1) % hero.weapons.Length];
        if (!IsAttacking) Equip(nextWeapon);
    }

    // The aim does not change during a swing.
    public void Aim(Vector2 direction)
    {
        if (!IsAttacking) aim = direction;
    }

    public void TryAttack()
    {
        if (cooldownTimer > 0 || IsAttacking) return;
        cooldownTimer = weapon.cooldown / playerStats[Stat.AttackSpeed];
        IsAttacking = true;
        isHitPending = true;
        swingProgress = 0;
    }

    private void Equip(WeaponData newWeapon)
    {
        nextWeapon = null;
        PlayerLoadout.Select(hero, newWeapon);
        weapon = newWeapon;
        attacker.Weapon = newWeapon;
    }

    private void UpdateSwing()
    {
        swingProgress += Time.deltaTime * playerStats[Stat.AttackSpeed] / swingTime;
        if (isHitPending && swingProgress >= WeaponPose.HitTime)
        {
            isHitPending = false;
            attacker.Attack(aim, isBackSwing);
            playerEffects.PlayAttackKick(aim);
        }
        if (swingProgress < 1) return;
        IsAttacking = false;
        idleTime = 0;
        isBackSwing = WeaponPose.HasBackSwing(weapon.type) && !isBackSwing;
    }
}
