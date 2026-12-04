using System;

namespace Entity
{
    /// <summary>
    /// Базовый абстрактный класс правил для существ.
    /// </summary>
    public abstract class EntityGameLogic
    {
        private const int HPPerVitality = 10;
        private const int DamageReductionPercentPerVitality = 1; // 1% за 1 живучесть
        private const int MaxVitalityDamageReductionPercent = 50; // максимум 50%
        private const int MinGuaranteedDamage = 0;

        private const float StaminaReductionPerAgility = 0.015f;
        private const float MaxAgilityStaminaReduction = 0.7f;


        /// <summary>
        /// Пересчитывает максимальное здоровье сущности от базового запаса и Живучести.
        /// Вызывается при инициализации сессии и при изменении Живучести.
        /// </summary>
        public void RecalculateMaxHP(EntitySessionData sessionData)
        {
            sessionData.MaxHP = sessionData.BaseMaxHP + sessionData.Vitality * HPPerVitality;
        }

        /// <summary>
        /// Наносит урон сущности с учётом неуязвимости при уклонении, Живучести и временной Брони прототипа.
        /// При полном перекрытии урона броней применяется гарантированный минимум (<see cref="MinGuaranteedDamage"/>).
        /// </summary>
        public void ApplyDamage(EntitySessionData sessionData, int rawDamage)
        {
            if (sessionData.IsDodging || rawDamage <= 0)
                return;

            int reductionPercent = Math.Min(sessionData.Vitality * DamageReductionPercentPerVitality, MaxVitalityDamageReductionPercent);
            int damageAfterVitality = (rawDamage * (100 - reductionPercent) + 50) / 100;

            // TODO: Заменить на расчёт защиты от экипированной брони
            int finalDamage = Math.Max(damageAfterVitality - sessionData.Armor, MinGuaranteedDamage);

            sessionData.CurrentHP = Math.Max(sessionData.CurrentHP - finalDamage, 0);
        }

        /// <summary>
        /// Восстанавливает выносливость, пока сущность не спринтует, и снимает блокировку усталости при достижении порога.
        /// </summary>
        /// <param name="sessionData">Игровые данные сущности.</param>
        /// <param name="deltaTime">Время, прошедшее с прошлого кадра (<see cref="UnityEngine.Time.deltaTime"/>).</param>
        public void UpdateStaminaRegen(EntitySessionData sessionData, float deltaTime)
        {
            // Восстанавливаем стамину, если энтини не спринтит
            if (sessionData.CurrentStamina < sessionData.MaxStamina && sessionData.IsSprinting == false)
            {
                sessionData.CurrentStamina = Math.Min(sessionData.MaxStamina, sessionData.CurrentStamina + sessionData.StaminaRegen * deltaTime);
            }

            // Ограничиваем возможность спринта, пока не восстановиться часть стамины
            if (sessionData.CurrentStamina > sessionData.MaxStamina * sessionData.StaminaRecoveryThreshold)
            {
                sessionData.IsSprintCooldown = false;
            }

            // Сбрасываем флаг в конце кадра: если в следующем кадре TrySprint не вызовется, пойдёт регенен
            sessionData.IsSprinting = false;
        }

        /// <summary>
        /// Пытается потратить выносливость на боевое действие (атаку или блок) с учётом Ловкости.
        /// </summary>
        /// <param name="sessionData">Игровые данные сущности.</param>
        /// <param name="staminaCost">Базовая стоимость действия.</param>
        /// <returns><see langword="true"/>, если выносливости хватило; иначе — <see langword="false"/>.</returns>
        public bool TryConsumeActionStamina(EntitySessionData sessionData, float staminaCost)
        {
            return TryConsumeStamina(sessionData, staminaCost);
        }

        /// <summary>
        /// Пытается потратить выносливость на спринт в текущем кадре.
        /// При полном истощении активирует блокировку спринта до частичного восстановления.
        /// </summary>
        /// <param name="sessionData">Игровые данные сущности.</param>
        /// <param name="deltaTime">Время, прошедшее с прошлого кадра (<see cref="UnityEngine.Time.deltaTime"/>).</param>
        /// <returns><see langword="true"/>, если выносливости хватило; иначе — <see langword="false"/>.</returns>
        public bool TryConsumeSprintStamina(EntitySessionData sessionData, float deltaTime)
        {
            if (sessionData.IsSprintCooldown)
                return false;

            float cost = sessionData.SprintStaminaCost * deltaTime;
            if (TryConsumeStamina(sessionData, cost))
            {
                if (sessionData.IsBattleMode)
                    sessionData.IsSprinting = true;

                return true;
            }

            sessionData.IsSprintCooldown = true;
            return false;
        }

        /// <summary>
        /// Пытается потратить выносливость на уклонение (перекат).
        /// </summary>
        public bool TryStartDodge(EntitySessionData sessionData)
        {
            return TryConsumeStamina(sessionData, sessionData.DodgeStaminaCost);
        }

        public void SetDodging(EntitySessionData sessionData, bool isDodging)
        {
            sessionData.IsDodging = isDodging;
        }

        /// <summary>
        /// Единое правило расхода выносливости с учётом Ловкости (вне боевого режима расход отсутствует).
        /// </summary>
        /// <param name="sessionData">Игровые данные сущности.</param>
        /// <param name="amount">Количество требуемой выносливости.</param>
        private bool TryConsumeStamina(EntitySessionData sessionData, float amount)
        {
            if (!sessionData.IsBattleMode)
                return true;

            float reduction = Math.Min(sessionData.Agility * StaminaReductionPerAgility, MaxAgilityStaminaReduction);
            float finalCost = amount * (1f - reduction);

            if (sessionData.CurrentStamina < finalCost)
                return false;

            sessionData.CurrentStamina -= finalCost;
            return true;
        }
    }
}