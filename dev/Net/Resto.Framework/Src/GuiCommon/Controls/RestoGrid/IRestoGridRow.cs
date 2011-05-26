namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Описывает рекорд Грида.
    /// </summary>
    public interface IRestoGridRow
    {
        /// <summary>
        /// Если true, то рекорд пустой.
        /// </summary>
        bool IsEmptyRecord { get; }
    }
}
