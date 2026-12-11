namespace Game.Utils
{
    /// <summary>
    /// Контракт генератора уникальных технических идентификаторов для динамически создаваемых объектов.
    /// </summary>
    public interface IIdGenerator
    {
        /// <summary>
        /// Формирует следующий уникальный технический идентификатор для заданного префикса.
        /// </summary>
        /// <param name="prefix">Префикс идентификатора (например, имя файла конфигурации).</param>
        /// <returns>Уникальный технический идентификатор вида <c>{prefix}_{number}</c>.</returns>
        string Generate(string prefix);
    }
}
