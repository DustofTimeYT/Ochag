using Game.Entity;

namespace Game.Character
{
    /// <summary>
    /// Класс, хранящий изменяемые данные игровой сессии, присущие игровому персонажу.
    /// </summary>
    public class CharacterSessionData : EntitySessionData
    {
        /// <summary>
        /// Инициализирует данные игровой сессии персонажа начальными значениями из конфигурации.
        /// </summary>
        /// <param name="config">Конфигурация игрового персонажа.</param>
        public CharacterSessionData(EntityConfig config) : base(config)
        {
        }
    }
}
