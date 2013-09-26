using System;
using Resto.Framework.Common.CardProcessor;

namespace Resto.Input.Processors
{
    /// <summary>
    /// Перечисление событий, которые генерируются процессором
    /// </summary>
    public enum KeyLockStatusEvents
    {
        Ok,          // Указывает на отсутствие ошибок связи с устройством
        Error,       // Указывает на наличие ошибок связи с устройством
        KeyInserted, // Ключ вставлен
        KeyRemoved   // Ключ удален
    }

    /// <summary>
    /// Класс, содержащий данные о текущем состоянии
    /// </summary>
    public abstract class KeyLockStateBase
    {
        /// <summary>
        /// Вставлен ли ключ
        /// </summary>
        public abstract bool IsKeyInserted { get; }

        /// <summary>
        /// Серийный номер ключа. Имеет смысл только если IsKeyInserted равно true.
        /// </summary>
        public abstract string SerialNumber { get; }

        /// <summary>
        /// Имеется ли ошибка связи с устройством
        /// </summary>
        public abstract bool IsError { get; }
    }

    /// <summary>
    /// Класс, содержащий данные о событии
    /// </summary>
    public abstract class KeyLockStatusUpdateEventArgsBase : EventArgs
    {
        /// <summary>
        /// Тип события
        /// </summary>
        public abstract KeyLockStatusEvents Status { get; }

        /// <summary>
        /// Состояние до срабатывание события
        /// </summary>
        public abstract KeyLockStateBase OldState { get; }

        /// <summary>
        /// Состояние после срабатывания события
        /// </summary>
        public abstract KeyLockStateBase NewState { get; }
    }

    /// <summary>
    /// Базовый класс для процессоров, отвечающих за авторизацию по ключу
    /// </summary>
    public abstract class KeyLockProcessorBase : Processor
    {
        /// <summary>
        /// Делегат уведомляет приложение при изменении состояния устройства
        /// </summary>
        public EventHandler<KeyLockStatusUpdateEventArgsBase> StatusUpdateEventHandler;

        /// <summary>
        /// Очищает очередь событий
        /// </summary>
        /// <param name="unFreezeEvents">следует ли размораживать генерацию событий из очереди</param>
        public abstract void ClearInput(bool unFreezeEvents);

        /// <summary>
        /// Если true, то события не генерируются, но продолжают накапливаться во внутреннем буфере до тех пор, пока свойство не будет установлено в false.
        /// Если false, то генерируются все события из очереди
        /// </summary>
        public abstract bool FreezeEvents { get; set; }

        protected void OnStatusUpdateEvent(object sender, KeyLockStatusUpdateEventArgsBase e)
        {
            if (StatusUpdateEventHandler != null)
            {
                StatusUpdateEventHandler(sender, e);
            }
        }

    }
}