namespace Game.Spawning.Spawners
{
    /// <summary>
    /// Источник состава объектов для группового спавнера.
    /// </summary>
    public enum SpawnSourceMode
    {
        /// <summary>
        /// Набор объектов задаётся вручную прямо в инспекторе спавнера на сцене.
        /// </summary>
        Manual,

        /// <summary>
        /// Набор объектов берётся из переиспользуемого <see cref="UnityEngine.ScriptableObject"/> пресета.
        /// </summary>
        Preset
    }
}
