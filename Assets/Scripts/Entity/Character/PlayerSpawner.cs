using Game.Spawning;
using Game.Weapon;
using Reflex.Attributes;
using UnityEngine;

namespace Game.Character
{
    /// <summary>
    /// Точка спавна игрового персонажа на сцене: создаёт игрока через <see cref="ICharacterFactory"/>.
    /// </summary>
    public class PlayerSpawner : MonoBehaviour
    {
        [Header("Конфигурация спавна")]
        [SerializeField] private CharacterConfig _characterConfig;
        [SerializeField] private WeaponConfig _startingWeaponConfig;
        [SerializeField] private bool _spawnOnStart = true;

        private ICharacterFactory _characterFactory;
        private SpawnedObjectHandle _spawnedPlayer;

        /// <summary>
        /// Внедряет фабрику игрового персонажа через DI.
        /// </summary>
        /// <param name="characterFactory">Фабрика игрового персонажа.</param>
        [Inject]
        public void Init(ICharacterFactory characterFactory)
        {
            _characterFactory = characterFactory;
        }

        private void Start()
        {
            if (_spawnOnStart)
            {
                Spawn();
            }
        }

        private void OnDestroy()
        {
            Despawn();
        }

        /// <summary>
        /// Спавнит игрока в позиции и ориентации этой точки спавна (если он ещё не создан).
        /// </summary>
        public void Spawn()
        {
            if (_spawnedPlayer != null || _characterFactory == null)
                return;

            _spawnedPlayer = _characterFactory.Spawn(
                _characterConfig,
                _startingWeaponConfig,
                transform.position,
                transform.rotation);
        }

        /// <summary>
        /// Удаляет заспавненного игрока и отписывает его модели от обновлений.
        /// </summary>
        public void Despawn()
        {
            if (_spawnedPlayer == null)
                return;

            _characterFactory?.Despawn(_spawnedPlayer);
            _spawnedPlayer = null;
        }
    }
}
