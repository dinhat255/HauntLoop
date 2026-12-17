using UnityEngine;
using System;

public class ExpGemPickup : MonoBehaviour
{
    [SerializeField] private int expValue = 1;

    private Action<ExpGemPickup> returnToPoolAction;
    private Transform target;
    private Vector2 scatter;
    private float age;
    private SpriteRenderer visual;
    private PixelClip spin;
    private Collider2D trigger;

    private void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        trigger = GetComponent<Collider2D>();
        spin = PixelClip.Get("twirl");
    }

    public void Launch(Transform player)
    {
        target = player;
        float angle = UnityEngine.Random.value * Mathf.PI * 2;
        scatter = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (68f / 16f);
        age = 0;
        trigger.enabled = false;
        visual.sprite = spin.Sample(0);
    }

    private void Update()
    {
        if (!target || Time.timeScale == 0) return;
        float dt = Time.deltaTime;
        if (age < .2f)
            transform.position += (Vector3)scatter * Mathf.Min(dt, .2f - age);
        else if ((target.position - transform.position).sqrMagnitude <= 35f * 35f / 256f)
            transform.position = Vector3.MoveTowards(transform.position, target.position, dt * (132f / 16f));
        age += dt;
        if (age >= .2f && !trigger.enabled) trigger.enabled = true;
        visual.sprite = spin.Sample(age);
    }

    public int ExpValue => expValue;

    public void ConfigureReturnToPool(Action<ExpGemPickup> onReturnToPool)
    {
        returnToPoolAction = onReturnToPool;
    }

    public void Collect()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayExpPickupSfx();
        }

        if (returnToPoolAction != null)
        {
            returnToPoolAction.Invoke(this);
            return;
        }

        Destroy(gameObject);
    }
}
