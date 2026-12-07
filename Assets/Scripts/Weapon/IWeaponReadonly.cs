using System;

namespace Game.Weapon
{
    /// <summary>
    /// Контракт только для чтения информации об экипированном оружии (для UI / HUD).
    /// </summary>
    public interface IWeaponReadonly
    {
        /// <summary>
        /// Событие, вызываемое при смене или снятии оружия.
        /// </summary>
        event Action OnWeaponChanged;

        /// <summary>
        /// Экипировано ли в данный момент какое-либо оружие.
        /// </summary>
        bool HasWeapon { get; }

        /// <summary>
        /// Ключ локализации названия текущего оружия.
        /// </summary>
        string LocalizationKey { get; }
    }
}
