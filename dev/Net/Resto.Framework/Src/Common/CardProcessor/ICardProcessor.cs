using System;
using System.Collections.Generic;

namespace Resto.Framework.Common.CardProcessor
{
    using CardRollFailedHandler = EventHandler<EventArgs<object>>;

    ///<summary>
    /// Интерфейс, описывающий непосредственный процессор распознавания карты
    ///</summary>
    public interface ICardProcessor
    {
        void AddCardRollStartedHandler(EventHandler onCardRollStartedHandler);
        void RemoveCardRollStartedHandler(EventHandler onCardRollStartedHandler);

        /// <summary>
        /// Подписаться на событие прокатки карты.
        /// </summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, string type);

        /// <summary>
        /// Подписаться на событие прокатки карты.
        /// </summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, CardRollFailedHandler errorHandler, string type);

        /// <summary>
        /// Отписаться от события прокатки карты.
        /// </summary>
        void RemoveCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler);

        /// <summary>
        /// Подписаться на событие прокатки карты, приводящее к обработке несколькими парсерами.
        /// </summary>
        void AddMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler, IEnumerable<SubCardHandlerInfo> types);

        /// <summary>
        /// Подписаться на событие прокатки карты, приводящее к обработке несколькими парсерами.
        /// </summary>
        void AddMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler, CardRollFailedHandler errorHandler, IEnumerable<SubCardHandlerInfo> types, int priority);

        /// <summary>
        /// Отписаться от события прокатки карты, приводящее к обработке несколькими парсерами.
        /// </summary>
        void RemoveMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler);

        /// <summary>
        /// Подключить все доступные на данный момент процессоры.
        /// </summary>
        void Attach();

        /// <summary>
        /// Отключить все доступные на данный момент процессоры.
        /// </summary>
        void Detach();

        /// <summary>
        /// Подписаться на событие о завершении прокатки карты. Обработчки вызваны или закончилось ошибкой.
        /// </summary> 
        void AddCardRollCompletedHandler(EventHandler cardRollCompletedHandler);

        /// <summary>
        /// Отписаться от события о завершении прокатки карты.
        /// </summary>
        void RemoveCardRollCompletedHandler(EventHandler cardRollCompletedHandler);

        /// <summary>
        /// Подписаться на событие об ошибке при прокатки карты.
        /// </summary> 
        void AddCardRollFailedHandler(CardRollFailedHandler cardRollFailedHandler);

        /// <summary>
        /// Отписаться от события об ошибке при прокатки карты.
        /// </summary>
        void RemoveCardRollFailedHandler(CardRollFailedHandler cardRollFailedHandler);

        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, CardRollFailedHandler failedHandler, string type, int priority);

        /// <summary>
        /// Устанавливает верхний попрог по приоритету для парсеров и процессоров.
        /// </summary>
        /// <remarks>
        /// Парсеры и процессоры приоритет которых выше <paramref name="priorityThreshold"/>, 
        /// не будут вызываться, пока не будет уничтожен объект, который возвращает функция.
        /// </remarks>
        /// <param name="priorityThreshold">Порог приоритета.</param>
        IDisposable CreateProcessorPriorityThresholdHolder(int priorityThreshold);
    }
}