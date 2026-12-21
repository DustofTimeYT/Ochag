namespace Game.Entity
{
    /// <summary>
    /// Контракт только для чтения состояния боевого режима сущности.
    /// </summary>
    public interface IBattleModeReadonly
    {
        /// <summary>
        /// Находится ли сущность в боевом режиме в данный момент.
        /// </summary>
        bool IsBattleMode { get; }
    }
}
