namespace Game.Utils
{
    /// <summary>
    /// Контракт для обновления состояния объектов, не наследующих <see cref="UnityEngine.MonoBehaviour"/>.
    /// </summary>
    public interface ITickable
    {
        /// <summary>
        /// Выполняет обновление состояния за прошедший кадр.
        /// </summary>
        /// <param name="deltaTime">Время, прошедшее с предыдущего кадра (сек).</param>
        void Tick(float deltaTime);
    }
}
