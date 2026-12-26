using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Reads the combat input, aims and attacks with the weapon.
[DisallowMultipleComponent]
public class WeaponHolder : MonoBehaviour
{
    [Tooltip("Set in the scene")]
    [SerializeField] private EnemyManager enemies;
    [SerializeField] private PlayerWeapon currentWeapon;
    [Tooltip("Distance from the player to the crosshair when aiming with a stick")]
    [SerializeField] private float stickAimDistance = 4;

    private PlayerInput.CombatActions input;
    private PlayerInput playerControls;
    private PlayerController playerController;
    private Camera mainCamera;
    private Vector2 stickAim;
    private bool isStickAiming;
    // Set when a button was held during a menu.
    private bool waitForRelease;

    // Null while the player aims with the mouse or the stick.
    public Transform AutoAimTarget { get; private set; }
    public bool IsAttacking => currentWeapon.IsAttacking;

    private void Awake()
    {
        playerControls = new PlayerInput();
        input = playerControls.Combat;
        playerController = GetComponentInParent<PlayerController>();
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void OnDestroy()
    {
        playerControls.Dispose();
    }

    private void Update()
    {
        UpdateAimDevice();
        bool isAutoAiming = input.AutoAim.IsPressed();
        bool isAttackPressed = input.Attack.IsPressed();
        bool isOverUI = isAttackPressed && !isStickAiming && EventSystem.current.IsPointerOverGameObject();
        if (Time.timeScale == 0 || isOverUI)
        {
            waitForRelease = isAttackPressed || isAutoAiming;
            return;
        }
        if (!isAttackPressed && !isAutoAiming) waitForRelease = false;
        if (input.SwitchWeapon.WasPressedThisFrame()) currentWeapon.EquipNext();
        if (IsAttacking) return;

        AutoAimTarget = isAutoAiming ? enemies.GetNearestEnemy(transform.position) : null;
        Vector2 aim = GetAimDirection();
        playerController.FaceAim(aim);
        currentWeapon.Aim(aim);
        if ((isAttackPressed || isAutoAiming) && !waitForRelease) currentWeapon.TryAttack();
    }

    // Position of the crosshair on the screen.
    public Vector2 GetAimScreenPoint()
    {
        if (AutoAimTarget) return mainCamera.WorldToScreenPoint(AutoAimTarget.position);
        if (!isStickAiming) return input.Point.ReadValue<Vector2>();
        return mainCamera.WorldToScreenPoint((Vector2)transform.position + GetAimDirection() * stickAimDistance);
    }

    // The last used device aims.
    private void UpdateAimDevice()
    {
        Vector2 stick = input.Aim.ReadValue<Vector2>();
        if (stick != Vector2.zero) stickAim = stick.normalized;
        bool isGamepadAttack = input.Attack.activeControl?.device is Gamepad;
        if (stick != Vector2.zero || isGamepadAttack) isStickAiming = true;
        else if (input.Point.WasPerformedThisFrame()) isStickAiming = false;
    }

    private Vector2 GetAimDirection()
    {
        Vector2 aim;
        if (AutoAimTarget) aim = AutoAimTarget.position - transform.position;
        else if (isStickAiming) aim = stickAim;
        else aim = input.Point.ReadValue<Vector2>() - (Vector2)mainCamera.WorldToScreenPoint(transform.position);
        // Without a direction the player attacks to the side it faces.
        if (aim == Vector2.zero) return playerController.FacingLeft ? Vector2.left : Vector2.right;
        return aim.normalized;
    }
}
