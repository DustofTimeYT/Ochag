using System.Collections.Generic;
using Game.Utils;
using UnityEngine;

namespace Game.Spawning
{
    /// <summary>
    /// Дескриптор заспавненного объекта, хранящий ссылки на его экземпляр на сцене и обновляемые модели
    /// для корректной отписки и очистки при деспавне.
    /// </summary>
    public sealed class SpawnedObjectHandle
    {
        /// <summary>
        /// Уникальный технический идентификатор объекта в текущей сессии.
        /// </summary>
        public string TechnicalId { get; }

        /// <summary>
        /// Корневой игровой объект на сцене.
        /// </summary>
        public GameObject RootObject { get; }

        /// <summary>
        /// Список обновляемых моделей объекта, зарегистрированных в <see cref="ITickService"/>.
        /// </summary>
        public IReadOnlyList<ITickable> Tickables { get; }

        /// <summary>
        /// Инициализирует дескриптор заспавненного объекта.
        /// </summary>
        /// <param name="technicalId">Технический идентификатор объекта.</param>
        /// <param name="rootObject">Корневой игровой объект на сцене.</param>
        /// <param name="tickables">Список моделей объекта, требующих покадрового обновления.</param>
        public SpawnedObjectHandle(string technicalId, GameObject rootObject, IReadOnlyList<ITickable> tickables)
        {
            TechnicalId = technicalId;
            RootObject = rootObject;
            Tickables = tickables;
        }
    }
}
