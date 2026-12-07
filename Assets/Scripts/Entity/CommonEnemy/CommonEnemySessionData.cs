using Game.Entity;

namespace CommonEnemy
{
    /// <summary>
    /// Класс, хранящий данные игровой сессии, присущие обычному врагу.
    /// Наследует <see cref="EntitySessionData"/>.
    /// </summary>
    public class CommonEnemySessionData : EntitySessionData
    {
        public CommonEnemySessionData(EntityConfig config) : base(config)
        {
        }
    }
}
