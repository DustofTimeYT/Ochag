using System.Collections.Generic;

namespace Game.Utils
{
    /// <summary>
    /// Генератор уникальных технических идентификаторов на основе монотонного счётчика по префиксу.
    /// </summary>
    public class IdGenerator : IIdGenerator
    {
        private const string FallbackPrefix = "Object";

        private readonly Dictionary<string, int> _counters = new();

        /// <inheritdoc />
        public string Generate(string prefix)
        {
            string normalizedPrefix = string.IsNullOrWhiteSpace(prefix) ? FallbackPrefix : prefix;

            if (_counters.TryGetValue(normalizedPrefix, out int currentCount))
            {
                currentCount++;
            }
            else
            {
                currentCount = 1;
            }

            _counters[normalizedPrefix] = currentCount;
            return $"{normalizedPrefix}_{currentCount}";
        }
    }
}
