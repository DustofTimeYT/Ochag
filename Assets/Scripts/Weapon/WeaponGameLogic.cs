using System.Collections.Generic;
using Game.Combat;
using UnityEngine;

namespace Game.Weapon
{
    /// <summary>
    /// Правила работы оружия: выбор удара в комбо, таймер сброса и сборка данных попадания.
    /// </summary>
    public class WeaponGameLogic
    {
        /// <summary>
        /// Обновляет таймер сброса комбо, когда оружие не находится в процессе удара.
        /// </summary>
        /// <param name="sessionData">Текущее состояние оружия в сессии.</param>
        /// <param name="deltaTime">Время, прошедшее с прошлого кадра (сек).</param>
        public void UpdateComboTimer(WeaponSessionData sessionData, float deltaTime)
        {
            if (sessionData.IsAttacking || sessionData.ActiveComboCategory == null)
                return;

            sessionData.ComboResetTimer = Mathf.Max(0f, sessionData.ComboResetTimer - deltaTime);

            if (sessionData.ComboResetTimer == 0f)
            {
                ClearCombo(sessionData);
            }
        }

        /// <summary>
        /// Возвращает следующую комбо-атаку выбранной категории без изменения состояния сессии (для проверки стоимости).
        /// </summary>
        /// <param name="sessionData">Текущее состояние оружия в сессии.</param>
        /// <param name="config">Конфигурация экипированного оружия.</param>
        /// <param name="category">Категория комбо-серии (лёгкая или тяжёлая).</param>
        /// <returns>Следующая атака серии или <see langword="null"/>, если серия пуста.</returns>
        public AttackData PeekComboAttack(WeaponSessionData sessionData, WeaponConfig config, AttackCategory category)
        {
            if (config == null)
                return null;

            IReadOnlyList<AttackData> attacks = category == AttackCategory.Light
                ? config.LightAttacks
                : config.HeavyAttacks;

            if (attacks == null || attacks.Count == 0)
                return null;

            int nextIndex = sessionData.ActiveComboCategory == category
                ? (sessionData.ComboIndex + 1) % attacks.Count
                : 0;

            return attacks[nextIndex];
        }

        /// <summary>
        /// Запускает следующую комбо-атаку выбранной категории и фиксирует силу атакующего.
        /// </summary>
        /// <param name="sessionData">Текущее состояние оружия в сессии.</param>
        /// <param name="config">Конфигурация экипированного оружия.</param>
        /// <param name="category">Категория комбо-серии (лёгкая или тяжёлая).</param>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент удара.</param>
        /// <returns>Выбранная атака комбо или <see langword="null"/>, если серия пуста.</returns>
        public AttackData StartComboAttack(WeaponSessionData sessionData, WeaponConfig config, AttackCategory category, int attackerStrength)
        {
            if (config == null)
                return null;

            IReadOnlyList<AttackData> attacks = category == AttackCategory.Light
                ? config.LightAttacks
                : config.HeavyAttacks;

            if (attacks == null || attacks.Count == 0)
                return null;

            if (sessionData.ActiveComboCategory == category)
            {
                sessionData.ComboIndex = (sessionData.ComboIndex + 1) % attacks.Count;
            }
            else
            {
                sessionData.ActiveComboCategory = category;
                sessionData.ComboIndex = 0;
            }

            AttackData selectedAttack = attacks[sessionData.ComboIndex];
            if (selectedAttack == null)
                return null;

            sessionData.IsAttacking = true;
            sessionData.CurrentAttack = selectedAttack;
            sessionData.CachedAttackerStrength = attackerStrength;
            sessionData.ComboResetTimer = config.ComboResetTime;
            return selectedAttack;
        }

        /// <summary>
        /// Запускает одиночную контекстную атаку (в прыжке, из переката, контратаку) со сбросом комбо-серии.
        /// </summary>
        /// <param name="sessionData">Текущее состояние оружия в сессии.</param>
        /// <param name="config">Конфигурация экипированного оружия.</param>
        /// <param name="contextAttack">Данные контекстной атаки.</param>
        /// <param name="attackerStrength">Актуальная сила атакующего на момент удара.</param>
        /// <returns>Запущенная контекстная атака или <see langword="null"/>, если она не задана.</returns>
        public AttackData StartContextAttack(WeaponSessionData sessionData, WeaponConfig config, AttackData contextAttack, int attackerStrength)
        {
            if (config == null || contextAttack == null)
                return null;

            ClearCombo(sessionData);

            sessionData.IsAttacking = true;
            sessionData.CurrentAttack = contextAttack;
            sessionData.CachedAttackerStrength = attackerStrength;
            return contextAttack;
        }

        /// <summary>
        /// Собирает структуру попадания (итоговый урон и эффекты текущей атаки) для передачи цели.
        /// </summary>
        /// <param name="sessionData">Текущее состояние оружия в сессии.</param>
        /// <param name="config">Конфигурация экипированного оружия.</param>
        /// <param name="hitDirection">Направление удара от атакующего к цели.</param>
        /// <returns>Структура <see cref="HitData"/> с рассчитанным уроном и списком эффектов.</returns>
        public HitData CreateHitData(WeaponSessionData sessionData, WeaponConfig config, Vector3 hitDirection)
        {
            int damage = CalculateDamage(sessionData, config);
            return new HitData(damage, hitDirection, sessionData.CurrentAttack?.Effects);
        }

        /// <summary>
        /// Завершает текущую фазу удара (окно комбо продолжает отсчитываться).
        /// </summary>
        /// <param name="sessionData">Текущее состояние оружия в сессии.</param>
        public void EndAttack(WeaponSessionData sessionData)
        {
            ClearCurrentAttack(sessionData);
        }

        /// <summary>
        /// Полностью сбрасывает состояние комбо и текущей атаки (например, при смене оружия).
        /// </summary>
        /// <param name="sessionData">Текущее состояние оружия в сессии.</param>
        public void ResetState(WeaponSessionData sessionData)
        {
            ClearCurrentAttack(sessionData);
            ClearCombo(sessionData);
        }

        private int CalculateDamage(WeaponSessionData sessionData, WeaponConfig config)
        {
            if (config == null || sessionData.CurrentAttack == null)
                return 0;

            float rawDamage = sessionData.CachedAttackerStrength * (config.BaseDamage * sessionData.CurrentAttack.DamageMultiplier);
            return Mathf.Max(1, Mathf.RoundToInt(rawDamage));
        }

        private void ClearCurrentAttack(WeaponSessionData sessionData)
        {
            sessionData.IsAttacking = false;
            sessionData.CurrentAttack = null;
            sessionData.CachedAttackerStrength = 0;
        }

        private void ClearCombo(WeaponSessionData sessionData)
        {
            sessionData.ActiveComboCategory = null;
            sessionData.ComboIndex = 0;
            sessionData.ComboResetTimer = 0f;
        }
    }
}
