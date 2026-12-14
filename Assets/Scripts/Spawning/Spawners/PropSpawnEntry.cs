using System;
using Game.Props;
using UnityEngine;

namespace Game.Spawning.Spawners
{
    /// <summary>
    /// Запись о спавне группы однотипных пропсов.
    /// </summary>
    [Serializable]
    public struct PropSpawnEntry
    {
        [Tooltip("Конфигурация пропса для спавна.")]
        [SerializeField] private PropConfig _config;

        [Tooltip("Количество экземпляров этого пропса для создания.")]
        [Min(1)][SerializeField] private int _count;

        /// <summary>
        /// Конфигурация пропса.
        /// </summary>
        public PropConfig Config => _config;

        /// <summary>
        /// Количество экземпляров для создания.
        /// </summary>
        public int Count => Mathf.Max(1, _count);
    }
}
