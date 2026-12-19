using System.Collections.Generic;
using UnityEngine;

public class SwordWeapon : WeaponBase
{
    private const string AttackTrigger = "Attack";

    [SerializeField] private GameObject slashAnimPrefab;
    [SerializeField] private Transform slashAnimSpawnPoint;
    [SerializeField] private WeaponHitbox weaponHitbox;
    [SerializeField] private int slashPoolPrewarm = 8;

    private Animator animatorRef;
    private PlayerController playerController;
    private SpriteRenderer blade;
    private SpriteRenderer actor;
    private bool isAttacking = false;
    public override bool LocksAim => isAttacking;
    private GameObject slashAnim;
    private readonly Queue<GameObject> slashPool = new Queue<GameObject>();

    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
        animatorRef = GetComponent<Animator>();
        blade = GetComponent<SpriteRenderer>();
        if (playerController != null) actor = playerController.GetComponent<SpriteRenderer>();

        if (slashAnimPrefab == null)
        {
            return;
        }

        for (int i = 0; i < slashPoolPrewarm; i++)
        {
            slashPool.Enqueue(CreateSlashAnimInstance());
        }
    }

    private void LateUpdate()
    {
        if (blade == null || actor == null) return;
        // Sort after the swing pose is evaluated, including overhead follow-through.
        bool behind = transform.position.y > actor.transform.position.y + 0.25f;
        int order = actor.sortingOrder + (behind ? -1 : 1);
        if (blade.sortingOrder != order) blade.sortingOrder = order;
    }

    protected override bool CanAttack()
    {
        return base.CanAttack() &&
            !isAttacking &&
            slashAnimPrefab != null &&
            slashAnimSpawnPoint != null &&
            weaponHitbox != null &&
            animatorRef != null;
    }

    protected override bool Attack(Vector2 aimDirection)
    {
        if (!CanAttack())
        {
            return false;
        }

        slashAnim = RentSlashAnim();
        if (slashAnim == null)
        {
            return false;
        }

        isAttacking = true;
        AimHitbox(aimDirection);
        if (playerController != null) playerController.PlayStrike();
        animatorRef.SetTrigger(AttackTrigger);
        slashAnim.transform.SetParent(GetSlashParent(), true);
        slashAnim.transform.localScale = Vector3.one;
        slashAnim.transform.SetPositionAndRotation(slashAnimSpawnPoint.position, weaponHitbox.transform.rotation);

        return true;
    }

    public void EndSweepAnimEvent()
    {
        if (weaponHitbox != null)
        {
            weaponHitbox.DisableHitbox();
        }
    }

    public void DoneAttackingAnimEvent()
    {
        EndSweepAnimEvent();
        isAttacking = false;
    }

    public void SwingUpFlipAnimEvent() => SetSweep(true);
    public void SwingDownFlipAnimEvent() => SetSweep(false);

    private void SetSweep(bool upward)
    {
        if (!isAttacking) return;
        weaponHitbox.EnableHitbox(GetDamage());
        if (slashAnim == null) return;
        var sprite = slashAnim.GetComponent<SpriteRenderer>();
        sprite.flipY = upward ^ (playerController != null && playerController.FacingLeft);
        slashAnim.SetActive(true);
    }

    private void OnDisable()
    {
        if (!isAttacking) return;
        DoneAttackingAnimEvent();
        if (slashAnim != null) ReturnSlashAnimToPool(slashAnim);
    }

    private GameObject CreateSlashAnimInstance()
    {
        GameObject instance = Instantiate(slashAnimPrefab, Vector3.zero, Quaternion.identity);
        instance.SetActive(false);
        instance.transform.SetParent(GetSlashParent(), true);

        SlashAnim slashAnimComp = instance.GetComponent<SlashAnim>();
        if (slashAnimComp != null)
        {
            slashAnimComp.SetReturnToPoolAction(ReturnSlashAnimToPool);
        }

        return instance;
    }

    private GameObject RentSlashAnim()
    {
        if (slashAnimPrefab == null)
        {
            return null;
        }

        while (slashPool.Count > 0)
        {
            GameObject pooled = slashPool.Dequeue();
            if (pooled != null)
            {
                return pooled;
            }
        }

        return CreateSlashAnimInstance();
    }

    private Transform GetSlashParent()
    {
        if (playerController != null)
        {
            return playerController.transform;
        }

        return transform.root;
    }

    private void AimHitbox(Vector2 aimDirection)
    {
        if (weaponHitbox == null || aimDirection.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        weaponHitbox.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void ReturnSlashAnimToPool(GameObject slashObject)
    {
        if (slashObject == null)
        {
            return;
        }

        slashObject.SetActive(false);
        if (slashObject == slashAnim) slashAnim = null;
        slashPool.Enqueue(slashObject);
    }
}
