using Game.Entity;

namespace BossEnemy
{
    /// <summary>
    /// Класс, хранящий данные игровой сессии, присущие боссу.
    /// Наследует <see cref="EntitySessionData"/>.
    /// </summary>
    public class BossEnemySessionData : EntitySessionData
    {
        public BossEnemySessionData(EntityConfig config) : base(config)
        {
        }
    }
}
