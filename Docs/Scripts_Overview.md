# Scripts (Overview)

```mermaid
classDiagram
    class AnimatorParams
    class AreaSpawnerBase~TEntry,TPreset~ {
        <<abstract>>
    }
    class AttackAnimationData {
        <<struct>>
    }
    class AttackCategory {
        <<enumeration>>
    }
    class AttackData
    class AttackEffectConfig {
        <<abstract>>
    }
    class AttackStateBehaviour
    class BossEnemyConfig
    class BossEnemyController
    class BossEnemyGameLogic
    class BossEnemyModel
    class BossEnemySessionData
    class CharacterConfig
    class CharacterFactory
    class CharacterGameLogic
    class CharacterModel
    class CharacterSessionData
    class CombatTarget
    class CommonEnemyConfig
    class CommonEnemyController
    class CommonEnemyGameLogic
    class CommonEnemyModel
    class CommonEnemySessionData
    class ComponentExtensions
    class ConditionalInspectorUtility
    class ConditionalMonoBehaviourEditor
    class ConditionalScriptableObjectEditor
    class DamagePopup
    class DamagePopupService
    class EnableIfAttribute
    class EnableIfDrawer
    class EntityConfig {
        <<abstract>>
    }
    class EntityController {
        <<abstract>>
    }
    class EntityGameLogic {
        <<abstract>>
    }
    class EntityModel~T1,T2~
    class EntitySessionData {
        <<abstract>>
    }
    class EntityWeaponController
    class FactoryBase {
        <<abstract>>
    }
    class GizmoShapes
    class HitData {
        <<struct>>
    }
    class IBattleModeControl {
        <<interface>>
    }
    class IBattleModeReadonly {
        <<interface>>
    }
    class IBossEnemyControl {
        <<interface>>
    }
    class ICharacterControl {
        <<interface>>
    }
    class ICharacterFactory {
        <<interface>>
    }
    class ICommonEnemyControl {
        <<interface>>
    }
    class IDamageable {
        <<interface>>
    }
    class IDamagePopupService {
        <<interface>>
    }
    class IdGenerator
    class IDodgeControl {
        <<interface>>
    }
    class IHealthControl {
        <<interface>>
    }
    class IHealthReadonly {
        <<interface>>
    }
    class IIdGenerator {
        <<interface>>
    }
    class IMoveControl {
        <<interface>>
    }
    class IPropFactory {
        <<interface>>
    }
    class IsometricCameraController
    class ISpawner {
        <<interface>>
    }
    class ISpawnPointResolver {
        <<interface>>
    }
    class IStaminaControl {
        <<interface>>
    }
    class IStatsReadonly {
        <<interface>>
    }
    class ITickable {
        <<interface>>
    }
    class ITickService {
        <<interface>>
    }
    class IWeaponControl {
        <<interface>>
    }
    class IWeaponReadonly {
        <<interface>>
    }
    class PlayerController
    class PlayerSpawner
    class PointSpawnSettings
    class Projectile
    class PropConfig
    class PropFactory
    class PropSpawnEntry {
        <<struct>>
    }
    class PropSpawner
    class PropSpawnerConfig
    class SceneInstaller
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
    class TargetSelector
    class TickService
    class TrainingDummy
    class WeaponConfig
    class WeaponGameLogic
    class WeaponHitbox
    class WeaponModel
    class WeaponSessionData
    class WeaponType {
        <<enumeration>>
    }
    class WeaponView
    class WeaponWeightClass {
        <<enumeration>>
    }
    IsometricCameraController --> Vector3 : LookDirection
    CombatTarget --> Vector3 : AimPosition
    IDamagePopupService <|.. DamagePopupService
    HitData --> Vector3 : HitDirection
    IInstaller <|-- SceneInstaller
    PropConfig --> GameObject : Prefab
    IDamageable <|.. TrainingDummy
    PointSpawnSettings --> LayerMask : GroundLayer
    PointSpawnSettings --> LayerMask : ObstacleLayer
    PointSpawnSettings <|-- SpawnAreaSettings
    SpawnAreaSettings --> SpawnAreaShape : Shape
    SpawnAreaSettings --> SpawnRotationMode : RotationMode
    SpawnAreaSettings --> Vector2 : AreaSize
    SpawnedObjectHandle --> GameObject : RootObject
    ISpawnPointResolver <|.. SpawnPointResolver
    IIdGenerator <|.. IdGenerator
    ITickService <|.. TickService
    AttackAnimationData --> AnimationClip : Clip
    AttackData --> AttackAnimationData : Animation
    AttackData --> Projectile : ProjectilePrefab
    WeaponConfig --> WeaponType : WeaponType
    WeaponConfig --> WeaponWeightClass : WeightClass
    WeaponConfig --> GameObject : WeaponPrefab
    WeaponConfig --> AttackData : JumpAttack
    WeaponConfig --> AttackData : DodgeAttack
    WeaponConfig --> AttackData : ParryAttack
    WeaponConfig --> AnimationClip : CombatIdleClip
    WeaponConfig --> AnimationClip : CombatMoveClip
    WeaponConfig --> AnimationClip : BlockIdleClip
    WeaponConfig --> AnimationClip : BlockHitClip
    IWeaponReadonly <|.. WeaponModel
    IWeaponControl <|.. WeaponModel
    ITickable <|.. WeaponModel
    WeaponModel --> WeaponConfig : CurrentConfig
    WeaponModel --> WeaponType : WeaponType
    WeaponModel --> AttackData : CurrentAttack
    WeaponModel --> AttackCategory : ActiveComboCategory
    WeaponModel --> AttackData : JumpAttack
    WeaponModel --> AttackData : DodgeAttack
    WeaponSessionData --> AttackData : CurrentAttack
    WeaponSessionData --> AttackCategory : ActiveComboCategory
    WeaponView --> WeaponHitbox : Hitbox
    WeaponView --> Transform : FirePoint
    EntityConfig <|-- BossEnemyConfig
    EntityController <|-- BossEnemyController
    EntityGameLogic <|-- BossEnemyGameLogic
    EntityModel~BossEnemySessionData,BossEnemyGameLogic~ <|-- BossEnemyModel
    IBossEnemyControl <|.. BossEnemyModel
    EntitySessionData <|-- BossEnemySessionData
    EntityConfig <|-- CharacterConfig
    EntityGameLogic <|-- CharacterGameLogic
    EntityModel~CharacterSessionData,CharacterGameLogic~ <|-- CharacterModel
    ICharacterControl <|.. CharacterModel
    EntitySessionData <|-- CharacterSessionData
    EntityController <|-- PlayerController
    TargetSelector --> CombatTarget : CurrentTarget
    EntityConfig <|-- CommonEnemyConfig
    EntityController <|-- CommonEnemyController
    EntityGameLogic <|-- CommonEnemyGameLogic
    EntityModel~CommonEnemySessionData,CommonEnemyGameLogic~ <|-- CommonEnemyModel
    ICommonEnemyControl <|.. CommonEnemyModel
    EntitySessionData <|-- CommonEnemySessionData
    EntityConfig --> GameObject : Prefab
    IDamageable <|.. EntityController
    IMoveControl <|.. EntityModel~T1,T2~
    IBattleModeControl <|.. EntityModel~T1,T2~
    IDodgeControl <|.. EntityModel~T1,T2~
    IHealthControl <|.. EntityModel~T1,T2~
    IStaminaControl <|.. EntityModel~T1,T2~
    IHealthReadonly <|.. EntityModel~T1,T2~
    IStatsReadonly <|.. EntityModel~T1,T2~
    IBattleModeReadonly <|.. EntityModel~T1,T2~
    ITickable <|.. EntityModel~T1,T2~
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
