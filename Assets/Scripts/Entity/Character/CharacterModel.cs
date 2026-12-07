using Game.Entity;

namespace Game.Character
{
    /// <summary>
    /// Фасад для связи логики и данных сессии игрового персонажа с остальной системой.
    /// </summary>
    public class CharacterModel : EntityModel<CharacterSessionData, CharacterGameLogic>, ICharacterControl
    {
        /// <summary>
        /// Инициализирует модель игрового персонажа с данными сессии и правилами логики.
        /// </summary>
        /// <param name="sessionData">Данные игровой сессии персонажа.</param>
        /// <param name="gameLogic">Экземпляр правил игровой логики персонажа.</param>
        public CharacterModel(CharacterSessionData sessionData, CharacterGameLogic gameLogic)
            : base(sessionData, gameLogic)
        {
        }
    }
}
