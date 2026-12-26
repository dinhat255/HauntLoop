using System.Collections.Generic;
using UnityEngine;

// A ghost of the player repeats an attack.
[CreateAssetMenu(menuName = "HauntLoop/Abilities/Echo")]
public class EchoAbility : Ability
{
    [Header("One value per level")]
    [Tooltip("Seconds between two ghosts")]
    [SerializeField] private float[] interval = { 1.2f, 0.84f, 0.84f, 0.42f };
    [SerializeField] private float[] damage = { 1, 1, 1.6f, 1.6f };

    [Header("Ghost")]
    [SerializeField] private EchoGhost ghostPrefab;
    [Tooltip("The ghost attacks the nearest enemy in this range")]
    [SerializeField] private float aimRange = 9;

    private readonly List<Enemy> nearbyEnemies = new List<Enemy>();
    private EchoGhost ghost;
    private AttackInfo savedAttack;
    private float nextGhostTime;
    private float attackTime;
    private bool isWaiting;

    public override void OnAttack(AttackInfo attack)
    {
        if (Time.time < nextGhostTime) return;
        nextGhostTime = Time.time + GetLevelValue(interval);
        attackTime = Time.time + GetLevelValue(interval) * 0.5f;
        savedAttack = attack;
        isWaiting = true;
        if (!ghost) ghost = Instantiate(ghostPrefab);
        ghost.Show(Context.HeldWeapon);
    }

    public override void OnTick(float dt)
    {
        Charge = 1 - Mathf.Clamp01((nextGhostTime - Time.time) / GetLevelValue(interval));
        if (isWaiting && Time.time >= attackTime) RepeatAttack();
    }

    public override void OnStop()
    {
        isWaiting = false;
        if (ghost) ghost.Hide();
    }

    private void RepeatAttack()
    {
        OnStop();
        NotifyTriggered();
        if (AudioManager.Instance) AudioManager.Instance.PlayEchoSfx();
        // Without an enemy in range the ghost attacks in the original direction.
        Vector2 origin = savedAttack.Origin;
        Vector2 aim = savedAttack.Aim;
        Context.HitDetector.FindNearest(origin, aimRange, 1, nearbyEnemies);
        if (nearbyEnemies.Count > 0) aim = ((Vector2)nearbyEnemies[0].transform.position - origin).normalized;
        Context.Weapon.PerformAttack(new AttackInfo(savedAttack.Weapon, origin, aim, savedAttack.Damage * GetLevelValue(damage)));
    }
}
