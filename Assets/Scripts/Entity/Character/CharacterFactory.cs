using Game.Entity;
using Game.Spawning;
using Game.Utils;
using Game.Weapon;
using Reflex.Core;
using UnityEngine;

namespace Game.Character
{
    /// <summary>
    /// Фабрика игрового персонажа: переиспользует stateless-логику персонажа и оружия,
    /// собирает локальные модели и делегирует инстанцирование в <see cref="FactoryBase"/>.
    /// </summary>
    public class CharacterFactory : FactoryBase, ICharacterFactory
    {
        private readonly CharacterGameLogic _characterGameLogic = new();
        private readonly WeaponGameLogic _weaponGameLogic = new();

        /// <summary>
        /// Инициализирует фабрику игрового персонажа.
        /// </summary>
        /// <param name="parentContainer">Родительский DI-контейнер сцены Reflex.</param>
        /// <param name="tickService">Сервис покадрового обновления моделей.</param>
        /// <param name="idGenerator">Генератор уникальных технических идентификаторов.</param>
        public CharacterFactory(
            Container parentContainer,
            ITickService tickService,
            IIdGenerator idGenerator)
            : base(parentContainer, tickService, idGenerator)
        {
        }

        /// <inheritdoc />
        public SpawnedObjectHandle Spawn(
            CharacterConfig characterConfig,
            WeaponConfig startingWeapon,
            Vector3 position,
            Quaternion rotation)
        {
            if (characterConfig == null)
            {
                Debug.LogError($"[{nameof(CharacterFactory)}] Не задан {nameof(CharacterConfig)}!");
                return null;
            }

            var sessionData = new CharacterSessionData(characterConfig);
            var characterModel = new CharacterModel(sessionData, _characterGameLogic);

            var weaponSessionData = new WeaponSessionData();
            var weaponModel = new WeaponModel(weaponSessionData, _weaponGameLogic, startingWeapon);

            return CreateInstance(
                characterConfig.Prefab,
                characterConfig.name,
                position,
                rotation,
                builder =>
                {
                    builder.RegisterValue(characterModel, new[]
                    {
                        typeof(ICharacterControl),
                        typeof(IMoveControl),
                        typeof(IBattleModeControl),
                        typeof(IDodgeControl),
                        typeof(IStatsReadonly),
                        typeof(IHealthControl),
                        typeof(IHealthReadonly),
                        typeof(IStaminaControl),
                        typeof(IBattleModeReadonly)
                    });

                    builder.RegisterValue(weaponModel, new[]
                    {
                        typeof(IWeaponReadonly),
                        typeof(IWeaponControl)
                    });
                },
                characterModel,
                weaponModel);
        }
    }
}
