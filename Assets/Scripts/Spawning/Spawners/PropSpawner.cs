using Reflex.Attributes;
using UnityEngine;

namespace Game.Spawning.Spawners
{
    /// <summary>
    /// Групповой спавнер объектов окружения (пропсов) с поддержкой области размещения,
    /// капа объектов и режимов <see cref="SpawnSourceMode.Manual"/> / <see cref="SpawnSourceMode.Preset"/>.
    /// </summary>
    public class PropSpawner : AreaSpawnerBase<PropSpawnEntry, PropSpawnerConfig>
    {
        private IPropFactory _propFactory;

        /// <inheritdoc />
        protected override Color GizmoColor => new Color(1f, 0.75f, 0.2f, 1f);

        /// <summary>
        /// Внедряет фабрику пропсов через DI.
        /// </summary>
        /// <param name="propFactory">Фабрика объектов окружения.</param>
        [Inject]
        public void Init(IPropFactory propFactory)
        {
            _propFactory = propFactory;
        }

        /// <inheritdoc />
        protected override int GetEntryCount(PropSpawnEntry entry) => entry.Count;

        /// <inheritdoc />
        protected override void SpawnSingleFromEntry(PropSpawnEntry entry)
        {
            if (_propFactory == null || entry.Config == null)
                return;

            if (!TryGetAreaPose(out Vector3 position, out Quaternion rotation))
            {
                Debug.LogWarning(
                    $"[{nameof(PropSpawner)}] Не удалось найти свободную точку спавна для {entry.Config.name} в {name}.",
                    this);
                return;
            }

            SpawnedObjectHandle handle = _propFactory.Spawn(entry.Config, position, rotation);
            RegisterSpawnedObject(handle);
        }

        /// <inheritdoc />
        protected override void DespawnHandle(SpawnedObjectHandle handle)
        {
            _propFactory?.Despawn(handle);
        }
    }
}
