using UnityEngine;

// Presentation follows gameplay state. No animation event controls the damage window.
[RequireComponent(typeof(EnemyAgent), typeof(SpriteRenderer))]
public sealed class EnemyPresentation : MonoBehaviour
{
    [SerializeField] private float hoverPixels;
    [SerializeField] private float hopPixels;
    [Header("Optional phased enemy")]
    [SerializeField] private string overtimeClip = "overtime";
    [SerializeField] private string transitionClip = "midnight";
    [SerializeField] private string walkClip = "march";
    [SerializeField] private string deathClip = "breakdown";
    [SerializeField] private string hurtClip = "dent";
    private EnemyAgent agent;
    private SpriteRenderer body, warning, puff;
    private PixelClip move, attack, vanish;
    private float phase, flash, age;
    private PixelClip overtime, transition, walk, broken, hurt;
    private Vector3 lastPosition;
    private bool dead;

    private SpriteRenderer Layer(string label, int order, float height = 0)
    {
        var sprite = new GameObject(label).AddComponent<SpriteRenderer>();
        sprite.transform.SetParent(transform, false);
        sprite.transform.localPosition = Vector3.up * height;
        sprite.sharedMaterial = puff.sharedMaterial;
        sprite.sortingLayerID = puff.sortingLayerID;
        sprite.sortingOrder = order;
        return sprite;
    }

    private void Awake()
    {
        agent = GetComponent<EnemyAgent>();
        puff = GetComponent<SpriteRenderer>();
        var definition = agent.Definition;
        move = PixelClip.Get(definition.MoveClip);
        attack = string.IsNullOrEmpty(definition.AttackClip) ? null : PixelClip.Get(definition.AttackClip);
        if (agent.IsBoss)
        {
            overtime = PixelClip.Get(overtimeClip);
            transition = PixelClip.Get(transitionClip);
            walk = PixelClip.Get(walkClip);
            broken = PixelClip.Get(deathClip);
            hurt = PixelClip.Get(hurtClip);
        }
        vanish = PixelClip.Get("poof");
        body = Layer("Body", 3);
        warning = Layer("Windup", 4, agent.IsBoss ? 2.25f : 1.35f);
        warning.sprite = PixelClip.Get("warning").Sample(0);
    }

    private void OnEnable()
    {
        agent.Damaged += Hit;
        agent.Died += Die;
        dead = false;
        flash = age = 0;
        puff.sprite = null;
        lastPosition = transform.position;
        phase = Random.value;
        warning.enabled = false;
        body.enabled = true;
        body.flipX = false;
        body.color = Color.white;
        body.sprite = move.Sample(phase);
    }

    private void OnDisable()
    {
        agent.Damaged -= Hit;
        agent.Died -= Die;
    }

    private void Hit() => flash = .11f;

    private void Die()
    {
        dead = true;
        age = 0;
        body.enabled = agent.IsBoss;
        warning.enabled = false;
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;
        puff.sprite = age < vanish.Duration ? vanish.Sample(age) : null;
        age += dt;
        if (dead)
        {
            if (agent.IsBoss)
            {
                body.sprite = broken.Sample(Mathf.Min(age, broken.Duration - .001f));
                body.color = Color.white;
            }
            return;
        }
        agent.Marker.Anchor();
        phase += dt;
        warning.enabled = agent.WindingUp;
        var action = agent.Brain.Current;
        bool moving = lastPosition != transform.position;
        lastPosition = transform.position;
        var idle = agent.Enraged ? overtime : moving && walk != null ? walk : move;
        body.sprite = idle.Sample(phase);
        if (agent.Transition > 0)
            body.sprite = transition.Sample(.75f - agent.Transition);
        else if (action)
        {
            var clip = string.IsNullOrEmpty(action.Clip) ? attack : PixelClip.Get(action.Clip);
            if (clip != null)
                body.sprite = clip.Sample(Mathf.Min(agent.Brain.Clock.Age, clip.Duration - .001f));
        }
        else if (hurt != null && flash > 0) body.sprite = hurt.Sample(.11f - flash);
        if (agent.PlayerTarget && !action && !agent.IsBoss)
            body.flipX = agent.PlayerTarget.position.x < transform.position.x;
        float lift = hoverPixels * (1 + .5f * Mathf.Sin(phase * 8)) +
            hopPixels * Mathf.Abs(Mathf.Sin(phase * Mathf.PI / move.Duration));
        body.transform.localPosition = Vector3.up * (Mathf.Round(lift) - (agent.WindingUp ? 2 : 0)) / 16;
        flash = Mathf.Max(0, flash - dt);
        body.color = flash > 0 ? new Color(1, .54f, .6f) : agent.Enraged ? new Color(1, .84f, .94f) : Color.white;
    }
}
