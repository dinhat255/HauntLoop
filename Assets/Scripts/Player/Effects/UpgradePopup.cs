using UnityEngine;

[RequireComponent(typeof(PlayerCombat), typeof(PlayerEffects))]
public class UpgradePopup : MonoBehaviour
{
    [SerializeField] private SpriteRenderer icon;
    [SerializeField] private float showTime = 0.8f;
    [Tooltip("Start height and rise of the icon in pixels")]
    [SerializeField] private float startHeight = 30;
    [SerializeField] private float riseHeight = 10;

    [Header("Knockback")]
    [SerializeField] private float knockbackRadius = 4.5f;
    [SerializeField] private float knockbackForce = 11;
    [SerializeField] private LayerMask enemyLayers;

    private PlayerCombat combat;
    private PlayerEffects playerEffects;
    private float timeLeft;

    private void Awake()
    {
        combat = GetComponent<PlayerCombat>();
        playerEffects = GetComponent<PlayerEffects>();
    }

    private void OnEnable()
    {
        combat.UpgradeApplied += Show;
    }

    private void OnDisable()
    {
        combat.UpgradeApplied -= Show;
        icon.enabled = false;
    }

    private void Update()
    {
        if (!icon.enabled) return;
        timeLeft -= Time.deltaTime;
        icon.enabled = timeLeft > 0;
        // The icon gets slower at the top.
        float remaining = Mathf.Clamp01(timeLeft / showTime);
        float rise = riseHeight * (1 - remaining * remaining * remaining);
        icon.transform.localPosition = PixelGrid.ToUnits(0, startHeight + Mathf.Round(rise));
    }

    private void Show(Ability ability)
    {
        icon.sprite = ability.icon;
        icon.enabled = true;
        timeLeft = showTime;
        playerEffects.PlayUpgrade();
        EnemyKnockback.PushAway(transform.position, knockbackRadius, knockbackForce, enemyLayers);
    }
}
