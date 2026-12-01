using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Данные о нанесённом попадании, передаваемые от источника атаки к цели.
/// </summary>
public readonly struct HitData
{
    public readonly float Damage;
    public readonly Vector3 HitPoint;
    public readonly Vector3 HitDirection;
    public readonly EntityController Attacker;
    public readonly IReadOnlyList<AttackEffectConfig> Effects;

    public HitData(
        float damage,
        Vector3 hitPoint,
        Vector3 hitDirection,
        EntityController attacker,
        IReadOnlyList<AttackEffectConfig> effects = null)
    {
        Damage = damage;
        HitPoint = hitPoint;
        HitDirection = hitDirection;
        Attacker = attacker;
        Effects = effects;
    }
}
