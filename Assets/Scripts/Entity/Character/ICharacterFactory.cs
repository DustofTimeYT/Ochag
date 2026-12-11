using Game.Spawning;
using Game.Weapon;
using UnityEngine;

namespace Game.Character
{
    /// <summary>
    /// Контракт фабрики игрового персонажа.
    /// </summary>
    public interface ICharacterFactory
    {
        /// <summary>
        /// Создаёт экземпляр игрового персонажа в заданной точке с указанной конфигурацией и оружием.
        /// </summary>
        /// <param name="characterConfig">Конфигурация игрового персонажа.</param>
        /// <param name="startingWeapon">Стартовая конфигурация оружия (может быть <see langword="null"/>).</param>
        /// <param name="position">Мировая позиция спавна.</param>
        /// <param name="rotation">Начальная ориентация персонажа.</param>
        /// <returns>Дескриптор созданного персонажа или <see langword="null"/> при ошибке.</returns>
        SpawnedObjectHandle Spawn(
            CharacterConfig characterConfig,
            WeaponConfig startingWeapon,
            Vector3 position,
            Quaternion rotation);

        /// <summary>
        /// Удаляет заспавненного персонажа и отписывает его модели от обновлений.
        /// </summary>
        /// <param name="handle">Дескриптор удаляемого персонажа.</param>
        void Despawn(SpawnedObjectHandle handle);
    }
}
