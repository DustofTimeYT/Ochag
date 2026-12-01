using UnityEngine;

/// <summary>
/// Абстрактная конфигурация для настройки существ в инспекторе
/// </summary>
public abstract class EntityConfig : ScriptableObject
{
    // _localizationKey будет использоваться для локализации. Если нужно имя то использовать имя файла *.name
    [Header("Системные настройки")]
    [SerializeField] private string _localizationKey;
    public string LocalizationKey => _localizationKey;


    [Header("Характеристики")]
    // TODO: Перенести в систему экипировки при реализации предметов брони
    [Tooltip("Временное значение брони прототипа; в будущем будет браться из надетой экипировки.")]
    [Min(0)][SerializeField] private int _armor = 0;
    public int Armor => _armor;

    [Min(1)][SerializeField] private int _strength = 10;
    public int Strength => _strength;

    [Min(1)][SerializeField] private int _agility = 10;
    public int Agility => _agility;
    
    [Min(1)][SerializeField] private int _vitality = 10;
    public int Vitality => _vitality;


    [Header("Здоровье")]
    [Min(1)][SerializeField] private int _maxHP = 150;
    public int MaxHP => _maxHP;


    [Header("Выносливость")]
    [Min(1)][SerializeField] private int _maxStamina = 100;
    public int MaxStamina => _maxStamina;

    [Min(0f)][SerializeField] private float _staminaRegen = 10f;
    public float StaminaRegen => _staminaRegen;

    [Min(0f)][SerializeField] private float _sprintStaminaCost = 15f;
    public float SprintStaminaCost => _sprintStaminaCost;

    [Tooltip("Доля стамины (0.2 = 20%), до которой она должна восстановиться после полного истощения.")]
    [Range(0f, 1f)][SerializeField] private float _staminaRecoveryThreshold = 0.2f;
    public float StaminaRecoveryThreshold => _staminaRecoveryThreshold;


    [Header("Передвижение")]
    [Range(0f, 50f)][SerializeField] private float _maxWalkingSpeed = 3f;
    public float MaxWalkingSpeed => _maxWalkingSpeed;

    [Range(0f, 50f)][SerializeField] private float _maxRunningSpeed = 7f;
    public float MaxRunningSpeed => _maxRunningSpeed;

    [Range(0f, 50f)][SerializeField] private float _maxSprintingSpeed = 10f;
    public float MaxSprintingSpeed => _maxSprintingSpeed;

    [Range(0f, 50f)][SerializeField] private float _maxJumpHeight = 2f;
    public float MaxJumpHeight => _maxJumpHeight;


    [Header("Уклонение")]
    [Range(1f, 15f)][SerializeField] private float _dodgeDistance = 4f;
    public float DodgeDistance => _dodgeDistance;

    [Range(0.1f, 1.5f)][SerializeField] private float _dodgeDuration = 0.35f;
    public float DodgeDuration => _dodgeDuration;

    [Range(0f, 2f)][SerializeField] private float _dodgeCooldown = 0.2f;
    public float DodgeCooldown => _dodgeCooldown;

    [Range(0f, 100f)][SerializeField] private float _dodgeStaminaCost = 20f;
    public float DodgeStaminaCost => _dodgeStaminaCost;
}
