using Entity;
using UnityEngine;

namespace Character
{
    /// <summary>
    /// Класс, хранящий данные игровой сессии, присущие персонажу.
    /// Наследует <see cref="EntitySessionData"/>.
    /// </summary>
    public class CharacterSessionData : EntitySessionData
    {
        public CharacterSessionData(EntityConfig config) : base(config)
        {
        }
    }
}
