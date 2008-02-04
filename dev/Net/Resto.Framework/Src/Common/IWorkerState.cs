namespace Resto.Framework.Common
{
    /// <summary>
    /// Интерфейс IWorkerState. Предназначен для получения исполняющим кодом состояния 
    /// вызывающего объекта.
    /// </summary>
    public interface IWorkerState
    {
        /// <summary>
        /// Запрошена отмена операции
        /// </summary>
        bool CancellationPending { get; }
    }
}