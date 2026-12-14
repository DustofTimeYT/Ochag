using Game.Camera;
using Game.Character;
using Game.Combat;
using Game.Spawning;
using Game.Spawning.Factories;
using Game.Utils;
using Game.Weapon;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;

namespace Game.Installers
{
    /// <summary>
    /// DI-инсталлер сцены для регистрации общих инфраструктурных сервисов, stateless-логик и фабрик.
    /// </summary>
    public class SceneInstaller : MonoBehaviour, IInstaller
    {
        [Header("Сервисы сцены")]
        [SerializeField] private TickService _tickService;
        [SerializeField] private DamagePopupService _damagePopupService;
        [SerializeField] private IsometricCameraController _cameraController;

        /// <summary>
        /// Регистрирует сервисы, логики и фабрики в контейнере Reflex.
        /// </summary>
        /// <param name="builder">Построитель контейнера зависимостей Reflex.</param>
        public void InstallBindings(ContainerBuilder builder)
        {
            if (_tickService != null)
                builder.RegisterValue(_tickService, new[] { typeof(ITickService) });

            if (_damagePopupService != null)
                builder.RegisterValue(_damagePopupService, new[] { typeof(IDamagePopupService) });

            if (_cameraController != null)
                builder.RegisterValue(_cameraController);

            builder.RegisterType(typeof(IdGenerator), new[] { typeof(IIdGenerator) }, Lifetime.Singleton, Reflex.Enums.Resolution.Lazy);
            builder.RegisterType(typeof(SpawnPointResolver), new[] { typeof(ISpawnPointResolver) }, Lifetime.Singleton, Reflex.Enums.Resolution.Lazy);

            builder.RegisterType(typeof(CharacterGameLogic), Lifetime.Singleton, Reflex.Enums.Resolution.Lazy);
            builder.RegisterType(typeof(WeaponGameLogic), Lifetime.Singleton, Reflex.Enums.Resolution.Lazy);

            builder.RegisterType(typeof(CharacterFactory), new[] { typeof(ICharacterFactory) }, Lifetime.Singleton, Reflex.Enums.Resolution.Lazy);
            builder.RegisterType(typeof(PropFactory), new[] { typeof(IPropFactory) }, Lifetime.Singleton, Reflex.Enums.Resolution.Lazy);
        }
    }
}
