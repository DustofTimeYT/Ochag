using System;
using Game.Entity;
using Game.Character;
using Game.Utils;
using Game.Weapon;
using Reflex.Core;
using UnityEngine;

namespace Game.Spawning.Factories
{
    /// <summary>
    /// Фабрика игрового персонажа: использует общие stateless-логики из DI,
    /// собирает локальные модели и делегирует инстанцирование в <see cref="FactoryBase"/>.
    /// </summary>
    public class CharacterFactory : FactoryBase, ICharacterFactory
    {
        private readonly CharacterGameLogic _characterGameLogic;
        private readonly WeaponGameLogic _weaponGameLogic;

        /// <summary>
        /// Инициализирует фабрику игрового персонажа.
        /// </summary>
        public CharacterFactory(
            Container parentContainer,
            ITickService tickService,
            IIdGenerator idGenerator,
            CharacterGameLogic characterGameLogic,
            WeaponGameLogic weaponGameLogic)
            : base(parentContainer, tickService, idGenerator)
        {
            _characterGameLogic = characterGameLogic ?? throw new ArgumentNullException(nameof(characterGameLogic));
            _weaponGameLogic = weaponGameLogic ?? throw new ArgumentNullException(nameof(weaponGameLogic));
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
