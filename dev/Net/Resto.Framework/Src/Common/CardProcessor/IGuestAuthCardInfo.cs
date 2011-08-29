using Resto.Framework.Common.CardProcessor;

namespace Resto.CashServer.Services.Data
{
    /// <summary>
    /// Информация о гостевой карте, используемой для авторизации
    /// </summary>
    public interface IGuestAuthCardInfo : ICardInfo
    {
        /// <summary>
        /// Трек карты гостя
        /// </summary>
        string Track { get; }
        /// <summary>
        /// Имя гостя (владельца карты)
        /// </summary>
        string Owner { get; }

        /// <summary>
        /// Платёжный лимит гостя. Если <c>null</c>, то ограничения нет.
        /// </summary>
        decimal? PaymentsLimit { get; }
    }
}
