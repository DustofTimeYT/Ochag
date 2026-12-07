namespace Game.Entity
{
    /// <summary>
    /// Контракт изменения здоровья сущности (получение урона и лечение).
    /// </summary>
    public interface IHealthControl
    {
        /// <summary>
        /// Наносит входящий урон с учётом защиты и состояний сущности.
        /// </summary>
        /// <param name="damage">Базовый урон до вычета защиты.</param>
        void ApplyDamage(int damage);
    }
}
