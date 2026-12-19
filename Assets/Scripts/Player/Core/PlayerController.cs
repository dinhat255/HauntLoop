using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerController : MonoBehaviour
{
    private const string MoveXParam = "moveX";
    private const string MoveYParam = "moveY";
    private const float MoveThresholdSqr = 0.01f;
    private static readonly int StrideRate = Animator.StringToHash("StrideRate");

    public bool FacingLeft { get; private set; }

    public float CurrentMoveSpeed => playerStats.MoveSpeed;

    private PlayerStats playerStats;
    private PlayerInput playerControls;
    private Vector2 movement;
    private Rigidbody2D rb;
    private Animator animatorRef;
    private SpriteRenderer spriteRendererRef;
    private Vector2 lastPosition;

    private void Awake()
    {
        playerControls = new PlayerInput();
        rb = GetComponent<Rigidbody2D>();
        animatorRef = GetComponent<Animator>();
        spriteRendererRef = GetComponent<SpriteRenderer>();
        playerStats = GetComponent<PlayerStats>();
    }

    private void OnEnable()
    {
        lastPosition = rb.position;
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetPlayerMoveSfxActive(false);
        }
    }

    private void OnDestroy()
    {
        playerControls.Dispose();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        movement = playerControls.Movement.Move.ReadValue<Vector2>();
        animatorRef.SetFloat(StrideRate, Mathf.Clamp(CurrentMoveSpeed / 4f, 0.75f, 1.6f));
    }

    private void FixedUpdate()
    {
        // Use displacement after collision resolution so pushing into a wall stops the walk cycle.
        Vector2 velocity = (rb.position - lastPosition) / Time.fixedDeltaTime;
        lastPosition = rb.position;
        animatorRef.SetFloat(MoveXParam, velocity.x);
        animatorRef.SetFloat(MoveYParam, velocity.y);
        Move();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetPlayerMoveSfxActive(velocity.sqrMagnitude > MoveThresholdSqr);
        }
    }

    private void Move()
    {
        rb.MovePosition(rb.position + movement * (CurrentMoveSpeed * Time.fixedDeltaTime));
    }

    public void FaceAim(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) < 0.025f) return;
        FacingLeft = direction.x < 0f;
        spriteRendererRef.flipX = FacingLeft;
    }

    public void PlayStrike()
    {
        animatorRef.Play("Base Layer.PlayerStrike", 0, 0f);
    }
}
