namespace Game.Entity
{
    /// <summary>
    /// Контракт только для чтения основных боевых характеристик сущности.
    /// </summary>
    public interface IStatsReadonly
    {
        /// <summary>
        /// Показатель Силы (влияет на урон).
        /// </summary>
        int Strength { get; }

        /// <summary>
        /// Показатель Ловкости (снижает расход выносливости).
        /// </summary>
        int Agility { get; }

        /// <summary>
        /// Показатель Живучести (увеличивает запас здоровья и снижает входящий урон).
        /// </summary>
        int Vitality { get; }
    }
}
