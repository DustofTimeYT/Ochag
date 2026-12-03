using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Правила работы оружия: выбор удара в комбо, таймер сброса и расчёт урона.
/// </summary>
public class WeaponGameLogic
{
    /// <summary>
    /// Обновляет таймер сброса комбо, когда оружие не находится в процессе удара.
    /// </summary>
    public void UpdateComboTimer(WeaponSessionData data, float deltaTime)
    {
        if (data.IsAttacking || data.ActiveComboCategory == null)
            return;

        data.ComboResetTimer = Mathf.Max(0f, data.ComboResetTimer - deltaTime);

        if (data.ComboResetTimer == 0f)
        {
            ClearCombo(data);
        }
    }

    /// <summary>
    /// Запускает следующую комбо-атаку выбранной категории (Light / Heavy).
    /// </summary>
    public AttackData StartComboAttack(WeaponSessionData data, WeaponConfig config, AttackCategory category, int attackerStrength)
    {
        if (config == null)
            return null;

        IReadOnlyList<AttackData> attacks = category == AttackCategory.Light
            ? config.LightAttacks
            : config.HeavyAttacks;

        if (attacks == null || attacks.Count == 0)
            return null;

        if (data.ActiveComboCategory == category)
        {
            data.ComboIndex = (data.ComboIndex + 1) % attacks.Count;
        }
        else
        {
            data.ActiveComboCategory = category;
            data.ComboIndex = 0;
        }

        AttackData selectedAttack = attacks[data.ComboIndex];
        if (selectedAttack == null)
            return null;

        data.IsAttacking = true;
        data.CurrentAttack = selectedAttack;
        data.CachedAttackerStrength = attackerStrength;
        data.ComboResetTimer = config.ComboResetTime;
        return selectedAttack;
    }

    /// <summary>
    /// Запускает одиночную контекстную атаку (в прыжке, из переката, контратаку) со сбросом комбо-серии.
    /// </summary>
    public AttackData StartContextAttack(WeaponSessionData data, WeaponConfig config, AttackData contextAttack, int attackerStrength)
    {
        if (config == null || contextAttack == null)
            return null;

        ClearCombo(data);

        data.IsAttacking = true;
        data.CurrentAttack = contextAttack;
        data.CachedAttackerStrength = attackerStrength;
        return contextAttack;
    }

    /// <summary>
    /// Считает урон текущей активной атаки с учётом закэшированной силы атакующего.
    /// </summary>
    public int CalculateCurrentAttackDamage(WeaponSessionData data, WeaponConfig config)
    {
        if (config == null || data.CurrentAttack == null)
            return 0;

        float rawDamage = data.CachedAttackerStrength * (config.BaseDamage * data.CurrentAttack.DamageMultiplier);
        return Mathf.Max(1, Mathf.RoundToInt(rawDamage));
    }

    /// <summary>
    /// Завершает текущую фазу удара (окно комбо продолжает отсчитываться).
    /// </summary>
    public void EndAttack(WeaponSessionData data)
    {
        ClearCurrentAttack(data);
    }

    /// <summary>
    /// Полностью сбрасывает состояние комбо и текущей атаки (например, при смене оружия).
    /// </summary>
    public void ResetState(WeaponSessionData data)
    {
        ClearCurrentAttack(data);
        ClearCombo(data);
    }

    private void ClearCurrentAttack(WeaponSessionData data)
    {
        data.IsAttacking = false;
        data.CurrentAttack = null;
        data.CachedAttackerStrength = 0;
    }

    private void ClearCombo(WeaponSessionData data)
    {
        data.ActiveComboCategory = null;
        data.ComboIndex = 0;
        data.ComboResetTimer = 0f;
    }
}
