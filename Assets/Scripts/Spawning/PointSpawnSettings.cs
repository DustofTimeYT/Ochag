using System;
using Game.Utils;
using UnityEngine;

namespace Game.Spawning
{
    /// <summary>
    /// Базовые настройки проверки поверхности и свободного пространства для точки спавна.
    /// </summary>
    [Serializable]
    public class PointSpawnSettings
    {
        [Header("Проверка поверхности")]
        [Tooltip("Выравнивать ли точку по высоте пола через Raycast вниз.")]
        [SerializeField] private bool _snapToGround = true;

        [EnableIf("_snapToGround")]
        [Tooltip("Глубина поиска пола вниз от плоскости спавнера (м).")]
        [Min(0.1f)][SerializeField] private float _groundCheckDepth = 2f;

        [EnableIf("_snapToGround")]
        [Tooltip("Слои пола/земли, на которые ставится объект.")]
        [SerializeField] private LayerMask _groundLayer = ~0;

        [Header("Проверка препятствий")]
        [Tooltip("Слои стен, пропсов и существ, в которых нельзя спавнить объект.")]
        [SerializeField] private LayerMask _obstacleLayer;

        [Tooltip("Радиус проверки свободного места вокруг точки спавна (м).")]
        [Min(0.1f)][SerializeField] private float _clearanceRadius = 0.6f;

        /// <summary>
        /// Нужно ли привязывать точку спавна к поверхности пола лучом вниз.
        /// </summary>
        public bool SnapToGround => _snapToGround;

        /// <summary>
        /// Глубина поиска пола вниз от плоскости спавнера (для плоских форм).
        /// </summary>
        public float GroundCheckDepth => _groundCheckDepth;

        /// <summary>
        /// Маска слоёв пола/земли.
        /// </summary>
        public LayerMask GroundLayer => _groundLayer;

        /// <summary>
        /// Маска слоёв стен, препятствий и других объектов.
        /// </summary>
        public LayerMask ObstacleLayer => _obstacleLayer;

        /// <summary>
        /// Минимальный радиус свободного пространства в точке спавна (м).
        /// </summary>
        public float ClearanceRadius => _clearanceRadius;

        /// <summary>
        /// Вычисляет верхний отступ старта луча и общую дистанцию проверки пола для кандидата.
        /// </summary>
        public virtual void GetGroundRayParameters(float defaultTopPadding, out float topOffset, out float maxDistance)
        {
            topOffset = defaultTopPadding;
            maxDistance = defaultTopPadding + _groundCheckDepth;
        }
    }
}
