namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Интерфейс для обертки над элементом, который необходимо искать
    /// </summary>
    /// <typeparam name="T">Тип элемента, который нужно искать</typeparam>
    public interface ISearchable<T> : ISearchable
    {
        /// <summary>
        /// Элемент, над которым создана обертка
        /// </summary>
        T SearchItem { get; }
    }
}