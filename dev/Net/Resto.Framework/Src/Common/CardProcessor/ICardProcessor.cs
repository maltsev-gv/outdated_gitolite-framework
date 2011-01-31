using System;
using System.Collections.Generic;

namespace Resto.Framework.Common.CardProcessor
{
    ///<summary>
    /// Интерфейс, описывающий непосредственный процессор распознавания карты
    ///</summary>
    public interface ICardProcessor
    {
        void AddCardRollStartedHandler(EventHandler onCardRollStartedHandler);
        void RemoveCardRollStartedHandler(EventHandler onCardRollStartedHandler);
        /// <summary>Подписыться на событие прокатки карты.</summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, string type);
        /// <summary>Подписаться на событие прокатки карты.</summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, EventHandler errorHandler, string type);
        /// <summary>Подписаться на событие прокатки карты.</summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, EventHandler errorHandler, string type, ICardParserSettings settings);
        /// <summary>Подписаться на событие прокатки карты.</summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, EventHandler errorHandler, string type, int priority);
        /// <summary>Подписаться на событие прокатки карты.</summary>
        void AddCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler, EventHandler errorHandler, string type, int priority, ICardParserSettings settings);
        /// <summary>Отписаться от события прокатки карты.</summary>
        void RemoveCardRolledHandler(EventHandler<CardRolledEventArgs> cardRolledHandler);
        /// <summary>Подписаться на событие прокатки карты, приводящей к обработке несколькими парсерами.</summary>
        void AddMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler, IEnumerable<SubCardHandlerInfo> types);
        /// <summary>Подписаться на событие прокатки карты, приводящей к обработке несколькими парсерами.</summary>
        void AddMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler, EventHandler errorHandler, IEnumerable<SubCardHandlerInfo> types);
        /// <summary>Отписаться от события прокатки карты, приводящей к обработке несколькими парсерами.</summary>
        void RemoveMultCardRolledHandler(EventHandler<MultCardRolledEventArgs> multCardRolledHandler);
        /// <summary>Подключить все доступные на данный момент процессоры.</summary>
        void Attach();
        /// <summary>Отключить все доступные на данный момент процессоры.</summary>
        void Detach();
        /// <summary>Подписаться на событие о завершении прокатки карты. Обработчки вызваны или закончилось ошибкой.</summary>
        void AddCardRollCompletedHandler(EventHandler сardRollCompletedHandler);
        /// <summary>Отписаться от события о завершении прокатки карты.</summary>
        void RemoveCardRollCompletedHandler(EventHandler сardRollCompletedHandler);
    }
}