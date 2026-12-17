using UnityEngine;

public sealed class SweepAttack : PulseAttack
{
    [SerializeField, Range(30, 330)] private float arc = 210;
    protected override float Angle => arc;
}
