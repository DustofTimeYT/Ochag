/// <summary>
/// Контракт объекта или сущности, способной получать урон и эффекты от атак.
/// </summary>
public interface IDamageable
{
    void TakeHit(in HitData hit);
}
