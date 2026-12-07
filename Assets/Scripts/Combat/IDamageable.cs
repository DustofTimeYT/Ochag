namespace Game.Combat
{
    /// <summary>
    /// Контракт объекта или сущности, способной получать урон и эффекты от атак.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>
        /// Принимает входящее попадание, применяет урон и накладывает эффекты атаки.
        /// </summary>
        /// <param name="hit">Данные о нанесённом ударе.</param>
        void TakeHit(in HitData hit);
    }
}