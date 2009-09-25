namespace Resto.Framework.Common.CardProcessor
{
    public interface ICardInfo
    {
        /// <summary>
        /// Возвращает тип карты.
        /// Один и тот же экземпляр всегда должен возвращать одно и то же значение
        /// </summary>
        string GetCardType();
    }
}