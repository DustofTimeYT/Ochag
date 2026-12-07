using System.Collections.Generic;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Конфигурация оружия (меч, топор, лук, огненный шар),
    /// содержащая базовые параметры, серии комбо и контекстные атаки/анимации оружия.
    /// </summary>
    [CreateAssetMenu(fileName = "NewWeaponConfig", menuName = "Configs/Weapon Config")]
    public class WeaponConfig : ScriptableObject
    {
        [Header("Основные параметры")]
        [SerializeField] private string _localizationKey;

        /// <summary>
        /// Ключ локализации названия оружия для UI.
        /// </summary>
        public string LocalizationKey => _localizationKey;

        [SerializeField] private WeaponType _weaponType = WeaponType.Melee;

        /// <summary>
        /// Тип оружия по способу нанесения удара (ближний или дальний бой).
        /// </summary>
        public WeaponType WeaponType => _weaponType;

        [SerializeField] private WeaponWeightClass _weightClass = WeaponWeightClass.Medium;

        /// <summary>
        /// Весовая категория оружия.
        /// </summary>
        public WeaponWeightClass WeightClass => _weightClass;

        [Tooltip("Базовый урон оружия до умножения на Силу и модификатор атаки.")]
        [Min(1)][SerializeField] private int _baseDamage = 10;

        /// <summary>
        /// Базовый урон оружия до применения множителей.
        /// </summary>
        public int BaseDamage => _baseDamage;

        [Tooltip("Время (сек) после окончания удара, в течение которого можно продолжить серию комбо.")]
        [Min(0.05f)][SerializeField] private float _comboResetTime = 0.8f;

        /// <summary>
        /// Длительность окна сохранения серии комбо после завершения удара (сек).
        /// </summary>
        public float ComboResetTime => _comboResetTime;

        [Header("Визуал и префаб оружия")]
        [Tooltip("Префаб оружия, который крепится в руку персонажа (WeaponSocket).")]
        [SerializeField] private GameObject _weaponPrefab;

        /// <summary>
        /// Префаб оружия для спавна в руке персонажа.
        /// </summary>
        public GameObject WeaponPrefab => _weaponPrefab;

        [Header("Серии комбо")]
        [Tooltip("Серия лёгких комбо-атак.")]
        [SerializeField] private List<AttackData> _lightAttacks = new();

        /// <summary>
        /// Список атак в серии лёгкого комбо.
        /// </summary>
        public IReadOnlyList<AttackData> LightAttacks => _lightAttacks;

        [Tooltip("Серия тяжёлых / особых комбо-атак.")]
        [SerializeField] private List<AttackData> _heavyAttacks = new();

        /// <summary>
        /// Список атак в серии тяжёлого комбо.
        /// </summary>
        public IReadOnlyList<AttackData> HeavyAttacks => _heavyAttacks;

        [Header("Контекстные атаки (кнопка лёгкой атаки)")]
        [Tooltip("Атака в прыжке.")]
        [SerializeField] private AttackData _jumpAttack;

        /// <summary>
        /// Параметры атаки в прыжке.
        /// </summary>
        public AttackData JumpAttack => _jumpAttack;

        [Tooltip("Атака после уклонения (переката).")]
        [SerializeField] private AttackData _dodgeAttack;

        /// <summary>
        /// Параметры атаки после уклонения.
        /// </summary>
        public AttackData DodgeAttack => _dodgeAttack;

        [Tooltip("Контратака после парирования.")]
        [SerializeField] private AttackData _parryAttack;

        /// <summary>
        /// Параметры контратаки после парирования.
        /// </summary>
        public AttackData ParryAttack => _parryAttack;

        [Header("Боевая стойка и блок оружия")]
        [Tooltip("Клип боевой стойки на месте (подменяет Idle в BTL Blend Tree).")]
        [SerializeField] private AnimationClip _combatIdleClip;

        /// <summary>
        /// Клип боевой стойки на месте.
        /// </summary>
        public AnimationClip CombatIdleClip => _combatIdleClip;

        [Tooltip("Клип боевого бега/передвижения (подменяет Move в BTL Blend Tree).")]
        [SerializeField] private AnimationClip _combatMoveClip;

        /// <summary>
        /// Клип передвижения в боевой стойке.
        /// </summary>
        public AnimationClip CombatMoveClip => _combatMoveClip;

        [Tooltip("Клип удержания блока.")]
        [SerializeField] private AnimationClip _blockIdleClip;

        /// <summary>
        /// Клип удержания блока оружием.
        /// </summary>
        public AnimationClip BlockIdleClip => _blockIdleClip;

        [Tooltip("Клип реакции на удар при удержании блока.")]
        [SerializeField] private AnimationClip _blockHitClip;

        /// <summary>
        /// Клип реакции на попадание в блок.
        /// </summary>
        public AnimationClip BlockHitClip => _blockHitClip;
    }
}
