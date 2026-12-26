using UnityEngine;

[RequireComponent(typeof(PlayerStats), typeof(Rigidbody2D), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    private static readonly int MoveXParam = Animator.StringToHash("moveX");
    private static readonly int MoveYParam = Animator.StringToHash("moveY");
    private static readonly int RunSpeedParam = Animator.StringToHash("StrideRate");

    [Header("Run animation")]
    [Tooltip("Move speed that fits the normal speed of the animation")]
    [SerializeField] private float runAnimationSpeed = 4;
    [SerializeField] private float minAnimationSpeed = 0.75f;
    [SerializeField] private float maxAnimationSpeed = 1.6f;

    private PlayerStats playerStats;
    private PlayerWeapon weapon;
    private PlayerInput playerControls;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;
    private Vector2 lastPosition;

    public bool FacingLeft { get; private set; }
    public float CurrentMoveSpeed => playerStats.MoveSpeed * weapon.MoveSpeedMultiplier;

    private void Awake()
    {
        playerControls = new PlayerInput();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerStats = GetComponent<PlayerStats>();
        weapon = GetComponentInChildren<PlayerWeapon>();
        animator.runtimeAnimatorController = PlayerLoadout.Hero.animator;
    }

    private void OnEnable()
    {
        lastPosition = rb.position;
        playerControls.Movement.Enable();
    }

    private void OnDisable()
    {
        playerControls.Movement.Disable();
        SetFootstepSound(false);
    }

    private void OnDestroy()
    {
        playerControls.Dispose();
    }

    private void FixedUpdate()
    {
        // Use the real movement, so running against a wall stops the animation.
        Vector2 velocity = (rb.position - lastPosition) / Time.fixedDeltaTime;
        lastPosition = rb.position;
        animator.SetFloat(MoveXParam, velocity.x);
        animator.SetFloat(MoveYParam, velocity.y);
        SetFootstepSound(velocity.magnitude > 0.1f);
        rb.MovePosition(rb.position + movement * (CurrentMoveSpeed * Time.fixedDeltaTime));
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        movement = playerControls.Movement.Move.ReadValue<Vector2>();
        // The player looks at the target, so the run cycle plays backwards while moving away from it.
        bool isMovingBackwards = FacingLeft ? movement.x > 0 : movement.x < 0;
        float runSpeed = Mathf.Clamp(CurrentMoveSpeed / runAnimationSpeed, minAnimationSpeed, maxAnimationSpeed);
        animator.SetFloat(RunSpeedParam, isMovingBackwards ? -runSpeed : runSpeed);
    }

    public void FaceAim(Vector2 direction)
    {
        // Do not turn while aiming straight up or down.
        if (Mathf.Abs(direction.x) < 0.025f) return;
        FacingLeft = direction.x < 0;
        spriteRenderer.flipX = FacingLeft;
    }

    private static void SetFootstepSound(bool isActive)
    {
        if (AudioManager.Instance) AudioManager.Instance.SetPlayerMoveSfxActive(isActive);
    }
}
