# Spawning (Full)

```mermaid
classDiagram
    class AreaSpawnerBase~TEntry,TPreset~ {
        <<abstract>>
        + Init(pointResolver:ISpawnPointResolver) : void
    }
    class CharacterFactory {
        + CharacterFactory(parentContainer:Container, tickService:ITickService, idGenerator:IIdGenerator, characterGameLogic:CharacterGameLogic, weaponGameLogic:WeaponGameLogic)
        + Spawn(characterConfig:CharacterConfig, startingWeapon:WeaponConfig, position:Vector3, rotation:Quaternion) : SpawnedObjectHandle
    }
    class FactoryBase {
        <<abstract>>
        + Despawn(handle:SpawnedObjectHandle) : void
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
    class PlayerSpawner {
        + Init(characterFactory:ICharacterFactory, pointResolver:ISpawnPointResolver) : void
    }
    class PointSpawnSettings {
        + SnapToGround : bool
        + GroundCheckDepth : float
        + ClearanceRadius : float
        +  GetGroundRayParameters(defaultTopPadding:float, topOffset:float, maxDistance:float) : void
    }
    class PropFactory {
        + PropFactory(parentContainer:Container, tickService:ITickService, idGenerator:IIdGenerator)
        + Spawn(propConfig:PropConfig, position:Vector3, rotation:Quaternion) : SpawnedObjectHandle
    }
    class PropSpawnEntry {
        <<struct>>
        + Count : int
    }
    class PropSpawner {
        + Init(propFactory:IPropFactory) : void
    }
    class PropSpawnerConfig
    class SpawnAreaSettings {
        + Radius : float
        + Height : float
        + IsVolumetric : bool
        +  GetGroundRayParameters(defaultTopPadding:float, topOffset:float, maxDistance:float) : void
    }
    class SpawnAreaShape {
        <<enumeration>>
        Point
        Circle
        Rect
        Cylinder
        Box
    }
    class SpawnedObjectHandle {
        + TechnicalId : string
        + SpawnedObjectHandle(technicalId:string, rootObject:GameObject, tickables:IReadOnlyList~ITickable~)
    }
    class SpawnerBase {
        <<abstract>>
        + Spawn() : void
        + Despawn() : void
    }
    class SpawnerPresetConfig~T~
    class SpawnPointResolver {
        + TryResolvePoint(origin:Transform, settings:PointSpawnSettings, position:Vector3, rotation:Quaternion) : bool
        + TryResolvePose(origin:Transform, settings:SpawnAreaSettings, position:Vector3, rotation:Quaternion) : bool
        +  DrawPointGizmos(origin:Transform, showDirectionArrow:bool, gizmoColor:Color) : void$
        +  DrawValidatedPointGizmos(origin:Transform, settings:PointSpawnSettings, gizmoColor:Color) : void$
        +  DrawAreaGizmos(origin:Transform, settings:SpawnAreaSettings, gizmoColor:Color) : void$
    }
    class SpawnRotationMode {
        <<enumeration>>
        SpawnerForward
        RandomY
    }
    class SpawnSourceMode {
        <<enumeration>>
        Manual
        Preset
    }
    PointSpawnSettings --> LayerMask : GroundLayer
    PointSpawnSettings --> LayerMask : ObstacleLayer
    PointSpawnSettings <|-- SpawnAreaSettings
    SpawnAreaSettings --> SpawnAreaShape : Shape
    SpawnAreaSettings --> SpawnRotationMode : RotationMode
    SpawnAreaSettings --> Vector2 : AreaSize
    SpawnedObjectHandle --> GameObject : RootObject
    ISpawnPointResolver <|.. SpawnPointResolver
    FactoryBase <|-- CharacterFactory
    ICharacterFactory <|.. CharacterFactory
    FactoryBase <|-- PropFactory
    IPropFactory <|.. PropFactory
    SpawnerBase <|-- AreaSpawnerBase~TEntry,TPreset~
    SpawnerBase <|-- PlayerSpawner
    PropSpawnEntry --> PropConfig : Config
    AreaSpawnerBase~PropSpawnEntry,PropSpawnerConfig~ <|-- PropSpawner
    SpawnerPresetConfig~PropSpawnEntry~ <|-- PropSpawnerConfig
    ISpawner <|.. SpawnerBase
```
