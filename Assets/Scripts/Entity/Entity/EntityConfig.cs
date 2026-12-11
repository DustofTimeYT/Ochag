using UnityEngine;

namespace Game.Entity
{
    /// <summary>
    /// Абстрактная конфигурация для настройки базовых параметров существ в инспекторе.
    /// </summary>
    public abstract class EntityConfig : ScriptableObject
    {
        [Header("Системные настройки")]
        [SerializeField] private string _localizationKey;

        /// <summary>
        /// Ключ локализации имени сущности.
        /// </summary>
        public string LocalizationKey => _localizationKey;


        [Header("Префаб сущности")]
        [Tooltip("Префаб сущности с контроллером (PlayerController или EnemyController).")]
        [SerializeField] private GameObject _prefab;

        /// <summary>
        /// Префаб сущности для создания на сцене через фабрику.
        /// </summary>
        public GameObject Prefab => _prefab;

        [Header("Характеристики")]
        // TODO: Перенести в систему экипировки при реализации предметов брони
        [Tooltip("Временное значение брони прототипа; в будущем будет браться из надетой экипировки.")]
        [Min(0)][SerializeField] private int _armor;

        /// <summary>
        /// Базовый показатель брони сущности.
        /// </summary>
        public int Armor => _armor;

        [Min(1)][SerializeField] private int _strength = 10;

        /// <summary>
        /// Показатель Силы (влияет на урон).
        /// </summary>
        public int Strength => _strength;

        [Min(1)][SerializeField] private int _agility = 10;

        /// <summary>
        /// Показатель Ловкости (снижает расход выносливости).
        /// </summary>
        public int Agility => _agility;

        [Min(1)][SerializeField] private int _vitality = 10;

        /// <summary>
        /// Показатель Живучести (увеличивает запас здоровья и снижает входящий урон).
        /// </summary>
        public int Vitality => _vitality;

        [Header("Здоровье")]
        [Min(1)][SerializeField] private int _maxHP = 150;

        /// <summary>
        /// Базовый максимальный запас здоровья до учёта Живучести.
        /// </summary>
        public int MaxHP => _maxHP;

        [Header("Выносливость")]
        [Min(1)][SerializeField] private int _maxStamina = 100;

        /// <summary>
        /// Базовый максимальный запас выносливости.
        /// </summary>
        public int MaxStamina => _maxStamina;

        [Min(0f)][SerializeField] private float _staminaRegen = 10f;

        /// <summary>
        /// Скорость восстановления выносливости в секунду.
        /// </summary>
        public float StaminaRegen => _staminaRegen;

        [Min(0f)][SerializeField] private float _sprintStaminaCost = 15f;

        /// <summary>
        /// Расход выносливости в секунду при спринте в боевом режиме.
        /// </summary>
        public float SprintStaminaCost => _sprintStaminaCost;

        [Tooltip("Доля выносливости (0.2 = 20%), до которой она должна восстановиться после полного истощения.")]
        [Range(0f, 1f)][SerializeField] private float _staminaRecoveryThreshold = 0.2f;

        /// <summary>
        /// Доля от максимальной выносливости, необходимая для снятия блокировки спринта после усталости.
        /// </summary>
        public float StaminaRecoveryThreshold => _staminaRecoveryThreshold;

        [Header("Передвижение")]
        [Range(0f, 50f)][SerializeField] private float _maxWalkingSpeed = 3f;

        /// <summary>
        /// Максимальная скорость передвижения шагом (м/с).
        /// </summary>
        public float MaxWalkingSpeed => _maxWalkingSpeed;

        [Range(0f, 50f)][SerializeField] private float _maxRunningSpeed = 7f;

        /// <summary>
        /// Максимальная скорость обычного бега (м/с).
        /// </summary>
        public float MaxRunningSpeed => _maxRunningSpeed;

        [Range(0f, 50f)][SerializeField] private float _maxSprintingSpeed = 10f;

        /// <summary>
        /// Максимальная скорость спринта (м/с).
        /// </summary>
        public float MaxSprintingSpeed => _maxSprintingSpeed;

        [Range(0f, 50f)][SerializeField] private float _maxJumpHeight = 2f;

        /// <summary>
        /// Максимальная высота прыжка (м).
        /// </summary>
        public float MaxJumpHeight => _maxJumpHeight;

        [Header("Уклонение")]
        [Range(1f, 15f)][SerializeField] private float _dodgeDistance = 4f;

        /// <summary>
        /// Дистанция рывка при уклонении (м).
        /// </summary>
        public float DodgeDistance => _dodgeDistance;

        [Range(0.1f, 1.5f)][SerializeField] private float _dodgeDuration = 0.35f;

        /// <summary>
        /// Длительность фазы уклонения (сек).
        /// </summary>
        public float DodgeDuration => _dodgeDuration;

        [Range(0f, 2f)][SerializeField] private float _dodgeCooldown = 0.2f;

        /// <summary>
        /// Время перезарядки между уклонениями (сек).
        /// </summary>
        public float DodgeCooldown => _dodgeCooldown;

        [Range(0f, 100f)][SerializeField] private float _dodgeStaminaCost = 20f;

        /// <summary>
        /// Базовый расход выносливости на выполнение уклонения.
        /// </summary>
        public float DodgeStaminaCost => _dodgeStaminaCost;
    }
}
