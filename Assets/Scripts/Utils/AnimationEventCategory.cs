using System;
using System.Collections.Generic;
using System.Text;

namespace Game.Utils
{
    /// <summary>
    /// Константы категорий для группировки событий анимации в инспекторе клипа.
    /// </summary>
    public static class AnimationEventCategory
    {
        public const string General = "Общее";
        public const string Movement = "Движение";
        public const string Combat = "Бой";
        public const string Interaction = "Взаимодействие";
        public const string Audio = "Звуки";
        public const string VFX = "Визуальные эффекты";
    }
}

