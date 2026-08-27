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
    private bool isAttacking = false;
    private GameObject slashAnim;
    private readonly Queue<GameObject> slashPool = new Queue<GameObject>();

    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
        animatorRef = GetComponent<Animator>();

        if (slashAnimPrefab == null)
        {
            return;
        }

        for (int i = 0; i < slashPoolPrewarm; i++)
        {
            GameObject pooled = CreateSlashAnimInstance();
            pooled.SetActive(false);
            slashPool.Enqueue(pooled);
        }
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
        animatorRef.SetTrigger(AttackTrigger);
        weaponHitbox.EnableHitbox(GetDamage());
        slashAnim.transform.SetPositionAndRotation(slashAnimSpawnPoint.position, Quaternion.identity);
        slashAnim.SetActive(true);

        return true;
    }

    public void DoneAttackingAnimEvent()
    {
        if (weaponHitbox != null)
        {
            weaponHitbox.DisableHitbox();
        }

        isAttacking = false;
    }

    public void SwingUpFlipAnimEvent()
    {
        if (slashAnim == null)
        {
            return;
        }

        slashAnim.transform.rotation = Quaternion.Euler(-180, 0, 0);
        SpriteRenderer sprite = slashAnim.GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sprite.flipX = false;
        }

        if (playerController != null && playerController.FacingLeft && sprite != null)
        {
            sprite.flipX = true;
        }
    }

    public void SwingDownFlipAnimEvent()
    {
        if (slashAnim == null)
        {
            return;
        }

        slashAnim.transform.rotation = Quaternion.Euler(0, 0, 0);
        SpriteRenderer sprite = slashAnim.GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sprite.flipX = false;
        }

        if (playerController != null && playerController.FacingLeft && sprite != null)
        {
            sprite.flipX = true;
        }
    }

    private GameObject CreateSlashAnimInstance()
    {
        GameObject instance = Instantiate(slashAnimPrefab, Vector3.zero, Quaternion.identity);
        instance.transform.SetParent(transform.parent);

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
        slashPool.Enqueue(slashObject);
    }
}
