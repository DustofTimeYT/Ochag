using System;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Настройки клипа и таймингов воспроизведения анимации конкретного удара.
    /// </summary>
    [Serializable]
    public struct AttackAnimationData
    {
        [Tooltip("Клип анимации для этого удара.")]
        [SerializeField] private AnimationClip _clip;

        /// <summary>
        /// Клип анимации удара.
        /// </summary>
        public AnimationClip Clip => _clip;

        [Tooltip("Длительность плавного перехода (бленда) в этот удар (сек).")]
        [Range(0f, 0.5f)][SerializeField] private float _transitionDuration;

        /// <summary>
        /// Длительность плавного перехода (бленда) в эту анимацию (сек).
        /// </summary>
        public float TransitionDuration => _transitionDuration;

        [Tooltip("Смещение старта клипа (0 — с самого начала, 0.1 — пропустить первые 10% замаха).")]
        [Range(0f, 0.5f)][SerializeField] private float _transitionOffset;

        /// <summary>
        /// Нормализованное смещение точки старта клипа (0..1).
        /// </summary>
        public float TransitionOffset => _transitionOffset;

        [Tooltip("Доля анимации (0..1), начиная с которой открывается окно для следующего удара комбо.")]
        [Range(0.1f, 0.95f)][SerializeField] private float _comboWindowStart;

        /// <summary>
        /// Нормализованное время анимации (0..1), с которого разрешено продолжить комбо.
        /// </summary>
        public float ComboWindowStart => _comboWindowStart > 0f ? _comboWindowStart : 0.66f;
    }
}
