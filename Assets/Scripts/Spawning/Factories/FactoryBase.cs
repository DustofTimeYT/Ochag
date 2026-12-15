using System;
using Game.Utils;
using Reflex.Core;
using Reflex.Injectors;
using UnityEngine;

namespace Game.Spawning.Factories
{
    /// <summary>
    /// Базовая абстрактная фабрика игровых объектов: генерирует технический ID, инстанцирует префаб,
    /// изолирует локальные зависимости в дочернем DI-контейнере и регистрирует тики в <see cref="ITickService"/>.
    /// </summary>
    public abstract class FactoryBase
    {
        private readonly Container _parentContainer;
        private readonly ITickService _tickService;
        private readonly IIdGenerator _idGenerator;

        /// <summary>
        /// Инициализирует базовую фабрику.
        /// </summary>
        /// <param name="parentContainer">Родительский DI-контейнер сцены Reflex.</param>
        /// <param name="tickService">Сервис покадрового обновления моделей.</param>
        /// <param name="idGenerator">Генератор уникальных технических идентификаторов.</param>
        protected FactoryBase(
            Container parentContainer,
            ITickService tickService,
            IIdGenerator idGenerator)
        {
            _parentContainer = parentContainer ?? throw new ArgumentNullException(nameof(parentContainer));
            _tickService = tickService ?? throw new ArgumentNullException(nameof(tickService));
            _idGenerator = idGenerator ?? throw new ArgumentNullException(nameof(idGenerator));
        }

        /// <summary>
        /// Создаёт экземпляр объекта на сцене, внедряет зависимости в дочернем контейнере и регистрирует тики.
        /// </summary>
        /// <param name="prefab">Префаб создаваемого объекта.</param>
        /// <param name="idPrefix">Префикс для генерации уникального технического идентификатора.</param>
        /// <param name="position">Мировая позиция спавна.</param>
        /// <param name="rotation">Начальная ориентация объекта.</param>
        /// <param name="registerLocalBindings">Делегат регистрации локальных моделей и контрактов в дочернем DI-контейнере.</param>
        /// <param name="tickables">Обновляемые модели объекта для регистрации в <see cref="ITickService"/>.</param>
        /// <returns>Дескриптор заспавненного объекта или <see langword="null"/> при ошибке.</returns>
        protected SpawnedObjectHandle CreateInstance(
            GameObject prefab,
            string idPrefix,
            Vector3 position,
            Quaternion rotation,
            Action<ContainerBuilder> registerLocalBindings = null,
            params ITickable[] tickables)
        {
            if (prefab == null)
            {
                Debug.LogError($"[{GetType().Name}] Не задан префаб для спавна!");
                return null;
            }

            string technicalId = _idGenerator.Generate(idPrefix);

            GameObject instance = UnityEngine.Object.Instantiate(prefab, position, rotation);
            instance.name = technicalId;

            if (registerLocalBindings != null)
            {
                using Container scopedContainer = _parentContainer.Scope(registerLocalBindings);
                GameObjectInjector.InjectRecursive(instance, scopedContainer);
            }
            else
            {
                GameObjectInjector.InjectRecursive(instance, _parentContainer);
            }

            ITickable[] registeredTickables = tickables ?? Array.Empty<ITickable>();
            for (int i = 0; i < registeredTickables.Length; i++)
            {
                _tickService.Register(registeredTickables[i]);
            }

            return new SpawnedObjectHandle(technicalId, instance, registeredTickables);
        }

        /// <summary>
        /// Отписывает модели объекта от <see cref="ITickService"/> и уничтожает его на сцене.
        /// </summary>
        /// <param name="handle">Дескриптор удаляемого объекта.</param>
        public void Despawn(SpawnedObjectHandle handle)
        {
            if (handle == null)
                return;

            if (handle.Tickables != null)
            {
                for (int i = 0; i < handle.Tickables.Count; i++)
                {
                    _tickService.Unregister(handle.Tickables[i]);
                }
            }

            if (handle.RootObject != null)
            {
                UnityEngine.Object.Destroy(handle.RootObject);
            }
        }
    }
}
