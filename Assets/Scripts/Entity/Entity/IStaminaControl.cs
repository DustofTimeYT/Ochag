namespace Game.Entity
{
    /// <summary>
    /// Контракт расхода выносливости на боевые действия (атаки, блок и т.д.).
    /// </summary>
    public interface IStaminaControl
    {
        /// <summary>
        /// Пытается потратить указанное количество выносливости с учётом Ловкости сущности.
        /// </summary>
        /// <param name="staminaCost">Базовая стоимость действия в единицах выносливости.</param>
        /// <returns><see langword="true"/>, если выносливости хватило и она списана; иначе — <see langword="false"/>.</returns>
        bool TryConsumeActionStamina(float staminaCost);
    }
}
