namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Интерфейс, реализуемый для отображения результатов поиска.
    /// </summary>
    public interface ISearchable
    {
        /// <summary>
        /// Заголовок элемента при выдаче в результатах поиска.
        /// </summary>
        string SearchDisplayName { get; }
    }
}
