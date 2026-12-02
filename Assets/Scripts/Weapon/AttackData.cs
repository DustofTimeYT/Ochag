using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описание одного конкретного удара / каста в серии комбо оружия.
/// </summary>
[Serializable]
public class AttackData
{
    [Tooltip("Клип анимации для этого удара (подставляется в перегрузку аниматора).")]
    [SerializeField] private AnimationClip _animationClip;
    public AnimationClip AnimationClip => _animationClip;

    [Tooltip("Множитель урона этого удара (умножается на базовый урон оружия и Силу).")]
    [Min(0.1f)][SerializeField] private float _damageMultiplier = 1f;
    public float DamageMultiplier => _damageMultiplier;

    [Tooltip("Расход выносливости на выполнение удара.")]
    [Min(0f)][SerializeField] private float _staminaCost = 15f;
    public float StaminaCost => _staminaCost;

    [Tooltip("Опциональные эффекты, накладываемые при попадании (например, горение от огненного шара).")]
    [SerializeField] private List<AttackEffectConfig> _effects = new();
    public IReadOnlyList<AttackEffectConfig> Effects => _effects;
}
