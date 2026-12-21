using UnityEngine;

namespace Game.Spawning
{
    /// <summary>
    /// Контракт stateless-сервиса подбора безопасных точек и ориентаций спавна.
    /// </summary>
    public interface ISpawnPointResolver
    {
        /// <summary>
        /// Проверяет и привязывает к поверхности одиночную точку спавна.
        /// </summary>
        bool TryResolvePoint(Transform origin, PointSpawnSettings settings, out Vector3 position, out Quaternion rotation);

        /// <summary>
        /// Пытается найти свободную и безопасную позицию и ориентацию внутри области спавна.
        /// </summary>
        bool TryResolvePose(Transform origin, SpawnAreaSettings settings, out Vector3 position, out Quaternion rotation);
    }
}
