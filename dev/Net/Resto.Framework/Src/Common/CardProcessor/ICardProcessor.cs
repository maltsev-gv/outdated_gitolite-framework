using System;

namespace Resto.Framework.Common.CardProcessor
{
    ///<summary>
    /// Интерфейс, описывающий непосредственный процессор распознавания карты
    ///</summary>
    public interface ICardProcessor
    {
        bool Enabled { get; set; }

        void AddCardRollStartedHandler(EventHandler onCardRollStartedEvent);
        void RemoveCardRollStartedHandler(EventHandler onCardRollStartedEvent);
        ///<summary>
        /// Подписываемся на событие прокатки карты
        ///</summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> onCardRolledEvent, string type);
        /// <summary>
        /// Подписываемся на событие прокатки карты
        /// </summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> onCardRolledEvent, EventHandler errorHandler, string type);
        ///<summary>
        /// Отписываемся от события прокатки карты
        ///</summary>
        void RemoveCardRolledHandler(EventHandler<CardRolledEventArgs> onCardRolledEvent);
        ///<summary>
        /// Подключает все доступные на данный момент процессоры
        ///</summary>
        void Attach();
        ///<summary>
        /// Отключает все доступные на данный момент процессоры
        ///</summary>
        void Detach();
        /// <summary>
        /// Подписка на событие о завершении прокатки карты. Обработчки вызваны или закончилось ошибкой.
        /// </summary>
        void AddCardRollCompletedHandler(EventHandler сardRollCompletedHandler);
        /// <summary>
        /// Отписка от события о завершении прокатки карты.
        /// </summary>
        void RemoveCardRollCompletedHandler(EventHandler сardRollCompletedHandler);
    }
}