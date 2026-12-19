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
    private EnemyManager enemies;
    public System.Func<Vector2, bool> PointerOverControl { get; set; }
    private bool waitForRelease;

    private void Awake()
    {
        playerControls = new PlayerInput();
        playerStats = GetComponentInParent<PlayerStats>();
        playerController = GetComponentInParent<PlayerController>();
        mainCamera = Camera.main;
        enemies = FindFirstObjectByType<EnemyManager>();

        if (currentWeapon == null)
        {
            currentWeapon = GetComponentInChildren<WeaponBase>(true);
        }

        InitializeCurrentWeapon();
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    private void OnDestroy()
    {
        playerControls.Dispose();
    }

    private void Update()
    {
        bool auto = Keyboard.current?.spaceKey.isPressed == true;
        bool held = playerControls.Combat.Attack.IsPressed();
        if (Time.timeScale == 0f || (held && Mouse.current != null &&
            PointerOverControl?.Invoke(Mouse.current.position.ReadValue()) == true))
        {
            waitForRelease = held || auto;
            return;
        }
        if (!held && !auto) waitForRelease = false;
        if (currentWeapon == null) return;
        currentWeapon.Tick(Time.deltaTime);
        if (currentWeapon.LocksAim) return;
        Transform target = auto && enemies != null ? enemies.NearestTarget(transform.position) : null;
        Vector2 aim = target ? ((Vector2)(target.position - transform.position)).normalized : GetAimDirection();
        AimWeapon(aim);
        if ((held || auto || playerControls.Combat.Attack.WasPressedThisFrame()) && !waitForRelease)
            currentWeapon.TryAttack(aim);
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
        if (playerController != null) playerController.FaceAim(aimDirection);
        bool facingLeft = playerController != null ? playerController.FacingLeft : aimDirection.x < 0f;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        transform.localScale = new Vector3(1f, facingLeft ? -1f : 1f, 1f);
    }
}
