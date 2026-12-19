using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
public sealed class PlayerFeedback : MonoBehaviour
{
    [SerializeField] private Sprite shadow;
    [SerializeField] private Sprite[] dust;
    [SerializeField] private Sprite[] impact;
    [SerializeField] private Sprite[] vanish;

    private SpriteRenderer actor;
    private SpriteRenderer shadowRenderer;
    private Animator animator;
    private readonly Burst[] bursts = new Burst[6];
    private int next;
    private bool dying;

    private struct Burst
    {
        public SpriteRenderer Renderer;
        public Sprite[] Frames;
        public Vector3 Position;
        public float Age;
        public float FrameTime;
    }

    private void Awake()
    {
        actor = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        shadowRenderer = CreateRenderer("Foot shadow");
        shadowRenderer.sortingLayerName = "Ground";
        shadowRenderer.sortingOrder = 2;
        shadowRenderer.transform.localPosition = new Vector3(0, -0.46f, 0);
        shadowRenderer.color = new Color(1, 1, 1, 0.65f);
        shadowRenderer.sprite = shadow;
        for (int i = 0; i < bursts.Length; i++)
            bursts[i].Renderer = CreateRenderer("Player burst");
    }

    private SpriteRenderer CreateRenderer(string effectName)
    {
        var renderer = new GameObject(effectName).AddComponent<SpriteRenderer>();
        renderer.transform.SetParent(transform, false);
        renderer.sharedMaterial = actor.sharedMaterial;
        renderer.sortingLayerName = "FX";
        return renderer;
    }

    // Contacts on the stride clip, so dust stays in sync with movement speed.
    public void Footstep(float offset)
    {
        if (dying || Time.timeScale == 0f) return;
        Emit(dust, transform.position + new Vector3(actor.flipX ? -offset : offset, -0.4f), 0.07f);
    }

    public void Hit(Vector3 position)
    {
        if (!dying) Emit(impact, position, 0.05f);
    }

    public void Hurt()
    {
        if (!dying) animator.Play("Base Layer.PlayerRecoil", 0, 0f);
    }

    public void BeginDeath()
    {
        dying = true;
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        animator.Play("Base Layer.PlayerFade", 0, 0f);
    }

    public void FinishDeath()
    {
        actor.enabled = false;
        shadowRenderer.enabled = false;
        Emit(vanish, transform.position, 0.075f);
    }

    private void Emit(Sprite[] frames, Vector3 position, float secondsPerFrame)
    {
        if (frames == null || frames.Length == 0) return;
        ref Burst burst = ref bursts[next];
        next = (next + 1) % bursts.Length;
        burst.Frames = frames;
        burst.Age = 0f;
        burst.FrameTime = secondsPerFrame;
        burst.Renderer.enabled = true;
        burst.Renderer.sprite = frames[0];
        burst.Renderer.transform.position = position;
        burst.Renderer.color = frames == dust ? new Color(1, 1, 1, 0.55f) : Color.white;
        burst.Renderer.sortingLayerName = frames == dust ? "Ground" : "FX";
        burst.Renderer.sortingOrder = 3;
        burst.Position = position;
    }

    private void LateUpdate()
    {
        for (int i = 0; i < bursts.Length; i++)
        {
            ref Burst burst = ref bursts[i];
            if (burst.Frames == null) continue;
            burst.Age += dying ? Time.unscaledDeltaTime : Time.deltaTime;
            int frame = (int)(burst.Age / burst.FrameTime);
            if (frame >= burst.Frames.Length)
            {
                burst.Renderer.sprite = null;
                burst.Frames = null;
                continue;
            }
            burst.Renderer.transform.position = burst.Position;
            burst.Renderer.sprite = burst.Frames[frame];
        }
    }
}
