using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Данные о нанесённом попадании, передаваемые от источника атаки к цели.
/// </summary>
public readonly struct HitData
{
    public readonly int Damage;
    public readonly Vector3 HitDirection;
    public readonly IReadOnlyList<AttackEffectConfig> Effects;

    public HitData(
        int damage,
        Vector3 hitDirection,
        IReadOnlyList<AttackEffectConfig> effects = null)
    {
        Damage = damage;
        HitDirection = hitDirection;
        Effects = effects;
    }
}