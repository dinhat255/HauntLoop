using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class WeaponHolder : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponData startingWeaponData;
    [SerializeField] private WeaponBase currentWeapon;

    private PlayerInput playerControls;
    private PlayerStats playerStats;
    private PlayerController playerController;
    private Camera mainCamera;
    public System.Func<Vector2, bool> PointerOverControl { get; set; }

    private void Awake()
    {
        playerControls = new PlayerInput();
        playerStats = GetComponentInParent<PlayerStats>();
        playerController = GetComponentInParent<PlayerController>();
        mainCamera = Camera.main;

        if (currentWeapon == null)
        {
            currentWeapon = GetComponentInChildren<WeaponBase>(true);
        }

        InitializeCurrentWeapon();
    }

    private void OnEnable()
    {
        playerControls.Enable();
        playerControls.Combat.Attack.started += OnAttackStarted;
    }

    private void OnDisable()
    {
        playerControls.Combat.Attack.started -= OnAttackStarted;
        playerControls.Disable();
    }

    private void OnDestroy()
    {
        playerControls.Dispose();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        Vector2 aimDirection = GetAimDirection();
        AimWeapon(aimDirection);

        if (currentWeapon != null)
        {
            currentWeapon.Tick(Time.deltaTime);
        }
    }

    public void Equip(WeaponBase weapon, WeaponData weaponData)
    {
        currentWeapon = weapon;
        startingWeaponData = weaponData;
        InitializeCurrentWeapon();
    }

    private void InitializeCurrentWeapon()
    {
        if (currentWeapon == null)
        {
            return;
        }

        Transform owner = playerController != null ? playerController.transform : transform.root;
        currentWeapon.Initialize(owner, playerStats, startingWeaponData);
    }

    private void OnAttackStarted(InputAction.CallbackContext _)
    {
        if (Time.timeScale == 0f || currentWeapon == null ||
            (Mouse.current != null && PointerOverControl?.Invoke(Mouse.current.position.ReadValue()) == true))
        {
            return;
        }

        currentWeapon.TryAttack(GetAimDirection());
    }

    private Vector2 GetAimDirection()
    {
        if (mainCamera == null || playerController == null)
        {
            return Vector2.right;
        }

        Vector3 mousePos = Input.mousePosition;
        Vector3 playerScreenPoint = mainCamera.WorldToScreenPoint(playerController.transform.position);
        Vector2 aimDirection = mousePos - playerScreenPoint;

        if (aimDirection.sqrMagnitude <= 0.0001f)
        {
            return playerController.FacingLeft ? Vector2.left : Vector2.right;
        }

        return aimDirection.normalized;
    }

    private void AimWeapon(Vector2 aimDirection)
    {
        if (aimDirection.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        bool facingLeft = aimDirection.x < 0f;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        transform.localScale = new Vector3(1f, facingLeft ? -1f : 1f, 1f);
    }
}
