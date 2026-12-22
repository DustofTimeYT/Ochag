# Spawning (Inheritance)

```mermaid
flowchart LR
    PointSpawnSettings["PointSpawnSettings"]
    SpawnAreaSettings["SpawnAreaSettings"]
    ISpawnPointResolver["ISpawnPointResolver"]
    SpawnPointResolver["SpawnPointResolver"]
    FactoryBase["FactoryBase"]
    CharacterFactory["CharacterFactory"]
    ICharacterFactory["ICharacterFactory"]
    PropFactory["PropFactory"]
    IPropFactory["IPropFactory"]
    SpawnerBase["SpawnerBase"]
    AreaSpawnerBase_TEntry_TPreset_["AreaSpawnerBase~TEntry,TPreset~"]
    PlayerSpawner["PlayerSpawner"]
    AreaSpawnerBase_PropSpawnEntry_PropSpawnerConfig_["AreaSpawnerBase~PropSpawnEntry,PropSpawnerConfig~"]
    PropSpawner["PropSpawner"]
    SpawnerPresetConfig_PropSpawnEntry_["SpawnerPresetConfig~PropSpawnEntry~"]
    PropSpawnerConfig["PropSpawnerConfig"]
    MonoBehaviour["MonoBehaviour"]
    ISpawner["ISpawner"]
    ScriptableObject["ScriptableObject"]
    SpawnerPresetConfig_T_["SpawnerPresetConfig~T~"]
    AreaSpawnerBase_PropSpawnEntry_PropSpawnerConfig_ --> PropSpawner
    FactoryBase --> CharacterFactory
    FactoryBase --> PropFactory
    ICharacterFactory -.-> CharacterFactory
    IPropFactory -.-> PropFactory
    ISpawner -.-> SpawnerBase
    ISpawnPointResolver -.-> SpawnPointResolver
    MonoBehaviour --> SpawnerBase
    PointSpawnSettings --> SpawnAreaSettings
    ScriptableObject --> SpawnerPresetConfig_T_
    SpawnerBase --> AreaSpawnerBase_TEntry_TPreset_
    SpawnerBase --> PlayerSpawner
    SpawnerPresetConfig_PropSpawnEntry_ --> PropSpawnerConfig
```
