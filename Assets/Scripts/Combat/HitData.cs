using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Данные о нанесённом попадании, передаваемые от источника атаки к цели.
    /// </summary>
    public readonly struct HitData
    {
        /// <summary>
        /// Базовый урон удара до учёта защиты цели.
        /// </summary>
        public readonly int Damage;

        /// <summary>
        /// Нормализованный вектор направления удара в мировых координатах.
        /// </summary>
        public readonly Vector3 HitDirection;

        /// <summary>
        /// Список эффектов, накладываемых при попадании (или <see langword="null"/>, если эффектов нет).
        /// </summary>
        public readonly IReadOnlyList<AttackEffectConfig> Effects;

        /// <summary>
        /// Инициализирует структуру данных попадания.
        /// </summary>
        /// <param name="damage">Базовый урон удара.</param>
        /// <param name="hitDirection">Нормализованный вектор направления удара.</param>
        /// <param name="effects">Список эффектов атаки (необязательно).</param>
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
}
