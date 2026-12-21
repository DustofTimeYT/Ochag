using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Базовый конфиг периодического эффекта, накладываемого при попадании атаки (горение, замедление и т.д.).
    /// </summary>
    public abstract class AttackEffectConfig : ScriptableObject
    {
        [Tooltip("Длительность действия эффекта (сек).")]
        [Min(0.1f)][SerializeField] private float _duration = 3f;

        [Tooltip("Интервал срабатывания тика эффекта (сек).")]
        [Min(0.1f)][SerializeField] private float _tickInterval = 1f;

        /// <summary>
        /// Общая длительность действия эффекта (сек).
        /// </summary>
        public float Duration => _duration;

        /// <summary>
        /// Интервал между срабатываниями эффекта (сек).
        /// </summary>
        public float TickInterval => _tickInterval;
    }
}
