using System.Collections.Generic;
using UnityEngine;

namespace Game.Spawning.Spawners
{
    /// <summary>
    /// Базовый компонент спавнера: управляет жизненным циклом созданных объектов (<see cref="Spawn"/> / <see cref="Despawn"/>)
    /// и отрисовывает точку и направление спавна в окне Scene.
    /// </summary>
    public abstract class SpawnerBase : MonoBehaviour, ISpawner
    {
        [Header("Общие настройки спавнера")]
        [SerializeField] private bool _spawnOnStart = true;

        private readonly List<SpawnedObjectHandle> _spawnedObjects = new();

        /// <summary>
        /// Список активных объектов, созданных этим спавнером.
        /// </summary>
        protected IReadOnlyList<SpawnedObjectHandle> SpawnedObjects => _spawnedObjects;

        /// <summary>
        /// Цвет отрисовки Gizmos спавнера в окне Scene.
        /// </summary>
        protected virtual Color GizmoColor => Color.green;

        /// <summary>
        /// Запускает спавн при старте сцены, если включён флаг <see cref="_spawnOnStart"/>.
        /// </summary>
        protected virtual void Start()
        {
            if (_spawnOnStart)
            {
                Spawn();
            }
        }

        /// <summary>
        /// Очищает все созданные спавнером объекты при его уничтожении.
        /// </summary>
        protected virtual void OnDestroy()
        {
            Despawn();
        }

        /// <inheritdoc />
        public void Spawn()
        {
            if (_spawnedObjects.Count > 0)
                return;

            OnSpawnRequested();
        }

        /// <inheritdoc />
        public void Despawn()
        {
            if (_spawnedObjects.Count == 0)
                return;

            for (int i = _spawnedObjects.Count - 1; i >= 0; i--)
            {
                DespawnHandle(_spawnedObjects[i]);
            }

            _spawnedObjects.Clear();
        }

        /// <summary>
        /// Регистрирует созданный дескриптор для автоматической очистки при вызове <see cref="Despawn"/>.
        /// </summary>
        /// <param name="handle">Дескриптор заспавненного объекта.</param>
        protected void RegisterSpawnedObject(SpawnedObjectHandle handle)
        {
            if (handle != null)
            {
                _spawnedObjects.Add(handle);
            }
        }

        /// <summary>
        /// Реализует логику спавна объектов в конкретном наследнике.
        /// </summary>
        protected abstract void OnSpawnRequested();

        /// <summary>
        /// Делегирует удаление конкретного объекта его фабрике.
        /// </summary>
        /// <param name="handle">Дескриптор удаляемого объекта.</param>
        protected abstract void DespawnHandle(SpawnedObjectHandle handle);

        /// <summary>
        /// Отрисовывает точку спавна и стрелку направления взгляда в окне Scene.
        /// </summary>
        protected virtual void OnDrawGizmos()
        {
            SpawnPointResolver.DrawPointGizmos(transform, true, GizmoColor);
        }


    }
}
