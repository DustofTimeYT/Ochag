# Spawning (Overview)

```mermaid
classDiagram
    class AreaSpawnerBase~TEntry,TPreset~ {
        <<abstract>>
    }
    class CharacterFactory
    class FactoryBase {
        <<abstract>>
    }
    class ICharacterFactory {
        <<interface>>
    }
    class IPropFactory {
        <<interface>>
    }
    class ISpawner {
        <<interface>>
    }
    class ISpawnPointResolver {
        <<interface>>
    }
    class PlayerSpawner
    class PointSpawnSettings
    class PropFactory
    class PropSpawnEntry {
        <<struct>>
    }
    class PropSpawner
    class PropSpawnerConfig
    class SpawnAreaSettings
    class SpawnAreaShape {
        <<enumeration>>
    }
    class SpawnedObjectHandle
    class SpawnerBase {
        <<abstract>>
    }
    class SpawnerPresetConfig~T~
    class SpawnPointResolver
    class SpawnRotationMode {
        <<enumeration>>
    }
    class SpawnSourceMode {
        <<enumeration>>
    }
    PointSpawnSettings --> LayerMask : _obstacleLayer
    PointSpawnSettings --> LayerMask : GroundLayer
    PointSpawnSettings --> LayerMask : ObstacleLayer
    PointSpawnSettings <|-- SpawnAreaSettings
    SpawnAreaSettings --> SpawnAreaShape : Shape
    SpawnAreaSettings --> SpawnRotationMode : RotationMode
    SpawnAreaSettings --> Vector2 : AreaSize
    SpawnedObjectHandle --> GameObject : RootObject
    SpawnedObjectHandle --> IReadOnlyList : Tickables<ITickable>
    ISpawnPointResolver <|.. SpawnPointResolver
    FactoryBase <|-- CharacterFactory
    ICharacterFactory <|.. CharacterFactory
    CharacterFactory --> CharacterGameLogic : _characterGameLogic
    CharacterFactory --> WeaponGameLogic : _weaponGameLogic
    FactoryBase --> Container : _parentContainer
    FactoryBase --> ITickService : _tickService
    FactoryBase --> IIdGenerator : _idGenerator
    FactoryBase <|-- PropFactory
    IPropFactory <|.. PropFactory
    SpawnerBase <|-- AreaSpawnerBase~TEntry,TPreset~
    AreaSpawnerBase --> ISpawnPointResolver : _pointResolver
    SpawnerBase <|-- PlayerSpawner
    PlayerSpawner --> CharacterConfig : _characterConfig
    PlayerSpawner --> WeaponConfig : _startingWeaponConfig
    PlayerSpawner --> ICharacterFactory : _characterFactory
    PlayerSpawner --> ISpawnPointResolver : _pointResolver
    PlayerSpawner --> Color : GizmoColor
    PropSpawnEntry --> PropConfig : _config
    PropSpawnEntry --> PropConfig : Config
    AreaSpawnerBase~PropSpawnEntry,PropSpawnerConfig~ <|-- PropSpawner
    PropSpawner --> IPropFactory : _propFactory
    PropSpawner --> Color : GizmoColor
    SpawnerPresetConfig~PropSpawnEntry~ <|-- PropSpawnerConfig
    MonoBehaviour <|-- SpawnerBase
    ISpawner <|.. SpawnerBase
    SpawnerBase --> IReadOnlyList : SpawnedObjects<SpawnedObjectHandle>
    SpawnerBase --> Color : GizmoColor
    ScriptableObject <|-- SpawnerPresetConfig~T~
    SpawnerPresetConfig --> IReadOnlyList : Entries<TEntry>
```
