using System;
using Resto.Framework.Common;
using Resto.CashServer.Services.Data;

namespace Resto.Front.Common
{
    ///<summary>
    /// Интерфейс, описывающий непосредственный процессор распознавания карты
    ///</summary>
    public interface ICardProcessor
    {
        ///<summary>
        ///
        ///</summary>
        bool Enabled { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="onCardRollStartedEvent"></param>
        void AddCardRollStartHandler(EventHandler onCardRollStartedEvent);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="onCardRollStartedEvent"></param>
        void RemoveCardRollStartHandler(EventHandler onCardRollStartedEvent);
        ///<summary>
        /// Подписываемся на событие прокатки карты
        ///</summary>
        ///<param name="onCardRolledEvent"></param>
        ///<param name="type"></param>
        void AddCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent, string type);
        /// <summary>
        /// Подписываемся на событие прокатки карты
        /// </summary>
        /// <param name="onCardRolledEvent"></param>
        /// <param name="errorHandler"></param>
        /// <param name="type"></param>
        void AddCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent, EventHandler errorHandler, string type);
        ///<summary>
        /// Отписываемся от события прокатки карты
        ///</summary>
        ///<param name="onCardRolledEvent"></param>
        void RemoveCardRolledHandler(EventHandler<EventArgs<ICardInfo>> onCardRolledEvent);
        /// <summary>
        /// Сообщение об ошибке от устройства
        /// </summary>
        /// <param name="onErrorEvent"></param>
        void AddErrorHandler(EventHandler<EventArgs<string>> onErrorEvent);
        ///<summary>
        /// Подключает все доступные на данный момент процессоры
        ///</summary>
        void Attach();
        ///<summary>
        /// Отключает все доступные на данный момент процессоры
        ///</summary>
        void Detach();
    }
}