using System.Collections.Generic;
using UnityEngine;

namespace Game.Spawning.Spawners
{
    /// <summary>
    /// Базовый абстрактный <see cref="ScriptableObject"/> для пресетов групповых спавнеров.
    /// </summary>
    /// <typeparam name="TEntry">Тип записи спавна (сущность, оружие, количество).</typeparam>
    public abstract class SpawnerPresetConfig<TEntry> : ScriptableObject
    {
        [SerializeField] private List<TEntry> _entries = new();

        /// <summary>
        /// Список записей объектов, входящих в этот пресет спавна.
        /// </summary>
        public IReadOnlyList<TEntry> Entries => _entries;
    }
}
