namespace Game.Entity
{
    /// <summary>
    /// Контракт для управления параметрами передвижения сущности и проверки возможности спринта.
    /// </summary>
    public interface IMoveControl
    {
        /// <summary>
        /// Максимальная скорость передвижения шагом (м/с).
        /// </summary>
        float MaxWalkingSpeed { get; }

        /// <summary>
        /// Максимальная скорость обычного бега (м/с).
        /// </summary>
        float MaxRunningSpeed { get; }

        /// <summary>
        /// Максимальная скорость спринта (м/с).
        /// </summary>
        float MaxSprintingSpeed { get; }

        /// <summary>
        /// Максимальная высота прыжка (м).
        /// </summary>
        float MaxJumpHeight { get; }

        /// <summary>
        /// Пытается списать выносливость для поддержания спринта в текущем кадре.
        /// </summary>
        /// <param name="deltaTime">Время, прошедшее с прошлого кадра (сек).</param>
        /// <returns><see langword="true"/>, если выносливости хватило и спринт разрешён; иначе — <see langword="false"/>.</returns>
        bool TrySprint(float deltaTime);
    }
}
