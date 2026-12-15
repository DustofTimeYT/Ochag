using System;
using Game.Utils;
using UnityEngine;

namespace Game.Spawning
{
    /// <summary>
    /// Настройки плоской или объёмной области спавна (расширяет <see cref="PointSpawnSettings"/>).
    /// </summary>
    [Serializable]
    public class SpawnAreaSettings : PointSpawnSettings
    {
        [Header("Геометрия и ориентация")]
        [SerializeField] private SpawnRotationMode _rotationMode = SpawnRotationMode.RandomY;
        [SerializeField] private SpawnAreaShape _shape = SpawnAreaShape.Circle;

        [EnableIf("_shape", (int)SpawnAreaShape.Circle, (int)SpawnAreaShape.Cylinder)]
        [Tooltip("Радиус области спавна (для форм Circle и Cylinder).")]
        [Min(0.1f)][SerializeField] private float _radius = 3f;

        [EnableIf("_shape", (int)SpawnAreaShape.Rect, (int)SpawnAreaShape.Box)]
        [Tooltip("Размеры области спавна по X и Z (для форм Rect и Box).")]
        [SerializeField] private Vector2 _areaSize = new Vector2(4f, 4f);

        [EnableIf("_shape", (int)SpawnAreaShape.Cylinder, (int)SpawnAreaShape.Box)]
        [Tooltip("Высота объёмной зоны спавна и коридора поиска пола (для форм Cylinder и Box).")]
        [Min(0.2f)][SerializeField] private float _height = 2f;

        /// <summary>
        /// Геометрическая форма области спавна.
        /// </summary>
        public SpawnAreaShape Shape => _shape;

        /// <summary>
        /// Правило выбора ориентации заспавненного объекта.
        /// </summary>
        public SpawnRotationMode RotationMode => _rotationMode;

        /// <summary>
        /// Радиус круга или цилиндра спавна.
        /// </summary>
        public float Radius => _radius;

        /// <summary>
        /// Размеры прямоугольника или параллелепипеда по X и Z.
        /// </summary>
        public Vector2 AreaSize => _areaSize;

        /// <summary>
        /// Высота объёмной области (для форм <see cref="SpawnAreaShape.Cylinder"/> и <see cref="SpawnAreaShape.Box"/>).
        /// </summary>
        public float Height => _height;

        /// <summary>
        /// Является ли выбранная форма объёмной (<see cref="SpawnAreaShape.Cylinder"/> или <see cref="SpawnAreaShape.Box"/>).
        /// </summary>
        public bool IsVolumetric => _shape == SpawnAreaShape.Cylinder || _shape == SpawnAreaShape.Box;

        /// <inheritdoc />
        public override void GetGroundRayParameters(float defaultTopPadding, out float topOffset, out float maxDistance)
        {
            if (IsVolumetric)
            {
                topOffset = _height;
                maxDistance = _height;
                return;
            }

            base.GetGroundRayParameters(defaultTopPadding, out topOffset, out maxDistance);
        }
    }
}
