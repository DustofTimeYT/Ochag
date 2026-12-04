using System;
using UnityEngine;

/// <summary>
/// Модель оружия: хранит текущий конфиг, состояние сессии и делегирует правила в WeaponGameLogic.
/// </summary>
public class WeaponModel : IWeaponReadonly, IWeaponControl, ITickable
{
    public event Action OnWeaponChanged;

    private readonly WeaponSessionData _sessionData;
    private readonly WeaponGameLogic _gameLogic;
    private WeaponConfig _config;

    public bool HasWeapon => _config != null;
    public string LocalizationKey => _config != null ? _config.LocalizationKey : string.Empty;
    public WeaponType WeaponType => _config != null ? _config.WeaponType : WeaponType.Melee;
    public bool IsAttacking => _sessionData.IsAttacking;
    public AttackData CurrentAttack => _sessionData.CurrentAttack;

    public int ComboIndex => _sessionData.ComboIndex;
    public AttackCategory? ActiveComboCategory => _sessionData.ActiveComboCategory;
    public AttackData JumpAttack => _config != null ? _config.JumpAttack : null;
    public AttackData DodgeAttack => _config != null ? _config.DodgeAttack : null;

    public WeaponConfig CurrentConfig => _config;

    public WeaponModel(WeaponSessionData sessionData, WeaponGameLogic gameLogic, WeaponConfig initialConfig = null)
    {
        _sessionData = sessionData;
        _gameLogic = gameLogic;
        _config = initialConfig;
    }

    public void Tick(float deltaTime)
    {
        _gameLogic.UpdateComboTimer(_sessionData, deltaTime);
    }

    public void Equip(WeaponConfig config)
    {
        _gameLogic.ResetState(_sessionData);
        _config = config;
        OnWeaponChanged?.Invoke();
    }

    public AttackData PeekComboAttack(AttackCategory category)
    {
        return _gameLogic.PeekComboAttack(_sessionData, _config, category);
    }

    public AttackData StartComboAttack(AttackCategory category, int attackerStrength)
    {
        return _gameLogic.StartComboAttack(_sessionData, _config, category, attackerStrength);
    }

    public AttackData StartJumpAttack(int attackerStrength)
    {
        return _config != null
            ? _gameLogic.StartContextAttack(_sessionData, _config, _config.JumpAttack, attackerStrength)
            : null;
    }

    public AttackData StartDodgeAttack(int attackerStrength)
    {
        return _config != null
            ? _gameLogic.StartContextAttack(_sessionData, _config, _config.DodgeAttack, attackerStrength)
            : null;
    }

    public AttackData StartParryAttack(int attackerStrength)
    {
        return _config != null
            ? _gameLogic.StartContextAttack(_sessionData, _config, _config.ParryAttack, attackerStrength)
            : null;
    }

    public HitData CreateHitData(Vector3 hitDirection)
    {
        return _gameLogic.CreateHitData(_sessionData, _config, hitDirection);
    }

    public void EndAttack()
    {
        _gameLogic.EndAttack(_sessionData);
    }
}
