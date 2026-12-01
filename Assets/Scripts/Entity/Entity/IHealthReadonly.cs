
/// <summary>
/// Контракт для чтения данных о здоровье сущности.
/// Реализуется моделью <see cref="EntityModel{TSessionData, TGameLogic}"/>.
/// </summary>
public interface IHealthReadonly
{
    public int MaxHP { get; }

    public int CurrentHP { get; }
}
