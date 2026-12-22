# Scripts (Full)

```mermaid
classDiagram
    class AnimatorParams {
        +  ~~readonly~~ BattleMode : int$
        +  ~~readonly~~ Horizontal : int$
        +  ~~readonly~~ Vertical : int$
        +  ~~readonly~~ Jump : int$
        +  ~~readonly~~ IsGrounded : int$
        +  ~~readonly~~ Sprint : int$
        +  ~~readonly~~ Dodge : int$
        +  ~~readonly~~ Block : int$
        +  ~~readonly~~ BlockReact : int$
        +  ~~readonly~~ Parry : int$
        +  ~~readonly~~ HitLeft : int$
        +  ~~readonly~~ HitRight : int$
        +  ~~readonly~~ AttackSlotA : int$
        +  ~~readonly~~ AttackSlotB : int$
    }
    class AreaSpawnerBase~TEntry,TPreset~ {
        <<abstract>>
        + Init(pointResolver:ISpawnPointResolver) : void
    }
    class AttackAnimationData {
        <<struct>>
        + TransitionDuration : float
        + TransitionOffset : float
        + ComboWindowStart : float
    }
    class AttackCategory {
        <<enumeration>>
        Light
        Heavy
    }
    class AttackData {
        + DamageMultiplier : float
        + StaminaCost : float
    }
    class AttackEffectConfig {
        <<abstract>>
        + Duration : float
        + TickInterval : float
    }
    class AttackStateBehaviour {
        +  OnStateExit(animator:Animator, stateInfo:AnimatorStateInfo, layerIndex:int) : void
    }
    class BossEnemyConfig
    class BossEnemyController
    class BossEnemyGameLogic
    class BossEnemyModel {
        + BossEnemyModel(sessionData:BossEnemySessionData, gameLogic:BossEnemyGameLogic)
    }
    class BossEnemySessionData {
        + BossEnemySessionData(config:EntityConfig)
    }
    class CharacterConfig
    class CharacterFactory {
        + CharacterFactory(parentContainer:Container, tickService:ITickService, idGenerator:IIdGenerator, characterGameLogic:CharacterGameLogic, weaponGameLogic:WeaponGameLogic)
        + Spawn(characterConfig:CharacterConfig, startingWeapon:WeaponConfig, position:Vector3, rotation:Quaternion) : SpawnedObjectHandle
    }
    class CharacterGameLogic
    class CharacterModel {
        + CharacterModel(sessionData:CharacterSessionData, gameLogic:CharacterGameLogic)
    }
    class CharacterSessionData {
        + CharacterSessionData(config:EntityConfig)
    }
    class CombatTarget {
        + IsAvailable : bool
    }
    class CommonEnemyConfig
    class CommonEnemyController
    class CommonEnemyGameLogic
    class CommonEnemyModel {
        + CommonEnemyModel(sessionData:CommonEnemySessionData, gameLogic:CommonEnemyGameLogic)
    }
    class CommonEnemySessionData {
        + CommonEnemySessionData(config:EntityConfig)
    }
    class ComponentExtensions {
        +  CheckReference(owner:MonoBehaviour, reference:TReference, referenceName:string) : bool$
        +  CheckComponent(owner:MonoBehaviour, component:TComponent) : bool$
        +  CheckComponentInChildren(owner:MonoBehaviour, component:TComponent, includeInactive:bool) : bool$
    }
    class ConditionalInspectorUtility {
        +  DrawInspector(serializedObj:SerializedObject, target:UnityEngine.Object) : void$
    }
    class ConditionalMonoBehaviourEditor {
        +  OnInspectorGUI() : void
    }
    class ConditionalScriptableObjectEditor {
        +  OnInspectorGUI() : void
    }
    class DamagePopup {
        + Play(damage:int, worldPosition:Vector3, cameraRotation:Quaternion, onCompleted:Action~DamagePopup~) : void
    }
    class DamagePopupService {
        + ShowDamage(damage:int, worldPosition:Vector3) : void
    }
    class EnableIfAttribute {
        + ConditionFieldName : string
        + EnableIfAttribute(boolFieldName:string)
        + EnableIfAttribute(enumFieldName:string, expectedEnumValues:int[])
    }
    class EnableIfDrawer {
        +  GetPropertyHeight(property:SerializedProperty, label:GUIContent) : float
        +  OnGUI(position:Rect, property:SerializedProperty, label:GUIContent) : void
    }
    class EntityConfig {
        <<abstract>>
        + LocalizationKey : string
        + Armor : int
        + Strength : int
        + Agility : int
        + Vitality : int
        + MaxHP : int
        + MaxStamina : int
        + StaminaRegen : float
        + SprintStaminaCost : float
        + StaminaRecoveryThreshold : float
        + MaxWalkingSpeed : float
        + MaxRunningSpeed : float
        + MaxSprintingSpeed : float
        + MaxJumpHeight : float
        + DodgeDistance : float
        + DodgeDuration : float
        + DodgeCooldown : float
        + DodgeStaminaCost : float
    }
    class EntityController {
        <<abstract>>
        + Init(moveControl:IMoveControl, battleModeControl:IBattleModeControl, dodgeControl:IDodgeControl, stats:IStatsReadonly, healthControl:IHealthControl) : void
        + OnJumpTakeoff() : void
        +  TakeHit(hit:HitData) : void
    }
    class EntityGameLogic {
        <<abstract>>
        + RecalculateMaxHP(sessionData:EntitySessionData) : void
        + ApplyDamage(sessionData:EntitySessionData, rawDamage:int) : void
        + UpdateStaminaRegen(sessionData:EntitySessionData, deltaTime:float) : void
        + TryConsumeActionStamina(sessionData:EntitySessionData, staminaCost:float) : bool
        + TryConsumeSprintStamina(sessionData:EntitySessionData, deltaTime:float) : bool
        + TryStartDodge(sessionData:EntitySessionData) : bool
        + SetDodging(sessionData:EntitySessionData, isDodging:bool) : void
    }
    class EntityModel~T1,T2~ {
        + Strength : int
        + Agility : int
        + Vitality : int
        + MaxHP : int
        + CurrentHP : int
        + MaxWalkingSpeed : float
        + MaxRunningSpeed : float
        + MaxSprintingSpeed : float
        + MaxJumpHeight : float
        + DodgeDistance : float
        + DodgeDuration : float
        + DodgeCooldown : float
        + IsBattleMode : bool
        + ApplyDamage(damage:int) : void
        + TryStartDodge() : bool
        + SetDodging(isDodging:bool) : void
        + SetBattleMode(isBattleMode:bool) : void
        + Tick(deltaTime:float) : void
        + TrySprint(deltaTime:float) : bool
        + TryConsumeActionStamina(staminaCost:float) : bool
    }
    class EntitySessionData {
        <<abstract>>
        + Armor : int
        + Strength : int
        + Agility : int
        + Vitality : int
        + BaseMaxHP : int
        + MaxHP : int
        + CurrentHP : int
        + BaseMaxStamina : float
        + MaxStamina : float
        + CurrentStamina : float
        + StaminaRegen : float
        + SprintStaminaCost : float
        + StaminaRecoveryThreshold : float
        + MaxWalkingSpeed : float
        + MaxRunningSpeed : float
        + MaxSprintingSpeed : float
        + MaxJumpHeight : float
        + DodgeDistance : float
        + DodgeDuration : float
        + DodgeCooldown : float
        + DodgeStaminaCost : float
        + IsSprinting : bool
        + IsSprintCooldown : bool
        + IsBattleMode : bool
        + IsDodging : bool
    }
    class EntityWeaponController {
        + IsAttacking : bool
        + Init(weaponControl:IWeaponControl, stats:IStatsReadonly, staminaControl:IStaminaControl) : void
        + Tick(deltaTime:float) : void
        + EquipWeapon(config:WeaponConfig) : void
        + TryAttack(category:AttackCategory, isGrounded:bool, isDodging:bool) : bool
        + CancelAttack() : void
        + NotifyAttackStateExited(exitedStateHash:int) : void
        + OnAttackHitboxEnable() : void
        + OnAttackHitboxDisable() : void
        + OnAttackShoot() : void
        + OnAttackEnd() : void
    }
    class FactoryBase {
        <<abstract>>
        + Despawn(handle:SpawnedObjectHandle) : void
    }
    class GizmoShapes {
        +  DrawSphere(center:Vector3, radius:float, color:Color) : void$
        +  DrawCircle(center:Vector3, radius:float, color:Color) : void$
        +  DrawWireRect(center:Vector3, rotation:Quaternion, size:Vector2, color:Color) : void$
        +  DrawWireSphere(center:Vector3, radius:float, color:Color) : void$
        +  DrawWireCylinder(baseCenter:Vector3, radius:float, height:float, color:Color) : void$
        +  DrawWireBox(baseCenter:Vector3, rotation:Quaternion, areaSize:Vector2, height:float, color:Color) : void$
        +  DrawArrow(origin:Vector3, direction:Vector3, length:float, color:Color, headSize:float) : void$
    }
    class HitData {
        <<struct>>
        + ~~readonly~~ Damage : int
        + HitData(damage:int, hitDirection:Vector3, effects:IReadOnlyList~AttackEffectConfig~)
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
    class IdGenerator {
        + Generate(prefix:string) : string
    }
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
    class IsometricCameraController {
        + HasLookInput : bool
        + SetTarget(followTarget:Transform, targetSelector:TargetSelector) : void
        + SetLookInput(lookInput:Vector2) : void
    }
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
    class PlayerController {
        + Init(cameraController:IsometricCameraController) : void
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
    class Projectile {
        + Launch(hitData:HitData, direction:Vector3, attackerCollider:Collider) : void
    }
    class PropConfig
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
    class SceneInstaller {
        + InstallBindings(builder:ContainerBuilder) : void
    }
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
    class TargetSelector {
        + HasTarget : bool
        + HasAnyTargetNearby : bool
        + ToggleLock() : void
        + SwitchTarget(directionSign:int) : void
        + ClearTarget() : void
    }
    class TickService {
        + IsPaused : bool
        + SetPaused(isPaused:bool) : void
        + Register(tickable:ITickable) : void
        + Unregister(tickable:ITickable) : void
    }
    class TrainingDummy {
        + Init(damagePopupService:IDamagePopupService) : void
        + TakeHit(hit:HitData) : void
    }
    class WeaponConfig {
        + LocalizationKey : string
        + BaseDamage : int
        + ComboResetTime : float
    }
    class WeaponGameLogic {
        + UpdateComboTimer(sessionData:WeaponSessionData, deltaTime:float) : void
        + PeekComboAttack(sessionData:WeaponSessionData, config:WeaponConfig, category:AttackCategory) : AttackData
        + StartComboAttack(sessionData:WeaponSessionData, config:WeaponConfig, category:AttackCategory, attackerStrength:int) : AttackData
        + StartContextAttack(sessionData:WeaponSessionData, config:WeaponConfig, contextAttack:AttackData, attackerStrength:int) : AttackData
        + CreateHitData(sessionData:WeaponSessionData, config:WeaponConfig, hitDirection:Vector3) : HitData
        + EndAttack(sessionData:WeaponSessionData) : void
        + ResetState(sessionData:WeaponSessionData) : void
    }
    class WeaponHitbox {
        + Init(weaponControl:IWeaponControl, attackerTransform:Transform, attackerCollider:Collider) : void
        + Activate() : void
        + Deactivate() : void
    }
    class WeaponModel {
        +  ~~event~~ OnWeaponChanged : Action
        + HasWeapon : bool
        + LocalizationKey : string
        + IsAttacking : bool
        + ComboIndex : int
        + WeaponModel(sessionData:WeaponSessionData, gameLogic:WeaponGameLogic, initialConfig:WeaponConfig)
        + Tick(deltaTime:float) : void
        + Equip(config:WeaponConfig) : void
        + PeekComboAttack(category:AttackCategory) : AttackData
        + StartComboAttack(category:AttackCategory, attackerStrength:int) : AttackData
        + StartJumpAttack(attackerStrength:int) : AttackData
        + StartDodgeAttack(attackerStrength:int) : AttackData
        + StartParryAttack(attackerStrength:int) : AttackData
        + CreateHitData(hitDirection:Vector3) : HitData
        + EndAttack() : void
    }
    class WeaponSessionData {
        + IsAttacking : bool
        + CachedAttackerStrength : int
        + ComboIndex : int
        + ComboResetTimer : float
    }
    class WeaponType {
        <<enumeration>>
        Melee
        Ranged
    }
    class WeaponView
    class WeaponWeightClass {
        <<enumeration>>
        None
        Light
        Medium
        Heavy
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
