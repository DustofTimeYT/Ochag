using Game.Character;
using Game.Weapon;
using Reflex.Attributes;
using UnityEngine;

namespace Game.Spawning.Spawners
{
    /// <summary>
    /// Точка спавна игрового персонажа на сцене: проверяет поверхность и свободное пространство
    /// через <see cref="ISpawnPointResolver"/> и создаёт игрока через <see cref="ICharacterFactory"/>.
    /// </summary>
    public class PlayerSpawner : SpawnerBase
    {
        [Header("Конфигурация игрока")]
        [SerializeField] private CharacterConfig _characterConfig;
        [SerializeField] private WeaponConfig _startingWeaponConfig;

        [Header("Проверка точки спавна")]
        [SerializeField] private PointSpawnSettings _pointSettings = new();

        private ICharacterFactory _characterFactory;
        private ISpawnPointResolver _pointResolver;

        /// <inheritdoc />
        protected override Color GizmoColor => new Color(0.2f, 0.7f, 1f, 1f);

        /// <summary>
        /// Внедряет фабрику персонажа и сервис проверки точки через DI.
        /// </summary>
        [Inject]
        public void Init(ICharacterFactory characterFactory, ISpawnPointResolver pointResolver)
        {
            _characterFactory = characterFactory;
            _pointResolver = pointResolver;
        }

        /// <inheritdoc />
        protected override void OnSpawnRequested()
        {
            if (_characterFactory == null)
                return;

            Vector3 position = transform.position;
            Quaternion rotation = transform.rotation;

            if (_pointResolver != null && !_pointResolver.TryResolvePoint(transform, _pointSettings, out position, out rotation))
            {
                Debug.LogWarning($"[{nameof(PlayerSpawner)}] Точка спавна игрока у {name} не прошла проверку пола или препятствий, спавн выполнен в позиции трансформа.", this);
                position = transform.position;
                rotation = transform.rotation;
            }

            SpawnedObjectHandle handle = _characterFactory.Spawn(
                _characterConfig,
                _startingWeaponConfig,
                position,
                rotation);

            RegisterSpawnedObject(handle);
        }

        /// <inheritdoc />
        protected override void DespawnHandle(SpawnedObjectHandle handle)
        {
            _characterFactory?.Despawn(handle);
        }

        /// <inheritdoc />
        protected override void OnDrawGizmos()
        {
            SpawnPointResolver.DrawValidatedPointGizmos(transform, _pointSettings, GizmoColor);
        }
    }
}
