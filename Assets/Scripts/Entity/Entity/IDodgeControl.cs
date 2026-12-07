namespace Game.Entity
{
    /// <summary>
    /// Контракт управления уклонением (перекатом) сущности.
    /// </summary>
    public interface IDodgeControl
    {
        /// <summary>
        /// Дистанция рывка при уклонении (м).
        /// </summary>
        float DodgeDistance { get; }

        /// <summary>
        /// Длительность фазы уклонения (сек).
        /// </summary>
        float DodgeDuration { get; }

        /// <summary>
        /// Время перезарядки между уклонениями (сек).
        /// </summary>
        float DodgeCooldown { get; }

        /// <summary>
        /// Пытается инициировать уклонение (проверяет и списывает выносливость в боевом режиме).
        /// </summary>
        /// <returns><see langword="true"/>, если уклонение разрешено; иначе — <see langword="false"/>.</returns>
        bool TryStartDodge();

        /// <summary>
        /// Обновляет состояние активного уклонения в данных сессии (для неуязвимости / I-Frames).
        /// </summary>
        /// <param name="isDodging"><see langword="true"/>, если уклонение активно в данный момент; иначе — <see langword="false"/>.</param>
        void SetDodging(bool isDodging);
    }
}
