using System;
using System.Collections.Generic;
using Game.Combat;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Описание одного конкретного удара или выстрела в серии комбо оружия.
    /// </summary>
    [Serializable]
    public class AttackData
    {
        [Tooltip("Настройки анимации и таймингов этого удара.")]
        [SerializeField] private AttackAnimationData _animation;

        /// <summary>
        /// Настройки клипа и таймингов анимации этого удара.
        /// </summary>
        public AttackAnimationData Animation => _animation;

        [Tooltip("Префаб снаряда (заполняется для дальних атак: стрела, огненный шар и т.д.).")]
        [SerializeField] private Projectile _projectilePrefab;

        /// <summary>
        /// Префаб выпускаемого снаряда (или <see langword="null"/> для атак ближнего боя).
        /// </summary>
        public Projectile ProjectilePrefab => _projectilePrefab;

        [Tooltip("Множитель урона этого удара (умножается на базовый урон оружия и Силу).")]
        [Min(0.1f)][SerializeField] private float _damageMultiplier = 1f;

        /// <summary>
        /// Множитель урона этого удара.
        /// </summary>
        public float DamageMultiplier => _damageMultiplier;

        [Tooltip("Расход выносливости на выполнение удара.")]
        [Min(0f)][SerializeField] private float _staminaCost = 15f;

        /// <summary>
        /// Расход выносливости на выполнение удара.
        /// </summary>
        public float StaminaCost => _staminaCost;

        [Tooltip("Опциональные эффекты, накладываемые при попадании (например, горение от огненного шара).")]
        [SerializeField] private List<AttackEffectConfig> _effects = new();

        /// <summary>
        /// Список периодических эффектов, накладываемых при попадании.
        /// </summary>
        public IReadOnlyList<AttackEffectConfig> Effects => _effects;
    }
}
