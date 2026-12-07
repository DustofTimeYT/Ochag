using System;

namespace Game.Entity
{
    /// <summary>
    /// Абстрактный класс, хранящий изменяемые данные игровой сессии, общие для всех существ.
    /// </summary>
    public abstract class EntitySessionData
    {
        // TODO: Перенести в систему экипировки (расчёт защиты от надетых предметов)
        /// <summary>
        /// Текущий показатель брони сущности.
        /// </summary>
        public int Armor { get; set; }

        /// <summary>
        /// Показатель Силы сущности.
        /// </summary>
        public int Strength { get; set; }

        /// <summary>
        /// Показатель Ловкости сущности.
        /// </summary>
        public int Agility { get; set; }

        /// <summary>
        /// Показатель Живучести сущности.
        /// </summary>
        public int Vitality { get; set; }

        /// <summary>
        /// Базовый максимальный запас здоровья до учёта Живучести.
        /// </summary>
        public int BaseMaxHP { get; set; }

        /// <summary>
        /// Итоговый максимальный запас здоровья с учётом Живучести.
        /// </summary>
        public int MaxHP { get; set; }

        /// <summary>
        /// Текущий запас здоровья сущности.
        /// </summary>
        public int CurrentHP { get; set; }

        /// <summary>
        /// Базовый максимальный запас выносливости.
        /// </summary>
        public float BaseMaxStamina { get; set; }

        /// <summary>
        /// Итоговый максимальный запас выносливости.
        /// </summary>
        public float MaxStamina { get; set; }

        /// <summary>
        /// Текущий запас выносливости сущности.
        /// </summary>
        public float CurrentStamina { get; set; }

        /// <summary>
        /// Скорость восстановления выносливости в секунду.
        /// </summary>
        public float StaminaRegen { get; set; }

        /// <summary>
        /// Расход выносливости в секунду при спринте в боевом режиме.
        /// </summary>
        public float SprintStaminaCost { get; set; }

        /// <summary>
        /// Доля от максимальной выносливости, необходимая для снятия блокировки спринта.
        /// </summary>
        public float StaminaRecoveryThreshold { get; set; }

        /// <summary>
        /// Максимальная скорость передвижения шагом (м/с).
        /// </summary>
        public float MaxWalkingSpeed { get; set; }

        /// <summary>
        /// Максимальная скорость обычного бега (м/с).
        /// </summary>
        public float MaxRunningSpeed { get; set; }

        /// <summary>
        /// Максимальная скорость спринта (м/с).
        /// </summary>
        public float MaxSprintingSpeed { get; set; }

        /// <summary>
        /// Максимальная высота прыжка (м).
        /// </summary>
        public float MaxJumpHeight { get; set; }

        /// <summary>
        /// Дистанция рывка при уклонении (м).
        /// </summary>
        public float DodgeDistance { get; set; }

        /// <summary>
        /// Длительность фазы уклонения (сек).
        /// </summary>
        public float DodgeDuration { get; set; }

        /// <summary>
        /// Время перезарядки между уклонениями (сек).
        /// </summary>
        public float DodgeCooldown { get; set; }

        /// <summary>
        /// Базовый расход выносливости на выполнение уклонения.
        /// </summary>
        public float DodgeStaminaCost { get; set; }

        /// <summary>
        /// Выполняет ли сущность спринт в текущем кадре.
        /// </summary>
        public bool IsSprinting { get; set; }

        /// <summary>
        /// Заблокирован ли спринт из-за полного истощения выносливости.
        /// </summary>
        public bool IsSprintCooldown { get; set; }

        /// <summary>
        /// Находится ли сущность в боевом режиме.
        /// </summary>
        public bool IsBattleMode { get; set; }

        /// <summary>
        /// Находится ли сущность в активной фазе уклонения (неуязвимость).
        /// </summary>
        public bool IsDodging { get; set; }

        /// <summary>
        /// Инициализирует данные игровой сессии начальными значениями из конфигурации сущности.
        /// </summary>
        /// <param name="config">Конфигурация сущности.</param>
        protected EntitySessionData(EntityConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            // TODO: Перенести в систему экипировки (расчёт защиты от надетых предметов)
            Armor = config.Armor;

            Strength = config.Strength;
            Agility = config.Agility;
            Vitality = config.Vitality;

            BaseMaxHP = config.MaxHP;
            BaseMaxStamina = config.MaxStamina;

            StaminaRegen = config.StaminaRegen;
            SprintStaminaCost = config.SprintStaminaCost;
            StaminaRecoveryThreshold = config.StaminaRecoveryThreshold;

            MaxWalkingSpeed = config.MaxWalkingSpeed;
            MaxRunningSpeed = config.MaxRunningSpeed;
            MaxSprintingSpeed = config.MaxSprintingSpeed;
            MaxJumpHeight = config.MaxJumpHeight;

            DodgeDistance = config.DodgeDistance;
            DodgeDuration = config.DodgeDuration;
            DodgeCooldown = config.DodgeCooldown;
            DodgeStaminaCost = config.DodgeStaminaCost;
        }
    }
}
