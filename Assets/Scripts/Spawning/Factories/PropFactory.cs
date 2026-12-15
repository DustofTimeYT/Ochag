using Game.Props;
using Game.Utils;
using Reflex.Core;
using UnityEngine;

namespace Game.Spawning.Factories
{
    /// <summary>
    /// Фабрика объектов окружения (пропсов): создаёт экземпляр префаба, присваивает уникальный ID
    /// и внедряет сервисы сцены (например, <see cref="Game.Combat.IDamagePopupService"/>) через <see cref="FactoryBase"/>.
    /// </summary>
    public class PropFactory : FactoryBase, IPropFactory
    {
        /// <summary>
        /// Инициализирует фабрику пропсов.
        /// </summary>
        /// <param name="parentContainer">Родительский DI-контейнер сцены Reflex.</param>
        /// <param name="tickService">Сервис покадрового обновления моделей.</param>
        /// <param name="idGenerator">Генератор уникальных технических идентификаторов.</param>
        public PropFactory(
            Container parentContainer,
            ITickService tickService,
            IIdGenerator idGenerator)
            : base(parentContainer, tickService, idGenerator)
        {
        }

        /// <inheritdoc />
        public SpawnedObjectHandle Spawn(PropConfig propConfig, Vector3 position, Quaternion rotation)
        {
            if (propConfig == null)
            {
                Debug.LogError($"[{nameof(PropFactory)}] Не задан {nameof(PropConfig)}!");
                return null;
            }

            return CreateInstance(
                propConfig.Prefab,
                propConfig.name,
                position,
                rotation);
        }
    }
}
