using UnityEngine;

namespace Game.Spawning.Spawners
{
    /// <summary>
    /// Переиспользуемый пресет-конфигурация для группового спавна пропсов.
    /// </summary>
    [CreateAssetMenu(fileName = "NewPropSpawnerConfig", menuName = "Game/Spawning/Prop Spawner Config")]
    public class PropSpawnerConfig : SpawnerPresetConfig<PropSpawnEntry>
    {
    }
}
