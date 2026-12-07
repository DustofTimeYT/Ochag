namespace Game.Entity
{
    /// <summary>
    /// Контракт только для чтения данных о здоровье сущности.
    /// </summary>
    public interface IHealthReadonly
    {
        /// <summary>
        /// Максимальный запас здоровья сущности.
        /// </summary>
        int MaxHP { get; }

        /// <summary>
        /// Текущий запас здоровья сущности.
        /// </summary>
        int CurrentHP { get; }
    }
}
