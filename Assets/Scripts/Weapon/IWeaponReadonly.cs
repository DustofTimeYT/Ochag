using System;

/// <summary>
/// Контракт только для чтения информации об экипированном оружии (для UI / HUD).
/// </summary>
public interface IWeaponReadonly
{
    event Action OnWeaponChanged;

    bool HasWeapon { get; }
    string LocalizationKey { get; }
}
