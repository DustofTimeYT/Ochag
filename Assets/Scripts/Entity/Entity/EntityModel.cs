using Entity;
using System;
using UnityEngine;

/// <summary>
/// Абстрактный фасад для связи логики и данных сессии существ с остальной системой.
/// Реализует <see cref="IMoveControl"/>, <see cref="IHealthReadonly"/>.
/// </summary>
/// <typeparam name="TSessionData">Тип данных сессии (наследник <see cref="EntitySessionData"/>).</typeparam>
/// <typeparam name="TGameLogic">Тип игровой логики (наследник <see cref="EntityGameLogic"/>).</typeparam>
public abstract class EntityModel<TSessionData, TGameLogic> : 
    IMoveControl, IBattleModeControl, IDodgeControl, IHealthControl, IStaminaControl,
    IHealthReadonly, IStatsReadonly, IBattleModeReadonly,
    ITickable
    where TSessionData : EntitySessionData
    where TGameLogic : EntityGameLogic
{
    protected TSessionData _sessionData;
    protected TGameLogic _gameLogic;

    protected EntityModel(TSessionData sessionData, TGameLogic gameLogic)
    {
        _sessionData = sessionData ?? throw new ArgumentNullException(nameof(sessionData));
        _gameLogic = gameLogic ?? throw new ArgumentNullException(nameof(gameLogic));

        _gameLogic.RecalculateMaxHP(_sessionData);
        _sessionData.MaxStamina = _sessionData.BaseMaxStamina;
        _sessionData.CurrentHP = _sessionData.MaxHP;
        _sessionData.CurrentStamina = _sessionData.MaxStamina;
    }
    // Характеристики
    public int Strength => _sessionData.Strength;
    public int Agility => _sessionData.Agility;
    public int Vitality => _sessionData.Vitality;

    // Здоровье
    public int MaxHP => _sessionData.MaxHP;
    public int CurrentHP => _sessionData.CurrentHP;

    // Передвижение
    public float MaxWalkingSpeed => _sessionData.MaxWalkingSpeed;
    public float MaxRunningSpeed => _sessionData.MaxRunningSpeed;
    public float MaxSprintingSpeed => _sessionData.MaxSprintingSpeed;
    public float MaxJumpHeight => _sessionData.MaxJumpHeight;

    // Уклонение
    public float DodgeDistance => _sessionData.DodgeDistance;
    public float DodgeDuration => _sessionData.DodgeDuration;
    public float DodgeCooldown => _sessionData.DodgeCooldown;
    
    // Состояния
    public bool IsBattleMode => _sessionData.IsBattleMode;

    // Методы
    public void ApplyDamage(int damage) => _gameLogic.ApplyDamage(_sessionData, damage);


    public bool TryStartDodge() => _gameLogic.TryStartDodge(_sessionData);
    public void SetDodging(bool isDodging) => _gameLogic.SetDodging(_sessionData, isDodging);

    public void SetBattleMode(bool isBattleMode)
    {
        _sessionData.IsBattleMode = isBattleMode;
    }

    public void Tick(float deltaTime)
    {
        _gameLogic.UpdateStaminaRegen(_sessionData, deltaTime);
    }

    public bool TrySprint(float deltaTime)
    {
        return _gameLogic.TryConsumeSprintStamina(_sessionData, deltaTime);
    }
    public bool TryConsumeActionStamina(float staminaCost) => _gameLogic.TryConsumeActionStamina(_sessionData, staminaCost);
}
