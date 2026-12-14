using Game.Props;
using UnityEngine;

namespace Game.Spawning
{
    /// <summary>
    /// Контракт фабрики для создания и удаления интерактивных объектов окружения (пропсов).
    /// </summary>
    public interface IPropFactory
    {
        /// <summary>
        /// Создаёт экземпляр пропса в заданной позиции и ориентации с внедрением сервисов сцены.
        /// </summary>
        /// <param name="propConfig">Конфигурация пропса.</param>
        /// <param name="position">Мировая позиция спавна.</param>
        /// <param name="rotation">Начальная ориентация объекта.</param>
        /// <returns>Дескриптор заспавненного объекта или <see langword="null"/> при ошибке.</returns>
        SpawnedObjectHandle Spawn(PropConfig propConfig, Vector3 position, Quaternion rotation);

        /// <summary>
        /// Удаляет заспавненный пропс и отписывает его обновляемые компоненты.
        /// </summary>
        /// <param name="handle">Дескриптор удаляемого объекта.</param>
        void Despawn(SpawnedObjectHandle handle);
    }
}
