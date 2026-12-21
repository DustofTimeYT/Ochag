using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Контракт сервиса отображения всплывающих цифр урона в мировом пространстве.
    /// </summary>
    public interface IDamagePopupService
    {
        /// <summary>
        /// Отображает всплывающее значение полученного урона в указанной мировой точке.
        /// </summary>
        /// <param name="damage">Итоговый нанесённый урон (после учёта брони и защиты).</param>
        /// <param name="worldPosition">Мировая позиция появления цифры урона.</param>
        void ShowDamage(int damage, Vector3 worldPosition);
    }
}
