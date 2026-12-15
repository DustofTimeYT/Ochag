namespace Game.Spawning
{
    /// <summary>
    /// Правило выбора начальной ориентации заспавненного объекта.
    /// </summary>
    public enum SpawnRotationMode
    {
        /// <summary>
        /// Объект смотрит в направлении оси Z (<see cref="UnityEngine.Transform.forward"/>) спавнера.
        /// </summary>
        SpawnerForward,

        /// <summary>
        /// Объект получает случайный поворот вокруг вертикальной оси Y.
        /// </summary>
        RandomY
    }
}
