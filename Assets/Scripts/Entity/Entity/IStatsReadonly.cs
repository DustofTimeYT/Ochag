/// <summary>
/// Контракт только для чтения основных боевых характеристик сущности.
/// </summary>
public interface IStatsReadonly
{
    int Strength { get; }
    int Agility { get; }
    int Vitality { get; }
}