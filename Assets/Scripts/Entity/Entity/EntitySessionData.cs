using UnityEngine;

namespace Entity
{
    /// <summary>
    /// Абстрактный класс, хранящий данные игровой сессии, присущие всем игровым и неигровым существам.
    /// </summary>
    public abstract class EntitySessionData
    {
        // Характеристики

        // TODO: Перенести в систему экипировки (расчёт защиты от надетых предметов)
        public int Armor { get; set; }

        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Vitality { get; set; }

        // Здоровье
        public int BaseMaxHP { get; set; }
        public int MaxHP { get; set; }
        public int CurrentHP { get; set; }

        // Выносливость
        public float BaseMaxStamina { get; set; }
        public float MaxStamina { get; set; }
        public float CurrentStamina { get; set; }

        public float StaminaRegen { get; set; }
        public float SprintStaminaCost { get; set; }
        public float StaminaRecoveryThreshold { get; set; }

        // Передвижение
        public float MaxWalkingSpeed { get; set; }
        public float MaxRunningSpeed { get; set; }
        public float MaxSprintingSpeed { get; set; }
        public float MaxJumpHeight { get; set; }

        // Уклонение
        public float DodgeDistance { get; set; }
        public float DodgeDuration { get; set; }
        public float DodgeCooldown { get; set; }
        public float DodgeStaminaCost { get; set; }

        // Состояния
        public bool IsSprinting { get; set; } = false;
        public bool IsSprintCooldown { get; set; } = false;
        public bool IsBattleMode { get; set; } = false;
        public bool IsDodging { get; set; } = false;

        protected EntitySessionData(EntityConfig config)
        {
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