namespace Game.Utils
{
    /// <summary>
    /// Контракт сервиса централизованного покадрового обновления объектов <see cref="ITickable"/>.
    /// </summary>
    public interface ITickService
    {
        /// <summary>
        /// Приостановлено ли выполнение покадровых обновлений.
        /// </summary>
        bool IsPaused { get; }

        /// <summary>
        /// Устанавливает состояние паузы для всех зарегистрированных объектов <see cref="ITickable"/>.
        /// </summary>
        /// <param name="isPaused"><see langword="true"/>, чтобы поставить обновления на паузу; иначе — <see langword="false"/>.</param>
        void SetPaused(bool isPaused);

        /// <summary>
        /// Регистрирует объект для ежекадрового вызова <see cref="ITickable.Tick"/>.
        /// </summary>
        /// <param name="tickable">Обновляемый объект.</param>
        void Register(ITickable tickable);

        /// <summary>
        /// Исключает объект из цикла ежекадрового обновления.
        /// </summary>
        /// <param name="tickable">Обновляемый объект.</param>
        void Unregister(ITickable tickable);
    }
}
