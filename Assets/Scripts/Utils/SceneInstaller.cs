using Game.Character;
using Game.Entity;
using Game.Utils;
using Game.Weapon;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;

namespace Game.Installers
{
    /// <summary>
    /// Временный DI-инсталлер сцены для сборки и регистрации зависимостей игрока и его стартового оружия.
    /// </summary>
    public class SceneInstaller : MonoBehaviour, IInstaller
    {
        [Header("Стартовая конфигурация игрока")]
        [SerializeField] private CharacterConfig _characterConfig;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private WeaponConfig _startingWeaponConfig;

        /// <summary>
        /// Регистрирует модели, логику, данные сессии и контроллер игрока в DI-контейнере сцены.
        /// </summary>
        /// <param name="builder">Построитель контейнера зависимостей Reflex.</param>
        public void InstallBindings(ContainerBuilder builder)
        {
            var sessionData = new CharacterSessionData(_characterConfig);
            var characterGameLogic = new CharacterGameLogic();

            builder.RegisterValue(sessionData);
            builder.RegisterValue(characterGameLogic);
            builder.RegisterType(
                typeof(CharacterModel),
                new[]
                {
                    typeof(IMoveControl), typeof(ITickable),
                    typeof(IBattleModeControl), typeof(IDodgeControl),
                    typeof(IStatsReadonly), typeof(IHealthControl), typeof(IStaminaControl)
                },
                Lifetime.Singleton,
                Reflex.Enums.Resolution.Lazy);

            var weaponSessionData = new WeaponSessionData();
            var weaponGameLogic = new WeaponGameLogic();
            var weaponModel = new WeaponModel(weaponSessionData, weaponGameLogic, _startingWeaponConfig);

            builder.RegisterValue(weaponModel, new[] { typeof(IWeaponReadonly), typeof(IWeaponControl) });
            builder.RegisterValue(_playerController);
        }
    }
}
